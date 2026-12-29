using System.Diagnostics;
using MoonSharp.Interpreter;

namespace RoHelper;

// Возможно кстати оно не только под РБ будет.
[MoonSharpUserData]
class LuaProgramSync{
    private ScriptMethods scriptMethods;
    public LuaLogReader logReader;
    public JoinedGameData? _joinedGameData = null;
    public JoinedGameData? joinedGameData{get=>_joinedGameData;}
    public LuaProgramSync(ScriptMethods methods){
        scriptMethods = methods;
        logReader = LogReader.createLogReaderEvents(methods);
        if (methods.permissions!=null){
            if (methods.permissions.isPermissionGranted("read_logs.all")){
                methods.permissions.GrantedPermissions.Add("roblox.joined_server");
            }
            if (methods.permissions.isPermissionGranted("roblox.joined_server")){
                _joinedGameData = new();
            }
        }
    }
    public string? UserId{
        get{
            if (scriptMethods.permissions==null||
                !scriptMethods.permissions.isPermissionGranted("roblox.userId"))
                    return null;
            else return LogAnalizator.Data.userId;
        }
    }
    public DynValue joinToServer(Table serverData){
        if (scriptMethods.permissions==null||
            !scriptMethods.permissions.isUserPermissionGranted("roblox.join_game"))
            return DynValue.FromObject(scriptMethods.script.luaScript,new CSharpLuaError("Permission is not granted"));
        if (!LogAnalizator.Flags.isRobloxPathInited) return DynValue.False;
        if (serverData.Get("PlaceId").Type==DataType.Nil)
            return DynValue.FromObject(scriptMethods.script.luaScript,
            new CSharpLuaError("PlaceId is nil"));
        if (serverData.Get("PlaceId").Type!=DataType.String)
            return DynValue.FromObject(scriptMethods.script.luaScript,
            new CSharpLuaError("PlaceId is incorrect (expected string)"));
        var deeplink = $"roblox://experiences/start?placeId={serverData.Get("PlaceId").String}";
        if (serverData.Get("JobId").Type==DataType.String)
            deeplink += $"&gameInstanceId={serverData.Get("JobId").String}";
        if (serverData.Get("accessCode").Type==DataType.String)
            deeplink += $"&accessCode={serverData.Get("accessCode").String}";
        if (serverData.Get("linkCode").Type==DataType.String)
            deeplink += $"&linkCode={serverData.Get("linkCode").String}";
        if (serverData.Get("reservedServerAccessCode").Type==DataType.String)
            deeplink += $"&reservedServerAccessCode={serverData.Get("reservedServerAccessCode").String}";
        Process.Start(LogAnalizator.Data.robloxClientPath, deeplink);
        return DynValue.True;
    }
    public DynValue joinToServer(string placeId,string? JobID){
        if (scriptMethods.permissions==null||
            !scriptMethods.permissions.isUserPermissionGranted("roblox.join_game"))
            return DynValue.FromObject(scriptMethods.script.luaScript,new CSharpLuaError("Permission is not granted"));
        if (!LogAnalizator.Flags.isRobloxPathInited) return DynValue.False;
        var deeplink = $"roblox://experiences/start?placeId={placeId}";
        if (JobID!=null)
            deeplink += $"&gameInstanceId={JobID}";
        Process.Start(LogAnalizator.Data.robloxClientPath, deeplink);
        return DynValue.True;
    }
    [MoonSharpHidden]
    public static void _initClass(){
        LuaPermissions.registeredPermissions.Add("roblox.join_game");
    }
    public DynValue? Users{
        get{
            if (scriptMethods.permissions.isPermissionGranted("roblox-api.users")){
                return RobloxAPI.Users.luaValue;
            }else return null;
        }
    }
    public DynValue Experience{
        get{ Console.WriteLine("Get");
            if (scriptMethods.permissions!=null&&scriptMethods.permissions.isPermissionGranted("roblox-api.experience")){
                Console.WriteLine(RobloxAPI.Experience.luaValue.Type);
                return RobloxAPI.Experience.luaValue;
            }else return DynValue.Nil;
        }
    }
}