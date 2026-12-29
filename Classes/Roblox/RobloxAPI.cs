using System.Text.Json;
using MoonSharp.Interpreter;

namespace RoHelper;

[MoonSharpUserData]
public static class RobloxAPI{
    public static class Users{
        [MoonSharpHidden]
        public static DynValue luaValue = UserData.CreateStatic(typeof(Users));
    }
    public static class Experience{
        private static string GameDomain = "https://games.roblox.com/";
        [MoonSharpHidden]
        public static DynValue luaValue = UserData.CreateStatic(typeof(Experience));
        public static LuaPromiseReturn GetServersByPlaceID(string placeID){
            LuaPromiseReturn promise = new();
            apiHTTP.GetRequest(GameDomain+"v1/games/"+placeID+"/servers/0",(response)=>{
                int code = (int)response.StatusCode;
                if (code==200){
                    try{
                        var servers = JsonSerializer.Deserialize<Server[]>(response.Content.ReadAsStream());
                        if (servers!=null) promise.Return([servers]);
                        else promise.Return([]);
                    }catch(Exception e){
                        promise.Return([new CSharpLuaError("Error when parsing servers: "+
                            e.Message
                        )]);
                    }
                }else if(code==404){
                    promise.Return([]);
                }else promise.Return([new CSharpLuaError("Error when getting servers: "+
                    (response.ReasonPhrase ??"No ReasonPhrase")+"["+code+"]"
                )]);
            },(error)=>promise.Return([error]));
            return promise;
        }
        public class Server{
            
        }
    }
    public static void addPermissions(){
        LuaPermissions.registeredPermissions.Add("roblox-api.users");
        LuaPermissions.registeredPermissions.Add("roblox-api.experience");
    }
}