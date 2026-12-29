namespace RoHelper;

using System.Globalization;
using System.Reflection;
using MoonSharp.Interpreter;

static class Program
{
    public static int Build = 0;
    public static Translator translator = new Translator();
    public static MainTray mainTray = null!;
    public static MainWindow mainWindow = null!;
    public static AppData appData = new AppData();
    [STAThread]
    static void Main()
    {
        // APP
        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.System);
        // Translator
        translator.setLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        // Tray
        mainTray = new MainTray();
        // RunWindow
        mainWindow = new MainWindow();
        // Addons
        UserData.RegisterAssembly(Assembly.GetExecutingAssembly());
        UserData.RegisterType<ScriptMethods>();
        UserData.RegisterType<LuaScript.LuaEvent>();
        UserData.RegisterType<LuaSetting>();
        UserData.RegisterType<LuaPermissions>();
        UserData.RegisterType<ScriptWindow>();
        UserData.RegisterType<LuaLogReader>();
        UserData.RegisterType<LuaProgramSync>();
        UserData.RegisterType<JoinedGameData>();
        UserData.RegisterType<LuaPromiseReturn>();
        UserData.RegisterType<LuaHTTP>();
        UserData.RegisterType(typeof(UDim_Creator));
        UserData.RegisterType(typeof(UDim2_Creator));
        UserData.RegisterType(typeof(PixelsSize_Creator));
        UserData.RegisterType(typeof(UIInstanceCreator));
        // UI Types
        UserData.RegisterType<LuaTextLabel>();
        apiHTTP._init();
        LuaProgramSync._initClass();
        RobloxAPI.addPermissions();
        LogReader.StartReader();
        loadEmbeddedAddons();
        loadAddons(AppData.Paths.Addons.Custom);
        mainWindow.HandleCreated += (_,_)=>runLoadedAddons();
        Application.Run(mainWindow);
        appData.saveWindows();
    }
    const string EmbeddedAddonsPrefix = "RoHelper.Addons.Embedded.";
    const string EmbeddedAddonsSuffix = ".info.json";
    static void loadEmbeddedAddons(){
        Assembly assembly = Assembly.GetExecutingAssembly();

        var filtered = assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(EmbeddedAddonsPrefix, StringComparison.OrdinalIgnoreCase)
                        && name.EndsWith(EmbeddedAddonsSuffix, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        
        foreach (string infoPath in filtered){
            var path = infoPath.Replace(EmbeddedAddonsSuffix,".");
            Console.WriteLine("Loading embedded addon: "+path+"*");
            var addon = new Addon();
            addon.AddonPath = path;
            using (Stream? stream = assembly.GetManifestResourceStream(infoPath))
            {
                if (stream != null){
                    try{
                        addon.loadInfoFromStream(stream,true);
                        addon.initAddonMethods();
                    }catch{
                        Console.WriteLine("Error to load "+path+"*");
                    }
                }
            }
            using (Stream? stream = assembly.GetManifestResourceStream(path+"script.lua"))
            {
                if (stream != null){
                    using StreamReader reader = new StreamReader(stream);
                    string content = reader.ReadToEnd();
                    addon.luaScript.Compile(content);
                }
            }
        }
    }
    static void loadAddons(string path){
        foreach (string dir in Directory.GetDirectories(path)){
            Console.WriteLine("Loading addon: "+path);
            var addon = new Addon();
            addon.AddonPath = dir;
            using (StreamReader stream = new(Path.Combine(dir,"info.json"))){
                if (stream != null){
                    try{
                        addon.loadInfoFromStream(stream.BaseStream,false);
                        addon.initAddonMethods();
                    }catch{
                        Console.WriteLine("Error to load "+path+"*");
                    }
                }
            } addon.luaScript.Compile(File.ReadAllText(Path.Combine(dir,"script.lua")));
        }
    }
    private static void runLoadedAddons(){
        foreach (KeyValuePair<string,Addon> pair in Addon.loadedAddons){
            Addon addon = pair.Value;
            if (addon.addonIsLoaded()) addon.luaScript.RunScript();
        }
    }
}