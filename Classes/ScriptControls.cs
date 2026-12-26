namespace RoHelper;

public class LuaScriptControls{
    public const int ButtonHeight =50;
    public Addon addon;
    private LuaScript script;
    public SettingsPage page;
    public TableLayoutPanel tableLayoutPanel = new(){
        Height=ButtonHeight, BackColor = Color.AntiqueWhite,
        ColumnCount=3, Padding=new(0), Margin=new(0)
    };
    public Button pauseButton = new(){
        Font = new Font("Segoe MDL2 Assets", 12),
        Size = new Size(ButtonHeight,ButtonHeight),
        Anchor = AnchorStyles.None,
    };
    public Button stopButton = new(){
        Text = "\uE71A",
        Font = new Font("Segoe MDL2 Assets", 12),
        Size = new Size(ButtonHeight,ButtonHeight),
        Anchor = AnchorStyles.None,
    };
    public void refreshStatusButtons(){
        if (script.isRunning&&!script.isPaused)
            pauseButton.Text = "\uE769";
        else pauseButton.Text = "\uE768";
        stopButton.Enabled = script.isRunning;
    }
    public LuaScriptControls(Addon addon){
        this.addon = addon;
        page = addon.settingsPage;
        script = addon.luaScript;
        page.LayoutPanel.Controls.Add(tableLayoutPanel);
        page.LayoutPanel.ClientSizeChanged += (_,_)=>
            tableLayoutPanel.Width=page.LayoutPanel.ClientSize.Width;
        for (int i = 0; i < tableLayoutPanel.ColumnCount; i++)
            tableLayoutPanel.ColumnStyles.Add(new(SizeType.Percent,1f));
        // PAUSE/RESUME / RUN
        tableLayoutPanel.Controls.Add(pauseButton,0,0);
        pauseButton.Click += (_,_)=>{
            if (script.isRunning){
                script.isPaused = !script.isPaused;
            }else{
                script.RunScript();
            }
        };
        // STOP
        tableLayoutPanel.Controls.Add(stopButton,1,0);
        stopButton.Click += (_,_)=>{
            script.StopScript();
        };
        script.scriptRunning += (_,_)=>refreshStatusButtons();
        script.scriptStopped += (_,_)=>refreshStatusButtons();
        script.isPausedChanged += (_,_)=>refreshStatusButtons();
        refreshStatusButtons();
    }
}