using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Input;
using System.Runtime.InteropServices;
#pragma warning disable WPF0001

class Surface : Window {
    protected StackPanel body=new StackPanel();
    protected DockPanel root=new DockPanel();
    protected static Button Btn(string label,Action action) {
        var b=new Button{Content=label,Padding=new Thickness(14,7,14,7),Margin=new Thickness(3)};
        b.Click+=delegate{action();};return b;
    }
    protected void Dock(UIElement c,Dock side) {DockPanel.SetDock(c,side);root.Children.Add(c);}
    public Surface() {
        ThemeMode=System.Windows.ThemeMode.System;
        Title=Program.Title;Topmost=true;
        Icon=Imaging.CreateBitmapSourceFromHIcon(Program.AppIcon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
        FontFamily=new FontFamily("Segoe UI Variable Text, Yu Gothic UI");FontSize=14;
        Content=root;root.Margin=new Thickness(16);
    }
    protected void Finish(){
        root.Children.Add(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
    }
}
sealed class Settings : Surface, IDisposable {
    readonly Dictionary<string,Control> inputs=new();
    readonly List<StackPanel> pages=new();
    readonly List<Button> tabs=new();
    readonly System.Windows.Controls.Primitives.UniformGrid nav=new(){Rows=1,Margin=new Thickness(0,0,0,14)};
    public Options Result;
    public void Dispose(){if(IsLoaded)Close();}
    public void ShowPage(int i){
        body.Children.Clear();body.Children.Add(pages[i]);
        for(int j=0;j<tabs.Count;j++){
            tabs[j].FontWeight=i==j?FontWeights.Bold:FontWeights.Normal;
            tabs[j].BorderThickness=new Thickness(1,1,1,i==j?3:1);
            if(i==j)tabs[j].BorderBrush=SystemParameters.WindowGlassBrush;
            else tabs[j].ClearValue(BorderBrushProperty);
        }
    }
    void Page(string title){
        int i=pages.Count;pages.Add(new StackPanel());
        var b=Btn(title,()=>ShowPage(i));tabs.Add(b);nav.Children.Add(b);
    }
    void Row(string key,string title,Control input,UIElement right){
        inputs.Add(key,input);
        System.Windows.Automation.AutomationProperties.SetName(input,title);
        var panel=new DockPanel();
        DockPanel.SetDock(right,System.Windows.Controls.Dock.Right);panel.Children.Add(right);
        panel.Children.Add(new TextBlock{Text=title,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center});
        pages[^1].Children.Add(new Border{Child=panel,Padding=new Thickness(16,10,16,10),CornerRadius=new CornerRadius(9),
            Margin=new Thickness(0,2,0,2),MinHeight=58,Background=new SolidColorBrush(Color.FromArgb(16,128,128,128)),
            BorderBrush=new SolidColorBrush(Color.FromArgb(42,128,128,128)),BorderThickness=new Thickness(1)});
    }
    void Number(string key,string title,int min,int max){
        var slider=new Slider{Minimum=min,Maximum=max,Width=175,IsSnapToTickEnabled=true,TickFrequency=1,VerticalAlignment=VerticalAlignment.Center};
        var value=new TextBlock{Width=48,TextAlignment=TextAlignment.Right,VerticalAlignment=VerticalAlignment.Center,FontWeight=FontWeights.SemiBold};
        value.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Value"){Source=slider,StringFormat="F0"});
        var line=new StackPanel{Orientation=Orientation.Horizontal};line.Children.Add(slider);line.Children.Add(value);
        Row(key,title,slider,line);
    }
    void Toggle(string key,string title){
        var t=new System.Windows.Controls.Primitives.ToggleButton{MinWidth=80,Padding=new Thickness(10,5,10,5)};
        t.Checked+=delegate{t.Content="●　オン";};t.Unchecked+=delegate{t.Content="オフ　○";};t.Content="オフ　○";
        Row(key,title,t,t);
    }
    void Values(Options o,bool write=false){
        foreach(var f in typeof(Options).GetFields()){
            if(inputs[f.Name] is Slider s){if(write)f.SetValue(o,(int)s.Value);else s.Value=(int)f.GetValue(o);}
            else {var t=(System.Windows.Controls.Primitives.ToggleButton)inputs[f.Name];if(write)f.SetValue(o,t.IsChecked==true);else t.IsChecked=(bool)f.GetValue(o);}
        }
    }
    public Settings(Options o){
        Title="設定  ·  "+Program.Title;
        Width=620;Height=Math.Min(610,SystemParameters.WorkArea.Height-10);MinWidth=520;MinHeight=300;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Dock(new TextBlock{Text="設定",FontSize=26,FontWeight=FontWeights.SemiBold,Margin=new Thickness(4,0,0,14)},System.Windows.Controls.Dock.Top);
        Dock(nav,System.Windows.Controls.Dock.Top);
        Page("基本");
        Number("Minutes","増える間隔（分）",1,60); Number("Limit","最大数（ボスを含む）",1,32);
        Number("Size","大きさ（px）",64,256); Number("Speed","速さ（%）",25,250);
        Number("Alpha","不透明度（%）",20,100);
        Toggle("AutoGif","行動に合わせてGIFを自動切替");
        Page("操作・画面");
        Toggle("StartupNotification","起動時に通知を表示");
        Toggle("Drag","つかんで投げる（クリック透過を解除）");
        Toggle("Full","全画面アプリ使用中は隠して一時停止");
        Toggle("Multi","複数モニターを移動");
        Toggle("Windows","手前のウィンドウに乗って一緒に移動");
        Toggle("Rest","タスクバー付近でひと休み");
        Page("演出");
        Toggle("Split","角で分裂（上限まで）"); Toggle("Rare","黄金のレア個体（1%）");
        Toggle("Giant","ときどき巨大化"); Toggle("Drunk","時間とともに千鳥足");
        Page("時間・終了");
        Toggle("Collide","15分から仲間と衝突");
        Toggle("Mouse","30分からマウスを追いかける・逃げる");
        Toggle("Group","45分から行進・集合・四散");
        Toggle("AutoBoss","60分でボス登場");
        Toggle("AutoExit","65分で退場してアプリを自動終了");
        var bar=new DockPanel{Margin=new Thickness(0,12,0,0)};
        bar.Children.Add(Btn("初期値に戻す",()=>Values(new Options())));
        var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var cancel=Btn("キャンセル",Close);cancel.IsCancel=true;actions.Children.Add(cancel);
        var save=Btn("保存して反映",()=>{
            var next=new Options();Values(next,true);
            try{next.Save();Result=next;DialogResult=true;}
            catch(Exception e){MessageBox.Show(this,e.Message,Title);}
        });
        save.IsDefault=true;actions.Children.Add(save);bar.Children.Add(actions);
        Dock(bar,System.Windows.Controls.Dock.Bottom);Finish();Values(o);ShowPage(0);
    }
}
sealed class Flyout : Surface {
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h,int attr,ref int val,int len);
    public Action Selected;
    internal static double Fit(double desired,double start,double end,double extent){
        return Math.Clamp(desired,start+4,Math.Max(start+4,end-extent-4));
    }
    public Flyout(string status){
        WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;
        Width=310;SizeToContent=SizeToContent.Height;root.Margin=new Thickness(8);
        var point=System.Windows.Forms.Cursor.Position;
        var area=System.Windows.Forms.Screen.FromPoint(point).WorkingArea;
        Left=point.X/System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleX;
        Top=point.Y/System.Windows.Media.VisualTreeHelper.GetDpi(this).DpiScaleY;
        SourceInitialized+=delegate{
            var helper=new WindowInteropHelper(this);int rounded=2;
            DwmSetWindowAttribute(helper.Handle,33,ref rounded,4);
            var scale=VisualTreeHelper.GetDpi(this);
            MaxWidth=Math.Max(1,area.Width/scale.DpiScaleX-12);
            MaxHeight=Math.Max(1,area.Height/scale.DpiScaleY-12);
        };
        Loaded+=delegate{
            var scale=VisualTreeHelper.GetDpi(this);
            Left=Fit(point.X/scale.DpiScaleX,area.Left/scale.DpiScaleX,area.Right/scale.DpiScaleX,ActualWidth);
            Top=Fit(point.Y/scale.DpiScaleY-ActualHeight,area.Top/scale.DpiScaleY,area.Bottom/scale.DpiScaleY,ActualHeight);
            Activate();MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
        };
        // Deactivation can occur during Close itself. Never close recursively.
        Deactivated+=delegate{Dispatcher.InvokeAsync(()=>{if(IsVisible && !IsActive)Close();});};
        PreviewKeyDown+=(_,e)=>{
            if(e.Key==Key.Escape)Close();
            else if(e.Key==Key.Down||e.Key==Key.Up){(Keyboard.FocusedElement as UIElement)?.MoveFocus(new TraversalRequest(e.Key==Key.Down?FocusNavigationDirection.Next:FocusNavigationDirection.Previous));e.Handled=true;}
        };
        Dock(new TextBlock{Text=status,FontWeight=FontWeights.SemiBold,Margin=new Thickness(14,7,0,9)},System.Windows.Controls.Dock.Top);
        Finish();
    }
    public void Line()=>body.Children.Add(new Separator{Margin=new Thickness(8,4,8,4)});
    public void Item(string glyph,string label,Action command,bool enabled=true){
        var button=Btn(label,()=>{Selected=command;Close();});
        button.HorizontalContentAlignment=HorizontalAlignment.Left;button.Margin=new Thickness(0,1,0,1);
        button.Background=Brushes.Transparent;button.BorderThickness=new Thickness(0);button.IsEnabled=enabled;
        var row=new StackPanel{Orientation=Orientation.Horizontal};
        row.Children.Add(new TextBlock{Text=glyph,FontFamily=new FontFamily("Segoe Fluent Icons"),Width=32,VerticalAlignment=VerticalAlignment.Center});
        row.Children.Add(new TextBlock{Text=label});button.Content=row;
        System.Windows.Automation.AutomationProperties.SetName(button,label);
        body.Children.Add(button);
    }
}
