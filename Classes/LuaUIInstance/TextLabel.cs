using MoonSharp.Interpreter;

namespace RoHelper;

class LuaTextLabel : UIObject{
    [MoonSharpHidden]
    private Label label = new();
    [MoonSharpHidden]
    public override Label control{get=>label;}
    public string Text{
        get=>label.Text;
        set=>Program.mainWindow.Invoke(new Action(()=>label.Text=value));
    }
    public LuaTextLabel(){
        // label.BackColor = Color.DarkBlue;
    }
}