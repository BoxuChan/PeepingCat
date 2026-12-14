using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.ImGuiFileDialog;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Utility;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

using ECommons.DalamudServices;

using System;
using System.IO;
using System.Numerics;

using PeepingCat.Helpers;

using PeepingCat.UI;

namespace PeepingCat.Windows {
    public partial class ConfigWindow : ThemedWindow, IDisposable {
        private const ImGuiColorEditFlags ColourFlags = ImGuiColorEditFlags.DisplayHex | ImGuiColorEditFlags.NoInputs;

        private Plugin plugin;
        private Configuration Configuration;
        private FileDialogManager FileDialogManager;
        private SoundManager SoundManager;
        
        private float contentBottom;
        private object? scrollKey;

        public ConfigWindow(Plugin plugin) : base("Peeping Cat  |  v2.8.5.0###PeepingCatConfig") {
            Flags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

            SizeConstraints = new WindowSizeConstraints {
                MinimumSize = new Vector2(550, 450),
                MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
            };

            Size = new Vector2(820, 540);
            AllowPinning = true;

            TitleBarButtons.Add(new TitleBarButton {
                Icon = FontAwesomeIcon.Heart,
                IconOffset = new Vector2(0, 1),
                ShowTooltip = () => {
                    using var tip = ImRaii.Tooltip();
                    ImGui.TextUnformatted("Support Peeping Cat on Ko-fi");
                },
                Click = _ => OpenUrl("https://ko-fi.com/boxu_chan")
            });

            TitleBarButtons.Add(new TitleBarButton {
                Icon = FontAwesomeIcon.Star,
                IconOffset = new Vector2(0, 1),
                ShowTooltip = () => {
                    using var tip = ImRaii.Tooltip();
                    ImGui.TextUnformatted(plugin.Configuration.HideBadge ? "Show Badge" : "Hide Badge");
                },
                Click = _ => {
                    plugin.Configuration.HideBadge = !plugin.Configuration.HideBadge;
                    plugin.Configuration.Save();
                }
            });

            SizeCondition = ImGuiCond.FirstUseEver;
            FileDialogManager = new FileDialogManager();
            SoundManager = new SoundManager(plugin);

            this.plugin = plugin;
            Configuration = plugin.Configuration;
        }

        private static readonly (string Label, FontAwesomeIcon Icon)[] Pages = {
            ("Pop-Up", FontAwesomeIcon.MousePointer),
            ("Window", FontAwesomeIcon.WindowMaximize),
            ("Markers", FontAwesomeIcon.MapMarkerAlt),
            ("Filters", FontAwesomeIcon.Filter),
            ("History", FontAwesomeIcon.History),
            ("Sound", FontAwesomeIcon.VolumeUp),
            ("IPC", FontAwesomeIcon.Plug),
            ("Colours", FontAwesomeIcon.Palette),
            ("About", FontAwesomeIcon.InfoCircle),
            ("Repository", FontAwesomeIcon.Cubes)
        };

        private string selected = "Pop-Up";

        private ISharedImmediateTexture? logo;
        private float _windowWidth;

        public void Dispose() => _repoClient?.Dispose();

        internal static void OpenUrl(string url) => Util.OpenLink(url);

        public override void PreDraw() {
            var minWidth = 550f;

            if (selected == "Repository") {
                minWidth = Math.Max(minWidth, _repoMinWidth / ImGuiHelpers.GlobalScale);
            }

            SizeConstraints = new WindowSizeConstraints {
                MinimumSize = new Vector2(minWidth, 450),
                MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
            };

            Theme.Push();
        }

        public override void PostDraw() => Theme.Pop();

        private static void BlockMove(string id, Vector2 min, Vector2 max) {
            var saved = ImGui.GetCursorScreenPos();

            ImGui.SetCursorScreenPos(min);
            ImGui.InvisibleButton(id, new Vector2(Math.Max(1f, max.X - min.X), Math.Max(1f, max.Y - min.Y)));
            ImGui.SetItemAllowOverlap();
            ImGui.SetCursorScreenPos(saved);
        }

        private static void PushScrollbarStyle() {
            ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize, 14f);
            ImGui.PushStyleColor(ImGuiCol.ScrollbarBg, new Vector4(0.12f, 0.06f, 0.06f, 0.90f));
            ImGui.PushStyleColor(ImGuiCol.ScrollbarGrab, Theme.Primary);
            ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabHovered, Theme.PrimaryHover);
            ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabActive, Theme.PrimaryHover);
        }

        private static void PopScrollbarStyle() {
            ImGui.PopStyleColor(4);
            ImGui.PopStyleVar();
        }

        public override void Draw() {
            FileDialogManager.Draw();
            _windowWidth = ImGui.GetWindowSize().X;

            var style = ImGui.GetStyle();
            var scale = ImGuiHelpers.GlobalScale;
            var footerHeight = ImGui.GetTextLineHeight() + style.ItemSpacing.Y * 2f;
            var topHeight = ImGui.GetContentRegionAvail().Y - footerHeight;

            var origin = ImGui.GetCursorScreenPos();
            var windowMax = ImGui.GetWindowPos() + ImGui.GetWindowSize();
            BlockMove("##NoMoveRoot", origin with { X = origin.X + 200f * scale + style.CellPadding.X * 2f }, windowMax with { Y = origin.Y + topHeight });

            if (!ImGui.BeginTable("##Layout", 2)) {
                return;
            }

            Vector2 childPos = default;
            Vector2 childSize = default;

            try {
                ImGui.TableSetupColumn("##Menu", ImGuiTableColumnFlags.WidthFixed, 200f * scale);
                ImGui.TableSetupColumn("##Content", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableNextColumn();

                var beforeLogoY = ImGui.GetCursorPosY();
                DrawLogoButton();
                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
                var topUsed = ImGui.GetCursorPosY() - beforeLogoY;

                PushScrollbarStyle();

                if (ImGui.BeginChild("##Categories", new Vector2(0, topHeight - topUsed), false, ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize)) {
                    foreach (var (label, icon) in Pages) {
                        if (label is "Sound" or "About") {
                            Separate();
                        }

                        DrawNav(label, icon);
                    }
                }

                ImGui.EndChild();
                PopScrollbarStyle();
                ImGui.TableNextColumn();
                PushScrollbarStyle();

                var flags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.AlwaysVerticalScrollbar | ImGuiWindowFlags.NoMove;

                if (ImGui.BeginChild($"##Content_{selected}", new Vector2(0, topHeight), false, flags)) {
                    childPos = ImGui.GetWindowPos();
                    childSize = ImGui.GetWindowSize();
                    
                    if (!Equals(scrollKey, selected)) {
                        scrollKey = selected;
                        contentBottom = 0f;
                    } else if (contentBottom > 0f) {
                        var maxScroll = Math.Max(0f, contentBottom - childSize.Y);

                        if (ImGui.GetScrollY() > maxScroll + 1f) {
                            ImGui.SetScrollY(maxScroll);
                        }
                    }

                    var blockHeight = Math.Min(childSize.Y, Math.Max(1f, Math.Max(contentBottom, childSize.Y) - ImGui.GetScrollY()));
                    BlockMove("##NoMoveContent", childPos, childPos + new Vector2(Math.Max(1f, childSize.X - 14f), blockHeight));

                    ImGui.SetCursorPos(ImGui.GetCursorPos() + new Vector2(10f, 8f));
                    ImGui.PushItemWidth(ImGui.GetContentRegionAvail().X - 20f);
                    ImGui.BeginGroup();
                    ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X - 10f);

                    DrawPage();

                    var contentEnd = ImGui.GetCursorScreenPos();
                    if (childSize != default && !Configuration.HideBadge) {
                        DrawBadgeButton(childPos, childSize, plugin.CurrentSupporter);
                        ImGui.SetCursorScreenPos(contentEnd);
                    }

                    Gap();
                    Gap();
                    contentBottom = ImGui.GetCursorPosY();
                    ImGui.EndGroup();
                    ImGui.PopTextWrapPos();
                    ImGui.PopItemWidth();
                }

                if (childSize != default && !Configuration.HideBadge) {
                    DrawBadgeImage(childPos, childSize, plugin.CurrentSupporter);
                }

                ImGui.EndChild();
                PopScrollbarStyle();
            } catch (Exception e) {
                ImGui.TextColored(new Vector4(1, 0.3f, 0.3f, 1), $"UI Error: {e.Message}");
            }

            ImGui.EndTable();

            const string footerText = "© Boxu - 2026 | Dalamud 15.0.0 (Patch 7.58)";
            var footerAvail = ImGui.GetContentRegionAvail().X;
            var footerY = ImGui.GetCursorPosY();

            ImGui.SetCursorPos(new Vector2(ImGui.GetCursorPosX() + footerAvail - ImGui.CalcTextSize(footerText).X - 4f, footerY));

            using (ImRaii.PushColor(ImGuiCol.Text, Theme.Muted)) {
                ImGui.TextUnformatted(footerText);
            }

            DrawBadgePopup();
        }

        private static void Gap() => ImGui.Dummy(new Vector2(0f, Widgets.SectionGap));

        private static void Separate() {
            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();
        }

        private void DrawLogoButton() {
            logo ??= Svc.Texture.GetFromFile(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName!, "images", "icon.png"));

            IDalamudTextureWrap? icon = null;
            logo.TryGetWrap(out icon, out _);

            const float button = 120f;
            var width = ImGui.GetContentRegionAvail().X;

            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.SetCursorPosX((width - button) * 0.5f);

            bool clicked;

            using (ImRaii.PushColor(ImGuiCol.Button, Vector4.Zero).Push(ImGuiCol.ButtonHovered, Theme.LogoHover).Push(ImGuiCol.ButtonActive, Theme.LogoActive).Push(ImGuiCol.Border, Theme.LogoBorder))
            using (ImRaii.PushStyle(ImGuiStyleVar.FrameBorderSize, 2f)) {
                clicked = icon != null ? ImGui.ImageButton(icon.Handle, new Vector2(button, button), Vector2.Zero, Vector2.One, 2, new Vector4(0f, 0f, 0f, 0f), Vector4.One) : ImGui.Button("Peeping Cat", new Vector2(button, button));
            }

            if (clicked) {
                plugin.ToggleMainWindow();
            }

            if (ImGui.IsItemHovered()) {
                using var tip = ImRaii.Tooltip();
                ImGui.TextUnformatted("Click to show or hide the Main Window");
            }
        }

        private void DrawNav(string label, FontAwesomeIcon fontAwesomeIcon) {
            var height = ImGui.GetTextLineHeight() + ImGui.GetStyle().ItemSpacing.Y * 3f;
            var cursor = ImGui.GetCursorScreenPos();
            var icon = fontAwesomeIcon.ToIconString();

            float width;

            using (Svc.PluginInterface.UiBuilder.IconFontHandle.Push()) {
                width = ImGui.CalcTextSize(icon).X;
            }

            if (ImGui.Selectable($"##{label}", selected == label, ImGuiSelectableFlags.None, new Vector2(0, height))) {
                selected = label;
            }

            var drawList = ImGui.GetWindowDrawList();
            var iconX = cursor.X + ImGui.GetStyle().FramePadding.X + 8f;
            var y = cursor.Y + (height - ImGui.GetTextLineHeight()) * 0.5f;

            using (var iconFont = Svc.PluginInterface.UiBuilder.IconFontHandle.Lock()) {
                drawList.AddText(iconFont.ImFont, ImGui.GetFontSize(), new Vector2(iconX, y), ImGui.ColorConvertFloat4ToU32(Theme.Icon), icon);
            }

            drawList.AddText(ImGui.GetFont(), ImGui.GetFontSize(), new Vector2(iconX + width + 8f, y), ImGui.GetColorU32(ImGuiCol.Text), label);
        }

        private void DrawPage() {
            switch (selected) {
                case "Pop-Up": DrawPopUpTab(); break;
                case "Window": DrawWindowTab(); break;
                case "Markers": DrawMarkersTab(); break;
                case "Filters": DrawFiltersTab(); break;
                case "History": DrawHistoryTab(); break;
                case "Sound": DrawSoundTab(); break;
                case "IPC": DrawIpcTab(); break;
                case "Colours": DrawColoursTab(); break;
                case "About": DrawAboutTab(); break;
                case "Repository": DrawRepository(); break;
            }
        }

        private static void DrawTitle(string text) {
            var width = ImGui.GetContentRegionAvail().X;
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + (width - ImGui.CalcTextSize(text).X) * 0.5f);
            ImGui.TextColored(Theme.Accent, text);
            ImGui.Separator();
            ImGui.Spacing();
            ImGui.Spacing();
        }

        private static void DrawSubTitle(string text) {
            ImGui.Spacing();
            ImGui.Spacing();
            ImGui.TextColored(Theme.Accent, text);
            ImGui.Separator();
            ImGui.Spacing();
        }

        private static void Tooltip(string text) {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) {
                ImGui.SetTooltip(text);
            }
        }

        private static void HalfWidth() => ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.5f);

        private static bool ColourRow(string label, ref Vector4 colour, string? tooltip = null, ImGuiColorEditFlags flags = ColourFlags) {
            bool changed = ImGui.ColorEdit4(label, ref colour, flags);
            if (tooltip != null) {
                Tooltip(tooltip);
            }
            return changed;
        }

        private static void DrawHint(string text) {
            ImGui.PushTextWrapPos(0f);
            ImGui.TextDisabled(text);
            ImGui.PopTextWrapPos();
        }

        private static bool Feature(string label, ref bool value, string? tooltip = null) {
            var changed = false;

            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8, ImGui.GetStyle().ItemSpacing.Y));

            if (ImGui.Checkbox($"##{label}", ref value)) {
                changed = true;
            }

            ImGui.PopStyleVar();
            ImGui.SameLine();
            ImGui.TextUnformatted(label);

            if (ImGui.IsItemClicked()) {
                value = !value;
                changed = true;
            }

            if (tooltip != null) {
                ImGui.SameLine();
                ImGuiComponents.HelpMarker(tooltip);
            }

            ImGui.Spacing();
            ImGui.Spacing();

            return changed;
        }

        private void Toggle(string label, bool value, Action<bool> set, string? tooltip = null) {
            if (Feature(label, ref value, tooltip)) {
                set(value);
                Configuration.Save();
            }
        }

        private static void Help(string text) {
            ImGui.SameLine();
            ImGuiComponents.HelpMarker(text);
        }

        private static float IconButtonWidth(FontAwesomeIcon icon) {
            ImGui.PushFont(UiBuilder.IconFont);
            try {
                return ImGuiHelpers.GetButtonSize(icon.ToIconString()).X;
            } finally {
                ImGui.PopFont();
            }
        }

        private void DrawPopUpTab() {
            DrawTitle("Pop-Up Settings");
            ImGui.TextWrapped("Choose which actions appear in the right-click menu for a player.");

            DrawSubTitle("Actions");
            ImGui.Indent();
            Toggle("Send Tell", Configuration.TellOption, v => Configuration.TellOption = v);
            Toggle("Use Emote", Configuration.EmoteOption, v => Configuration.EmoteOption = v);
            Toggle("Stalk", Configuration.StalkOption, v => Configuration.StalkOption = v, "Opens a window showing who a player is targeting and who is or has been targeting them.");
            
            Toggle("Stalk Own Minion/Pet Buttons", Configuration.StalkOwnMinionPet, v => Configuration.StalkOwnMinionPet = v, "Adds buttons to the Main Window to Stalk your own Minion and Summons, while you have them out.");
            
            Toggle("View Buffs", Configuration.BuffInfoOption, v => Configuration.BuffInfoOption = v);
            ImGui.Unindent();

            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Player Info");
            ImGui.Indent();
            Toggle("Open Context Menu", Configuration.SearchInfoOption, v => Configuration.SearchInfoOption = v);
            Toggle("Open Lodestone", Configuration.LodestoneOption, v => Configuration.LodestoneOption = v, "Opens the Lodestone character search for this player in your browser.");
            Toggle("View Search Info", Configuration.ViewSearchInfoOption, v => Configuration.ViewSearchInfoOption = v, "Looks the player up through the game's player search and opens their Search Info window. Only works for players who are online and searchable.");
            Toggle("View Adventurer Plate", Configuration.AdventurePlateOption, v => Configuration.AdventurePlateOption = v);
            Toggle("Examine", Configuration.ExamineOption, v => Configuration.ExamineOption = v);
            ImGui.Unindent();
        }

        private void DrawIpcTab() {
            DrawTitle("IPC Integrations");
            DrawHint("These options won't do anything unless the matching plugins are installed and enabled.");
            ImGui.Spacing();

            var chat2Menu = Configuration.Chat2MenuOption;
            if (Feature("Chat 2 Integration", ref chat2Menu, "Adds Peeping Cat's actions to Chat 2's right-click menu.")) {
                Configuration.Chat2MenuOption = chat2Menu;
                Configuration.Save();
                plugin.SetChat2Integration(chat2Menu);
            }

            var useXim = Configuration.UseXIVMessenger;
            if (Feature("XIV Instant Messenger Integration", ref useXim, "Send Tell opens the XIV Instant Messenger chat with that player instead of the quick message window.")) {
                Configuration.UseXIVMessenger = useXim;
                Configuration.Save();
            }
            if (!plugin.HasXIVMessagerIpc()) {
                ImGui.TextDisabled("XIV Instant Messenger not detected.");
                ImGui.Spacing();
            }

            var usePetNicknames = Configuration.UsePetNicknames;
            if (Feature("Pet Nicknames Integration", ref usePetNicknames, "When a stalked player targets a minion or summon, shows the nickname set in Pet Nicknames instead of its default name.")) {
                Configuration.UsePetNicknames = usePetNicknames;
                Configuration.Save();
            }
            if (!plugin.HasPetNicknames()) {
                ImGui.TextDisabled("Pet Nicknames not detected.");
                ImGui.Spacing();
            }

        }

        private void DrawWindowTab() {
            DrawTitle("Window Settings");
            ImGui.TextWrapped("Choose how the Main Window behaves and when it is shown.");
            ImGui.Spacing();

            DrawSubTitle("Behaviour");
            ImGui.Indent();
            Toggle("Open on Login", Configuration.OpenOnLogin, v => Configuration.OpenOnLogin = v);
            Toggle("Allow closing the Main Window with the Escape Key", Configuration.AllowClosingWithEscape, v => Configuration.AllowClosingWithEscape = v);
            ImGui.Unindent();

            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Main Window");
            ImGui.Indent();
            Toggle("Show Settings Button", Configuration.ShowSettingsButton, v => Configuration.ShowSettingsButton = v);
            Toggle("Allow Moving the Main Window", Configuration.AllowMovingMainWindow, v => Configuration.AllowMovingMainWindow = v);
            Toggle("Allow Resizing the Main Window", Configuration.AllowResizingMainWindow, v => Configuration.AllowResizingMainWindow = v);
            Toggle("Show \"No viewers yet.\" Text", Configuration.ShowNoViewersText, v => Configuration.ShowNoViewersText = v, "Shows a placeholder text in the Main Window and Stalker windows when nobody is viewing.");
            ImGui.Unindent();

            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Visibility");
            ImGui.Indent();
            Toggle("Show Window while in Combat", Configuration.ShowInCombat, v => Configuration.ShowInCombat = v);
            Toggle("Show Window while in Instance", !Configuration.HideWindowWhileInDuty, v => Configuration.HideWindowWhileInDuty = !v);
            Toggle("Show Window while in Cutscenes", Configuration.ShowInCutscenes, v => Configuration.ShowInCutscenes = v);
            ImGui.Unindent();
        }

        private void DrawMarkersTab() {
            DrawTitle("Marker Settings");
            ImGui.TextWrapped("Draw markers on your target and on the players targeting you.");
            ImGui.Spacing();

            DrawSubTitle("Your Target");
            var markTargeted = Configuration.MarkTargeted;
            var targetedColour = Configuration.MarkTargetedColour;
            var targetedSize = Configuration.MarkTargetedSize;
            if (DrawMarkerBlock("targeted", "Mark your target", "Draws a marker on the player you are currently targeting.", ref markTargeted, ref targetedColour, ref targetedSize)) {
                Configuration.MarkTargeted = markTargeted;
                Configuration.MarkTargetedColour = targetedColour;
                Configuration.MarkTargetedSize = Math.Max(0f, targetedSize);
                Configuration.Save();
            }

            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Targeting You");
            var markTargeting = Configuration.MarkTargeting;
            var targetingColour = Configuration.MarkTargetingColour;
            var targetingSize = Configuration.MarkTargetingSize;
            if (DrawMarkerBlock("targeting", "Mark players targeting you", "Draws a marker on players who are currently targeting you.", ref markTargeting, ref targetingColour, ref targetingSize)) {
                Configuration.MarkTargeting = markTargeting;
                Configuration.MarkTargetingColour = targetingColour;
                Configuration.MarkTargetingSize = Math.Max(0f, targetingSize);
                Configuration.Save();
            }
        }

        private static bool DrawMarkerBlock(string id, string label, string tooltip, ref bool enabled, ref Vector4 colour, ref float size) {
            bool changed = false;
            ImGui.PushID(id);
            changed |= Feature(label, ref enabled, tooltip);

            ImGui.Indent();
            ImGui.BeginDisabled(!enabled);

            HalfWidth();
            changed |= ColourRow("Colour", ref colour, null, ImGuiColorEditFlags.None);
            HalfWidth();
            changed |= ImGui.SliderFloat("Size", ref size, 0f, 15f, "%.2f");

            ImGui.EndDisabled();
            ImGui.Unindent();

            ImGui.PopID();
            return changed;
        }

        private void DrawFiltersTab() {
            DrawTitle("Filter Settings");
            ImGui.TextWrapped("Choose who gets logged when they target you.");

            DrawSubTitle("Who to Log");
            ImGui.Indent();
            Toggle("Log party members", Configuration.LogParty, v => Configuration.LogParty = v);
            Toggle("Log alliance members", Configuration.LogAlliance, v => Configuration.LogAlliance = v);
            Toggle("Log targeters while in combat", Configuration.LogInCombat, v => Configuration.LogInCombat = v);
            Toggle("Log during duties", Configuration.LogInDuties, v => Configuration.LogInDuties = v, "Turn off to stop logging targeters while in any duty or PvP.");
            Toggle("Log yourself", Configuration.DetectSelfTarget, v => Configuration.DetectSelfTarget = v);
            ImGui.Unindent();
        }

        private void DrawHistoryTab() {
            DrawTitle("History Settings");
            ImGui.TextWrapped("Control how previous targeters and their timestamps are kept.");
            ImGui.Spacing();

            DrawSubTitle("Previous Targeters");
            ImGui.Indent();
            Toggle("Show previous targeters", Configuration.KeepHistory, v => Configuration.KeepHistory = v);

            ImGui.BeginDisabled(!Configuration.KeepHistory);
            Toggle("Record history when window is closed", Configuration.HistoryWhenClosed, v => Configuration.HistoryWhenClosed = v);

            Toggle("Keep history for my own minion/pet", Configuration.KeepOwnCompanionHistory, v => Configuration.KeepOwnCompanionHistory = v);
            
            var numHistory = Math.Clamp(Configuration.NumHistory, 1, 50);
            HalfWidth();
            if (ImGui.SliderInt("Previous targeters to keep", ref numHistory, 1, 50)) {
                Configuration.NumHistory = Math.Clamp(numHistory, 1, 50);
                Configuration.Save();
            }
            ImGui.EndDisabled();
            ImGui.Unindent();

            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Timestamps");
            ImGui.Indent();
            Toggle("Show timestamps", Configuration.ShowTimestamps, v => Configuration.ShowTimestamps = v);

            ImGui.BeginDisabled(!Configuration.ShowTimestamps);
            Toggle("Use 24-hour time", Configuration.Use24HourTime, v => Configuration.Use24HourTime = v);
            ImGui.EndDisabled();
            ImGui.Unindent();
            
            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Target Count");
            ImGui.Indent();
            Toggle("Show Target Count on Hover", Configuration.ShowTargetCount, v => Configuration.ShowTargetCount = v, "Hovering a name shows how many times they targeted you. In Stalk Window it shows how many times they targeted that player, or how many times that player targeted them.");
            Toggle("Show Global Total", Configuration.ShowGlobalTotal, v => Configuration.ShowGlobalTotal = v, "Adds a Global line to the main window tooltip that adds up targets from all your characters. Total only counts the character you are logged on.");
            Toggle("Pause Counters in Duties", Configuration.PauseCountersInDuty, v => Configuration.PauseCountersInDuty = v, "While in a duty or PvP, targeters are still logged to your window but their counts and timers don't increase.");
            
            string[] noteOptions = ["Show All", "Hide Session Note", "Hide Total Note", "Hide Both"];
            HalfWidth();
            if (ImGui.BeginCombo("Explanation Notes", noteOptions[Math.Clamp(Configuration.HideTargetNotes, 0, 3)])) {
                for (int i = 0; i < noteOptions.Length; i++) {
                    if (ImGui.Selectable(noteOptions[i], Configuration.HideTargetNotes == i)) {
                        Configuration.HideTargetNotes = i;
                        Configuration.Save();
                    }
                }

                ImGui.EndCombo();
            }
            Tooltip("Choose which small explanation notes are hidden in the target count tooltip. The Session Note shows in the Main Window, and the Total Note shows in the Stalk Window.");
            ImGui.Unindent();
            ImGui.Spacing();
            ImGui.Spacing();

            DrawSubTitle("Minion/Pet Stalk");
            ImGui.Indent();
            Toggle("Record Own Minion/Pet Stats", Configuration.RecordCompanionStats, v => Configuration.RecordCompanionStats = v, "Saves how many times and how long people targeted your Minion/Pet. Other Minions/Pets and Objects are never saved to your files.");
            Toggle("Always Track Own Minion/Pet", Configuration.CompanionAlwaysRecord, v => Configuration.CompanionAlwaysRecord = v, "Keeps counting your own Minion/Pet's targeters even when its window is closed. Nobody is logged on it while you're in combat.");
            ImGui.Unindent();
        }

        private void DrawSoundTab() {
            DrawTitle("Sound Settings");
            ImGui.TextWrapped("Play an alert when somebody targets you.");
            ImGui.Spacing();

            Toggle("Enable Sound", Configuration.SoundEnabled, v => Configuration.SoundEnabled = v, "Enable or disable the plugin's sound playback.");

            if (!Configuration.SoundEnabled) {
                ImGui.Spacing();
                ImGui.TextDisabled("Turn sound on to configure alerts.");
                return;
            }

            var spacing = ImGui.GetStyle().ItemSpacing.X;
            var playWidth = IconButtonWidth(FontAwesomeIcon.Play);
            var browseWidth = IconButtonWidth(FontAwesomeIcon.FolderOpen);
            var resetWidth = IconButtonWidth(FontAwesomeIcon.Undo);
            var edge = ImGui.GetStyle().ScrollbarSize;

            DrawSubTitle("Volume");
            ImGui.Indent();

            var volumePercent = Configuration.SoundVolume * 100f;
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - playWidth - spacing - edge);
            if (ImGui.SliderFloat("##volume", ref volumePercent, 0f, 100f, "%.0f%%")) {
                Configuration.SoundVolume = Math.Clamp(volumePercent / 100f, 0f, 1f);
                Configuration.Save();
            }
            Tooltip("Adjust the volume for sound effects.");

            ImGui.SameLine();
            if (ImGuiComponents.IconButton("sound_test", FontAwesomeIcon.Play)) {
                SoundManager.PlaySound(true);
            }
            Tooltip("Play a test sound with the current settings.");

            ImGui.Unindent();

            DrawSubTitle("Alerts");
            ImGui.Indent();

            Toggle("Play Sound when Window is Closed", Configuration.SoundEnabledWindowClosed, v => Configuration.SoundEnabledWindowClosed = v, "If enabled, sound will still play even if the Main Window is not visible.");
            Toggle("Mute Alerts while in Duties", Configuration.SuppressSoundWhileInDuty, v => Configuration.SuppressSoundWhileInDuty = v, "Disables alert sounds whenever you are bound by a duty (e.g., dungeons, trials, raids).");
            Toggle("Mute Alerts while in PvP", Configuration.SuppressSoundWhileInPvP, v => Configuration.SuppressSoundWhileInPvP = v, "Disables alert sounds while you are in PvP.");

            ImGui.Spacing();
            var soundCooldown = Configuration.SoundCooldownSeconds;
            ImGui.SetNextItemWidth(120);
            if (ImGui.InputInt("Sound Delay (seconds)", ref soundCooldown)) {
                Configuration.SoundCooldownSeconds = Math.Clamp(soundCooldown, 0, 3600);
                Configuration.Save();
            }
            Tooltip("Minimum time before the same viewer can trigger another sound alert.");

            ImGui.Unindent();

            DrawSubTitle("Audio File");
            ImGui.Indent();

            var path = Configuration.SoundFilePath ?? "";
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - browseWidth - resetWidth - spacing * 2 - edge);
            if (ImGui.InputText("##sound-path", ref path, 1_000)) {
                path = path.Trim();
                if (path.Length > 0) {
                    string newpath = SoundManager.CopySoundFileToPluginDirectory(path);
                    if (newpath != "") {
                        Configuration.SoundFilePath = newpath;
                    }
                } else {
                    Configuration.SoundFilePath = Configuration.OriginalSoundFile;
                }
                Configuration.Save();
            }
            Tooltip("Specify the path to your preferred audio file.");

            ImGui.SameLine();
            if (ImGuiComponents.IconButton("sound_browse", FontAwesomeIcon.FolderOpen)) {
                FileDialogManager.OpenFileDialog("Path to Audio File", ".wav,.mp3,.aif,.aiff,.wma,.aac", (selected, selectedPath) => {
                        if (!selected) {
                            return;
                        }
                        
                        var chosen = selectedPath.Trim();
                        if (chosen.Length > 0) {
                            string newpath = SoundManager.CopySoundFileToPluginDirectory(chosen);
                            if (newpath != "") Configuration.SoundFilePath = newpath;
                        } else {
                            Configuration.SoundFilePath = Configuration.OriginalSoundFile;
                        }
                        
                        Configuration.Save(); 
                    }
                );
            }
            Tooltip("Browse for an audio file.");

            ImGui.SameLine();
            if (ImGuiComponents.IconButton("sound_reset", FontAwesomeIcon.Undo)) {
                Configuration.SoundFilePath = Configuration.OriginalSoundFile;
                Configuration.Save();
            }
            Tooltip("Restore the default sound file that shipped with the plugin.");

            ImGui.Unindent();
        }

        private void DrawColoursTab() {
            var colorPickerFlags = ImGuiColorEditFlags.None;

            DrawTitle("Colour Settings");
            ImGui.TextWrapped("Pick the colours used for each player state.");
            ImGui.Spacing();

            ImGui.Text("Adjust the Colours for different states:");
            ImGui.Indent();
            ImGui.Spacing();

            var targetingColor = Configuration.targetingColour;
            HalfWidth();
            if (ImGui.ColorEdit4("Active", ref targetingColor, colorPickerFlags)) {
                Configuration.targetingColour = targetingColor;
                Configuration.Save();
            }
            if (ImGui.IsItemHovered()) {
                ImGui.SetTooltip("Colour used when a player is actively targeting you.");
            }

            var loadedColor = Configuration.loadedColour;
            HalfWidth();
            if (ImGui.ColorEdit4("Recent", ref loadedColor, colorPickerFlags)) {
                Configuration.loadedColour = loadedColor;
                Configuration.Save();
            }
            if (ImGui.IsItemHovered()) {
                ImGui.SetTooltip("Colour used for players recently targeting you (if they are in your current surroundings).");
            }

            var unloadedColor = Configuration.unloadedColour;
            HalfWidth();
            if (ImGui.ColorEdit4("Away", ref unloadedColor, colorPickerFlags)) {
                Configuration.unloadedColour = unloadedColor;
                Configuration.Save();
            }
            if (ImGui.IsItemHovered()) {
                ImGui.SetTooltip("Colour used for players recently targeting you (if they are not in your loaded area).");
            }

            ImGui.Unindent();
            
            DrawSubTitle("Nearby Players");
            ImGui.Indent();

            Toggle("Colour players with Moodles", Configuration.ColourMoodlesNearby, v => Configuration.ColourMoodlesNearby = v, "Colours the names of players in the Nearby Players window who currently have Moodles applied.");

            var moodlesColor = Configuration.moodlesColour;
            HalfWidth();
            if (ImGui.ColorEdit4("Moodles", ref moodlesColor, colorPickerFlags)) {
                Configuration.moodlesColour = moodlesColor;
                Configuration.Save();
            }

            if (!plugin.HasMoodlesIpc()) {
                ImGui.TextDisabled("Moodles not detected.");
            }

            ImGui.Unindent();
        }

        private static void AboutRow(string label, string value) {
            ImGui.TextDisabled(label);
            ImGui.SameLine(110);
            ImGui.TextUnformatted(value);
        }

        private void DrawAboutTab() {
            DrawTitle("About Peeping Cat");

            ImGui.Indent();
            AboutRow("Version", Configuration.DevVersion);
            AboutRow("Original", "thakyZ (Peeping Tom)");
            AboutRow("Fork", "kcuY (Peeping Tim)");
            AboutRow("Edited by", "BoxuChan (Peeping Cat)");
            ImGui.Unindent();

            ImGui.Spacing();
            ImGui.Spacing();

            DrawHint("A slightly different version of Peeping Tom, offering additional functions.");
        }
    }
}
