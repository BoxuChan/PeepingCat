using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;

using System.Numerics;

using PeepingCat.UI;

namespace PeepingCat.Windows {
    public class MessageWindow : Window {
        private Plugin Plugin;
        private string message = string.Empty;
        private Plugin.ViewerInfo Viewer;
        private bool focusInput;
        private const string WindowId = "###PeepingCatMessage";

        public MessageWindow(Plugin plugin, Plugin.ViewerInfo viewer) : base($"Message - {viewer.Name}{WindowId}", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse) {
            Plugin = plugin;
            Viewer = viewer;
            IsOpen = true;
            focusInput = true;
            ShowCloseButton = false;
            RespectCloseHotkey = true;

            SizeConstraints = new WindowSizeConstraints {
                MinimumSize = new Vector2(250, 0),
                MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
            };
        }

        public void Show(Plugin.ViewerInfo viewer) {
            bool samePlayer = Viewer.Name == viewer.Name && Viewer.World == viewer.World;
            Viewer = viewer;
            WindowName = $"Message - {viewer.Name}{WindowId}";

            if (!samePlayer) {
                message = string.Empty;
            }

            focusInput = true;
            IsOpen = true;
        }

        public override void Draw() {
            if (ImGui.IsWindowAppearing() || focusInput) {
                ImGui.SetKeyboardFocusHere();
                focusInput = false;
            }

            ImGui.PushItemWidth(-1);

            if (ImGui.InputTextWithHint("##messageInput", "Type your message...", ref message, 1024, ImGuiInputTextFlags.EnterReturnsTrue)) {
                AttemptSendMessage();
            }

            ImGui.PopItemWidth();
            ImGui.Spacing();

            float spacing = ImGui.GetStyle().ItemSpacing.X;
            var buttonSize = new Vector2((ImGui.GetContentRegionAvail().X - spacing) / 2f, ImGui.GetFrameHeight() * 1.5f);
            bool canSend = !string.IsNullOrEmpty(message);

            ImGui.BeginDisabled(!canSend);
            bool send = Widgets.IconButton("send", FontAwesomeIcon.PaperPlane, "Send", buttonSize, new Vector4(0.20f, 0.50f, 0.30f, 1f));
            ImGui.EndDisabled();

            ImGui.SameLine();
            bool cancel = Widgets.IconButton("cancel", FontAwesomeIcon.Times, "Cancel", buttonSize, new Vector4(0.50f, 0.22f, 0.22f, 1f));

            if (send) {
                AttemptSendMessage();
            }
            if (cancel) {
                IsOpen = false;
            }
        }

        private void AttemptSendMessage() {
            if (!string.IsNullOrEmpty(message)) {
                Plugin.OpenChatWith(Viewer, message);
                message = string.Empty;
                IsOpen = false;
            } else {
                Plugin.ChatGui.PrintError("Please enter a message before sending.");
            }
        }
    }
}
