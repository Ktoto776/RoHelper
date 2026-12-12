using System.Globalization;
using System.Windows;
using MoonSharp.Interpreter;

namespace RoHelper;

[MoonSharpUserData]
public class UDim{
    private double _Scale;
    private int _Offset;
    [MoonSharpHidden]
    public EventHandler? changedEvent;
    public double Scale{
        get=>_Scale;
        set{ _Scale = value;
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    }
    public int Offset{
        get=>_Offset;
        set{ _Offset = value;
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    }
    [MoonSharpHidden]
    public void CloneFrom(UDim uDim,bool doRunEvent=true){
        _Scale = uDim.Scale;
        _Offset = uDim.Offset;
        if (doRunEvent) changedEvent?.Invoke(this,EventArgs.Empty);
    }
    private void UDimInit(double scale=0, int offset=0){
        _Scale = scale; _Offset = offset;
    }
    public UDim(){UDimInit();} 
    public UDim(double scale){UDimInit(scale);} 
    public UDim(double scale, int offset){UDimInit(scale,offset);} 
    public UDim(double scale, double offset){UDimInit(scale,(int)(offset));}
} public static class UDim_Creator{
    [MoonSharpHidden]
    public static DynValue obj = UserData.CreateStatic(typeof(UDim_Creator));
    public static UDim _new(double scale =0,int offset =0){
        return new(scale,offset);
    }
    public static UDim fromScale(double scale=0){
        return new(scale);
    } public static UDim fromOffset(int offset=0){
        return new(0,offset);
    }
}
[MoonSharpUserData]
public class UDim2{
    private UDim _X =new();
    private UDim _Y =new();
    public UDim X{
        get=>_X;
        set{ _X.CloneFrom(value);
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    } public UDim Y{
        get=>_Y;
        set{ _Y.CloneFrom(value);
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    } [MoonSharpHidden]
    public void CloneFrom(UDim2 clone){
        _X.CloneFrom(clone.X,false);
        _Y.CloneFrom(clone.Y,false);
        changedEvent?.Invoke(this,EventArgs.Empty);
    }
    [MoonSharpHidden]
    public EventHandler? changedEvent;
    public UDim2(UDim? x, UDim? y){
        if (x!=null) _X.CloneFrom(x);
        if (y!=null) _Y.CloneFrom(y);
        _X.changedEvent += (_,_)=>changedEvent?.Invoke(this,EventArgs.Empty);
        _Y.changedEvent += (_,_)=>changedEvent?.Invoke(this,EventArgs.Empty);
    } [MoonSharpHidden]
    static public UDim2 Clone(UDim2 uDim2){return new(uDim2.X,uDim2.Y);}
} public static class UDim2_Creator{
    [MoonSharpHidden]
    public static DynValue obj = UserData.CreateStatic(typeof(UDim2_Creator));
    public static UDim2 _new(UDim? x, UDim? y){
        return new(x,y);
    }
    public static UDim2 fromScale(double xScale=0,double yScale =0){
        UDim x = new(xScale,0);
        UDim y = new(yScale,0);
        return new(x,y);
    } public static UDim2 fromOffset(int xOffset=0,int yOffset =0){
        UDim x = new(0,xOffset);
        UDim y = new(0,yOffset);
        return new(x,y);
    }
}

[MoonSharpUserData]
public class PixelsSize{
    private int _Width;
    private int _Height;
    [MoonSharpHidden]
    public EventHandler? changedEvent;
    public int Width{
        get=>_Width;
        set{ _Width = value;
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    } public int Height{
        get=>_Height;
        set{ _Height = value;
            changedEvent?.Invoke(this,EventArgs.Empty);
        }
    }
    [MoonSharpHidden]
    public void RawSet(int width=0,int height=0){
        _Width = width;
        _Height = height;
    } [MoonSharpHidden]
    public void CloneFrom(PixelsSize size){
        _Width = size.Width;
        _Height = size.Height;
        changedEvent?.Invoke(this,EventArgs.Empty);
    }
    public PixelsSize(int width=0,int height=0){
        RawSet(width,height);
    }
} [MoonSharpUserData]
public static class PixelsSize_Creator{
    [MoonSharpHidden]
    public static DynValue obj = UserData.CreateStatic(typeof(PixelsSize_Creator));
    public static PixelsSize _new(int width =0, int height =0){
        return new(width,height);
    }
    private static Rectangle ScreenBounds = (Screen.PrimaryScreen?? Screen.AllScreens.First()).Bounds;
    public static PixelsSize fromScreenScale(double widthScale=0, double heightScale =0){
        int width = (int)(ScreenBounds.Width*widthScale);
        int height = (int)(ScreenBounds.Height*heightScale);
        return new(width,height);
    }
}

[MoonSharpUserData]
public class CSharpLuaError{
    public string description;
    public CSharpLuaError(string errorDescription =""){
        description = errorDescription;
    }
}