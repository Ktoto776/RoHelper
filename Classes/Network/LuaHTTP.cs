using MoonSharp.Interpreter;

namespace RoHelper;

class LuaHTTP{
    private static HttpClient httpClient = new();
    private LuaScript script;
    public LuaHTTP(LuaScript script){
        this.script = script;
    }
}