using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

sealed class Sprite : Form {
    public Bitmap Frame;
    public double X, Y, VX, VY;

    public Sprite(Random random, Rectangle bounds, int size) {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = TransparencyKey = Color.Lime;
        DoubleBuffered = true;
        ClientSize = new Size(size, size);
        X = random.Next(Math.Max(1, bounds.Width-size));
        Y = random.Next(Math.Max(1, bounds.Height-size));
        VX = random.Next(320, 600) * (random.Next(2)*2-1);
        VY = random.Next(240, 500) * (random.Next(2)*2-1);
        Location = new Point(bounds.Left+(int)X, bounds.Top+(int)Y);
    }

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams {
        get {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08080020; // no activation, layered, click-through
            return cp;
        }
    }
    protected override void OnPaint(PaintEventArgs e) {
        if (Frame != null) e.Graphics.DrawImageUnscaled(Frame,0,0);
    }
    static void Reflect(ref double p, ref double v, int limit, double dt) {
        p += v*dt;
        if (p <= 0) { p = 0; v = Math.Abs(v); }
        if (p >= limit) { p = Math.Max(0,limit); v = -Math.Abs(v); }
    }
    public void MoveFrame(Rectangle area, double dt, Bitmap frame) {
        Reflect(ref X,ref VX,area.Width-Width,dt);
        Reflect(ref Y,ref VY,area.Height-Height,dt);
        Location = new Point(area.Left+(int)X,area.Top+(int)Y);
        if (Frame != frame) { Frame = frame; Invalidate(); }
    }
}

static class Program {
    [STAThread]
    static void Main() {
        bool first;
        using (var mutex = new System.Threading.Mutex(true, "Local\\FemmeSoulePyonPyonDesktop", out first)) {
            if (!first) return;
            Application.EnableVisualStyles();
            try {
                using (var stream = typeof(Program).Assembly.GetManifestResourceStream("mascot.gif"))
                using (var gif = Image.FromStream(stream)) Run(gif);
            } catch (Exception ex) { MessageBox.Show(ex.Message,"ファム・スール ぴょんぴょん"); }
        }
    }
    static void Run(Image gif) {
        int size = 160;
        int n = gif.GetFrameCount(FrameDimension.Time);
        byte[] delays = n > 1 ? gif.GetPropertyItem(0x5100).Value : new byte[4];
        var frames = new Bitmap[n];
        int[] ends = new int[n];
        int duration = 0;
        double scale = (double)size / Math.Max(gif.Width,gif.Height);
        int w = Math.Max(1,(int)(gif.Width*scale)), h = Math.Max(1,(int)(gif.Height*scale));
        for (int i=0;i<n;i++) {
            gif.SelectActiveFrame(FrameDimension.Time,i);
            duration += Math.Max(20,BitConverter.ToInt32(delays,i*4)*10);
            ends[i] = duration;
            frames[i] = new Bitmap(size,size);
            using (var g = Graphics.FromImage(frames[i])) {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.DrawImage(gif,new Rectangle((size-w)/2,(size-h)/2,w,h),0,0,gif.Width,gif.Height,GraphicsUnit.Pixel);
            }
        }
        var sprites = new List<Sprite>();
        var random = new Random();
        var clock = Stopwatch.StartNew();
        long last = 0;
        using (var timer = new Timer())
        using (var tray = new NotifyIcon())
        using (var menu = new ContextMenuStrip()) {
            menu.Items.Add("終了",null,delegate { Application.ExitThread(); });
            tray.ContextMenuStrip = menu;
            tray.Icon = SystemIcons.Application;
            tray.Text = "ファム・スール ぴょんぴょん | ダブルクリックで終了";
            tray.DoubleClick += delegate { Application.ExitThread(); };
            tray.Visible = true;
            timer.Interval = 16;
            timer.Tick += delegate {
                long now = clock.ElapsedMilliseconds;
                double dt = Math.Min(0.05,(now-last)/1000.0);
                last = now;
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                if (sprites.Count < 12 && now >= sprites.Count*300000L) {
                    var s = new Sprite(random,area,size);
                    sprites.Add(s);
                    s.Show();
                    tray.Text = "ファム・スール ぴょんぴょん  " + sprites.Count + "体 | ダブルクリックで終了";
                }
                for (int i=0;i<sprites.Count;i++) {
                    int phase = (int)((now+i*173L)%duration);
                    int f = 0;
                    while (phase >= ends[f]) f++;
                    sprites[i].MoveFrame(area,dt,frames[f]);
                }
            };
            timer.Start();
            try { Application.Run(); }
            finally {
                timer.Stop();
                tray.Visible = false;
                foreach (var s in sprites) s.Dispose();
                foreach (var frame in frames) frame.Dispose();
            }
        }
    }
}
