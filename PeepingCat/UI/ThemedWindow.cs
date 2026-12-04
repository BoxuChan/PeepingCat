using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace PeepingCat.UI;

public abstract class ThemedWindow : Window {
    protected ThemedWindow(string name, ImGuiWindowFlags flags = ImGuiWindowFlags.None) : base(name, flags) { }

    public override void PreDraw() {
        Theme.Push();
        Theme.PushRounding();
    }

    public override void PostDraw() {
        Theme.PopRounding();
        Theme.Pop();
    }
}
