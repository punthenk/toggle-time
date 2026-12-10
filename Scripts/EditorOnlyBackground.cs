using Godot;

[Tool]
public partial class EditorOnlyBackground : ColorRect
{
    public override void _Ready()
    {
        Visible = !Engine.IsEditorHint();
    }
}