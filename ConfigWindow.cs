using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace ThrowCrapOut;

internal sealed class ConfigWindow(Configuration config, Action save) : Window("ThrowCrapOut - Einstellungen###TcoConfig")
{
    private const float MinimumWidth = 360f;
    private const float WindowHeight = 285f;
    private const float ControlWidth = 120f;
    private string T(string key) => Text.Get(config.Language, key);

    public override void PreDraw()
    {
        WindowName = $"ThrowCrapOut - {T("Settings")}###TcoConfig";
        var style = ImGui.GetStyle();
        var labels = MainWindow.CardOrder.Select(type => T(type.ToString())).ToArray();
        var categoryWidth = CategoryWidth(labels, style);
        var fieldWidth = Math.Max(ImGui.CalcTextSize(T("Language")).X,
            ImGui.CalcTextSize(T("FreeInventorySlots")).X) + style.ItemSpacing.X + ControlWidth;
        var chatWidth = ImGui.CalcTextSize(T("ChatInfos")).X + ImGui.GetFrameHeight() + style.ItemInnerSpacing.X;
        var width = Math.Max(MinimumWidth, Math.Max(categoryWidth, Math.Max(fieldWidth, chatWidth)) + style.WindowPadding.X * 2);
        Size = new Vector2(width, WindowHeight);
        SizeCondition = ImGuiCond.Always;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = Size.Value, MaximumSize = Size.Value };
        Flags = ImGuiWindowFlags.NoResize;
    }

    public override void Draw()
    {
        var style = ImGui.GetStyle();
        var contentStart = ImGui.GetCursorPosX();
        var contentWidth = ImGui.GetContentRegionAvail().X;
        var controlX = contentStart + contentWidth - ControlWidth;

        Draw_Language(controlX, style);
        Draw_Sections(controlX, contentStart, contentWidth, style);
        Draw_InventorySlots(controlX, style);
        Draw_ChatLog(style);
    }

    private void Draw_Language(float controlX, ImGuiStylePtr style)
    {
        ImGui.TextUnformatted(T("Language"));
        var language = Enum.IsDefined(config.Language) ? (int)config.Language : 0;
        ImGui.SameLine();
        ImGui.SetCursorPosX(controlX);
        ImGui.SetNextItemWidth(ControlWidth);
        if (ImGui.Combo("##Language", ref language, "English\0Deutsch\0Français\0日本語\0"))
        {
            config.Language = (Language)language;
            save();
        }
    }
    private void Draw_Sections(float controlX, float contentStart, float contentWidth, ImGuiStylePtr style)
    {
        var labels = MainWindow.CardOrder.Select(type => T(type.ToString())).ToArray();
        var checkboxWidth = ImGui.GetFrameHeight();
        var gap = style.ItemSpacing.X;
        var centerX = contentStart + contentWidth / 2;
        var leftCheckboxX = centerX - gap / 2 - checkboxWidth;
        var rightCheckboxX = centerX + gap / 2;
        for (var row = 0; row < MainWindow.CardOrder.Length / 2; row++)
        {
            var left = labels[row * 2];
            ImGui.SetCursorPosX(leftCheckboxX - gap - ImGui.CalcTextSize(left).X);
            ImGui.TextUnformatted(left);
            ImGui.SameLine();
            ImGui.SetCursorPosX(leftCheckboxX);
            Checkbox(row * 2);
            ImGui.SameLine();
            ImGui.SetCursorPosX(rightCheckboxX);
            Checkbox(row * 2 + 1);
            ImGui.SameLine();
            ImGui.SetCursorPosX(rightCheckboxX + checkboxWidth + gap);
            ImGui.TextUnformatted(labels[row * 2 + 1]);
        }
    }
    private void Draw_InventorySlots(float controlX, ImGuiStylePtr style)
    {
        ImGui.TextUnformatted(T("FreeInventorySlots"));
        var freeSlots = config.EffectiveFreeInventorySlots;
        ImGui.SameLine();
        ImGui.SetCursorPosX(controlX);
        ImGui.SetNextItemWidth(ControlWidth);
        if (ImGui.SliderInt("##FreeInventorySlots", ref freeSlots, 0, 140, "%d", ImGuiSliderFlags.NoInput))
        {
            config.FreeInventorySlots = freeSlots;
            save();
        }
    }
    private void Draw_ChatLog(ImGuiStylePtr style)
    {
        var chatInfos = config.ChatInfos;
        if (ImGui.Checkbox(T("ChatInfos"), ref chatInfos))
        {
            config.ChatInfos = chatInfos;
            save();
        }
    }

    private static float CategoryWidth(string[] labels, ImGuiStylePtr style) =>
        2 * (Math.Max(
            labels.Where((_, index) => index % 2 == 0).Max(label => ImGui.CalcTextSize(label).X),
            labels.Where((_, index) => index % 2 == 1).Max(label => ImGui.CalcTextSize(label).X)) +
            ImGui.GetFrameHeight() + style.ItemSpacing.X * 1.5f);

    private void Checkbox(int index)
    {
        InventoryType type = MainWindow.CardOrder[index];
        var enabled = config.IsEnabled(type);
        if (!ImGui.Checkbox($"##Category{index}", ref enabled)) return;
        if (enabled) config.DisabledCategories.Remove(type);
        else config.DisabledCategories.Add(type);
        save();
    }
}
