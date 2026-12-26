using MoonSharp.Interpreter;
namespace RoHelper;

public class ScriptMethods{
    public LuaScript.LuaEvent? addonSettingsChanged;
    public Dictionary<string,Dictionary<string,LuaSetting>>? settings;
    public LuaPermissions? permissions;
    [MoonSharpHidden]
    public LuaScript script;
    [MoonSharpHidden]
    public LuaTrayMenu? luaTrayMenu;
    private HashSet<ScriptWindow> scriptWindows =new();
    private Addon? addon;
    public string Name{
        get=>script.scriptName;
    }
    public string Id{
        get{
            if (addon!=null) return addon.addonID;
            else return script.scriptName+"(unknown)";
        }
    }
    public string Author{
        get{
            if (addon!=null) return addon.Author;
            else return "unknown";
        }
    }
    public string DisplayName{
        get{
            if (addon!=null) return addon.addonDisplayName;
            else return script.scriptName;
        }
    }
    private void bindLTMToAddonName(){
        if (luaTrayMenu!=null){
            if (addon!=null)
                Program.translator.bindToTranslator(()=>{
                    Program.mainWindow.Invoke(()=>luaTrayMenu.stripItem.Text = addon.addonDisplayName);
                });
            else Program.mainWindow.Invoke(()=>luaTrayMenu.stripItem.Text = script.scriptName);
        }
    }
    [MoonSharpHidden]
    public void setAddon(Addon addon){
        this.addon = addon;
        bindLTMToAddonName();
    }
    public LuaTrayMenu? getTrayMenuButton(){
        if (permissions==null||!permissions.isPermissionGranted("create.tray_button")) return null;
        if (luaTrayMenu!=null) return luaTrayMenu;
        luaTrayMenu = new(this);
        bindLTMToAddonName();
        return luaTrayMenu;
    }
    public ScriptWindow? createWindow(string WindowName){
        if (permissions==null||!permissions.isPermissionGranted("create.window")) return null;
        var scriptWindow = new ScriptWindow(this,WindowName);
        scriptWindow.Destroying.theEvent += (_,_)=>
            scriptWindows.Remove(scriptWindow);
        scriptWindows.Add(scriptWindow);
        return scriptWindow;
    }
    private LuaHTTP? _http;
    public DynValue getHTTPService(){
        if (permissions!=null&permissions!.isUserPermissionGranted("network")){
            if (_http==null) _http = new LuaHTTP(script);
            return DynValue.FromObject(script.luaScript,_http);
        } return DynValue.FromObject(script.luaScript,
            new CSharpLuaError("Error to destroy window. Window is already destroyed."));
    }
    public LuaPromiseReturn ShowMessageBox(string Text,string? Header){
        string header;
        if (Header!=null)
            header = DisplayName+": "+Header;
        else header = DisplayName;
        LuaPromiseReturn promise = new();
        Program.mainWindow.Invoke(() =>
            Task.Run(() =>{
                MessageBox.Show(Text,header);
                promise.Return([]);
            })
        );
        return promise;
    }
    public LuaPromiseReturn ShowWarnMessageBox(string Text,string? Header){
        string header;
        if (Header!=null)
            header = DisplayName+": "+Header;
        else header = DisplayName;
        LuaPromiseReturn promise = new();
        Program.mainWindow.Invoke(() =>
            Task.Run(() =>{
                MessageBox.Show(Text,header,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                promise.Return([]);
            })
        );
        return promise;
    }
    public LuaPromiseReturn ShowErrorMessageBox(string Text,string? Header){
        string header;
        if (Header!=null)
            header = DisplayName+": "+Header;
        else header = DisplayName;
        LuaPromiseReturn promise = new();
        Program.mainWindow.Invoke(() =>
            Task.Run(() =>{
                MessageBox.Show(Text,header,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                promise.Return([]);
            })
        );
        return promise;
    }
    public ScriptMethods(LuaScript script){
        this.script = script;
        script.scriptStopped += (_,_)=>{
            foreach (var window in scriptWindows) window.Destroy();
            scriptWindows = new();
            if (luaTrayMenu!=null) luaTrayMenu.Destroy();
        };
    }
    public class LuaTrayMenu{
        [MoonSharpHidden]
        public ToolStripMenuItem stripItem =new();
        private ScriptMethods methods;
        public LuaScript.LuaEvent Clicked;
        public void Destroy(){
            methods.luaTrayMenu = null;
            Program.mainWindow.Invoke(()=>Program.mainTray.trayMenu.Items.Remove(stripItem));
        }
        public LuaTrayMenu(ScriptMethods methods){
            this.methods = methods;
            Clicked = new(methods.script);
            Program.mainWindow.Invoke(()=>{
                stripItem.Text = "_";
                Program.mainTray.trayMenu.Items.Insert(0,stripItem);
                stripItem.Click += (_,_)=>{
                    Clicked.trigger();
                };
            });
        }
    }
}