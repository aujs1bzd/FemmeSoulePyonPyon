using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml.Serialization;

public class Options {
    public int Minutes=5, Limit=12, Size=160, Speed=100, Alpha=100;
    // Older settings used one switch for both events. Read it only during migration.
    public bool Finale {
        get { return AutoBoss && AutoExit; }
        set { AutoBoss=AutoExit=value; }
    }
    public bool ShouldSerializeFinale() { return false; }
    public bool AutoGif=true, AutoBoss=true, AutoExit=true, Split=true, Rare=true, Giant=true, Drunk=true, Collide=true,
        Mouse=true, Rest=true, Group=true, Windows=true, Multi=true, Full=true, Drag=false;
    static string FileName { get { return Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),"FemmeSoulePyonPyon","options.xml"); } }
    public static Options Read() {
        try {
            using(var f=File.OpenRead(FileName)) {
                var o=(Options)new XmlSerializer(typeof(Options)).Deserialize(f);
                if(o.Minutes>=1 && o.Minutes<=60 && o.Limit>=1 && o.Limit<=32 &&
                   o.Size>=64 && o.Size<=256 && o.Speed>=25 && o.Speed<=250 &&
                   o.Alpha>=20 && o.Alpha<=100) return o;
            }
        } catch(Exception) {}
        return new Options();
    }
    public void Save() {
        Directory.CreateDirectory(Path.GetDirectoryName(FileName));
        using(var f=File.Create(FileName)) new XmlSerializer(typeof(Options)).Serialize(f,this);
    }
}

sealed class SwitchRow : CheckBox {
    public SwitchRow(string label) {
        Text=AccessibleName=label;
        AutoSize=false; Size=new Size(504,46);Margin=new Padding(0,0,0,5);
        Cursor=Cursors.Hand;BackColor=Color.White;DoubleBuffered=true;
        FlatStyle=FlatStyle.Flat;
    }
    protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics;
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int d=Height/2,x=Width-3*d,y=Height/4;
        bool hover=ClientRectangle.Contains(PointToClient(Cursor.Position));
        g.Clear(hover?Color.FromArgb(254,239,244):BackColor);
        TextRenderer.DrawText(g,Text,Font,new Rectangle(d*2/3,0,x-d,Height),ForeColor,
            TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
        using(var b=new SolidBrush(Checked?Settings.Accent:Color.FromArgb(139,139,155))) {
            g.FillEllipse(b,x,y,d,d);g.FillEllipse(b,x+d,y,d,d);g.FillRectangle(b,x+d/2,y,d,d);
        }
        int pad=Math.Max(2,d/8);
        g.FillEllipse(Brushes.White,x+(Checked?d:0)+pad,y+pad,d-pad*2,d-pad*2);
        if(Focused && ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(3,3,Width-6,Height-6));
    }
}

class Settings : Form {
    public Options Result;
    public static readonly Color Accent=Color.FromArgb(164,45,91);
    static readonly Color Ink=Color.FromArgb(49,34,55),Paper=Color.FromArgb(247,244,248);
    readonly Dictionary<string,Control> inputs=new Dictionary<string,Control>();
    readonly List<FlowLayoutPanel> pages=new List<FlowLayoutPanel>();
    readonly List<Button> tabs=new List<Button>();
    readonly Panel content=new Panel {Dock=DockStyle.Fill};
    readonly FlowLayoutPanel nav=new FlowLayoutPanel {Dock=DockStyle.Top,Height=54,Padding=new Padding(18,8,0,0)};
    FlowLayoutPanel list;
    static Button ButtonFor(string text,int width) {
        var b=new Button {Text=text,Width=width,Height=36,FlatStyle=FlatStyle.Flat,BackColor=Color.White,
            ForeColor=Ink,Cursor=Cursors.Hand,Margin=new Padding(0,0,6,0),UseVisualStyleBackColor=false};
        b.FlatAppearance.BorderSize=0;
        return b;
    }
    public void ShowPage(int selected) {
        for(int i=0;i<pages.Count;i++) {
            pages[i].Visible=i==selected;
            tabs[i].BackColor=i==selected?Accent:Color.White;
            tabs[i].ForeColor=i==selected?Color.White:Ink;
        }
        pages[selected].BringToFront();
    }
    void Page(string name) {
        int index=pages.Count;
        var b=ButtonFor(name,125); b.Click+=delegate{ShowPage(index);};
        tabs.Add(b);nav.Controls.Add(b);
        list=new FlowLayoutPanel {Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,
            Padding=new Padding(18,4,0,0),AutoScroll=true,WrapContents=false,Visible=false};
        pages.Add(list); content.Controls.Add(list);
    }
    void Number(string key,string label,int min,int max) {
        var p=new Panel { Width=504,Height=50,BackColor=Color.White,Margin=new Padding(0,0,0,5) };
        p.Controls.Add(new Label { Text=label,Left=15,Width=300,Height=50,TextAlign=ContentAlignment.MiddleLeft });
        var v=new NumericUpDown { Left=375,Top=12,Width=110,Minimum=min,Maximum=max,AccessibleName=label,
            TextAlign=HorizontalAlignment.Center,ForeColor=Ink,BorderStyle=BorderStyle.FixedSingle };
        p.Controls.Add(v); list.Controls.Add(p); inputs[key]=v;
    }
    void Toggle(string key,string label) {
        var c=new SwitchRow(label);
        list.Controls.Add(c); inputs[key]=c;
    }
    void LoadValues(Options o) {
        foreach(var field in typeof(Options).GetFields()) {
            Control c=inputs[field.Name];
            if(c is CheckBox) ((CheckBox)c).Checked=(bool)field.GetValue(o);
            else ((NumericUpDown)c).Value=(int)field.GetValue(o);
        }
    }
    public Settings(Options o) {
        SuspendLayout();
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        Text=Program.Title+"  /  設定";Icon=Program.AppIcon;
        Font=new Font("Yu Gothic UI",10);ForeColor=Ink;BackColor=Paper;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(556,564);
        var header=new Panel {Dock=DockStyle.Top,Height=84,BackColor=Ink};
        var portrait=new PictureBox {Left=18,Top=10,Size=new Size(64,64),SizeMode=PictureBoxSizeMode.Zoom,Image=Program.AppIcon.ToBitmap()};
        portrait.Disposed+=delegate{portrait.Image.Dispose();};
        header.Controls.Add(portrait);
        header.Controls.Add(new Label {Text="ファム・スール ぴょんぴょん",Font=new Font(Font.FontFamily,15,FontStyle.Bold),
            AutoSize=true,Left=92,Top=11,ForeColor=Color.White});
        header.Controls.Add(new Label {Text="設定は「保存して反映」で次回の起動時にも引き継がれます",AutoSize=true,
            Left=94,Top=49,ForeColor=Color.FromArgb(244,192,213),Font=new Font(Font.FontFamily,9)});
        Page("基本");
        Number("Minutes","増える間隔（分）",1,60); Number("Limit","最大数（ボスを含む）",1,32);
        Number("Size","大きさ（px）",64,256); Number("Speed","速さ（%）",25,250);
        Number("Alpha","不透明度（%）",20,100);
        Toggle("AutoGif","行動に合わせてGIFを自動切替");
        Page("操作・画面");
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
        var bar=new FlowLayoutPanel { Dock=DockStyle.Bottom,Height=62,Padding=new Padding(18,11,0,0) };
        var reset=ButtonFor("初期値に戻す",125);
        reset.Margin=new Padding(0,0,114,0);
        reset.Click+=delegate {LoadValues(new Options());};
        var cancel=ButtonFor("キャンセル",120);cancel.DialogResult=DialogResult.Cancel;
        var save=ButtonFor("保存して反映",150);save.BackColor=Accent;save.ForeColor=Color.White;
        save.Click+=delegate {
            var n=new Options();
            foreach(var field in typeof(Options).GetFields()) {
                Control c=inputs[field.Name];
                field.SetValue(n,c is CheckBox ? (object)((CheckBox)c).Checked : (object)(int)((NumericUpDown)c).Value);
            }
            try { n.Save(); Result=n; DialogResult=DialogResult.OK; }
            catch(Exception e) { MessageBox.Show(e.Message,Text); }
        };
        bar.Controls.AddRange(new Control[]{reset,cancel,save}); Controls.Add(content); Controls.Add(nav); Controls.Add(header); Controls.Add(bar);
        AcceptButton=save; CancelButton=cancel; LoadValues(o); ShowPage(0);
        ResumeLayout(true);
        Shown+=delegate {
            var a=Screen.FromControl(this).WorkingArea;
            if(Height>a.Height-12){Height=a.Height-12;Top=a.Top+6;}
        };
    }
}

static class Desktop {
    [StructLayout(LayoutKind.Sequential)] struct Box { public int L,T,R,B; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Box b);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder b,int n);
    public static IntPtr Front;
    public static Rectangle Bounds;
    public static bool Poll() {
        Bounds=Rectangle.Empty; Front=GetForegroundWindow();
        Box b;
        if(Front==IntPtr.Zero || Front==GetShellWindow() || Control.FromHandle(Front)!=null ||
           IsIconic(Front) || !IsWindowVisible(Front) || !GetWindowRect(Front,out b)) return false;
        var name=new System.Text.StringBuilder(128); GetClassName(Front,name,128);
        if(name.ToString()=="WorkerW" || name.ToString()=="Progman" || name.ToString().Contains("TrayWnd")) return false;
        Bounds=Rectangle.FromLTRB(b.L,b.T,b.R,b.B);
        Rectangle screen=Screen.FromHandle(Front).Bounds;
        return Bounds.Contains(screen);
    }
}

class Art : IDisposable {
    public Bitmap[,] Frames;
    int[] ends; int duration;
    public double Seconds { get { return duration/1000.0; } }
    public Art(Image gif) {
        var dimension=new FrameDimension(gif.FrameDimensionsList[0]);
        int n=gif.GetFrameCount(dimension);
        if(n>300 || (long)n*gif.Width*gif.Height>100000000) throw new Exception("GIFが大きすぎます。");
        byte[] delay=null;
        try {delay=gif.GetPropertyItem(0x5100).Value;} catch(ArgumentException){}
        ends=new int[n]; Frames=new Bitmap[2,n];
        double scale=Math.Min(1,256.0/Math.Max(gif.Width,gif.Height));
        int width=Math.Max(1,(int)(gif.Width*scale)),height=Math.Max(1,(int)(gif.Height*scale));
        using(var filter=new ImageAttributes()) {
            filter.SetColorMatrix(new ColorMatrix(new float[][] {
                new float[]{.55f,.41f,.08f,0,0},new float[]{.35f,.35f,.08f,0,0},
                new float[]{.2f,.14f,.04f,0,0},new float[]{0,0,0,1,0},new float[]{.12f,.06f,0,0,1}
            }));
            for(int i=0;i<n;i++) {
                gif.SelectActiveFrame(dimension,i);
                int ms=delay!=null && delay.Length>=4*i+4 ? BitConverter.ToInt32(delay,4*i)*10 : 100;
                if(delay!=null && delay.Length==4 && n>1)
                    ms=BitConverter.ToInt32(gif.GetPropertyItem(0x5100).Value,0)*10;
                duration+=Math.Max(20,Math.Min(60000,ms)); ends[i]=duration;
                for(int j=0;j<2;j++) {
                    var bmp=Frames[j,i]=new Bitmap(width,height);
                    using(var g=Graphics.FromImage(bmp))
                        g.DrawImage(gif,new Rectangle(0,0,width,height),0,0,gif.Width,gif.Height,GraphicsUnit.Pixel,j==1?filter:null);
                }
            }
        }
    }
    public Bitmap At(double t,bool gold) {
        int p=(int)(t*1000%duration),i=0; while(p>=ends[i])i++;
        return Frames[gold?1:0,i];
    }
    public void Dispose(){foreach(var b in Frames) if(b!=null)b.Dispose();}
}

// All pets share decoded frames. Individual playback clocks live on Pet.
sealed class Wardrobe : IDisposable {
    readonly Art[] clips=new Art[12];
    public Wardrobe() {
        try {
            for(int i=1;i<=11;i++) {
                string name=i==1?"mascot.gif":"pose"+i.ToString("00")+".gif";
                using(var stream=typeof(Program).Assembly.GetManifestResourceStream(name)) {
                    if(stream==null && i>1)continue;
                    using(var gif=Image.FromStream(stream))clips[i]=new Art(gif);
                }
            }
        } catch {Dispose();throw;}
    }
    public Art this[int id] {get{return clips[id]??clips[1];}}
    public void Dispose(){foreach(var clip in clips)if(clip!=null)clip.Dispose();}
}

enum Act { Free, Chase, Flee, March, Gather, Scatter, Exit }
static class Rules {
    public static int Pose(Act mode,Pet p,double now,double time,Options o) {
        if(!o.AutoGif)return 1;
        if(mode==Act.Exit)return 9;
        if(now<p.IntroUntil)return 11;
        if(p.Held)return 7;
        switch(mode) {
            case Act.Chase:return 4;
            case Act.Flee:return 3;
            case Act.March:return 8;
            case Act.Gather:return 6;
            case Act.Scatter:return 5;
        }
        if(now<p.RestUntil)return 2;
        if(now<p.HitUntil)return 7;
        if(p.Boss)return 11;
        if(now<p.GiantUntil)return 5;
        if(o.Drunk && time>=300 && (now+p.Seed*3)%30<2.16)return 10;
        return 1;
    }
    public static bool BossDue(double t,Options o) { return o.AutoBoss && t>=3600; }
    public static Act Phase(double t,Options o) {
        if(o.AutoExit && t>=3900)return Act.Exit;
        if(o.Group && t>=2700) {
            double p=(t-2700)%90;
            if(p<10)return Act.March;
            if(p<14)return Act.Gather;
            if(p<17)return Act.Scatter;
        }
        if(o.Mouse && t>=1800) {
            double p=(t-1800)%60;
            if(p<7)return Act.Chase;
            if(p<13)return Act.Flee;
        }
        return Act.Free;
    }
    public static int Count(double t,Options o){return Math.Min(o.Limit,1+(int)(t/(60*o.Minutes)));}
    public static Rectangle Nearest(Rectangle[] areas,double x,double y) {
        double best=double.MaxValue; Rectangle result=areas[0];
        foreach(var a in areas) {
            double dx=x-Math.Max(a.Left,Math.Min(a.Right-1,x)),dy=y-Math.Max(a.Top,Math.Min(a.Bottom-1,y));
            if(dx*dx+dy*dy<best){best=dx*dx+dy*dy;result=a;}
        }
        return result;
    }
}

class Pet : Form {
    public double X,Y,VX,VY,RestUntil,GiantUntil,Offset,Seed;
    public bool Gold,Boss,Held;
    public double IntroUntil,HitUntil,ClipStart;
    public int Clip,DisplaySize;
    public Bitmap Picture(Wardrobe art,int id,double now) {
        if(Clip!=id) {Clip=id;ClipStart=now;}
        return art[id].At(now-ClipStart+(id==1?Seed:0),Gold);
    }
    public IntPtr Ride;
    public int Radius {get{return Width/2;}}
    Bitmap frame; bool drag;
    Point mouse; Stopwatch watch=new Stopwatch();
    public Pet() {
        FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.Manual;
        ShowInTaskbar=false; TopMost=true; DoubleBuffered=true;
        BackColor=TransparencyKey=Color.Lime;
        AutoScaleMode=AutoScaleMode.None;
    }
    public void Configure(Options o) {
        if(drag!=o.Drag) {drag=o.Drag; Held=false; if(IsHandleCreated) RecreateHandle();}
        Opacity=o.Alpha/100.0;
    }
    protected override bool ShowWithoutActivation {get{return true;}}
    protected override CreateParams CreateParams {
        get {var p=base.CreateParams; p.ExStyle|=0x08080000 | (drag?0:32);return p;}
    }
    protected override void OnMouseDown(MouseEventArgs e) {
        if(!drag || e.Button!=MouseButtons.Left)return;
        Held=true; Capture=true; Ride=IntPtr.Zero; RestUntil=0; mouse=Cursor.Position;watch.Restart();
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        if(!Held)return;
        Point m=Cursor.Position;
        double dt=Math.Max(.008,watch.Elapsed.TotalSeconds);watch.Restart();
        int dx=m.X-mouse.X,dy=m.Y-mouse.Y;
        if(dx!=0 || dy!=0) {
            VX=Math.Max(-1500,Math.Min(1500,dx/dt)); VY=Math.Max(-1500,Math.Min(1500,dy/dt));
            X+=dx;Y+=dy;mouse=m;
        }
    }
    protected override void OnMouseUp(MouseEventArgs e){Held=false;Capture=false;}
    protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)Held=false;}
    public void Draw(Bitmap b,int size) {
        if(Width!=size || Height!=size) {Size=new Size(size,size); Invalidate();}
        Location=new Point((int)X-Radius,(int)Y-Radius);
        if(frame!=b){frame=b;Invalidate();}
        if(!Visible)Show();
    }
    protected override void OnPaint(PaintEventArgs e) {
        if(frame==null)return;
        double s=(double)Width/Math.Max(frame.Width,frame.Height);
        int w=(int)(s*frame.Width),h=(int)(s*frame.Height);
        e.Graphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
        e.Graphics.DrawImage(frame,new Rectangle((Width-w)/2,(Height-h)/2,w,h),0,0,frame.Width,frame.Height,GraphicsUnit.Pixel);
    }
}

static class Spacing {
    // Spread a group across rows, keeping incomplete rows centered.
    public static PointF Slot(Rectangle area,int index,int count,int size,bool march,double cx,double cy) {
        int cols=Math.Max(1,Math.Min(area.Width/(size+4),march?count:(int)Math.Ceiling(Math.Sqrt(count))));
        int rows=(count+cols-1)/cols,row=index/cols;
        int inRow=Math.Min(cols,count-row*cols);
        double gap=Math.Min(size+4,Math.Min((double)area.Width/cols,(double)area.Height/rows));
        double halfW=cols*gap/2,halfH=rows*gap/2;
        cx=Math.Max(area.Left+halfW,Math.Min(area.Right-halfW,cx));
        cy=Math.Max(area.Top+halfH,Math.Min(area.Bottom-halfH,cy));
        return new PointF((float)(cx+(index%cols-(inRow-1)*.5)*gap),
                          (float)(cy+(row-(rows-1)*.5)*gap));
    }
    static void Shift(Pet p,double dx,double dy,Rectangle[] areas) {
        if(p.Held)return;
        Rectangle a=Rules.Nearest(areas,p.X,p.Y);
        double r=Math.Min(p.DisplaySize,Math.Min(a.Width,a.Height))*.5;
        double x=p.X+dx,y=p.Y+dy;
        // Allow movement through a shared monitor edge.
        if(!Rules.Nearest(areas,x+Math.Sign(dx)*r,y).Contains((int)Math.Floor(x+Math.Sign(dx)*r),(int)y))
            x=Math.Max(a.Left+r,Math.Min(a.Right-r,x));
        if(!Rules.Nearest(areas,x,y+Math.Sign(dy)*r).Contains((int)x,(int)Math.Floor(y+Math.Sign(dy)*r)))
            y=Math.Max(a.Top+r,Math.Min(a.Bottom-r,y));
        p.X=x;p.Y=y;
    }
    public static bool Separate(Pet a,Pet b,Rectangle[] areas,int pair) {
        double dx=b.X-a.X,dy=b.Y-a.Y;
        double min=(a.DisplaySize+b.DisplaySize)*.48;
        double d2=dx*dx+dy*dy;
        if(d2>=min*min || (a.Held && b.Held))return false;
        double d=Math.Sqrt(d2);
        if(d<.001) {dx=Math.Cos(pair*2.4);dy=Math.Sin(pair*2.4);}
        else {dx/=d;dy/=d;}
        double amount=(min-d+.1)/(a.Held||b.Held?1:2);
        Shift(a,-amount*dx,-amount*dy,areas);
        Shift(b,amount*dx,amount*dy,areas);
        return true;
    }
}

class Party : ApplicationContext {
    Options o=Options.Read();
    readonly Wardrobe art;
    readonly Random rnd=new Random();
    readonly List<Pet> pets=new List<Pet>();
    readonly NotifyIcon tray=new NotifyIcon();
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly Timer timer=new Timer();
    readonly Stopwatch clock=Stopwatch.StartNew();
    Rectangle[] areas;
    double last,time,anim,nextPoll,nextSpawn,forcedUntil,exitTime,info;
    bool paused,hidden,preview,boss,ending,manualExit;
    Act forced,prior;
    ToolStripMenuItem status,pause,fast;
    ToolStripMenuItem Item(string text,Action a) {
        var item=new ToolStripMenuItem(text);item.Click+=delegate{a();};menu.Items.Add(item);return item;
    }
    void Areas() {
        var list=new List<Rectangle>(); list.Add(Screen.PrimaryScreen.WorkingArea);
        if(o.Multi)foreach(var screen in Screen.AllScreens)if(!screen.Primary)list.Add(screen.WorkingArea);
        areas=list.ToArray();
    }
    public Party(Wardrobe a) {
        art=a; Areas();
        status=Item(Program.Title,delegate{});status.Enabled=false;
        Item("設定…",Edit);
        pause=Item("一時停止",delegate {paused=!paused;pause.Text=paused?"再開":"一時停止";});
        fast=Item("早送り（1秒で1分）",delegate {preview=!preview;fast.Checked=preview;});
        menu.Items.Add(new ToolStripSeparator());
        Item("1体追加",delegate{if(!ending)Add(null);});
        Item("1体減らす",delegate{if(pets.Count>1 && !ending)Remove();});
        Item("マウスを追う",delegate{Force(Act.Chase);});
        Item("マウスから逃げる",delegate{Force(Act.Flee);});
        Item("整列して行進",delegate{Force(Act.March);});
        Item("集合 → 四散",delegate{Force(Act.Gather);});
        Item("ボス登場",Boss);
        Item("最初から",Reset);
        menu.Items.Add(new ToolStripSeparator());
        Item("整列して退場",delegate{paused=false;pause.Text="一時停止";manualExit=ending=true;});
        Item("今すぐ終了",ExitThread);
        tray.Icon=Program.AppIcon;tray.Text=Program.Title;tray.ContextMenuStrip=menu;
        tray.DoubleClick+=delegate{Edit();};tray.Visible=true;
        Reset();timer.Interval=16;timer.Tick+=Tick;timer.Start();
        tray.ShowBalloonTip(4500,Program.Title,"通知領域で右クリック → 設定・終了 ／ ダブルクリックで設定",ToolTipIcon.Info);
    }
    void Force(Act a){forced=a;forcedUntil=anim+7;}
    void Edit() {
        timer.Stop();
        using(var f=new Settings(o)) {
            if(f.ShowDialog()==DialogResult.OK) {
                int old=o.Minutes;o=f.Result;Areas();
                if(!o.AutoExit && !manualExit) {ending=false;exitTime=0;}
                if(old!=o.Minutes)nextSpawn=time+o.Minutes*60;
                while(pets.Count>o.Limit)Remove();
                foreach(var p in pets) {p.Configure(o);p.RestUntil=0;p.Ride=IntPtr.Zero;if(!o.Giant)p.GiantUntil=0;}
            }
        }
        last=clock.Elapsed.TotalSeconds;timer.Start();
    }
    void Reset() {
        while(pets.Count>0)Remove();
        time=anim=exitTime=forcedUntil=info=0;boss=manualExit=ending=paused=preview=false;
        fast.Checked=false;pause.Text="一時停止";nextSpawn=o.Minutes*60;Add(null);
    }
    void Remove(){int i=pets.Count-1;pets[i].Dispose();pets.RemoveAt(i);}
    void Add(Pet parent) {
        if(pets.Count>=o.Limit)return;
        var p=new Pet(); p.Configure(o);p.Seed=rnd.NextDouble()*10;
        p.Gold=o.Rare && rnd.Next(100)==0;
        Rectangle a=areas[rnd.Next(areas.Length)];
        p.X=a.Left+a.Width*(.15+rnd.NextDouble()*.7);p.Y=a.Top+a.Height*(.15+rnd.NextDouble()*.7);
        double angle=.48+rnd.NextDouble()*.58;
        p.VX=520*Math.Cos(angle)*(rnd.Next(2)*2-1);p.VY=520*Math.Sin(angle)*(rnd.Next(2)*2-1);
        if(parent!=null){p.X=parent.X;p.Y=parent.Y;p.VX=parent.VY;p.VY=parent.VX;}
        pets.Add(p);
    }
    void Boss(){if(!ending && pets.Count>0){pets[0].Boss=true;pets[0].IntroUntil=anim+art[11].Seconds;pets[0].Clip=0;boss=true;}}
    void Tick(object sender,EventArgs e) {
        double now=clock.Elapsed.TotalSeconds,elapsed=now-last;last=now;
        if(now>=nextPoll) {
            nextPoll=now+.15;Areas();hidden=Desktop.Poll() && o.Full;
            if(hidden)foreach(var p in pets)p.Hide();
        }
        if(hidden)return;
        if(paused){foreach(var p in pets)if(!p.Visible && p.IsHandleCreated)p.Show();return;}
        double dt=Math.Min(.05,elapsed);anim+=dt;
        if(!ending)time+=Math.Min(elapsed,1)*(preview?60:1);
        if(!ending && time>=nextSpawn){Add(null);nextSpawn+=o.Minutes*60;}
        if(Rules.BossDue(time,o) && !boss)Boss();
        Act mode=Rules.Phase(time,o);
        // Keep short scenes visible during accelerated previews.
        if(preview && time>=1800 && time<3900) {
            double phase=(time-1800)%900;
            mode=Act.Free;
            if(o.Mouse && phase<240)mode=phase<120?Act.Chase:Act.Flee;
            if(o.Group && time>=2700 && phase>=240 && phase<720)
                mode=phase<480?Act.March:phase<600?Act.Gather:Act.Scatter;
        }
        if(mode==Act.Exit)ending=true;
        if(ending){exitTime+=dt;mode=Act.Exit;if(exitTime>=8){ExitThread();return;}}
        else if(anim<forcedUntil)mode=forced==Act.Gather && anim>forcedUntil-3?Act.Scatter:forced;
        if(anim>=info){
            info=anim+.4;
            status.Text=string.Format("{0}体   {1:00}:{2:00}   {3}",pets.Count,(int)time/60,(int)time%60,preview?"早送り":"");
            tray.Text=Program.Title+"  "+pets.Count+"体 ｜ 右クリックで終了";
        }
        int n=pets.Count;
        for(int i=0;i<n;i++)MovePet(i,n,dt,mode);
        if(o.Collide && time>=900 && mode==Act.Free)
            for(int i=0;i<n;i++)for(int j=0;j<i;j++)Bounce(pets[i],pets[j]);
        // Resolve overlaps before painting, even before timed collisions start.
        if(mode!=Act.Exit)for(int pass=0;pass<6;pass++) {
            bool changed=false;
            for(int i=1;i<n;i++)for(int j=0;j<i;j++)
                changed|=Spacing.Separate(pets[i],pets[j],areas,i*37+j);
            if(!changed)break;
        }
        for(int i=0;i<n;i++) {
            Pet p=pets[i];
            int id=Rules.Pose(mode,p,anim,time,o);
            if(art[id]==art[1])id=1;
            p.Draw(p.Picture(art,id,anim),p.DisplaySize);
        }
        prior=mode;
    }
    void Bounce(Pet a,Pet b) {
        if(a.Held || b.Held || a.RestUntil>anim || b.RestUntil>anim)return;
        double x=b.X-a.X,y=b.Y-a.Y,d=x*x+y*y,r=.48*(a.DisplaySize+b.DisplaySize);
        double dot=(a.VX-b.VX)*x+(a.VY-b.VY)*y;
        if(d<1 || d>r*r || dot<=0)return;
        a.HitUntil=b.HitUntil=anim+art[7].Seconds;
        double k=dot/d;
        a.VX-=k*x;a.VY-=k*y;b.VX+=k*x;b.VY+=k*y;
    }
    void MovePet(int i,int n,double dt,Act mode) {
        Pet p=pets[i];Rectangle home=areas[0];
        if(o.Giant && !p.Boss && anim>p.GiantUntil && rnd.NextDouble()<dt/150)p.GiantUntil=anim+6;
        int size=Math.Min(o.Size*(p.Boss?3:anim<p.GiantUntil?2:1),Math.Min(home.Width,home.Height)/2);
        p.DisplaySize=size;
        int r=size/2;
        if(!p.Held || ending) {
            if(mode!=Act.Free){p.RestUntil=0;p.Ride=IntPtr.Zero;}
            if(mode==Act.March || mode==Act.Gather || mode==Act.Exit) {
                bool march=mode!=Act.Gather;
                double cx=home.Left+home.Width*.5,cy=home.Top+home.Height*.5;
                if(march) {
                    cy=home.Bottom;
                    if(mode==Act.March)cx+=Math.Sin(anim*1.6)*home.Width*.18;
                }
                PointF target=Spacing.Slot(home,i,n,o.Size,march,cx,cy);
                double x=target.X,y=target.Y;
                if(march)y-=Math.Abs(Math.Sin(anim*7-i*.55))*20;
                if(mode==Act.Exit)x+=Math.Max(0,exitTime-2)*(home.Width+size)*.22;
                p.X+=(x-p.X)*Math.Min(1,dt*6);p.Y+=(y-p.Y)*Math.Min(1,dt*6);
            } else if(p.RestUntil>anim) {
                if(p.Ride!=IntPtr.Zero) {
                    if(p.Ride!=Desktop.Front || Desktop.Bounds.IsEmpty)p.RestUntil=0;
                    else {p.X=Desktop.Bounds.Left+Math.Min(Desktop.Bounds.Width,p.Offset);p.Y=Desktop.Bounds.Top-r;}
                }
            } else {
                p.Ride=IntPtr.Zero;
                if(mode==Act.Scatter && prior!=mode){double angle=2*Math.PI*i/n+.3;p.VX=830*Math.Cos(angle);p.VY=830*Math.Sin(angle);}
                if(mode==Act.Chase || mode==Act.Flee) {
                    Point m=Cursor.Position;
                    PointF target=mode==Act.Chase
                        ? Spacing.Slot(Rules.Nearest(areas,m.X,m.Y),i,n,o.Size,false,m.X,m.Y)
                        : new PointF(m.X,m.Y);
                    double dx=target.X-p.X,dy=target.Y-p.Y;
                    double k=(mode==Act.Flee?-650:590)/Math.Max(40,Math.Sqrt(dx*dx+dy*dy));
                    p.VX+=(dx*k-p.VX)*dt*6;p.VY+=(dy*k-p.VY)*dt*6;
                } else {
                    double v=Math.Sqrt(p.VX*p.VX+p.VY*p.VY);
                    if(v<50){p.VX=310;p.VY=290;}
                    else {
                        double k=1+(490/v-1)*dt*.7;
                        double a=o.Drunk?Math.Min(1,time/3600)*dt*2.5*Math.Sin(4*anim+p.Seed):0;
                        double vx=k*(p.VX*Math.Cos(a)-p.VY*Math.Sin(a));
                        p.VY=k*(p.VY*Math.Cos(a)+p.VX*Math.Sin(a));p.VX=vx;
                    }
                }
                double oldY=p.Y;
                p.X+=p.VX*dt*o.Speed/100;p.Y+=p.VY*dt*o.Speed/100;
                Rectangle a1=Rules.Nearest(areas,p.X,p.Y),w=Desktop.Bounds;
                if(mode==Act.Free && o.Windows && !w.IsEmpty && oldY+r<w.Top && p.Y+r>=w.Top &&
                    p.X>w.Left && p.X<w.Right && w.Top>=a1.Top+size && rnd.Next(3)==0) {
                    p.Ride=Desktop.Front;p.Offset=p.X-w.Left;p.Y=w.Top-r;p.VY=-Math.Abs(p.VY);p.RestUntil=anim+5;
                }
                bool bx=false,by=false;
                foreach(var area in areas) {
                    if(area.Contains((int)p.X+(p.VX>0?r:-r),(int)p.Y))bx=true;
                    if(area.Contains((int)p.X,(int)p.Y+(p.VY>0?r:-r)))by=true;
                }
                if(!a1.Contains((int)p.X,(int)p.Y)) {
                    p.X=Math.Max(a1.Left+r,Math.Min(a1.Right-r,p.X));
                    p.Y=Math.Max(a1.Top+r,Math.Min(a1.Bottom-r,p.Y));
                }
                if(!bx){p.X=Math.Max(a1.Left+r,Math.Min(a1.Right-r,p.X));p.VX=-p.VX;}
                if(!by){
                    p.Y=Math.Max(a1.Top+r,Math.Min(a1.Bottom-r,p.Y));
                    if(p.VY>0 && o.Rest && mode==Act.Free && rnd.Next(6)==0)p.RestUntil=anim+rnd.Next(2,6);
                    p.VY=-p.VY;
                }
                if(o.Split && (!bx || !by) && Math.Min(p.X-a1.Left,a1.Right-p.X)<r+35 &&
                   Math.Min(p.Y-a1.Top,a1.Bottom-p.Y)<r+35 && rnd.Next(8)==0)Add(p);
            }
        }
    }
    protected override void ExitThreadCore() {
        timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();
        while(pets.Count>0)Remove();base.ExitThreadCore();
    }
}
static class Program {
    public static readonly Icon AppIcon=ReadIcon();
    static Icon ReadIcon() {
        using(var stream=typeof(Program).Assembly.GetManifestResourceStream("mascot.ico"))
        using(var icon=new Icon(stream,64,64))return (Icon)icon.Clone();
    }
    public const string Title="ファム・スール ぴょんぴょん";
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main(string[] args) {
#if NET10_0_OR_GREATER
        if(args.Length==2 && args[0]=="--self-test") {
            Environment.ExitCode=Checks.Run(args[1]);
            return;
        }
#endif
        bool first;
        using(var mutex=new System.Threading.Mutex(true,"Local\\FemmeSoulePyonPyon",out first)) {
            if(!first){MessageBox.Show("起動中です。通知領域のアイコンを右クリックしてください。",Title);return;}
            SetProcessDPIAware();Application.EnableVisualStyles();
            try {
                using(var art=new Wardrobe())
                using(var party=new Party(art))Application.Run(party);
            } catch(Exception e){MessageBox.Show(e.Message,Title);}
        }
    }
}
