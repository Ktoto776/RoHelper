using System.Text.Json;
using MoonSharp.Interpreter;

namespace RoHelper;

public class Addon{
    public string? AddonPath;
    private string theAddonName = "";
    private bool isLoadedPrivate = false;
    public bool isEmbedded = false;
    public int versionBuild = 0;
    public string versionName = "-";
    public bool isLoaded{
        get=>isLoadedPrivate;
    }
    public string addonName{
        get=>theAddonName;
        set{theAddonName=value; if (theAddonDisplayName=="") setDisplayName(value); loadedCheck(); 
            luaScript.scriptName=value;}
    }
    public string addonID{
        get=>addonName+"("+Author+")";
    }
    private string theAddonDisplayName = "";
    public string addonDisplayName{
        get{
            if (theAddonDisplayName=="") return theAddonName;
            else return theAddonDisplayName;
        } set{theAddonDisplayName = value; setDisplayName(value);}
    }
    public string Author = "unknown";
    private void setDisplayName(string dName){
        SettingsButton.Text = dName;
        settingsPanel.Name = dName;
    }
    public static Dictionary<string,Addon> loadedAddons = new();
    private void loadedCheck(){
        isLoadedPrivate = theAddonName!="";
        if (isLoadedPrivate) if(loadedAddons.TryGetValue(addonID,out var addon)){
            if (addon.versionBuild<versionBuild){
                loadedAddons[addonID] = this;
            }
        }else loadedAddons[addonID] = this;
    }
    public void initAddonMethods(){
        luaScript.luaScript.Globals["Roblox"] = new LuaProgramSync(luaScript.scriptMethods);
    }
    public bool addonIsLoaded(){
        if (isLoadedPrivate&&luaScript.isCompiled){
            SettingsButton.Visible = isLoadedPrivate;
            return true;
        } return false;
    }
    public Button SettingsButton;
    public SettingsPanel settingsPanel;
    public SettingsPage settingsPage;
    public LuaScriptControls scriptControls;
    public LuaScript luaScript = new();
    public LuaScript.LuaEvent settingsChanged;
    public void addonSettingsChanged(string groupName, string settingName, DynValue value){
        settingsChanged.trigger([DynValue.NewString(groupName),DynValue.NewString(settingName),value]);
    }
    public Addon(){
        permissions = new(luaScript);
        SettingsButton = Program.mainWindow.createLeftItemButton();
        Program.mainWindow.leftAddonPanel.Controls.Add(SettingsButton);
        settingsPanel = Program.mainWindow.createSettingsPanel();
        settingsPage = settingsPanel.settingsPage;
        scriptControls = new(this);
        // Functions
        SettingsButton.Click += (_,_)=>settingsPanel.Activate();
        loadedCheck();
        // Events
        settingsChanged = new(luaScript);
        luaScript.scriptMethods.setAddon(this);
        luaScript.scriptMethods.addonSettingsChanged = settingsChanged;
        luaScript.scriptMethods.settings = luaSettings;
        luaScript.scriptMethods.permissions = permissions;
    }
    public Dictionary<string,SettingsPageGroup> settingsGroups = new();
    public Dictionary<string,Dictionary<string,LuaSetting>> luaSettings = new();
    public LuaPermissions permissions;
    public void loadInfo(AddonJsonInfo info,bool isEmbedded =false){
        this.isEmbedded = isEmbedded;
        var Name = info.Name;
        versionBuild = info.versionBuild;
        if (info.versionName!=null) versionName = info.versionName;
        if (isEmbedded) Name = "_"+Name+"_";
        else Name = Name.Replace("_","__");
        addonName = Name;
        Author = info.Author;
        if (info.DisplayName!=null){
            Program.translator.bindToTranslator(()=>{
                var langCode = Program.translator.langCode;
                if (info.DisplayName.ContainsKey(langCode))
                    addonDisplayName=info.DisplayName[langCode];
                else addonDisplayName=info.Name;
            });
        }
        if (info.Settings!=null){
            foreach (var Group in info.Settings){
                var name = Group.Key;
                var GroupData = Group.Value;
                var sGroup = settingsPage.createGroup();
                if (GroupData.groupDisplayName!=null){
                    Program.translator.bindToTranslator(()=>{
                        var langCode = Program.translator.langCode;
                        if (GroupData.groupDisplayName.TryGetValue(langCode,out var translate))
                            sGroup.HeaderText=translate;
                        else sGroup.HeaderText=name;
                    });
                }else sGroup.HeaderText=name;
                Dictionary<string,LuaSetting> luaSGroup = new();
                foreach (var setting in GroupData.settings){
                    var sdata = setting.Value;
                    var type = sdata.type.Replace("-","").ToLower();
                    var withMinus = sdata.type.Length > 0 && sdata.type[0] == '-';
                    var defVal = sdata.defaultValue;
                    dynamic baseSetting = null!;
                    if (type=="int"){
                        var bsetting = sGroup.createIntSetting();
                        bsetting.canBeNegative = withMinus;
                        bsetting.defaultValue = JSONTypeGetter.getInt(defVal) ?? bsetting.defaultValue;
                        baseSetting = bsetting;
                    }else if (type=="float"){
                        var bsetting = sGroup.createFloatSetting();
                        bsetting.canBeNegative = withMinus;
                        bsetting.defaultValue = JSONTypeGetter.getFloat(defVal) ?? bsetting.defaultValue;
                        baseSetting = bsetting;
                    }else if (type=="double"){
                        var bsetting = sGroup.createDoubleSetting();
                        bsetting.canBeNegative = withMinus;
                        bsetting.defaultValue = JSONTypeGetter.getDouble(defVal) ?? bsetting.defaultValue;
                        baseSetting = bsetting;
                    }else if (type=="string"){
                        var bsetting = sGroup.createStringSetting();
                        bsetting.defaultValue = JSONTypeGetter.getString(defVal) ?? bsetting.defaultValue;
                        baseSetting = bsetting;
                    }
                    if (baseSetting!=null){
                        if (sdata.DisplayName!=null){
                            Program.translator.bindToTranslator(()=>{
                                var langCode = Program.translator.langCode;
                                if (sdata.DisplayName.TryGetValue(langCode,out var translate))
                                    baseSetting.NameText=translate;
                                else baseSetting.NameText=setting.Key;
                            });
                        }else baseSetting.NameText=setting.Key;
                        var luaSetting = new LuaSetting(luaScript,()=>{
                            return DynValue.FromObject(luaScript.luaScript,baseSetting.value);
                        }, () => {
                            return baseSetting.NameText;
                        });
                        luaSGroup[setting.Key] = luaSetting;
                        EventHandler ValueChanged = (_,_)=>{
                            var val = luaSetting.value;
                            luaSetting.onValueChanged.trigger([val]);
                            addonSettingsChanged(name,setting.Key,val);
                        }; baseSetting.ValueChanged += ValueChanged;
                    }
                }
                luaSettings[name] = luaSGroup;
                //addonSettingsChanged
                settingsGroups[name] = sGroup;
            }
            if (info.Permissions!=null) foreach (var permission in info.Permissions){
                if (LuaPermissions.registeredPermissions.Contains(permission)){
                    permissions.GrantedPermissions.Add(permission);
                }
            } if (info.UserPermissions!=null) foreach (var permission in info.UserPermissions){
                permissions.RequiredUserPermissions.Add(permission);
            }
        }
    }
    public Exception? InfoJSONExcepltion;
    public void loadInfoFromStream(Stream stream,bool isEmbedded =false){
        try{
            var info = JsonSerializer.Deserialize<AddonJsonInfo>(stream);
            if (info!=null) loadInfo(info,isEmbedded);
        }catch(Exception e){
            InfoJSONExcepltion = e;
            Console.WriteLine("Error to read info.json: "+e.Message);
        }
    }
}
static class JSONTypeGetter{
    static public int? getInt(JsonElement? element){
        if (element==null) return null;
        if (element?.ValueKind==JsonValueKind.Number){
            if (element?.TryGetInt32(out var res) ?? false) return res;
        } return null;
    }
    static public double? getDouble(JsonElement? element){
        if (element==null) return null;
        if (element?.ValueKind==JsonValueKind.Number){
            return element?.GetDouble();
        } return null;
    }
    static public float? getFloat(JsonElement? element){
        if (element==null) return null;
        if (element?.ValueKind==JsonValueKind.Number){
            return element?.GetSingle();
        } return null;
    }
    static public string? getString(JsonElement? element){
        if (element==null) return null;
        if (element?.ValueKind==JsonValueKind.String){
            return element?.GetString();
        } return null;
    }
}

public class AddonJsonInfo{
    public string Name {get;set;} = "";
    public Dictionary<string,string>? DisplayName {get;set;}
    public string Author {get;set;} = "unknown";
    public string? versionName {get;set;}
    public int versionBuild {get;set;} = 0;
    public Dictionary<string,AddonSettingsGroupJsonInfo>? Settings {get;set;}
    public string[]? Permissions {get;set;}
    public string[]? UserPermissions {get;set;}
}

public class AddonSettingsGroupJsonInfo{
    public Dictionary<string,string>? groupDisplayName {get;set;}
    public Dictionary<string,AddonSettingJsonInfo> settings {get;set;} = new();
}

public class AddonSettingJsonInfo{
    public Dictionary<string,string>? DisplayName {get;set;}
    public string type {get;set;} = "bool";
    public JsonElement? defaultValue {get;set;}
}

[MoonSharpUserData]
public class LuaSetting{
    private Func<DynValue> getValue;
    private Func<string> getDisplayName;
    private Action<DynValue>? setValue;
    public DynValue value{
        get=>getValue();
        set{if (setValue!=null) setValue(value);}
    }
    public LuaScript.LuaEvent onValueChanged;
    public string displayName{
        get=>getDisplayName();
    }
    public LuaSetting(LuaScript script,Func<DynValue> getValue,Func<string> getDisplayName,Action<DynValue>? setValue =null){
        this.getValue = getValue;
        this.setValue = setValue;
        this.getDisplayName = getDisplayName;
        onValueChanged = new(script);
    }
}