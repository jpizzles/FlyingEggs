using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using System.IO;
using System.Globalization;
namespace FlyingEggs {
 internal class Options {
   internal int Direction;
   internal int Chance=25, Speed=100, BackgroundFrequency=50;
   // 50% keeps the original schedule. Only the wait between events changes.
   internal double BackgroundRate {get{return Fun?BackgroundFrequency/50.0:0;}}
   internal double Rate {get{return Speed/115.0*(Calm?.35:1);}}
   internal bool Cracked=true, Calm, Angles=true, Stars=true, Toasters=true;
   internal int EggSize=100, ToasterSize=100, Count=20, Style=2, ToastMode=2;
   internal bool Collisions=true,Collect=true,Night=true,Fun=true,Holidays=true,Sizzle;
   internal bool Char(int i,long pass){return ToastMode==1 || (ToastMode==2 && (i+pass)%3==1);}
   static int Number(string value,int lo,int hi,int fallback){
     int n;return int.TryParse(value,out n)&&n>=lo&&n<=hi?n:fallback;
   }
   internal static string FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Flying Eggs","options.txt");
   internal static Options Read(){
     Options o=new Options();
     try{
       if(File.Exists(FileName)){
         var p=File.ReadAllLines(FileName);
         int n;
         if((p.Length==7||p.Length==9||p.Length==14||p.Length==15||p.Length==17||p.Length==18||p.Length==19||p.Length==20||p.Length==21) && int.TryParse(p[3],out n) && n>=0 && n<3){
           if(p.Length>=9){o.Stars=p[7]!="0";o.Toasters=p[8]!="0";}
           o.Direction=p[0]=="2"?2:p[0]=="1"?1:0;o.ToastMode=p[1]=="0"?0:2;o.Cracked=p[2]!="0";o.EggSize=o.ToasterSize=n==0?78:n==2?121:100;
           if(p.Length>=14){
             if(p.Length==21)o.BackgroundFrequency=Number(p[20],0,100,50);
             if(p.Length>=20)o.Speed=Number(p[19],50,200,100);
             if(p.Length>=19)o.Sizzle=p[18]=="1";
             if(p.Length>=18)o.Holidays=p[17]!="0";
             if(p.Length>=17){o.Night=p[15]!="0";o.Fun=p[16]!="0";}
             o.Collect=p.Length==14||p[14]!="0";
             o.EggSize=Number(p[9],50,160,100);o.ToasterSize=Number(p[10],50,160,100);
             o.Count=Math.Min(150,Number(p[11],5,250,20));o.Style=Number(p[12],0,3,2);
             o.ToastMode=Number(p[1],0,2,2);o.Collisions=p[13]!="0";
           }o.Calm=p[4]=="1";o.Angles=p[5]!="0";
           if(int.TryParse(p[6],out n) && n>=0 && n<=100)o.Chance=n;
         }
       }
     }catch(IOException){}catch(UnauthorizedAccessException){}
     return o;
   }
   internal void Save(){
     Directory.CreateDirectory(Path.GetDirectoryName(FileName));
     string temp=FileName+"."+Guid.NewGuid().ToString("N");
     try{
       File.WriteAllLines(temp,new string[]{Direction.ToString(),ToastMode.ToString(),Cracked?"1":"0","1",Calm?"1":"0",Angles?"1":"0",Chance.ToString(),Stars?"1":"0",Toasters?"1":"0",EggSize.ToString(),ToasterSize.ToString(),Count.ToString(),Style.ToString(),Collisions?"1":"0",Collect?"1":"0",Night?"1":"0",Fun?"1":"0",Holidays?"1":"0",Sizzle?"1":"0",Speed.ToString(),BackgroundFrequency.ToString()});
       if(File.Exists(FileName))File.Replace(temp,FileName,null);else File.Move(temp,FileName);
     }finally{if(File.Exists(temp))File.Delete(temp);}
   }
 }
 internal sealed partial class Flight : FrameworkElement {
   internal static readonly Art A=new Art();
   internal Options Opt;
   internal double Time=double.NaN;
   internal double Offset;
   internal double FocusUntil;
   readonly Reservoir pool=new Reservoir();
   double born;
   internal int FocusItem;
   internal void Inspect(int item){FocusItem=item;FocusUntil=ms+2600*Opt.Rate;InvalidateVisual();}
   internal static readonly Stopwatch Watch=Stopwatch.StartNew();
   DispatcherTimer tick;
   double previous,ms;
   internal Flight(Options opt,bool small,double offset){
     if(!small)pool.Sound=delegate{if(Opt.Sizzle)Fizzle.Play();};
     Offset=offset;Opt=opt;ClipToBounds=true;Focusable=false;
     RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.NearestNeighbor);
     tick=new DispatcherTimer(DispatcherPriority.Render);
     tick.Interval=TimeSpan.FromMilliseconds(small?42:16);
     tick.Tick+=delegate{InvalidateVisual();};
     Loaded+=delegate{born=previous=Watch.Elapsed.TotalMilliseconds;tick.Start();};
     Unloaded+=delegate{tick.Stop();};
   }
   internal static void Sprite(DrawingContext g, BitmapSource image,double x,double y,double scale,double alpha=1){
     double w=image.PixelWidth*scale,h=image.PixelHeight*scale;
     var rect=new Rect(x-w/2,y-h/2,w,h);
     if(alpha>=1)g.DrawImage(image,rect);
     else if(alpha>0)g.DrawRectangle(new ImageBrush(image){Opacity=alpha},null,rect);
   }
   // Separate the two toast slices. Stagger opposite halves of each
   // crossing so wide displays never bunch all eight sprites into a corner.
   static int Track(int i){return i==6?3:i==7?2:i%4;}
   internal static int Duration(int i){return 12000+Track(i)*1300;}
   static double LaneOffset(int i){return Track(i)*2201+(i>=4?Duration(i)*.5:0)+Rand(i,0,7)*2400;}
   internal static int Release(int i,long crossing){return (int)(Duration(i)*(38+(i*7+crossing*11)%19)/100);}
   internal static bool Cracks(int i,long c){return i!=2 && i!=6 && (i+3*c)%5<=1;}
   internal static int Seed=Guid.NewGuid().GetHashCode();
   internal static double Rand(int i,long c,int salt){
     unchecked {
       uint v=(uint)(Seed+salt*1597334677+i*374761393+c*668265263);
       v=(v^(v>>13))*1274126177;return (v^(v>>16))/4294967296.0;
     }
   }
   internal const double VisitorPeriod=270000;
   internal static double Dir(int i,int direction){
     if(direction!=2)return direction==1?1:-1;
     return ((Track(i)+(Seed&1))%2==0)?1:-1;
   }
   internal static double Alt(int i,long c,double progress,bool angles){
     double mid=33+Track(i)*58+(Rand(i,c,8)-.5)*27;
     double slope=angles ? (Rand(i,c,4)<.5?-1:1)*(12+Rand(i,c,2)*43):0;
     mid=Math.Max(21+Math.Abs(slope)/2,Math.Min(219-Math.Abs(slope)/2,mid));
     return (mid+slope*(progress-.5))/240.0;
   }
   static double X(double w,double off,double dir,double progress){
     return w/2+dir*(progress-.5)*(w+2*off);
   }
   internal static void Scene(DrawingContext g,double w,double h,double time, Options o,bool demo=false,int sample=0,Reservoir lake=null,double elapsed=0,int month=0,Gravity field=null){
     if(w<1||h<1)return;
     g.DrawRectangle(Brushes.Black,null,new Rect(0,0,w,h));
     double baseSize=Math.Min(h/240,w/320)*1.13;
     double unit=baseSize*o.EggSize/100;
     double off=unit*42;
     int season=o.Holidays?(month==0?DateTime.Now.Month:month):0;
     double rate=o.BackgroundRate;
     if(lake!=null)lake.Begin(w,h,elapsed,o.Collect,season==10,o.Fun,o.Rate);
     double bottom=h-(lake==null?0:lake.Level);
     double floor=bottom-unit*4;
     long visit=(long)(time*rate/VisitorPeriod);
     int guest=demo||rate<=0?-1:GuestIndex(visit,season);
     double start=guest<0?0:Arrival(visit,rate,season);
     double eventAge=time-start;
     if(guest==Hole){
       if(field==null)field=new Gravity();
       field.Begin(w,h,time,unit,o,visit,start);
       field.Paint(g);
     }else if(field!=null){field.Reset();field=null;}
     if(o.Night)Sky(g,w,h,time,field);
     if(demo){
       Pair(g,w,h,time,sample,unit,o,true,true,sample,lake,bottom);
       if(lake!=null)lake.Paint(g);
       return;
     }
     Distance(g,w,h,time,unit,o,season,field,true);
     Tow tow=new Tow();
     HuntPass action=new HuntPass();
     if(guest>=0&&guest!=Hole&&eventAge>=0&&eventAge<=23500){
       if((guest==12||guest==Crawler)&&(lake==null||!lake.Ready(eventAge,o.Rate))){
         Orbit(g,w,h,time,-1,season,field,lake,bottom,rate,(int)(Rand(3,visit,934)*6));
       }else if(guest==Witch){
         FlyBy(g,w,h,eventAge/WitchDuration(visit),visit);
       }else if(guest==Crawler){
         lake.CrawlerAge=eventAge*.001;lake.CrawlerTurn=(int)visit;
       }else if(guest==12||guest==13){
         action=new HuntPass(w,h,start,time,guest,o,season);
         action.Back(g);
       }else if(guest==9||guest==10){
         tow=new Tow(w,h,time,start,o);
         tow.Paint(g,w,h,time,visit,guest==10,season);
       }else Orbit(g,w,h,time,-1,season,field,lake,bottom,rate);
     }
     if(o.Stars)Meteor(g,w,h,time,field);
     Distance(g,w,h,time,unit,o,season,field);
     Visitor(g,w,h,time,baseSize*o.ToasterSize/100,o,field,lake,season);
     long pass=(long)(time/16000);
     bool collide=o.Collisions&&Encounter(pass,o.Chance);
     for(int i=0;i<8;i++){
       if(i==1||i==7||i>=4&&i-1>=o.Count-2)continue;
       double period=Duration(i);
       double dir=Dir(i,o.Direction);
       double age=time+LaneOffset(i);
       long c=(long)(age/period);
       if(i==3&&((tow.Holding&&tow.Crossing==c)||action.Owns(c)))continue;
       age%=period;
       double delay=Rand(i,c,73)*1020;
       double crossing=period-delay;
       double u=(age-delay)/crossing;
       double k=unit*(1+.046*Math.Sin(i*5.13+c));
       double scale=k/4;
       double x=X(w,off,dir,u),y=Alt(i,c,u,o.Angles)*h;
       if(i==2||i==6){
         bool bent=false;
         if(field!=null&&field.Bend(g,i,c,x,y,out bent))continue;
         Sprite(g,o.Char(i/4,c)?A.Charred:A.Slice,x,y,scale);
         if(bent)g.Pop();continue;
       }
       bool cracked=o.Cracked && Cracks(i,c);
       int pattern=(int)((i*7+c*5+((uint)Seed%12))%12);
       int look=Costume(season,i,c,cracked);
       bool green=look>=6;
       if(look==7)pattern=0;
       int family=WingStyle(i,c);
       if(field!=null&&field.Swallow(g,i,c,x,y,scale,family,dir,look))continue;
       Bird(g,Shell(look,cracked,pattern,ShellKind(i,c)),x,y,scale,dir,Beat(time,i,family),0,0,family,look,time);
       if(!cracked)continue;
       double rel=delay+Release(i,c)*crossing/period;
       double t=(age-rel)/1000;
       double lip=Art.Lip[pattern]-56;
       BitmapSource drop=green?A.SlimeDrip[pattern]:A.Drips[pattern];
       bool drips=(i+c)%3!=1;
       if(!drips || t<0){
         double growth=drips ? Math.Max(0,1+t/(.6+pattern*.055)) : .08+.075*Math.Sin(time/(215+pattern*24)+i);
         double factor=.43+.55*growth;
         double length=factor*(1+.39*Math.Pow(growth,4));
         if(green){length*=1.13;factor*=.84;}
         DrawPiece(g,drop,x-dir*lip*scale,y+(Art.LipY(pattern)-72+35*length)*scale,scale*factor,scale*length,0,1);
       }else if(t<3.9){
         double startY=Alt(i,c,(rel-delay)/crossing,o.Angles)*h+(Art.LipY(pattern)-72+73)*scale;
         double startX=X(w,off,dir,(rel-delay)/crossing)-dir*lip*scale;
         double a=h*.87, vy=k*19+h*(Alt(i,c,1,o.Angles)-Alt(i,c,0,o.Angles))*1000/crossing;
         double hit=(-vy+Math.Sqrt(vy*vy+4*a*Math.Max(0,floor-startY)))/(2*a);
         double vx=dir*(w+2*off)*1000/crossing;
         if(lake!=null)hit=lake.Impact(i,c,t,hit,startX,startY,vx,vy,a,4*k,1);
         double xx=startX+vx*Math.Min(t,hit);
         if(t<hit){
            double yy=startY+vy*t+a*t*t;
            double stretch=1+.52*Math.Exp(-t*9)*Math.Cos(t*22);
            DrawPiece(g,green?A.Slime:A.Bead,xx,yy,scale*.59/Math.Sqrt(stretch),scale*.59*stretch,-dir*6,1);
            double hang=green?.23:.14;
            if(t<hang){
              double amount=1-t/hang;
              if(green){
                var thread=new Pen(Tint(Brushes.OliveDrab,amount),scale*3.5*amount);
                double anchor=y+(Art.LipY(pattern)-72)*scale;
                g.DrawLine(thread,new Point(x-dir*lip*scale,anchor),new Point(xx,yy));
              }
              DrawPiece(g,drop,xx,startY-scale*(49-11*amount),scale*.26*amount,scale*.56*amount,0,1);
            }
         }else if(t-hit<1.95){
            double f=t-hit;
            Land(g,xx,bottom,f,k*.72,dir,c+i,lake,green);
         }
       }
     }
     Pair(g,w,h,time-pass*16000,pass,unit,o,collide,demo,sample,lake,bottom,field,season);
     action.Front(g,lake,bottom);
     if(lake!=null)lake.Paint(g);
   }
   protected override void OnRender(DrawingContext g){
     double now=Watch.Elapsed.TotalMilliseconds;
     ms+=Math.Max(0,now-previous)*Opt.Rate;
     previous=now;
     if(ms<FocusUntil){
       double w=ActualWidth,h=ActualHeight;
       g.DrawRectangle(Brushes.Black,null,new Rect(0,0,w,h));
       if(FocusItem==4){SlimeExample(g,w,h,6500-(FocusUntil-ms));return;}
       if(Opt.Night)Sky(g,w,h,ms);
       bool machine=FocusItem==1;
       double scale=Math.Min(h/440,w/560)*(machine?Opt.ToasterSize:Opt.EggSize)/100;
       int style=(int)(ms/850)%Art.Families;
       bool christmas=Opt.Holidays&&DateTime.Now.Month==12;
       Bird(g,machine?Model(Opt,0):A.Cracks[(int)(ms/850)%12],w*.5,h*.5,scale,Opt.Direction==1?1:-1,Beat(ms,0,style),0,0,style,christmas&&!machine?1:0,ms,1,christmas&&machine?1:0);
       return;
     }
     Scene(g,ActualWidth,ActualHeight,double.IsNaN(Time)?ms+Offset:Time,Opt,false,0,pool,now-born,0,gravity);
   }
   internal static BitmapSource Shot(int w,int h,double time,Options o){
     var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
     using(var g=v.RenderOpen()) Scene(g,w,h,time,o);
     var b=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);b.Render(v);b.Freeze();return b;
   }
   internal static void Write(BitmapSource b,string path){
     var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
     using(var f=File.Create(path))png.Save(f);
   }
 }
}
