namespace RoHelper;

public static class apiHTTP{
    public static HttpClient httpClient = new();
    public static void GetRequest(string url,Action<HttpResponseMessage> callback,Action<CSharpLuaError> error){
        httpClient.GetAsync(url).ContinueWith((rawResponse)=>{
            try{
                callback(rawResponse.Result);
            } catch (AggregateException e) {
                error(new(e.Message));
            }
        });
    }
    public static void _init(){
        
    }
}