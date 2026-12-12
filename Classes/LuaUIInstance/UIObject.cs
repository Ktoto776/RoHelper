namespace RoHelper;

abstract class UINode{
    [MoonSharpHidden]
    public abstract Control control;
    [MoonSharpHidden]
    public void addObject(UIObject obj){
        control.Controls.Add(obj.control);
    }
    [MoonSharpHidden]
    public void removeObject(UIObject obj){
        control.Controls.Remove(obj.control);
    }
}

abstract class UIObject :UINode{
    private UINode? _parent;
    [MoonSharpHidden]
    abstract public Control control;
    public string Name{
        get=>control.Name;
        set=>control.Name=value;
    }
    public UINode? Parent{
        get=>_parent;
        set{
            if (_parent!=null){
                _parent.removeObject();
            } _parent=value;
            value.addObject(this);
        }
    }
}