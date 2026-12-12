using MoonSharp.Interpreter;

namespace RoHelper;

static class UIInstanceCreator{
    [MoonSharpHidden]
    public static DynValue obj = UserData.CreateStatic(typeof(UIInstanceCreator));
    public static LuaTextLabel CreateTextLabel(){
        return new LuaTextLabel();
    }
}