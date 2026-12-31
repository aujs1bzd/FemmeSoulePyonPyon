using System;
using System.Drawing;
using System.Runtime.InteropServices;

static class Checks {
    public static int Run(string expected) {
        try {
            if (!RuntimeInformation.ProcessArchitecture.ToString().Equals(expected,StringComparison.OrdinalIgnoreCase)) return 10;
            var o=new Options();
            if(Rules.Count(299.99,o)!=1 || Rules.Count(300,o)!=2 || Rules.Count(3600,o)!=12) return 11;
            if(Rules.BossDue(3599.99,o) || !Rules.BossDue(3600,o)) return 12;
            if(Rules.Phase(3899.99,o)==Act.Exit || Rules.Phase(3900,o)!=Act.Exit) return 13;
            o.AutoExit=false;
            if(!Rules.BossDue(3600,o) || Rules.Phase(3900,o)==Act.Exit || Rules.Phase(7200,o)==Act.Exit) return 17;
            var xml=new System.Xml.Serialization.XmlSerializer(typeof(Options));
            using(var buffer=new System.IO.MemoryStream()) {
                xml.Serialize(buffer,o);
                buffer.Position=0;
                var saved=(Options)xml.Deserialize(buffer);
                if(!saved.AutoBoss || saved.AutoExit) return 18;
            }
            o.AutoBoss=false;
            o.AutoExit=true;
            if(Rules.BossDue(3600,o) || Rules.Phase(3900,o)!=Act.Exit) return 19;
            using(var legacy=new System.IO.StringReader("<Options><Finale>false</Finale></Options>"))
                o=(Options)xml.Deserialize(legacy);
            if(Rules.BossDue(3600,o) || Rules.Phase(7200,o)==Act.Exit) return 14;
            using(var s=typeof(Program).Assembly.GetManifestResourceStream("mascot.gif"))
            using(var img=Image.FromStream(s))
            using(var a=new Art(img)) {
                if(a.Frames.GetLength(1)!=8 || a.At(0,false)!=a.At(1,false))return 15;
            }
            using(var f=new Settings(o))
            using(var pet=new Pet()) {
                pet.Configure(o);
                if(f.Handle==IntPtr.Zero || pet.Handle==IntPtr.Zero)return 16;
            }
            return 0;
        } catch(Exception e) {
            System.IO.File.WriteAllText("self-test-error.txt",e.ToString());
            return 20;
        }
    }
}
