using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

using System;
using System.Collections.Generic;
using System.Numerics;

using PeepingCat.UI;

namespace PeepingCat.Windows {
    public enum TargetCountMode { None, Main, StalkTargeting, StalkTargeted, StalkOwnCompanion }
    
    public static class ViewerRow {
        private static float stats;
        
        public static void Draw(Plugin plugin, Plugin.ViewerInfo viewer, HashSet<Plugin.ViewerInfo> allViewers, bool showTime = true, Vector4? colourOverride = null, TargetCountMode countMode = TargetCountMode.None) {
            var cfg = plugin.Configuration;
            var color = colourOverride ?? GetColor(plugin, viewer);
            var time = FormatTime(viewer.LastSeen, cfg.Use24HourTime);

            ImGui.PushStyleColor(ImGuiCol.Text, color);
            ImGui.Selectable(viewer.Name, false);

            float windowWidth = ImGui.GetWindowContentRegionMax().X - ImGui.GetWindowContentRegionMin().X;
            ImGui.PopStyleColor();

            if (ImGui.IsItemHovered()) {
                if (countMode != TargetCountMode.None && cfg.ShowTargetCount && !plugin.CountersPaused()) {
                    string span = countMode == TargetCountMode.Main ? "Session" : "Total";

                    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(10f, 8f));
                    ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 8f);
                    ImGui.PushStyleVar(ImGuiStyleVar.CellPadding, new Vector2(12f, 3f));
                    ImGui.BeginTooltip();

                    float tableLeft = ImGui.GetCursorScreenPos().X;
                    stats = 0f;
                    
                    if (ImGui.BeginTable("##targetStats", 3, ImGuiTableFlags.SizingFixedFit)) {
                        StatRow(FontAwesomeIcon.Stopwatch, "Last", string.Empty, cfg.PauseCountersInDuty && viewer.SeenInDuty && viewer.LastTime == TimeSpan.Zero ? "In Duty" : FormatTime(viewer.LastTime));
                        StatRow(FontAwesomeIcon.Clock, span, CountText(viewer.TargetCount), FormatTime(viewer.SessionTime));

                        if (countMode == TargetCountMode.Main) {
                            var total = plugin.GetTotal(viewer, false);
                            StatRow(FontAwesomeIcon.ChartBar, "Total", CountText(total.Count), FormatTime(total.Time));

                            if (cfg.ShowGlobalTotal) {
                                var global = plugin.GetTotal(viewer, true);
                                StatRow(FontAwesomeIcon.Globe, "Global", CountText(global.Count), FormatTime(global.Time));
                            }
                        }

                        ImGui.EndTable();
                    }
                    
                    bool showNote = countMode == TargetCountMode.Main ? cfg.HideTargetNotes is not (1 or 3) : cfg.HideTargetNotes is not (2 or 3);
                    if (showNote) {
                        string note = countMode == TargetCountMode.Main ? "Peeping Cat starts a session whenever you're logged in." : "Total only counts while this window is open.";
                        if (countMode == TargetCountMode.StalkOwnCompanion) {
                            if (cfg.CompanionAlwaysRecord) {
                                note = "Counts while this Minion/Pet is out, even with this window closed.";
                            }
                        }

                        DrawNote(note, tableLeft);
                    }

                    ImGui.EndTooltip();
                    ImGui.PopStyleVar(3);
                }
                
                if (viewer.isLoaded) {
                    plugin.SetHoverFocus(viewer);
                }

                if (ImGui.IsMouseClicked(ImGuiMouseButton.Left)) {
                    plugin.TargetCharacter(viewer);
                    ImGui.SetWindowFocus(ImU8String.Empty);
                }
                if (ImGui.IsMouseClicked(ImGuiMouseButton.Right)) {
                    ImGui.OpenPopup($"ContextMenu_{viewer.Name}");
                }
            }

            Popup.Draw(plugin, viewer);

            if (showTime && cfg.ShowTimestamps) {
                ImGui.PushStyleColor(ImGuiCol.Text, color);
                ImGui.SameLine(windowWidth - ImGui.CalcTextSize(time).X);
                ImGui.TextUnformatted(time);
                ImGui.PopStyleColor();
            }
        }

        private static string CountText(int count) => $"{count} {(count == 1 ? "time" : "times")}";

        private static void StatRow(FontAwesomeIcon icon, string label, string count, string time) {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();

            float startX = ImGui.GetCursorPosX();
            using (ImRaii.PushFont(UiBuilder.IconFont)) {
                ImGui.TextColored(Theme.Icon, icon.ToIconString());
            }

            ImGui.SameLine(startX + 30f * ImGuiHelpers.GlobalScale);
            ImGui.TextColored(Theme.Muted, label);

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(count);

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(time);
            stats = Math.Max(stats, ImGui.GetItemRectMax().X);
        }

        private static void DrawNote(string note, float tableLeft) {
            ImGui.Spacing();

            float noteX = ImGui.GetCursorPosX();
            float noteY = ImGui.GetCursorPosY();

            ImGui.SetCursorPosX(noteX + 30f * ImGuiHelpers.GlobalScale);
            ImGui.PushTextWrapPos(noteX + (stats - tableLeft));
            ImGui.SetWindowFontScale(0.85f);
            ImGui.TextDisabled(note);
            ImGui.SetWindowFontScale(1f);
            ImGui.PopTextWrapPos();

            float noteHeight = ImGui.GetItemRectSize().Y;
            float endY = ImGui.GetCursorPosY();

            using (ImRaii.PushFont(UiBuilder.IconFont)) {
                ImGui.SetCursorPos(new Vector2(noteX, noteY + (noteHeight - ImGui.GetTextLineHeight()) * 0.5f));
                ImGui.TextDisabled(FontAwesomeIcon.InfoCircle.ToIconString());
            }

            ImGui.SetCursorPosY(endY);
            ImGui.Dummy(Vector2.Zero);
        }

        internal static void ObjectTooltip(Plugin plugin, Plugin.ObjectTargetInfo info, Plugin.StalkerObjectEntry? entry) {
            var cfg = plugin.Configuration;
            string displayName = string.IsNullOrEmpty(info.OriginalName) ? info.Name : info.OriginalName;
            string details = string.IsNullOrEmpty(info.OwnerName) ? info.KindLabel : $"{info.KindLabel} · {info.OwnerName}";

            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(10f, 8f));
            ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 8f);
            ImGui.PushStyleVar(ImGuiStyleVar.CellPadding, new Vector2(12f, 3f));
            ImGui.BeginTooltip();

            ImGui.TextColored(info.TextColour ?? cfg.loadedColour, displayName);
            if (!string.IsNullOrEmpty(info.Title)) {
                ImGui.SameLine();
                ImGui.TextDisabled($"«{info.Title}»");
            }

            ImGui.TextDisabled(details);

            if (entry != null && cfg.ShowTargetCount && !plugin.CountersPaused()) {
                ImGui.Spacing();

                float tableLeft = ImGui.GetCursorScreenPos().X;
                stats = 0f;

                if (ImGui.BeginTable("##objectStats", 3, ImGuiTableFlags.SizingFixedFit)) {
                    StatRow(FontAwesomeIcon.Stopwatch, "Last", string.Empty, cfg.PauseCountersInDuty && entry.SeenInDuty && entry.LastTime == TimeSpan.Zero ? "In Duty" : FormatTime(entry.LastTime));
                    StatRow(FontAwesomeIcon.Clock, "Total", CountText(entry.TargetCount), FormatTime(entry.SessionTime));
                    ImGui.EndTable();
                }

                if (cfg.HideTargetNotes is not (2 or 3)) {
                    DrawNote("Total only counts while this window is open.", tableLeft);
                }
            }

            ImGui.EndTooltip();
            ImGui.PopStyleVar(3);
        }
        
        private static string FormatTime(TimeSpan time) {
            var parts = new List<string>();

            if (time.TotalDays >= 1) {
                parts.Add($"{(int) time.TotalDays}d");
            }

            if (time.TotalHours >= 1) {
                parts.Add($"{time.Hours}h");
            }

            if (time.TotalMinutes >= 1) {
                parts.Add($"{time.Minutes}m");
            }

            parts.Add($"{time.Seconds}s");
            return string.Join(" ", parts);
        }
        
        private static string FormatTime(DateTime seen, bool use24Hour) {
            if (DateTime.Now - seen >= TimeSpan.FromDays(1)) {
                return seen.ToString("dd/MM");
            }

            return use24Hour ? seen.ToString("HH:mm") : seen.ToString("h:mm tt");
        }

        private static Vector4 GetColor(Plugin plugin, Plugin.ViewerInfo viewer) {
            if (viewer.IsActive) {
                return plugin.Configuration.targetingColour;
            }
            return viewer.isLoaded ? plugin.Configuration.loadedColour : plugin.Configuration.unloadedColour;
        }
    }
}
