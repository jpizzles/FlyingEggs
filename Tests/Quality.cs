using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;
using System.Globalization;
using System.Diagnostics;
namespace FlyingEggs {
 public class Quality {
  static int checks;
  static void Check(bool yes,string task){if(!yes)throw new Exception(task);checks++;}
  static void SaveWindow(Window w,string filename){
    w.UpdateLayout();var b=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);
    b.Render(w);Flight.Write(b,filename);
  }
  static void Pump(){var frame=new DispatcherFrame();Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(delegate{frame.Continue=false;}));Dispatcher.PushFrame(frame);}
  static void Click(Button b){((IInvokeProvider)new ButtonAutomationPeer(b).GetPattern(PatternInterface.Invoke)).Invoke();Pump();}
  static int[] Pix(BitmapSource b){int[] data=new int[b.PixelWidth*b.PixelHeight];b.CopyPixels(data,b.PixelWidth*4,0);return data;}
  static BitmapSource DateShot(double t,Options opt,int month){
    var v=new DrawingVisual();
    using(var g=v.RenderOpen())Flight.Scene(g,600,260,t,opt,false,0,null,0,month);
    var b=new RenderTargetBitmap(600,260,96,96,PixelFormats.Pbgra32);b.Render(v);return b;
  }
  static bool Equal(BitmapSource a,BitmapSource b){
    if(a.PixelWidth!=b.PixelWidth||a.PixelHeight!=b.PixelHeight)return false;
    int[] x=Pix(a),y=Pix(b);for(int i=0;i<x.Length;i++)if(x[i]!=y[i])return false;return true;
  }
  static BitmapSource VisitFrame(int id,int season,double ms){
    var layer=new DrawingVisual();
    using(var g=layer.RenderOpen())Flight.Orbit(g,480,200,ms,id,season);
    var b=new RenderTargetBitmap(480,200,96,96,PixelFormats.Pbgra32);b.Render(layer);return b;
  }
  static int Opaque(BitmapSource frame){
    int count=0;foreach(int pixel in Pix(frame))if(pixel!=0)count++;
    return count;
  }
  static void AutumnChecks(){
    var pool=new Reservoir();int pops=0,visits=0;
    pool.Sound=delegate{pops++;};
    bool visible=false;
    for(int tick=0;tick<=9000;tick++){
      var stage=new DrawingVisual();
      using(var g=stage.RenderOpen()){
        pool.Begin(5120,2160,tick*100,true,true);
        if(tick%50==0&&tick<9000)pool.Land(tick%5120,.01,1);
        pool.Paint(g);
      }
      if(pool.Running&&!visible)visits++;
      visible=pool.Running;
      Check(pool.Peak<=172.801,"green pool cap");
      if(tick==8900)Check(pool.Peak>150,"green pool nearly full");
    }
    Check(pops==(Reservoir.PopTime(154)<=899.9?155:154)&&visits==0&&pool.Peak==0&&pool.Level==0,"15-minute swamp cycle");
    Console.WriteLine("15 minutes of slime, "+pops+" sizzles, "+visits+" crawler visits, 8% cap and reset passed.");
    long turn=0;while(Flight.GuestIndex(turn,10)!=Flight.Crawler)turn++;
    double stamp=220000;
    for(int mode=0;mode<5;mode++){
      var lake=new Reservoir();lake.Begin(800,450,0,true);lake.Prime(.65);
      lake.Begin(800,450,stamp-1200,true);lake.Land(400,0,1);
      var o=new Options{BackgroundFrequency=50,Fun=mode!=1,Holidays=mode!=2,Collect=mode!=3};
      var v=new DrawingVisual();
      using(var g=v.RenderOpen())Flight.Scene(g,800,450,Flight.Arrival(turn,1,10)+1440,o,false,0,lake,stamp,mode==4?12:10);
      Check(lake.Running==(mode==0),"October visitor gate");
      var b=new RenderTargetBitmap(800,450,96,96,PixelFormats.Pbgra32);b.Render(v);
      int[] px=Pix(b);int green=0,gold=0;
      for(int i=px.Length-800;i<px.Length;i++){
        if(((px[i]>>8)&255)>((px[i]>>16)&255))green++;else if((px[i]&0xff0000)!=0)gold++;
      }
      if(mode==3)Check(lake.Peak==0,"collection switch");
      else Check(mode<2?green>780:gold>780,"October and ordinary shoreline");
    }
    foreach(double duration in new[]{5.2,23.5}){
      double prev=0,min=0,max=0;
      for(int tick=0;tick<=300;tick++){
        double t=duration*tick/300;
        double n=Flight.Eaten(t,duration);
        Check(n>=prev&&n<=1,"bites only shorten food");prev=n;
        min=Math.Min(min,Flight.Wag(t));max=Math.Max(max,Flight.Wag(t));
      }
      Check(prev==1&&max-min>65,"last bite and wag");
    }
    Check(Opaque(VisitFrame(7,0,3500))>4000,"Enterprise levels");
    Check(Opaque(VisitFrame(7,0,4420))>0,"warp wake");
    Check(Opaque(VisitFrame(7,0,4870))==0,"clear after warp");
    long ship=0;while(Flight.GuestIndex(ship)!=7)ship++;
    foreach(double t in new[]{.34,.7,.765,.83}){
      var stage=new DrawingVisual();
      using(var g=stage.RenderOpen())Flight.Orbit(g,5120,2160,Flight.Arrival(ship)+23500*t);
      Check(stage.ContentBounds.IsEmpty==(t>.8),"live warp");
    }
    var audio=Fizzle.Wave();int peak=0;
    for(int i=44;i<audio.Length;i+=2)peak=Math.Max(peak,Math.Abs((int)BitConverter.ToInt16(audio,i)));
    Check(audio.Length==28268&&BitConverter.ToInt32(audio,24)==22050&&peak>800&&peak<4500,"quiet PCM sizzle");
    Console.WriteLine("Slime gates, seasonal meals, bite progress, wag, warp, PCM peak "+peak+" passed.");
  }
  static void AtlasChecks(){
    var live=System.Reflection.Assembly.ReflectionOnlyLoadFrom(Path.GetFullPath(@"..\Flying Eggs.scr"));
    var art=Flight.A;
    var front=(BitmapSource[])art.Wing.Clone();var rear=(BitmapSource[])art.Far.Clone();
    var torn=(BitmapSource[])art.Torn.Clone();var tips=(BitmapSource[])art.Loose.Clone();
    var x=(int[])art.OriginX.Clone();var y=(int[])art.OriginY.Clone();
    using(var resource=live.GetManifestResourceStream("Wings.bin")){
      Check(resource!=null,"packaged wing frames");
      art.ReadWings(resource);
    }
    for(int j=0;j<front.Length;j++)
      Check(x[j]==art.OriginX[j]&&y[j]==art.OriginY[j]&&Equal(front[j],art.Wing[j])&&Equal(rear[j],art.Far[j]),"identical saved wings "+j);
    for(int j=0;j<torn.Length;j++)
      Check(Equal(torn[j],art.Torn[j])&&Equal(tips[j],art.Loose[j]),"saved feathers "+j);
    Console.WriteLine("Embedded artwork matches all "+front.Length+" poses and detached feathers.");
  }
  static BitmapSource LensFrame(int facing,double ms){
    var layer=new DrawingVisual();
    using(var g=layer.RenderOpen())Flight.Bird(g,Flight.A.Plain[0],180,160,1,facing,6,0,0,Art.Mechanical,0,ms);
    var b=new RenderTargetBitmap(360,320,96,96,PixelFormats.Pbgra32);
    b.Render(layer);return b;
  }
  static BitmapSource AttackFrame(int facing,double dt){
    var layer=new DrawingVisual();
    using(var g=layer.RenderOpen())Flight.Intercept(g,960,540,dt,5,facing,null,540);
    var b=new RenderTargetBitmap(960,540,96,96,PixelFormats.Pbgra32);
    b.Render(layer);return b;
  }
  static void InterceptorChecks(){
    for(int dir=-1;dir<=1;dir+=2){
      var bright=LensFrame(dir,0);
      int[] on=Pix(bright),dim=Pix(LensFrame(dir,1200)),mid=Pix(LensFrame(dir,600));
      int x=180+43*dir,center=152*360+x;
      Check(Equal(bright,LensFrame(dir,2400)),"optic repeats");
      Check((on[center]>>8&255)>(mid[center]>>8&255)&&(mid[center]>>8&255)>(dim[center]>>8&255),"lens dims through half light");
      int spread=0;
      for(int i=0;i<on.Length;i++)if(on[i]!=dim[i]){
        if(Math.Abs(i%360-x)>28||Math.Abs(i/360-152)>33)throw new Exception("second animated lens");
        spread++;
      }
      Check(spread>450,"light spills beyond the lens");
      foreach(double t in new[]{-1.14,-.67,-.18}){
        int beams=0;
        foreach(int pixel in Pix(AttackFrame(dir,t)))if((pixel>>8&255)>230&&(pixel>>16&255)<90&&(pixel&255)<90)beams++;
        Check(beams>30,"pulse pair in flight "+dir+" at "+t);
      }
      Check(Opaque(AttackFrame(dir,-5.1))==0&&Opaque(AttackFrame(dir,4.3))==0,"pass clears");
      Check(Opaque(AttackFrame(dir,.18))>Opaque(AttackFrame(dir,-.01))*1.6,"explosive expansion");
    }
    long n=0;while(Flight.GuestIndex(n)!=11)n++;
    var o=new Options{Count=5,Cracked=false,Collisions=false,Toasters=false,Night=false,Stars=false,Holidays=false,BackgroundFrequency=100};
    foreach(int chance in new[]{100,0}){
      o.BackgroundFrequency=chance;
      var lake=new Reservoir();
      for(int frame=-60;frame<=126;frame++){
        var layer=new DrawingVisual();
        using(var g=layer.RenderOpen())Flight.Scene(g,960,540,Flight.Arrival(n,2)+11750+frame*1000.0/30,o,false,0,lake,(frame+60)*1000.0/30,6);
        if(frame==0)Check(lake.Level==0,"no early splash");
      }
      Check((lake.Level>0)==(chance>0),"fighter hit feeds the pool only when enabled");
    }
    Console.WriteLine("Single pulsing lens, mirrored attack runs, three bursts, explosion and live pool passed.");
  }
  static void FrequencyChecks(){
    var o=new Options();
    foreach(int pct in new[]{1,25,38,50,75,100}){
      o.BackgroundFrequency=pct;
      double rate=o.BackgroundRate;
      Check(rate==pct*.02,"frequency mapping");
      foreach(int season in new[]{0,10}){
        int count=Flight.EventCount(season);
        Check(count==(season==10?17:15),"one black hole in each rotation");
        for(int round=0;round<160;round++){
          var seen=new System.Collections.Generic.HashSet<int>();
          for(int j=0;j<count;j++){
            int i=round*count+j,id=Flight.GuestIndex(i,season);
            Check(id>=0&&id<count&&seen.Add(id),"one turn per event");
            Check(i==0||id!=Flight.GuestIndex(i-1,season),"consecutive events differ");
            double visit=Flight.Arrival(i,rate,season);
            Check(visit>=i*270000.0/rate&&visit+23500<=(i+1)*270000.0/rate,"complete event");
          }
          Check(seen.Contains(Flight.Hole),"black hole in rotation");
        }
      }
      double wait=(Flight.Arrival(2400,rate)-Flight.Arrival(0,rate))/2400000/o.Rate;
      Check(Math.Abs(wait*rate-310.5)<.1,"cadence");
      Console.WriteLine("{0}% mean event interval {1:F2}s",pct,wait);
    }
  }
  static void TargetChecks(){
    bool waiting=false,retreat=false;
    foreach(int id in new[]{12,13}){
      foreach(int pct in new[]{50,100})foreach(int direction in new[]{0,1})foreach(int month in new[]{6,10,12}){
        var o=new Options{Count=5,Direction=direction,EggSize=direction==0?50:160,BackgroundFrequency=pct,
                          Toasters=false,Collisions=false,Night=false,Stars=false,Cracked=false};
        long n=0;while(Flight.GuestIndex(n,month)!=id)n++;
        double start=Flight.Arrival(n,o.BackgroundRate,month);
        var before=new Flight.HuntPass(960,540,start,start+11749,id,o,month);
        var after=new Flight.HuntPass(960,540,start,start+11751,id,o,month);
        Check(!before.Owns(before.Crossing)&&after.Owns(before.Crossing)&&!after.Owns(before.Crossing+1),"take only the crossing egg");
        var lake=new Reservoir();lake.Begin(960,540,0,true);lake.Prime(.42);
        double initial=lake.Volume;
        if(id==12){
          Check(before.TailX>0&&before.TailX<960,"tail reaches water on screen");
          waiting|=before.TailTime<0;retreat|=before.TailTime>1.52;
          var slap=new Flight.HuntPass(960,540,start,start+11750+before.TailTime*1000+1,id,o,month);
          var probe=new Reservoir();probe.Begin(960,540,0,true);probe.Prime(.45);
          var still=new Reservoir();still.Begin(960,540,0,true);still.Prime(.45);
          double volume=probe.Volume;
          using(var g=new DrawingVisual().RenderOpen())slap.TailSplash(g,probe,540-probe.Level);
          probe.Begin(960,540,45,true);still.Begin(960,540,45,true);
          Check(Math.Abs(probe.Surface(slap.TailX)-still.Surface(slap.TailX))>.02,"tail displaces water at the contact point");
          Check(probe.Volume==volume,"the tail adds no yolk");
        }
        for(int tick=-120;tick<=214;tick++){
          double dt=tick*1000.0/30;
          var stage=new DrawingVisual();
          using(var g=stage.RenderOpen())Flight.Scene(g,960,540,start+11750+dt,o,false,0,lake,40000+dt/o.Rate,month);
          if(tick==(id==12?44:-1))Check(lake.Volume==initial,"no premature strike");
          Check(lake.Peak<=43.201,"pool cap during attack");
        }
        Check(lake.Volume>initial,"verified splash "+id);
      }
    }
    Check(waiting&&retreat,"tail hits while waiting and after the crush");
    foreach(double speed in new[]{.18,1,1.74}){
      var lake=new Reservoir();lake.Begin(800,450,100,true);lake.Land(200,0,2);
      lake.Begin(800,450,350000,true,false,true,speed);
      Check(lake.Ready(12000,speed),"pool is deep enough to visit");
      lake.Begin(800,450,899900,true,false,true,speed);
      Check(!lake.Ready(1100,speed)&&lake.Volume>0,"skip before drain");
      lake.Begin(800,450,900100,true,false,true,speed);
      Check(lake.Level==0&&lake.Volume==0,"real time reset");
    }
    Console.WriteLine("24 live grabs and cannon strikes, both directions, 3 seasons, 50/100% frequency, real-time drain passed.");
  }
  static void VisitorChecks(){
    TargetChecks();
    InterceptorChecks();
    var o=new Options{Count=5,Stars=false,Night=false,Collisions=false};
    var poses=new System.Collections.Generic.HashSet<int>();
    var visits=new int[Flight.EventCount(0)];
    for(int n=0;n<visits.Length*100;n++){
      int id=Flight.GuestIndex(n);
      visits[id]++;
      if(n>0)Check(Flight.GuestIndex(n-1)!=id,"no repeats across rounds");
      Check(Flight.WingStyle(n%20,n)<Art.Mechanical,"mechanical wings excluded");
      if(id!=9&&id!=10)continue;
      o.Direction=n%3;
      o.EggSize=n%2==0?160:50;
      double start=Flight.Arrival(n);
      var initial=new Flight.Tow(1280,720,start,start,o);
      Check(!initial.Holding&&initial.X>0&&initial.X<1280&&initial.Y>0&&initial.Y<720,"capture on screen");
      for(int j=0;j<=95;j++){
        double t=j*.1;
        var tow=new Flight.Tow(1280,720,initial.Lock+t*1000,start,o);
        Check(tow.Crossing==initial.Crossing&&tow.Holding,"one target per beam");
        Check(tow.Returning(id==10)==(id==10&&j>54),"cube only after capture");
        if(tow.Returning(id==10))poses.Add(Flight.Beat(initial.Lock+t*1000,3,Art.Mechanical));
      }
    }
    foreach(int n in visits)Check(n==100,"balanced rotation");
    Check(poses.Count==32,"all mechanical poses during exit");
    for(int id=8;id<=11;id++){
      int n=0;while(Flight.GuestIndex(n)!=id)n++;
      double start=Flight.Arrival(n,2),time=start+11750;
      if(id==9||id==10)time=new Flight.Tow(960,540,time,start,o).Lock+1800;
      o.BackgroundFrequency=100;o.Fun=true;
      var on=Flight.Shot(960,540,time,o);
      o.BackgroundFrequency=0;
      var none=Flight.Shot(960,540,time,o);
      o.Fun=false;o.BackgroundFrequency=100;
      Check(!Equal(on,none)&&Equal(none,Flight.Shot(960,540,time,o)),"gated visitor "+id);
    }
    Console.WriteLine("14 visitors, 200 captures, cube-only return and 32 mechanical wing poses passed.");
  }
  static void HolidayChecks(){
    VisitorChecks();
    var art=Flight.A;
    for(int i=0;i<64;i++){
      Check(!Equal(art.Witch[i],art.Witch[(i+1)%64]),"wind animation");
      int[] a=Pix(art.Witch[i]);int w=art.Witch[i].PixelWidth;
      for(int j=0;j<a.Length;j++)if(a[j]!=0&&(j<w||j>=a.Length-w||j%w==0||j%w==w-1))throw new Exception("witch clipped");
    }
    var frank=Pix(art.Monster[0]);var mummy=Pix(art.Monster[1]);
    Check(Array.IndexOf(mummy,unchecked((int)0xff1c1727))<0,"no mummy pupils");
    for(int facing=-1;facing<=1;facing+=2){
      for(int pose=0;pose<Art.Families*32;pose++){
        var layer=new DrawingVisual();
        using(var g=layer.RenderOpen())Flight.Bird(g,art.Monster[0],56,72,1,facing,pose%32,0,0,pose/32,4);
        var b=new RenderTargetBitmap(112,144,96,96,PixelFormats.Pbgra32);b.Render(layer);
        var px=Pix(b);
        for(int yy=55;yy<73;yy++)for(int xx=18;xx<41;xx++){
          int rgb=frank[yy*112+xx];
          if(px[yy*112+(facing<0?xx:111-xx)]!=rgb)throw new Exception("eye covered "+pose);
        }
        Check(px[65*112+(facing<0?23:88)]==unchecked((int)0xff1c1727),"gaze");
      }
    }
    for(int id=0;id<Flight.Visitors.Length;id++){
      var plain=VisitFrame(id,0,1470);
      Check(Equal(plain,VisitFrame(id,6,1470)),"ordinary orbit");
      foreach(int month in new[]{10,12}){
        Check(Equal(plain,VisitFrame(id,month,1470))==(id!=0&&id!=2&&id!=5&&!(id==1&&month==12)),"seasonal visitors");
      }
    }
    for(int slot=0;slot<Flight.Visitors.Length;slot++){
      int id=Flight.GuestIndex(slot);
      if(id!=0&&id!=1&&id!=2&&id!=5)continue;
      var opt=new Options{Holidays=false};
      double ms=Flight.Arrival(slot,opt.BackgroundRate)+10800;
      Check(Equal(DateShot(ms,opt,10),DateShot(ms,opt,12)),"flight holiday opt-out");
      opt.Holidays=true;
      Check(!Equal(DateShot(ms,opt,10),DateShot(ms,opt,12)),"flight holiday opt-in");
    }
    Console.WriteLine("Both directions, all wing poses, 64 wind frames and seasonal visitors passed.");
  }
  static BitmapSource Reflection(int month,double fraction){
    var v=new DrawingVisual();
    using(var g=v.RenderOpen()){
      g.PushTransform(new TranslateTransform(192,192));g.PushTransform(new ScaleTransform(3,3));
      Flight.Reflect(g,fraction,fraction*5.2,month==12);
      g.Pop();g.Pop();
    }
    var b=new RenderTargetBitmap(384,384,96,96,PixelFormats.Pbgra32);b.Render(v);return b;
  }
  static void CloseUps(){
    var baseGlass=Reflection(6,.5);
    Check(Opaque(Reflection(6,.22))>Opaque(baseGlass)+1000,"moving sunlight");
    Check(Equal(baseGlass,Reflection(10,.5)),"ordinary panel outside December");
    Check(!Equal(baseGlass,Reflection(12,.5)),"December reflection");
    for(int j=0;j<=20;j++){
      var b=Pix(Reflection(12,j*.05));
      for(int i=0;i<b.Length;i++){
        if(b[i]!=0&&(i%384<66||i%384>=321||i/384<39||i/384>=249))throw new Exception("reflection left the panel");
      }
    }
    var face=Pix(Flight.A.Head);
    Check(Array.IndexOf(face,unchecked((int)0xff3e2e2c))<0,"old frown removed");
    for(int gap=1;gap<20;gap++){
      Check(!Equal(Flight.A.Jaws[gap],Flight.A.Jaws[gap-1]),"jaw movement");
      Check(Flight.A.BiteMasks[gap].FillContains(new Point(0,gap*.5)),"bite is inside mouth");
      Check(!Flight.A.BiteMasks[gap].FillContains(new Point(0,-1)),"food avoids nose");
    }
    foreach(double duration in new[]{5.2,23.5}){
      double start=duration*.09;
      for(int i=0;i<Math.Floor(duration*.79*2.15);i++){
        var opening=new Flight.Bite(start+(i+.41)/2.15,duration);
        var closing=new Flight.Bite(start+(i+.76)/2.15,duration);
        Check(opening.gap>closing.gap&&opening.eaten<closing.eaten,"food advances as jaw closes");
      }
      Check(new Flight.Bite(duration,duration).gap==0,"mouth relaxes");
    }
    Console.WriteLine("Jaw, lip alignment, closing bites and December reflection bounds passed.");
  }
  static void EventChecks(){
    CloseUps();
    var field=new Flight.Gravity();var opt=new Options();
    for(int tick=0;tick<=348;tick++){
      var layer=new DrawingVisual();
      using(var g=layer.RenderOpen())Flight.HoleExample(g,860,432,tick*1000.0/30,field,opt);
    }
    Check(field.Eggs==2&&field.Has(400,0)&&!field.Has(1,0)&&!field.Has(4,0),"local pull only");
    Check(field.Has(301,0),"shooting star preview");
    var dry=new Flight.Gravity();
    for(int i=0;i<120;i++){
      var stage=new DrawingVisual();
      using(var g=stage.RenderOpen())Flight.HoleExample(g,860,432,3000+i*20,dry,new Options{Stars=false});
    }
    Check(!dry.Has(301,0),"no meteors when disabled");
    var test=new Flight.Gravity();
    test.Begin(1280,720,2300,1,opt,preview:true);
    double px=test.X+test.R*.74,py=test.Y,sz=2;
    test.Star(ref px,ref py,ref sz);
    Check(py!=test.Y&&Math.Sqrt(Math.Pow(px-test.X,2)+Math.Pow(py-test.Y,2))<test.R*.74,"nearby stars curve inward");
    px=test.X+test.R*1.15;py=test.Y;sz=2;
    test.Star(ref px,ref py,ref sz);
    Check(px==test.X+test.R*1.15&&py==test.Y&&sz==2,"distant stars stay put");
    Check(test.Swallow(null,301,1,test.X+test.R*.99,test.Y),"capture meteor");
    double prior=test.R;
    for(int i=1;i<=20;i++){
      test.Begin(1280,720,2300+i*77,1,opt,preview:true);
      Point p;double size;
      Check(test.MeteorPoint(1,0,0,0,out p,out size),"tracked meteor");
      double r=(p-new Point(test.X,test.Y)).Length;
      Check(r<prior,"descending orbit");prior=r;
    }
    Check(prior<.001,"meteor reached center");
    int hits=0,total=0,meteors=0;
    long turn=-1;
    for(int slot=0;slot<18;slot++){
      var well=new Flight.Gravity();
      opt.Direction=slot%3;
      while(Flight.GuestIndex(++turn,10)!=Flight.Hole){}
      double start=Flight.Arrival(turn,opt.BackgroundRate,10);
      bool streak=false;
      for(int tick=0;tick<110;tick++){
        var layer=new DrawingVisual();
        using(var g=layer.RenderOpen())Flight.Scene(g,1280,540,start+tick*100,opt,false,0,null,0,10,well);
        if(well.Has(301,(long)((start+tick*100)/5300)))streak=true;
      }
      if(streak)meteors++;
      if(well.Eggs>0)hits++;
      total+=well.Eggs;
    }
    foreach(bool enabled in new[]{false,true}){
      var gate=new Flight.Gravity();
      var quiet=new Options{Fun=enabled,BackgroundFrequency=enabled?0:50};
      var layer=new DrawingVisual();
      double t=Flight.Arrival(turn,1,10)+3600;
      using(var g=layer.RenderOpen())Flight.Scene(g,960,540,t,opt,false,0,null,0,10,gate);
      Check(gate.Open==1,"scheduled black hole");
      using(var g=layer.RenderOpen())Flight.Scene(g,960,540,t,quiet,false,0,null,0,10,gate);
      Check(gate.Open==0,"frequency and switch silence the black hole");
    }
    Console.WriteLine("Shooting stars captured in "+meteors+"/18 events.");
    Check(meteors==18,"meteor encounters");
    Console.WriteLine("Black hole passes with egg captures "+hits+"/18, eggs "+total);
    Check(hits==18&&total<18*9,"gravity events");
    var pool=new Reservoir();long pass=0;
    while(Flight.GuestIndex(pass)!=6)pass++;
    double impact=Flight.Arrival(pass)+23500*.565;
    for(int frame=-60;frame<90;frame++){
      double ms=impact+frame*1000.0/30;
      pool.Begin(960,432,ms,true);
      var layer=new DrawingVisual();
      using(var g=layer.RenderOpen())Flight.Orbit(g,960,432,ms,-1,0,null,pool,432);
    }
    Check(pool.Level>0,"beam spills into reservoir");
    Console.WriteLine("Live Death Star firing sequence and yolk collection passed.");
  }
  static void TideChecks(){
    var o=new Options();
    var scene=new DrawingVisual();
    var lake=new Reservoir();
    lake.Begin(1280,720,0,true);
    for(int tick=0;tick<100;tick++){
      lake.Begin(1280,720,tick*16,true);
      lake.Impact(1,0,tick*.016,.8,640,320,0,0,625,0,1);
      Check(lake.Volume==(tick<50?0:1),"one deposit per hit");
      if(tick==53)Check(lake.Surface(640)<lake.Surface(300),"impact starts locally");
    }
    lake.Begin(1280,720,300000,true);
    Check(lake.Volume==1&&lake.Surface(100)<720,"spreads without creation");
    int pops=0;var times=new System.Collections.Generic.HashSet<double>();
    for(int pass=0;pass<100;pass++){
      double launch=Flight.Launch(pass);
      if(double.IsInfinity(launch))continue;
      pops++;times.Add(launch);
    }
    Check(pops>45&&pops<92&&times.Count==pops,"random launch and quiet passes");
    for(int shade=1;shade<=2;shade++)for(int color=0;color<2;color++)
      Check(!Equal(Flight.A.Toast[shade],Flight.A.Soaked[color,shade]),"saturation");
    var v=new Reservoir();v.Begin(1280,720,0,true);v.Prime(.62);
    double before=v.Volume;
    v.Impact(200,2,1,.8,640,320,0,0,625,0,0);
    v.Begin(1280,720,28,true);
    Check(v.Volume==before&&v.Surface(640)>v.Surface(680),"bread displaces existing yolk");
    int visible=0;
    for(int i=0;i<8;i++){
      // A wing can cover a distant meteor at mid-flight. Sample its path.
      foreach(double offset in new[]{522,317,781}){
        double t=Flight.StarTime(i)+offset;
        o.Stars=false;var sky=Flight.Shot(720,360,t,o);
        o.Stars=true;if(!Equal(sky,Flight.Shot(720,360,t,o))){visible++;break;}
      }
    }
    Check(visible==7,"one quiet interval per eight meteor slots");
    var field=new Flight.Gravity();
    var natural=new Reservoir();
    for(int tick=0;tick<=8900;tick++){
      using(var g=scene.RenderOpen())Flight.Scene(g,1280,540,tick*100*o.Rate,o,false,0,natural,tick*100,6,field);
      if(tick%1000==0||tick==8900)Console.WriteLine("Default pool at "+tick/10+"s = "+natural.Level.ToString("F2")+" of 43.2 px");
      Check(natural.Peak<=43.201,"pool bounds");
    }
    Check(natural.Level>36&&natural.Level<=43.201,"default 15-minute fill");
    for(int month=6;month<=10;month+=4){
      o.Style=month==10?3:2;o.Direction=month==10?1:0;
      var pool=new Reservoir();pool.Begin(960,540,0,true);pool.Prime(.68);
      var plain=new Reservoir();plain.Begin(960,540,0,true);plain.Prime(.68);
      double maxRipple=0,launch=Flight.Launch(2);
      for(int tick=0;tick<=240;tick++){
        double dt=tick*1000.0/60;
        pool.Begin(960,540,dt,true,month==10,false);plain.Begin(960,540,dt,true,month==10,false);
        using(var g=scene.RenderOpen())Flight.Visitor(g,960,540,86000+launch+dt,4,o,null,pool);
        for(int x=0;x<960;x+=10)maxRipple=Math.Max(maxRipple,Math.Abs(pool.Surface(x)-plain.Surface(x)));
      }
      Check(pool.Volume==plain.Volume&&maxRipple>1,"slice launches, splashes and displaces liquid");
      // Compare the bottom strip with an empty layer. Feather bitmaps
      // include transparent padding beyond the visible wing.
      var end=new RenderTargetBitmap(960,540,96,96,PixelFormats.Pbgra32);end.Render(scene);
      var strip=new int[960*32];end.CopyPixels(new Int32Rect(0,508,960,32),strip,960*4,0);
      Check(Array.TrueForAll(strip,pixel=>pixel==0),"slice fully submerged");
    }
    Console.WriteLine(pops+" launches per 100 toaster passes. Local ripples, volume, distant stars and soaked bread passed.");
  }
  [STAThread] static int Main(){
    try{
      Flight.Seed=4835;
      AtlasChecks();
      TideChecks();
      Options.FileName=Path.GetFullPath("test-options.txt");
      var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
      var p=new Preferences(new Options());
      p.Box.WindowStartupLocation=WindowStartupLocation.Manual;p.Box.Left=-24000;p.Box.Top=-24000;p.Box.ShowInTaskbar=false;p.Box.ShowActivated=false;
      p.Box.Show();Pump();
      Check(p.Item<TextBlock>("Publisher").Text=="Hatch IQ"&&p.Item<TextBlock>("Publisher").IsVisible,"Hatch IQ subtitle");
      p.Preview.Time=5160;p.Preview.InvalidateVisual();
      SaveWindow(p.Box,"settings.png");
      foreach(string name in new[]{"Speed","EggSize","ToasterSize"}){
        var slider=p.Item<Slider>(name);
        var track=(System.Windows.Controls.Primitives.Track)slider.Template.FindName("PART_Track",slider);
        double mid=track.Thumb.TranslatePoint(new Point(track.Thumb.ActualWidth/2,0),slider).X;
        Check(Math.Abs(mid-slider.ActualWidth*.5)<=1&&slider.Value==100,name+" default centered");
        int tick=50;
        foreach(double at in slider.Ticks){
          slider.Value=at;
          int actual=name=="Speed"?p.Values.Speed:name=="EggSize"?p.Values.EggSize:p.Values.ToasterSize;
          Check(tick==actual,name+" step "+tick);
          tick+=name=="Speed"?5:1;
        }
        Check(slider.Value==slider.Maximum&&tick==(name=="Speed"?205:161),name+" end");
        slider.Value=100;
      }
      var frequencySlider=p.Item<Slider>("BackgroundFrequency");
      Check(frequencySlider.IsVisible&&frequencySlider.Value==50,"visitor default");
      frequencySlider.Value=100;
      var timing=p.Item<TextBlock>("BackgroundHint");
      Check(timing.Text.Contains("2m 35s")&&timing.Text.Contains("black holes"),"full frequency estimate "+timing.Text);
      frequencySlider.Value=50;
      Check(timing.Text.Contains("5m 11s")&&timing.Text.Contains("black holes"),"normal frequency estimate "+timing.Text);
      SaveWindow(p.Box,"half-frequency.png");
      frequencySlider.Value=0;
      Check(timing.Text.Contains("off"),"disabled estimate");
      Check(frequencySlider.IsVisible&&p.Values.Chance==25&&p.Values.BackgroundFrequency==0,"zero is still editable");
      frequencySlider.Value=38;
      var fun=new CheckBoxAutomationPeer(p.Item<CheckBox>("Fun"));
      var toggle=(IToggleProvider)fun.GetPattern(PatternInterface.Toggle);
      toggle.Toggle();Pump();
      Check(!frequencySlider.IsVisible&&!p.Item<TextBlock>("BackgroundPercent").IsVisible&&p.Item<Slider>("Chance").IsVisible,"only background hides");
      SaveWindow(p.Box,"background-off.png");
      toggle.Toggle();Pump();
      Check(frequencySlider.IsVisible&&p.Values.BackgroundFrequency==38&&p.Item<TextBlock>("BackgroundPercent").Text=="38%","visitor slider restored");
      SaveWindow(p.Box,"background-on.png");
      var scroll=(ScrollViewer)((DockPanel)p.Box.Content).Children[2];
      Console.WriteLine("Dialog overflow "+scroll.ScrollableHeight);
      Check(scroll.ScrollableHeight<=1||p.Box.MaxHeight<926,"dialog needs scrolling");
      Check(!p.Values.Sizzle,"silent default");
      Check(p.Item<Slider>("Count").Maximum==150,"flock cap");
      p.Item<Slider>("Count").Value=250;
      Check(p.Values.Count==150,"UI clamps flock");
      foreach(int speed in new[]{50,100,115,200}){
        p.Item<Slider>("Speed").Value=speed>=100?speed:2*(speed-50);
        Check(p.Values.Rate==speed/115.0&&p.Item<TextBlock>("SpeedValue").Text==speed+"%","speed gauge");
      }
      Click(p.Item<Button>("Pool"));Check(p.Preview.FocusItem==4,"slime preview");
      p.Item<CheckBox>("Sizzle").IsChecked=true;
      p.Item<RadioButton>("Dir2").IsChecked=true;p.Item<Slider>("EggSize").Value=100+37/.6;p.Item<Slider>("ToasterSize").Value=48;p.Item<Slider>("Count").Value=46;
      p.Item<RadioButton>("Style3").IsChecked=true;p.Read();
      Check(p.Values.Style==3&&Flight.Model(p.Values,0)==Flight.A.Four,"4-slot only");
      p.Item<RadioButton>("Toast0").IsChecked=true;p.Item<RadioButton>("Style1").IsChecked=true;
      p.Item<CheckBox>("Stars").IsChecked=false;p.Item<CheckBox>("Toasters").IsChecked=false;
      p.Item<CheckBox>("Collisions").IsChecked=false;p.Item<CheckBox>("Angles").IsChecked=false;
      p.Item<CheckBox>("Calm").IsChecked=true;p.Item<CheckBox>("Cracked").IsChecked=false;
      foreach(string id in new[]{"Visit","Demo","Hole"})Check(p.Box.FindName(id)==null,"removed "+id);
      p.Item<Slider>("Speed").Value=115;
      Check(Math.Abs(p.Values.Rate-.35)<1e-7,"true slow motion");
      p.Item<CheckBox>("Holidays").IsChecked=false;p.Item<CheckBox>("Fun").IsChecked=false;p.Item<CheckBox>("Night").IsChecked=false;
      p.Item<CheckBox>("Collect").IsChecked=false;
      p.Item<Slider>("Chance").Value=77;
      SaveWindow(p.Box,"settings2.png");
      Click(p.Item<Button>("Save"));
      Options saved=Options.Read();
      Check(saved.Sizzle&&!p.Item<CheckBox>("Sizzle").IsEnabled,"sizzle preference and gate");
      string[] stored=File.ReadAllLines(Options.FileName);
      File.WriteAllLines(Options.FileName,new ArraySegment<string>(stored,0,18));
      Check(!Options.Read().Holidays&&!Options.Read().Sizzle,"legacy holiday preferences");
      Check(saved.BackgroundFrequency==38,"saved while hidden");
      File.WriteAllLines(Options.FileName,new ArraySegment<string>(stored,0,20));
      Check(Options.Read().Speed==115&&Options.Read().BackgroundFrequency==50,"older settings load speed and default frequency");
      stored[11]="250";
      File.WriteAllLines(Options.FileName,new ArraySegment<string>(stored,0,19));
      Check(Options.Read().Count==150&&Options.Read().Sizzle&&Options.Read().Speed==100,"cap old flock and retain choices");
      saved.Save();
      Check(!saved.Holidays&&!saved.Fun&&!saved.Night&&!saved.Collect&&saved.Direction==2 && saved.EggSize==137&&saved.ToasterSize==74&&saved.Count==46&&!saved.Stars&&!saved.Toasters&&!saved.Collisions&&saved.Style==1 && !saved.Cracked && !saved.Angles && saved.ToastMode==0 && saved.Calm && saved.Chance==77&&saved.Speed==115,"save and reopen");
      var q=new Preferences(saved);
      q.Box.WindowStartupLocation=WindowStartupLocation.Manual;q.Box.Left=-24000;q.Box.Top=-24000;q.Box.ShowInTaskbar=false;q.Box.ShowActivated=false;q.Box.Show();Pump();
      Click(q.Item<Button>("Reset"));
      Check(q.Values.BackgroundFrequency==50&&!q.Values.Sizzle&&q.Values.Holidays&&q.Values.Night&&q.Values.Fun&&q.Values.Collect&&q.Values.Angles&&q.Values.Chance==25&&q.Values.Speed==100&&q.Values.Count==20&&q.Values.ToastMode==2&&q.Values.Collisions&&q.Values.Toasters&&q.Values.Stars&&q.Values.Cracked&&!q.Values.Calm&&q.Values.Direction==0&&q.Values.EggSize==100&&q.Values.ToasterSize==100,"reset");
      q.Box.Close();Check(Options.Read().Chance==77,"cancel");
      for(int i=0;i<3;i++)for(int j=0;j<4;j++)for(int mask=0;mask<16;mask++){
        var v=new Options{Direction=i,Style=j,ToastMode=(mask%3),Calm=(mask&1)>0,Angles=(mask&2)>0,Toasters=(mask&4)>0,Cracked=(mask&8)>0,Chance=(i*23+j*11+mask)%101};
        v.Save();var a=Options.Read();
        Check(v.Direction==a.Direction && v.Style==a.Style&&v.ToastMode==a.ToastMode && v.Angles==a.Angles && v.Toasters==a.Toasters && v.Cracked==a.Cracked && v.Calm==a.Calm && v.Chance==a.Chance,"settings roundtrip");
      }
      File.WriteAllLines(Options.FileName,new[]{"2","1","1","2","0","1","30","1","1"});
      var legacy=Options.Read();
      Check(legacy.Direction==2&&legacy.ToastMode==2&&legacy.ToasterSize==121&&legacy.EggSize==121&&legacy.Chance==30,"early preview settings");
      File.WriteAllLines(Options.FileName,new[]{"1","0","1","0","1","1","0"});
      legacy=Options.Read();
      Check(legacy.Direction==1&&legacy.ToastMode==0&&legacy.ToasterSize==78&&legacy.EggSize==78&&legacy.Chance==0,"original settings");
      for(int i=0;i<12;i++)for(int j=0;j<i;j++){
        Check(!Equal(Flight.A.Cracks[i],Flight.A.Cracks[j]),"unique fracture");
        Check(!Equal(Flight.A.Drips[i],Flight.A.Drips[j]),"unique yolk");
      }
      var styles=new System.Collections.Generic.HashSet<int>();
      for(int a=0;a<Art.Families;a++){
        styles.Add(Flight.WingStyle(a,0));
        for(int b=0;b<a;b++){
          Check(!Equal(Flight.A.Wing[32*a],Flight.A.Wing[32*b]),"distinct wing");
          Check(!Equal(Flight.A.Torn[a],Flight.A.Torn[b]),"distinct torn wing");
        }
      }
      Check(styles.Count==Art.Families&&Flight.Cycle.Length==Art.AllWings,"all wing families");
      for(int n=0;n<Art.AllWings*32;n++){
        Check(!Equal(Flight.A.Wing[n],Flight.A.Wing[n/32*32+(n+1)%32]),"moving wings");
        var wing=Flight.A.Wing[n];
        int x=Flight.A.OriginX[n],y=Flight.A.OriginY[n];
        Check(x>0&&y>0&&wing.PixelWidth>0&&wing.PixelHeight>0&&x+wing.PixelWidth<192&&y+wing.PixelHeight<300,"wing bounds");
      }
      for(int pct=0;pct<=100;pct++){
        int hits=0,last=-1,gap=0;
        for(int pass=0;pass<1000;pass++)if(Flight.Encounter(pass,pct)){hits++;gap=Math.Max(pass-last,gap);last=pass;}
        Check(hits==pct*10,"slider rate");
        Check(pct==0||gap<=Math.Ceiling(100.0/pct)+2,"bounded gap");
        if(pct==25)Console.WriteLine("Longest observed gap at default settings "+gap+" passes.");
      }
      int[] seen=new int[8];
      int front=0,lit=0;
      var kinds=new int[Art.Varieties];
      for(int j=0;j<2400;j++){
        foreach(int lane in new[]{0,3,4,5,10,11})if(Flight.Costume(12,lane,j,false)!=0)front++;
        if(Flight.Garland(12,j)>0)lit++;
        Check(Flight.Garland(10,j)==0&&Flight.Garland(0,j)==0,"seasonal lights");
        if(Flight.Cracks(4,j))kinds[Flight.ShellKind(4,j)]++;
      }
      Check(front>3400&&front<3800&&lit==800,"moderate decorations");
      Console.WriteLine("Hats "+front+"/14400, lights "+lit+"/2400");
      FrequencyChecks();
      for(int kind=0;kind<Art.Varieties;kind++){
        Check(kinds[kind]>0,"each shade cracks");
        for(int other=0;other<kind;other++)
          Check(!Equal(Flight.A.Plain[kind],Flight.A.Plain[other])&&!Equal(Flight.A.Left[kind],Flight.A.Left[other]),"distinct shells and fragments");
        for(int pattern=0;pattern<12;pattern++)
          Check(!Equal(Flight.A.Plain[kind],Flight.A.Split[kind,pattern]),"distinct cracks by shade");
      }
      for(int wrap=1;wrap<=3;wrap++)foreach(bool wide in new[]{false,true})
        Check(!Equal(Art.LightString(wide,wrap,0),Art.LightString(wide,wrap,620)),"twinkling bulbs");
      for(int slot=0;slot<1500;slot++){
        seen[Flight.Costume(12,4,slot,false)]++;
        seen[Flight.Costume(10,4,slot,false)]++;
        seen[Flight.Costume(10,4,slot,true)]++;
        Check(Flight.Costume(9,4,slot,true)==0,"off season");
      }
      for(int a=1;a<8;a++)Check(seen[a]>0&&seen[a]<780,"seasonal variety");
      Check(Flight.Cycle[1]*4<Flight.Cycle[3]&&Flight.Cycle[6]*4<Flight.Cycle[7],"small wings beat faster");
      Check(!Equal(Flight.A.Slime,Flight.A.Bead)&&!Equal(Flight.A.SlimeSpread[22],Flight.A.Spread[22]),"green yolk splash");
      HolidayChecks();EventChecks();AutumnChecks();
      int witchFrames=0;
      long witch=0;while(Flight.GuestIndex(witch,10)!=Flight.Witch)witch++;
      for(int tick=0;tick<24;tick++){
        var frame=new DrawingVisual();
        using(var g=frame.RenderOpen())Flight.FlyBy(g,800,400,tick*1000/Flight.WitchDuration(witch),witch);
        if(!frame.ContentBounds.IsEmpty)witchFrames++;
      }
      Check(witchFrames>=4&&witchFrames<=6,"witch timing");
      foreach(int month in new[]{10,12}){
        bool visited=false;
        for(int i=0;i<25&&!visited;i++){
          var v=new Options{Holidays=false};
          var plain=DateShot(i*4813,v,6);
          Check(Equal(plain,DateShot(i*4813,v,month)),"holiday switch off");
          v.Holidays=true;Check(Equal(plain,DateShot(i*4813,v,6)),"ordinary month");
          visited=!Equal(plain,DateShot(i*4813,v,month));
        }
        Check(visited,"costumed eggs");
      }
      Console.WriteLine("Holiday switch, calendar, all seven looks, splash, witch and flight timing passed.");
      var skyOpt=new Options{Night=false,Fun=false,Stars=false,BackgroundFrequency=100};
      int station=0;while(Flight.GuestIndex(station)!=0)station++;
      double arrival=Flight.Arrival(station,2)+11600;
      var blank=Flight.Shot(960,540,arrival,skyOpt);
      skyOpt.Night=true;
      Check(!Equal(blank,Flight.Shot(960,540,arrival,skyOpt)),"night visible");
      skyOpt.Night=false;skyOpt.Fun=true;
      Check(!Equal(blank,Flight.Shot(960,540,arrival,skyOpt)),"orbiter visible");
      skyOpt.BackgroundFrequency=0;
      Check(Equal(blank,Flight.Shot(960,540,arrival,skyOpt)),"zero visitor frequency");
      skyOpt.BackgroundFrequency=100;
      long leviathan=0;while(Flight.GuestIndex(leviathan)!=8)leviathan++;
      double flyby=Flight.Arrival(leviathan,2)+11750;
      var withShip=Flight.Shot(960,540,flyby,skyOpt);
      skyOpt.BackgroundFrequency=0;
      var noShip=Flight.Shot(960,540,flyby,skyOpt);
      skyOpt.Fun=false;skyOpt.BackgroundFrequency=100;
      Check(!Equal(withShip,noShip)&&Equal(noShip,Flight.Shot(960,540,flyby,skyOpt)),"ship in normal rotation and fun control");
      for(int j=0;j<100;j++){double dt=Flight.Arrival(j+1)-Flight.Arrival(j);Check(dt>=165000&&dt<=375000,"visitor cadence");}
      Check(Flight.Lamps(0)==0&&Flight.Lamps(1)==1&&Flight.Lamps(3)==1&&Flight.Lamps(6)==0,"headlights");
      Check(Flight.WheelFrame(0)==Flight.WheelFrame(6)&&Flight.WheelFrame(0)!=Flight.WheelFrame(2),"wheels");
      Check(!Equal(Flight.A.Swimmer[0],Flight.A.Swimmer[14]),"waving astronaut");
      var orbiters=new System.Collections.Generic.HashSet<int>();
      for(int i=0;i<Flight.EventCount(0);i++)orbiters.Add(Flight.GuestIndex(i));
      Check(orbiters.Count==15,"fourteen visitors and a black hole");
      for(int i=0;i<Flight.Visitors.Length;i++){
        var frame=new DrawingVisual();
        using(var g=frame.RenderOpen())Flight.Orbit(g,480,176,2500,i);
        var bb=frame.ContentBounds;
        Check(bb.Width>50&&bb.Left>=0&&bb.Right<=480&&bb.Top>=0&&bb.Bottom<=176,"visitor in bounds "+i);
      }
      var options=new Options{Count=5,EggSize=50,ToasterSize=50,Toasters=false,Stars=false};
      var quiet=Flight.Shot(720,360,6410,options);
      options.ToasterSize=160;Check(Equal(quiet,Flight.Shot(720,360,6410,options)),"no toasters");
      options.Toasters=true;
      var large=Flight.Shot(720,360,6410,options);
      options.ToasterSize=50;
      var small=Flight.Shot(720,360,6410,options);
      Check(!Equal(large,small)&&!Equal(small,quiet),"toaster scaling");
      options.EggSize=160;Check(!Equal(small,Flight.Shot(720,360,6410,options)),"egg scaling");
      options.Style=1;Check(Flight.Model(options,0)==Flight.A.Modern,"modern");
      options.Style=0;Check(Flight.Model(options,1)==Flight.A.Machine,"classic");
      options.Style=2;Check(Flight.Model(options,0)!=Flight.Model(options,1)&&Flight.Model(options,3)==Flight.A.Four,"mixed toaster fleet");
      Check(Flight.Model(options,2)==Flight.A.Rusty&&Flight.Model(options,5)==Flight.A.RustyModern,"weathered metal");
      Check(Flight.DeepCount(new Options())==4,"deep layer at default flock");
      double star=Flight.StarTime(0)+522;
      var noStar=Flight.Shot(760,370,star,options);
      options.Stars=true;Check(!Equal(noStar,Flight.Shot(760,370,star,options)),"star visible");
      for(int d=0;d<3;d++){
        options.Direction=d;options.Collisions=false;options.Chance=100;
        var off=Flight.Shot(760,370,8550,options);
        options.Collisions=true;options.Chance=0;
        Check(Equal(off,Flight.Shot(760,370,8550,options)),"zero equals off");
        options.Chance=100;Check(!Equal(off,Flight.Shot(760,370,8550,options)),"active pair");
      }
      options.Count=150;
      var watch=Stopwatch.StartNew();
      var maxFrame=Flight.Shot(5120,2160,6710,options);
      Check(maxFrame.PixelWidth==5120,"maximum frame");
      Console.WriteLine("150 at 5120 x 2160, single offscreen render "+watch.ElapsedMilliseconds+" ms");
      for(int rate=1;rate<=100;rate++){
        int prev=-1;
        for(int pass=0;pass<1600;pass++)if(Flight.Encounter(pass,rate)){
          int id=Flight.CrashIndex(pass,rate);
          if(prev>=0&&id!=(prev+5)%11)throw new Exception("sequence "+rate+" "+pass);
          prev=id;
        }
        Check(prev>=0,"crash variety");
      }
      var lake=new Reservoir();
      var scene=new DrawingVisual();
      using(var g=scene.RenderOpen()){
        for(int sec=0;sec<=900;sec++){
          lake.Begin(1920,1080,sec*1000,true);
          if(sec%8==0&&sec<899)lake.Land((62+sec*3)%1920,0,1);
          lake.Paint(g);
          Check(lake.Peak<=86.401&&lake.Peak>=0,"8% cap");
          if(sec==450)Check(lake.Peak>39&&lake.Peak<52,"half full");
          if(sec==890)Check(lake.Peak>75,"nearly full");
          if(sec==900)Check(lake.Peak==0&&lake.Level==0,"15 minute reset");
        }
        lake.Begin(1920,1080,902000,true);lake.Land(540,.02,1);lake.Paint(g);
        Check(lake.Peak>0,"new cycle");
        lake.Begin(1920,1080,903000,false);lake.Land(450,.02,1);lake.Paint(g);
        Check(lake.Peak==0&&lake.Level==0,"disabled");
      }
      Console.WriteLine("15-minute cycle, 8% cap, reset and switch passed.");
      for(int mode=0;mode<11;mode++){
        var wet=new Reservoir();var dv=new DrawingVisual();
        using(var g=dv.RenderOpen()){
          for(int tick=0;tick<=70;tick++)
            Flight.Scene(g,780,340,7200+tick*50,new Options{Direction=mode%3},true,mode,wet,50*tick);
        }
        Check(wet.Peak>0,"collision landed "+mode);
      }
      var rain=new Reservoir();
      var rainOptions=new Options{Collisions=false,Toasters=false,Stars=false};
      for(int tick=0;tick<1300&&rain.Peak==0;tick++){
        using(var g=scene.RenderOpen())Flight.Scene(g,720,360,50*tick,rainOptions,false,0,rain,50*tick);
      }
      Check(rain.Peak>0,"regular flying cracked egg feeds pool");
      int crashes=0;
      for(int p1=0;p1<10000;p1++){
         if(Flight.Encounter(p1,25))crashes++;
         Check(!Flight.Encounter(p1,0)&&Flight.Encounter(p1,100),"limits");
      }
      Check(crashes==2500,"chance");Console.WriteLine("25 percent collisions "+crashes+"/10000");
      bool up=false,down=false;
      for(int i=0;i<8;i++)for(int j=0;j<64;j++){
         Check(Flight.Alt(i,j,.2,false)==Flight.Alt(i,j,.8,false),"level");
         up|=Flight.Alt(i,j,.2,true)>Flight.Alt(i,j,.8,true);
         down|=Flight.Alt(i,j,.2,true)<Flight.Alt(i,j,.8,true);
         Check(Flight.Dir(i,0)==-1&&Flight.Dir(i,1)==1,"direction");
      }
      Check(up&&down&&Flight.Dir(0,2)!=Flight.Dir(1,2),"both");
      IntPtr handle; Check(Saver.Parse(new string[]{"/C:1234"},out handle)=="c" && handle.ToInt64()==1234,"/c");
      Check(Saver.Parse(new string[]{"-P","9876"},out handle)=="p"&&handle.ToInt64()==9876,"/p");
      Check(Saver.Parse(new string[]{"/S"},out handle)=="s","/s");
      var o=new Options{Chance=0};
      Check(!Equal(Flight.Shot(640,360,4000,o),Flight.Shot(640,360,4200,o)),"animated frames");
      Flight.Write(Flight.Shot(5120,2160,4270,o),"wide.png");
      Flight.Write(Flight.Shot(3840,2160,4270,o),"uhd.png");
      Flight.Write(Flight.Shot(1920,1080,4270,o),"hd.png");
      Flight.Write(Flight.Shot(1280,540,4270,o),"sample.png");
      o.Direction=2;o.EggSize=130;o.Chance=100;
      for(int f=0;f<7;f++){
        var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
        using(var g=v.RenderOpen())Flight.Scene(g,1024,432,7100+f*250,o,true);
        var b=new RenderTargetBitmap(1024,432,96,96,PixelFormats.Pbgra32);b.Render(v);
        Flight.Write(b,"bump"+f+".png");
      }
      var before=Flight.Shot(480,270,7660,o);o.Chance=0;
      Check(!Equal(before,Flight.Shot(480,270,7660,o)),"collision changes frame");
      var demo=new Setup(Path.GetFullPath("setup-fixture"),Path.GetFullPath(@"..\Flying Eggs.scr"));
      string old=Path.GetFullPath("Quality.exe"),choice=old;
      bool enabled=true,fail=true;
      demo.Current=()=>choice;demo.Enabled=()=>enabled;
      demo.Select=(name,on)=>{choice=name;enabled=on;if(fail){fail=false;throw new IOException("interrupted");}};
      try{demo.Change(false);throw new Exception("expected interruption");}catch(IOException ex){Check(ex.Message=="interrupted","correct failure");}
      Check(choice==old&&!File.Exists(demo.Target),"interrupted install");
      demo.Change(false);demo.Change(false);
      Check(enabled&&choice==demo.Target&&File.Exists(demo.Target),"installation");
      fail=true;
      try{demo.Change(true);throw new Exception("expected interruption");}catch(IOException ex){Check(ex.Message=="interrupted","correct restoration failure");}
      Check(choice==demo.Target&&File.Exists(demo.Target),"interrupted removal");
      demo.Change(true);
      Check(enabled&&choice==old&&!File.Exists(demo.Target),"restored");
      enabled=false;choice="";
      demo.Change(false);demo.Change(true);
      Check(!enabled&&choice=="","originally off");
      demo.Change(false);choice=old;demo.Change(true);
      Check(choice==old,"keep later selection");
      Console.WriteLine("Setup fixture passed including interruptions, repeat and removal.");
      Console.WriteLine("PASS "+checks+" checks");return 0;
    }catch(Exception ex){Console.WriteLine(ex);return 1;}
  }
 }
}
