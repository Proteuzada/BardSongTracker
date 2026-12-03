using Dalamud.Game.ClientState.JobGauge.Types;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;
using System;
using ActionRow = Lumina.Excel.Sheets.Action;
using System.Collections.Generic;

namespace BardSongTracker.Openers
{
    /// <summary>
    /// Watches the actions the player sends and scores them against the job opener.
    /// Peloton can be skipped. A tincture is a required step while Count tinctures is on,
    /// and it is left out of the strip while that option is off.
    /// </summary>
    internal sealed unsafe class OpenerPractice : IDisposable
    {
        private const int Peloton = 7557;
        private const string SendSignature =
            "48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B E9 41 0F B7 D9";

        private delegate void SendActionDelegate(
            ulong targetObjectId,
            ActionType actionType,
            uint actionId,
            ushort sequence,
            long a5,
            long a6,
            long a7,
            long a8,
            long a9);

        private readonly IDataManager data;
        private readonly IJobGauges gauges;
        private readonly IPluginLog log;
        private readonly Dictionary<uint, uint> categories = new();
        private readonly Hook<SendActionDelegate>? sendAction;
        private readonly object gate = new();

        private JobOpener? opener;
        private OpenerStep[] steps = [];
        private uint jobId;
        private string variantId = "standard";
        private bool countTinctures = true;
        private int index;
        private int hits;
        private int misses;
        private long missUntil;
        private long clearAt;
        private bool wasCombat;
        private uint lastAction;
        private ActionType lastType;
        private long lastTick;

        public OpenerPractice(IGameInteropProvider interop, IDataManager data, IJobGauges gauges, IPluginLog log)
        {
            this.data = data;
            this.gauges = gauges;
            this.log = log;
            var check = OpenerCatalog.SelfCheck();
            if (check != null)
                log.Error("Opener table failed self-check: " + check);

            try
            {
                sendAction = interop.HookFromSignature<SendActionDelegate>(SendSignature, SendDetour);
                sendAction.Enable();
            }
            catch (Exception ex)
            {
                log.Error("Opener action hook failed: " + ex.Message);
                sendAction?.Dispose();
                sendAction = null;
            }
        }

        public bool Listening => sendAction != null;

        public void Dispose()
        {
            sendAction?.Dispose();
        }

        public void Tick(IPlayerCharacter? player, Configuration configuration)
        {
            var nextJob = player?.ClassJob.RowId ?? 0;
            var nextVariant = configuration.OpenerVariantFor(nextJob);
            var nextPots = configuration.CountOpenerTinctures;
            var inCombat = player != null && player.StatusFlags.HasFlag(StatusFlags.InCombat);
            lock (gate)
            {
                if (nextJob != jobId || nextVariant != variantId || nextPots != countTinctures)
                {
                    jobId = nextJob;
                    variantId = nextVariant;
                    countTinctures = nextPots;
                    opener = OpenerCatalog.ForVariant(nextJob, nextVariant);
                    steps = ShownSteps(opener, nextPots);
                    ClearScore();
                }

                if (wasCombat && !inCombat && (index > 0 || misses > 0))
                    clearAt = Environment.TickCount64 + 2000;
                if (!wasCombat && inCombat)
                    clearAt = 0;
                wasCombat = inCombat;
                if (clearAt != 0 && Environment.TickCount64 >= clearAt)
                {
                    clearAt = 0;
                    ClearScore();
                }
            }
        }

        public void Reset()
        {
            lock (gate)
                ClearScore();
        }

        public OpenerScore Copy()
        {
            lock (gate)
            {
                var step = index >= 0 && index < steps.Length ? steps[index] : default;
                return new OpenerScore
                {
                    Opener = opener,
                    Steps = steps,
                    Index = index,
                    Hits = hits,
                    Misses = misses,
                    Flash = Environment.TickCount64 < missUntil,
                    Listening = sendAction != null,
                    CurrentIcon = step.IconAction == 0 ? 0 : ShownIcon(step),
                };
            }
        }

        private void SendDetour(
            ulong targetObjectId,
            ActionType actionType,
            uint actionId,
            ushort sequence,
            long a5,
            long a6,
            long a7,
            long a8,
            long a9)
        {
            try
            {
                Note(actionType, actionId);
            }
            catch (Exception ex)
            {
                log.Error("Opener score failed: " + ex.Message);
            }

            sendAction!.Original(targetObjectId, actionType, actionId, sequence, a5, a6, a7, a8, a9);
        }

        private void Note(ActionType type, uint actionId)
        {
            if (actionId == 0)
                return;

            var now = Environment.TickCount64;
            lock (gate)
            {
                if (opener == null || index >= steps.Length)
                    return;
                if (actionId == lastAction && type == lastType && now - lastTick < 80)
                    return;
                lastAction = actionId;
                lastType = type;
                lastTick = now;

                var step = steps[index];
                if (Matches(step, type, actionId))
                {
                    Advance();
                    return;
                }

                var look = index;
                while (look < steps.Length && Optional(steps[look]) && !Matches(steps[look], type, actionId))
                    look++;
                if (look != index && look < steps.Length && Matches(steps[look], type, actionId))
                {
                    index = look;
                    Advance();
                    return;
                }

                if (type != ActionType.Action || !Counts(actionId))
                    return;

                misses++;
                missUntil = now + 700;
            }
        }

        private void Advance()
        {
            index++;
            hits++;
            missUntil = 0;
        }

        private void ClearScore()
        {
            index = 0;
            hits = 0;
            misses = 0;
            missUntil = 0;
            clearAt = 0;
            lastAction = 0;
        }

        private bool Matches(OpenerStep step, ActionType type, uint actionId)
        {
            if (step.Kind == StepKind.Potion)
                return type == ActionType.Item;

            if (type != ActionType.Action)
                return false;

            if (step.Kind == StepKind.Dance)
            {
                var expected = LiveDance();
                if (expected != 0)
                    return actionId == expected || Adjusted(actionId) == expected;
            }

            if (Listed(step, actionId) || Listed(step, Adjusted(actionId)))
                return true;

            var adjusted = Adjusted(actionId);
            for (var i = 0; i < step.Ids.Length; i++)
            {
                if (Adjusted(step.Ids[i]) == actionId || Adjusted(step.Ids[i]) == adjusted)
                    return true;
            }

            return false;
        }

        private static bool Listed(OpenerStep step, uint actionId)
        {
            for (var i = 0; i < step.Ids.Length; i++)
            {
                if (step.Ids[i] == actionId)
                    return true;
            }

            return false;
        }

        private static OpenerStep[] ShownSteps(JobOpener? source, bool countTinctures)
        {
            if (source == null)
                return [];
            if (countTinctures)
                return source.Steps;

            var kept = new List<OpenerStep>(source.Steps.Length);
            foreach (var step in source.Steps)
            {
                if (step.Kind != StepKind.Potion)
                    kept.Add(step);
            }

            return kept.ToArray();
        }

        private static bool Optional(OpenerStep step) =>
            step.Ids.Length == 1 && step.Ids[0] == Peloton;

        private uint ShownIcon(OpenerStep step)
        {
            if (step.Kind == StepKind.Dance)
            {
                var expected = LiveDance();
                if (expected != 0)
                    return expected;
            }

            return step.IconAction;
        }

        private uint LiveDance()
        {
            if (jobId != 38)
                return 0;

            try
            {
                var gauge = gauges.Get<DNCGauge>();
                return gauge.IsDancing ? gauge.NextStep : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private uint Adjusted(uint actionId)
        {
            if (actionId == 0)
                return 0;

            try
            {
                var manager = ActionManager.Instance();
                if (manager == null)
                    return actionId;
                var adjusted = manager->GetAdjustedActionId(actionId);
                return adjusted == 0 ? actionId : adjusted;
            }
            catch (Exception)
            {
                return actionId;
            }
        }

        private bool Counts(uint actionId)
        {
            if (categories.TryGetValue(actionId, out var category))
                return category is 2 or 3 or 4;

            uint found = 0;
            try
            {
                var sheet = data.GetExcelSheet<ActionRow>();
                if (sheet.TryGetRow(actionId, out var row))
                    found = row.ActionCategory.RowId;
            }
            catch (Exception)
            {
                found = 0;
            }

            categories[actionId] = found;
            return found is 2 or 3 or 4;
        }
    }

    internal sealed class OpenerScore
    {
        public JobOpener? Opener { get; init; }
        public OpenerStep[] Steps { get; init; } = [];
        public int Index { get; init; }
        public int Hits { get; init; }
        public int Misses { get; init; }
        public bool Flash { get; init; }
        public bool Listening { get; init; }
        public uint CurrentIcon { get; init; }
    }
}
