using MoonSharp.Interpreter;

namespace RoHelper;

public abstract class UINode{
    [MoonSharpHidden]
    public abstract Control control {get;}
    public string Name{
        get=>control.Name;
        set=>control.Name=value;
    }
    [MoonSharpHidden]
    public List<UIObject> Children = new();
    [MoonSharpHidden]
    public virtual void addObject(UIObject obj){
        Program.mainWindow.Invoke(new Action(()=>control.Controls.Add(obj.control)));
        Children.Add(obj);
    }
    [MoonSharpHidden]
    public virtual void removeObject(UIObject obj){
        Program.mainWindow.Invoke(new Action(()=>control.Controls.Remove(obj.control)));
        Children.Remove(obj);
    }
    [MoonSharpHidden]
    public void setEvents(){
        control.ClientSizeChanged += (_,_)=>{
            foreach (var obj in Children){
                obj.refreshControlFields();
            }
        };
    }
}

public abstract class UIObject :UINode{
    private UINode? _parent;
    public UINode? Parent{
        get=>_parent;
        set{
            if (_parent!=null){
                _parent.removeObject(this);
            } _parent=value;
            if (value!=null) value.addObject(this);
            refreshControlFields();
        }
    }
    public bool Visible{get=>control.Visible; set=>control.Visible=value;}
    public bool Enabled{get=>control.Enabled; set=>control.Enabled=value;}
    private UDim2 _position = new(null,null);
    private UDim2 _size = new(null,null);
    public UDim2 Position {get=>_position; set=>_position.CloneFrom(value);}
    public UDim2 Size {get=>_size; set=>_size.CloneFrom(value);}
    private LuaColor? _backgroundColor = null;
    public LuaColor BackgroundColor{
        get{
            if (_backgroundColor==null){
                _backgroundColor=new(control.BackColor);
            } return _backgroundColor;
        }
        set{
            _backgroundColor = value;
            control.BackColor = value.color;
        }
    }
    [MoonSharpHidden]
    public void refreshControlFields(){
        if (_parent!=null){
            Program.mainWindow.Invoke(new Action(()=>{
                var Size = _parent.control.Size;
                control.Size = new(_size.X.Offset+(int)(_size.X.Scale*Size.Width),
                                    _size.Y.Offset+(int)(_size.Y.Scale*Size.Height));
                control.Location = new(_position.X.Offset+(int)(_position.X.Scale*Size.Width),
                                    _position.Y.Offset+(int)(_position.Y.Scale*Size.Height));
            }));
        }
    }
    public UIObject(){
        _position.changedEvent += (_,_)=>refreshControlFields();
        _size.changedEvent += (_,_)=>refreshControlFields();
    }
}