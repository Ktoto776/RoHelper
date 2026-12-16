using System.Net;
using MoonSharp.Interpreter;

namespace RoHelper;

class LuaHTTP{
    private static HttpClient httpClient = new();
    private LuaScript script;
    public double DefaultTimeout = 30;
    public LuaPromiseReturn? Fetch(string url){
        var coroutine = script.RunningCoroutine;
        if (coroutine==null) return null;
        LuaPromiseReturn promise = new();
        httpClient.GetStringAsync(url).ContinueWith((value)=>{
            try{
                promise.Return([DynValue.NewString(value.Result)]);
            }catch (AggregateException e){
                promise.Return([new CSharpLuaError(e.Message)]);
            }
        });
        return promise;
    }
    private Task<HttpResponseMessage> Request(HttpMethod requestMethod,string uri,Table? Headers,HttpContent? content,
        double? timeout){
        var request = new HttpRequestMessage(requestMethod,uri);
        request.Content = content;
        if (Headers!=null){
            foreach (var v in Headers.Pairs){
                if (v.Key.Type==DataType.String&v.Value.Type==DataType.String){
                    if (!request.Headers.TryAddWithoutValidation(v.Key.String, v.Value.String)){
                        if (content!=null) 
                            content.Headers.TryAddWithoutValidation(v.Key.String, v.Value.String);
                    }
                }
            }
        } var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeout??DefaultTimeout));
        return httpClient.SendAsync(request,cts.Token);
    }
    public LuaPromiseReturn GetAsync(string uri,Table? Headers,double? timeout){
        var response = Request(HttpMethod.Get,uri,Headers,null,timeout);
        LuaPromiseReturn ret = new();
        response.ContinueWith((res)=>{
            try{
                var Response = res.Result;
                ret.Return([new LuaHttpResponse(Response,script.luaScript)]);
            }catch(AggregateException e){
                ret.Return([LuaHttpResponse.createFromException(e)]);
            }finally {res.Dispose();}
        }); return ret;
    }
    public LuaPromiseReturn PostAsync(string uri,string content,Table? Headers,double? timeout){
        StringContent httpContent = new(content);
        var response = Request(HttpMethod.Post,uri,Headers,httpContent,timeout);
        LuaPromiseReturn ret = new();
        response.ContinueWith((res)=>{
            try{
                var Response = res.Result;
                ret.Return([new LuaHttpResponse(Response,script.luaScript)]);
            }catch(AggregateException e){
                ret.Return([LuaHttpResponse.createFromException(e)]);
            }finally {res.Dispose();}
        }); return ret;
    }
    public LuaHTTP(LuaScript script){
        this.script = script;
        httpClient.Timeout = TimeSpan.FromHours(1);
    }
}

[MoonSharpUserData]
public class LuaHttpResponse{
    public string Content ="";
    public bool isOk = false;
    public int statusCode = -1;
    public string statusName = "UNKNOWN";
    public string? ReasonPhrase;
    public Table? Headers;
    public LuaHttpResponse(HttpResponseMessage? message, Script? script){
        if (message==null) return;
        isOk = message.IsSuccessStatusCode;
        statusCode = (int)message.StatusCode;
        statusName = message.StatusCode.ToString();
        Content = message.Content.ReadAsStringAsync().Result;
        ReasonPhrase = message.ReasonPhrase;
        if (script!=null){
            Headers = new Table(script);
            foreach (var header in message.Headers)
                Headers[header.Key] = string.Join(", ", header.Value);
            if (message.Content != null){
                foreach (var header in message.Content.Headers)
                    Headers[header.Key] = string.Join(", ", header.Value);
            }
        } message.Dispose();
    }
    [MoonSharpHidden]
    public static LuaHttpResponse createWithError(string statusName="UNKNOWN"){
        LuaHttpResponse resp = new(null,null);
        resp.statusName = statusName;
        return resp;
    }
    [MoonSharpHidden]
    public static LuaHttpResponse createFromException(AggregateException e){
        var inner = e.InnerException;
        if (inner is HttpRequestException exc){
            return createWithError(exc.HttpRequestError.ToString());
        }else if (inner is OperationCanceledException){
            return createWithError("TimedOut");
        }else{
            return createWithError();
        }
    }
}