using System;
using System.Drawing;
using System.Runtime.InteropServices;

static class Checks {
    public static int Run(string expected) {
        try {
            if (!RuntimeInformation.ProcessArchitecture.ToString().Equals(expected,StringComparison.OrdinalIgnoreCase)) return 10;
            var o=new Options();
            var dir=System.IO.Directory.CreateTempSubdirectory();
            try {
                var path=System.IO.Path.Combine(dir.FullName,"options.xml");
                o.SaveTo(path);
                new Options{Limit=31}.SaveTo(path);
                using(var file=System.IO.File.OpenRead(path))
                    if(((Options)new System.Xml.Serialization.XmlSerializer(typeof(Options)).Deserialize(file)).Limit!=31)return 42;
                if(dir.GetFiles().Length!=1)return 43;
            } finally {dir.Delete(true);}
            if(Rules.Count(299.99,o)!=1 || Rules.Count(300,o)!=2 || Rules.Count(3600,o)!=12) return 11;
            if(Rules.BossDue(3599.99,o) || !Rules.BossDue(3600,o)) return 12;
            if(Rules.Phase(3899.99,o)==Act.Exit || Rules.Phase(3900,o)!=Act.Exit) return 13;
            if(Rules.Phase(3900,o,true)!=Act.Exit)return 38;
            o.AutoExit=false;
            if(Rules.Phase(3899.99,o,true)!=Act.March || Rules.Phase(3900,o,true)!=Act.March ||
               Rules.Phase(3900,o)!=Act.Chase)return 39;
            // Sample every simulated second through 24 hours, including the 65-minute boundary.
            Act[] cycle={Act.Chase,Act.Flee,Act.March,Act.March,Act.Gather,Act.Scatter,Act.Free};
            for(int t=3600;t<=86400;t++){
                int slot=Math.Min(6,(t%900)/120);
                if(Rules.Phase(t,o,true)!=cycle[slot])return 40;
            }
            if(!Rules.BossDue(3600,o) || Rules.Phase(3900,o)==Act.Exit || Rules.Phase(7200,o)==Act.Exit) return 17;
            if(!o.StartupNotification)return 35;
            o.StartupNotification=false;
            var xml=new System.Xml.Serialization.XmlSerializer(typeof(Options));
            using(var buffer=new System.IO.MemoryStream()) {
                xml.Serialize(buffer,o);
                buffer.Position=0;
                var saved=(Options)xml.Deserialize(buffer);
                if(saved.StartupNotification)return 36;
                if(!saved.AutoBoss || saved.AutoExit) return 18;
            }
            o.AutoBoss=false;
            o.AutoExit=true;
            if(Rules.BossDue(3600,o) || Rules.Phase(3900,o)!=Act.Exit) return 19;
            using(var legacy=new System.IO.StringReader("<Options><Finale>false</Finale></Options>"))
                o=(Options)xml.Deserialize(legacy);
            if(!o.StartupNotification)return 37;
            if(Rules.BossDue(3600,o) || Rules.Phase(7200,o)==Act.Exit) return 14;
            using(var art=new Wardrobe())
            using(var f=new Settings(o))
            using(var pet=new Pet()) {
                long decodedBytes=0;
                int[] lengths={0,8,6,8,21,29,21,8,13,14,13,82};
                for(int i=1;i<=11;i++) {
                    var clip=art[i];
                    if((i>1 && clip==art[1]) || clip.Frames.Length!=lengths[i])return 15;
                    if(pet.Picture(art,i,10)!=clip.Frames[0] || pet.Picture(art,i,10.4)==clip.Frames[0])return 21;
                    foreach(var frame in clip.Frames)decodedBytes+=4L*frame.Width*frame.Height;
                }
                if(decodedBytes>54L*1024*1024)return 41;
                if(art[1].At(0)!=art[1].At(1))return 23;
                int[] expectedIds={1,4,3,8,6,5,9};
                foreach(Act mode in Enum.GetValues(typeof(Act)))
                    if(Rules.Pose(mode,pet,0,0,o)!=expectedIds[(int)mode])return 24;
                if(Rules.Pose(Act.Free,pet,30,300,o)!=10)return 25;
                pet.RestUntil=2;
                if(Rules.Pose(Act.Free,pet,1,0,o)!=2)return 26;
                pet.HitUntil=4;
                if(Rules.Pose(Act.Free,pet,3,0,o)!=7)return 27;
                pet.Boss=true;pet.IntroUntil=9;
                if(Rules.Pose(Act.March,pet,6,0,o)!=11 || Rules.Pose(Act.March,pet,10,0,o)!=8)return 28;
                o.AutoGif=false;
                if(Rules.Pose(Act.Exit,pet,10,0,o)!=1)return 29;
                var screens=new[]{new Rectangle(0,0,1280,720)};
                using(var other=new Pet()) {
                    pet.DisplaySize=other.DisplaySize=160;
                    pet.X=other.X=80;pet.Y=other.Y=80;
                    for(int pass=0;pass<12;pass++)Spacing.Separate(pet,other,screens,37);
                    double dx=pet.X-other.X,dy=pet.Y-other.Y;
                    if(dx*dx+dy*dy<150*150)return 30;
                    pet.X=other.X=500;pet.Y=other.Y=400;pet.Held=true;
                    Spacing.Separate(pet,other,screens,37);
                    if(pet.X!=500 || pet.Y!=400 || (other.X==500 && other.Y==400))return 31;
                    pet.Held=false;
                }
                var slots=new System.Collections.Generic.HashSet<PointF>();
                for(int i=0;i<12;i++)
                    if(!slots.Add(Spacing.Slot(screens[0],i,12,160,false,0,0)))return 32;
                for(int tab=0;tab<4;tab++)f.ShowPage(tab);
                if(Program.AppIcon.Width!=64)return 33;
                pet.Configure(o);
                pet.X=320;pet.Y=320;pet.Draw(art[1].Frames[0],160);
                pet.X+=80;pet.Draw(art[11].Frames[0],300);pet.Hide();
                if(pet.Allocations!=2)return 44;
                var crowd=new System.Collections.Generic.List<Pet>();
                try{
                    for(int i=0;i<32;i++)crowd.Add(new Pet{Gold=i%2==0,X=100+i%8*90,Y=100+i/8*90});
                    for(int tick=0;tick<120;tick++)foreach(var actor in crowd){
                        actor.X+=1;
                        actor.Draw(art[1].Frames[(tick/3)%8],80);
                        if(actor.Allocations!=1)return 45;
                    }
                    foreach(var actor in crowd){
                        actor.Configure(new Options{Rare=false,Alpha=60,Drag=true});
                        actor.Draw(art[1].Frames[7],80);
                        if(actor.Gold || actor.Allocations!=1)return 46;
                    }
                } finally {foreach(var actor in crowd)actor.Dispose();}
                if(Flyout.Fit(-50,-200,0,310)!=-196 || Flyout.Fit(700,0,800,310)!=486)return 47;
                var popup=new Flyout("12体");popup.Item("＋","追加",()=>{});popup.Line();
                popup.ContentRendered+=delegate{popup.Close();};
                popup.ShowDialog();
                if(pet.Handle==IntPtr.Zero)return 16;
                foreach(var window in new[]{f,new Settings(o)}){
                    bool rendered=false;
                    window.ContentRendered+=delegate{
                        for(int tab=0;tab<4;tab++){window.ShowPage(tab);window.UpdateLayout();}
                        rendered=true;
                        window.Close();
                    };
                    if(window.ShowDialog()==true || !rendered || window.Dispatcher.HasShutdownStarted)return 34;
                }
            }
            return 0;
        } catch(Exception e) {
            System.IO.File.WriteAllText("self-test-error.txt",e.ToString());
            return 20;
        }
    }
}
