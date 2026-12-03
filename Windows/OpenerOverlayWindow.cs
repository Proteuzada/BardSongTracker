using BardSongTracker.Openers;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using System;
using System.Numerics;

namespace BardSongTracker.Windows
{
    public class OpenerOverlayWindow : Window, IDisposable
    {
        private readonly Configuration configuration;
        private readonly OpenerPractice practice;
        private readonly ITextureProvider textures;
        private readonly IDataManager data;

        internal OpenerOverlayWindow(
            Configuration configuration,
            OpenerPractice practice,
            ITextureProvider textures,
            IDataManager data) : base(
            "BardSongTrackerOpener",
            ImGuiWindowFlags.NoTitleBar |
            ImGuiWindowFlags.NoBackground |
            ImGuiWindowFlags.NoScrollbar |
            ImGuiWindowFlags.AlwaysAutoResize |
            ImGuiWindowFlags.NoFocusOnAppearing |
            ImGuiWindowFlags.NoNav)
        {
            this.IsOpen = true;
            this.RespectCloseHotkey = false;
            this.SizeCondition = ImGuiCond.Always;
            this.configuration = configuration;
            this.practice = practice;
            this.textures = textures;
            this.data = data;
        }

        public void Dispose() { }

        public override bool DrawConditions()
        {
            if (!configuration.ShowOpenerOverlay)
                return false;

            return practice.Copy().Opener != null;
        }

        public override void PreDraw()
        {
            var viewport = ImGui.GetMainViewport();
            var x = viewport.WorkPos.X + viewport.WorkSize.X * 0.5f - 280f;
            var y = viewport.WorkPos.Y + viewport.WorkSize.Y * 0.74f;
            ImGui.SetNextWindowPos(new Vector2(x, y), ImGuiCond.FirstUseEver);
        }

        public override void Draw()
        {
            var score = practice.Copy();
            if (score.Burst)
            {
                if (score.BurstOpen)
                    DrawBurst(score);
                else
                    DrawCountdown(score);
                return;
            }

            var opener = score.Opener;
            var steps = score.Steps;
            if (opener == null || steps.Length == 0)
                return;

            var scale = Math.Clamp(configuration.OpenerScale, 0.7f, 2.2f);
            var icon = 42f * scale;
            var gap = 6f * scale;
            const int window = 9;
            var done = score.Index >= steps.Length;
            var current = done ? steps.Length - 1 : score.Index;
            var start = Math.Max(0, current - 1);
            var shown = Math.Min(window, steps.Length - start);
            var rowWidth = shown * icon + Math.Max(0, shown - 1) * gap;
            var name = done ? "Opener complete" : steps[score.Index].Name;
            var title = opener.JobName + "  ·  " + opener.Title;
            var scoreLine = done
                ? $"Hits {score.Hits}    Misses {score.Misses}"
                : $"Step {score.Index + 1} / {steps.Length}    Hits {score.Hits}    Misses {score.Misses}";
            var potLabel = configuration.CountOpenerTinctures ? "Tincture" : "No tincture";
            var potWidth = ImGui.CalcTextSize(potLabel).X + 16f;
            var resetWidth = ImGui.CalcTextSize("Reset").X + 16f;
            var rotationWidth = ImGui.CalcTextSize("Rotation").X + 16f;

            var pad = 12f;
            var textWidth = Math.Max(
                ImGui.CalcTextSize(title).X + 18f + rotationWidth + potWidth + resetWidth,
                Math.Max(ImGui.CalcTextSize(name).X, ImGui.CalcTextSize(scoreLine).X));
            var width = Math.Max(rowWidth, textWidth) + pad * 2f;
            var height = pad + ImGui.GetTextLineHeight() * 2f + 8f + icon + 8f + ImGui.GetTextLineHeight() + pad;
            if (!score.Listening)
                height += ImGui.GetTextLineHeight() + 4f;

            var origin = ImGui.GetCursorScreenPos();
            var drawList = ImGui.GetWindowDrawList();
            var max = origin + new Vector2(width, height);
            drawList.AddRectFilled(origin, max, ImGui.ColorConvertFloat4ToU32(new Vector4(0.04f, 0.05f, 0.07f, 0.88f)), 8f);
            drawList.AddRect(origin, max, ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, 0.12f)), 8f);

            var cursor = origin + new Vector2(pad, pad);
            drawList.AddText(cursor, ImGui.ColorConvertFloat4ToU32(new Vector4(0.78f, 0.88f, 1f, 1f)), title);
            cursor.Y += ImGui.GetTextLineHeight() + 2f;
            var scoreColor = score.Misses == 0
                ? new Vector4(0.55f, 0.9f, 0.62f, 1f)
                : new Vector4(1f, 0.72f, 0.45f, 1f);
            drawList.AddText(cursor, ImGui.ColorConvertFloat4ToU32(scoreColor), scoreLine);
            cursor.Y += ImGui.GetTextLineHeight() + 8f;

            for (var i = 0; i < shown; i++)
            {
                var stepIndex = start + i;
                var step = steps[stepIndex];
                var iconId = stepIndex == score.Index && score.CurrentIcon != 0 ? score.CurrentIcon : step.IconAction;
                var slot = cursor + new Vector2(i * (icon + gap), 0f);
                DrawIcon(drawList, slot, icon, iconId);
                var border = Border(stepIndex, score, done);
                drawList.AddRect(slot, slot + new Vector2(icon, icon), ImGui.ColorConvertFloat4ToU32(border), 4f, ImDrawFlags.RoundCornersAll, stepIndex == score.Index ? 2.5f : 1.5f);
                if (stepIndex < score.Index)
                    drawList.AddRectFilled(slot, slot + new Vector2(icon, icon), ImGui.ColorConvertFloat4ToU32(new Vector4(0.15f, 0.45f, 0.22f, 0.28f)), 4f);
            }

            cursor.Y += icon + 8f;
            var nameColor = done
                ? new Vector4(0.55f, 0.9f, 0.62f, 1f)
                : score.Flash
                    ? new Vector4(1f, 0.45f, 0.4f, 1f)
                    : new Vector4(0.94f, 0.94f, 0.96f, 1f);
            drawList.AddText(cursor, ImGui.ColorConvertFloat4ToU32(nameColor), name);

            ImGui.Dummy(new Vector2(width, height));
            ImGui.SetCursorScreenPos(origin + new Vector2(width - pad - resetWidth - 6f - potWidth - 6f - rotationWidth, pad));
            if (ImGui.SmallButton("Rotation"))
                ImGui.OpenPopup("bst-rotation");
            if (ImGui.BeginPopup("bst-rotation"))
            {
                var currentId = configuration.OpenerVariantFor(opener.JobId);
                foreach (var choice in OpenerCatalog.Rotations)
                {
                    var available = choice.Id == "standard" || OpenerCatalog.HasVariant(opener.JobId, choice.Id);
                    if (ImGui.MenuItem(choice.Label, "", available && currentId == choice.Id, available) && available)
                        configuration.SetOpenerVariant(opener.Abbreviation, choice.Id);
                }

                ImGui.EndPopup();
            }

            ImGui.SameLine(0f, 6f);
            var potOn = configuration.CountOpenerTinctures;
            if (potOn)
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.22f, 0.42f, 0.26f, 1f));
            if (ImGui.SmallButton(potLabel))
            {
                configuration.CountOpenerTinctures = !potOn;
                configuration.Save();
            }

            if (potOn)
                ImGui.PopStyleColor();
            ImGui.SameLine(0f, 6f);
            if (ImGui.SmallButton("Reset"))
                practice.Reset();

            if (!score.Listening)
            {
                ImGui.SetCursorScreenPos(origin + new Vector2(pad, height - pad - ImGui.GetTextLineHeight()));
                ImGui.TextDisabled("Action reading is not available in this client.");
            }
        }

        private void DrawCountdown(OpenerScore score)
        {
            var title = score.BurstTitle.Length == 0
                ? "Burst"
                : score.BurstTitle + " in " + score.BurstCountdown;
            var names = BurstNames(score);
            var pad = 10f;
            var width = Math.Max(ImGui.CalcTextSize(title).X, ImGui.CalcTextSize(names).X) + pad * 2f;
            var height = pad + ImGui.GetTextLineHeight() * (names.Length == 0 ? 1 : 2) + (names.Length == 0 ? 0 : 2f) + pad;
            var origin = ImGui.GetCursorScreenPos();
            var drawList = ImGui.GetWindowDrawList();
            var max = origin + new Vector2(width, height);
            drawList.AddRectFilled(origin, max, ImGui.ColorConvertFloat4ToU32(new Vector4(0.04f, 0.05f, 0.07f, 0.72f)), 8f);
            drawList.AddText(origin + new Vector2(pad, pad), ImGui.ColorConvertFloat4ToU32(new Vector4(0.78f, 0.88f, 1f, 1f)), title);
            if (names.Length > 0)
                drawList.AddText(origin + new Vector2(pad, pad + ImGui.GetTextLineHeight() + 2f), ImGui.ColorConvertFloat4ToU32(new Vector4(0.75f, 0.75f, 0.78f, 1f)), names);
            ImGui.Dummy(new Vector2(width, height));
        }

        private void DrawBurst(OpenerScore score)
        {
            var steps = score.BurstSteps;
            if (steps.Length == 0)
            {
                DrawCountdown(score);
                return;
            }

            var scale = Math.Clamp(configuration.OpenerScale, 0.7f, 2.2f);
            var icon = 42f * scale;
            var gap = 6f * scale;
            var title = score.BurstTitle + " cooldowns";
            var names = BurstNames(score);
            var pad = 12f;
            var rowWidth = steps.Length * icon + Math.Max(0, steps.Length - 1) * gap;
            var textWidth = Math.Max(ImGui.CalcTextSize(title).X, ImGui.CalcTextSize(names).X);
            var width = Math.Max(rowWidth, textWidth) + pad * 2f;
            var height = pad + ImGui.GetTextLineHeight() + 8f + icon + 8f + ImGui.GetTextLineHeight() + pad;
            var origin = ImGui.GetCursorScreenPos();
            var drawList = ImGui.GetWindowDrawList();
            var max = origin + new Vector2(width, height);
            drawList.AddRectFilled(origin, max, ImGui.ColorConvertFloat4ToU32(new Vector4(0.04f, 0.05f, 0.07f, 0.88f)), 8f);
            drawList.AddRect(origin, max, ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, 0.12f)), 8f);
            drawList.AddText(origin + new Vector2(pad, pad), ImGui.ColorConvertFloat4ToU32(new Vector4(0.78f, 0.88f, 1f, 1f)), title);

            var row = origin + new Vector2(pad, pad + ImGui.GetTextLineHeight() + 8f);
            for (var i = 0; i < steps.Length; i++)
            {
                var done = i < score.BurstDone.Length && score.BurstDone[i];
                var slot = row + new Vector2(i * (icon + gap), 0f);
                DrawIcon(drawList, slot, icon, steps[i].IconAction);
                var border = done
                    ? new Vector4(0.35f, 0.82f, 0.45f, 1f)
                    : new Vector4(0.95f, 0.82f, 0.35f, 1f);
                drawList.AddRect(slot, slot + new Vector2(icon, icon), ImGui.ColorConvertFloat4ToU32(border), 4f, ImDrawFlags.RoundCornersAll, done ? 1.5f : 2.5f);
                if (done)
                    drawList.AddRectFilled(slot, slot + new Vector2(icon, icon), ImGui.ColorConvertFloat4ToU32(new Vector4(0.15f, 0.45f, 0.22f, 0.28f)), 4f);
            }

            drawList.AddText(row + new Vector2(0f, icon + 8f), ImGui.ColorConvertFloat4ToU32(new Vector4(0.94f, 0.94f, 0.96f, 1f)), names);
            ImGui.Dummy(new Vector2(width, height));
        }

        private static string BurstNames(OpenerScore score)
        {
            var names = new System.Collections.Generic.List<string>();
            for (var i = 0; i < score.BurstSteps.Length; i++)
            {
                if (i < score.BurstDone.Length && score.BurstDone[i])
                    continue;
                names.Add(score.BurstSteps[i].Name);
            }

            return names.Count == 0 ? "Window clear" : string.Join("  ·  ", names);
        }

        private void DrawIcon(ImDrawListPtr drawList, Vector2 slot, float size, uint iconAction)
        {
            var icon = IconId(iconAction);
            if (icon == 0)
            {
                drawList.AddRectFilled(slot, slot + new Vector2(size, size), ImGui.ColorConvertFloat4ToU32(new Vector4(0.2f, 0.2f, 0.24f, 1f)), 4f);
                return;
            }

            var handle = textures.GetFromGameIcon(icon).GetWrapOrEmpty().Handle;
            drawList.AddImage(handle, slot, slot + new Vector2(size, size));
        }

        private uint IconId(uint actionId)
        {
            if (actionId == OpenerCatalog.PotionIcon)
                return OpenerCatalog.PotionIcon;
            if (actionId == 0)
                return 0;

            try
            {
                var sheet = data.GetExcelSheet<Lumina.Excel.Sheets.Action>();
                if (sheet.TryGetRow(actionId, out var row) && row.Icon != 0)
                    return row.Icon;
            }
            catch (Exception)
            {
            }

            return 0;
        }

        private static Vector4 Border(int stepIndex, OpenerScore score, bool done)
        {
            if (!done && stepIndex == score.Index && score.Flash)
                return new Vector4(1f, 0.28f, 0.24f, 1f);
            if (!done && stepIndex == score.Index)
                return new Vector4(0.95f, 0.82f, 0.35f, 1f);
            if (stepIndex < score.Index)
                return new Vector4(0.35f, 0.82f, 0.45f, 1f);
            return new Vector4(1f, 1f, 1f, 0.18f);
        }
    }
}
