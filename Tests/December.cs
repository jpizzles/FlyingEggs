using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class December {
   const int W=1280,H=720;
   static BitmapSource Frame(int shot,double ms,Options o,Reservoir pool){
     var v=new DrawingVisual();
     RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
     using(var g=v.RenderOpen()){
       g.DrawRectangle(Brushes.Black,null,new Rect(0,0,W,H));
       Flight.Sky(g,W,H,ms);
       if(shot==0)Flight.Scene(g,W,H,3000+ms,o,false,0,pool,ms/o.Rate,12);
       if(shot==1)for(int i=0;i<6;i++){
         int family=new[]{10,14,11,16,15,12}[i];
         double x=204+i%3*421+13*Math.Sin(ms/1240+i);
         double y=197+i/3*332+13*Math.Sin(ms/930+i*2);
         var img=i<3?Flight.Shell(0,i==1,i+3,new[]{1,5,0}[i]):i==3?Flight.A.Machine:i==4?Flight.A.Four:Flight.A.Modern;
         Flight.Bird(g,img,x,y,i<3?1.13:1,i%3==2?1:-1,Flight.Beat(ms,i,family),0,0,family,i<3?i+1:0,ms,1,i<3?0:i-2);
       }
       if(shot==2||shot==3)for(int i=0;i<8;i++){
         int family=i+10;
         double x=151+(i%4)*318+14*Math.Sin(ms/1220+i);
         double y=181+(i/4)*353+15*Math.Sin(ms/1100+i);
         var img=shot==2?Flight.Shell(0,i==1||i==5,i,i%6):i%3==0?Flight.A.Four:i%2==1?Flight.A.Machine:Flight.A.Modern;
         Flight.Bird(g,img,x,y,shot==2?.97:.81,-1,Flight.Beat(ms,i,family),0,0,family);
       }
       if(shot==4)Flight.Orbit(g,W,H,ms,8,12);
       if(shot==7){
         long n=0;while(Flight.GuestIndex(n)!=11)n++;
         pool.Begin(W,H,ms/o.Rate,true,false,true,o.Rate);
         Flight.Orbit(g,W,H,Flight.Arrival(n)+11750+ms-4700,-1,12,null,pool,H-pool.Level);
         pool.Paint(g);
       }
       if(shot==5||shot==6){
         long pass=0;while(Flight.GuestIndex(pass)!=shot+4)pass++;
         double start=Flight.Arrival(pass);
         var plan=new Flight.Tow(W,H,start,start,o);
         double now=plan.Lock+ms-700;
         var capture=new Flight.Tow(W,H,now,start,o);
         capture.Paint(g,W,H,now,pass,shot==6,12);
         if(!capture.Holding){
           double x=plan.X+plan.Course*(W+84*plan.Unit)*capture.Age*1000/(Flight.Duration(3)-Flight.Rand(3,plan.Crossing,73)*1020);
           int f=Flight.WingStyle(3,plan.Crossing);
           double u=(x-W*.5)/(plan.Course*(W+84*plan.Unit))+.5;
           bool cracked=o.Cracked&&Flight.Cracks(3,plan.Crossing);
           int look=Flight.Costume(12,3,plan.Crossing,cracked);
           int pattern=(int)((21+plan.Crossing*5+((uint)Flight.Seed%12))%12);
           Flight.Bird(g,Flight.Shell(look,cracked,pattern,Flight.ShellKind(3,plan.Crossing)),x,Flight.Alt(3,plan.Crossing,u,o.Angles)*H,plan.Scale,plan.Course,Flight.Beat(now,3,f),0,0,f,look,now);
         }
       }
     }
     var b=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);b.Render(v);return b;
   }
   [STAThread] static int Main(string[] args){
     Flight.Seed=4835;
     while(Flight.Garland(12,0)==0||double.IsInfinity(Flight.Launch(0)))Flight.Seed++;
     Console.WriteLine("Seed "+Flight.Seed);
     var opt=new Options{Direction=2};
     string[] names={"Flock","December","Plumage","Toasters","Ship","Tractor","Cube","Fighter"};
     for(int i=0;i<names.Length;i++)
       Flight.Write(Frame(i,i==0?2750:i==7?4480:2170,opt,new Reservoir()),names[i]+".png");
     Flight.Write(Frame(6,8750,opt,new Reservoir()),"Return.png");
     for(int i=0;i<6;i++)Flight.Write(Frame(6,7980+i*120,opt,new Reservoir()),"Exit"+i+".png");
     var detail=new DrawingVisual();
     RenderOptions.SetBitmapScalingMode(detail,BitmapScalingMode.NearestNeighbor);
     using(var g=detail.RenderOpen()){
       g.DrawRectangle(Brushes.Black,null,new Rect(0,0,1240,540));
       Flight.Bird(g,Flight.A.Plain[0],303,273,2.05,-1,6,0,0,Art.Mechanical,0,0);
       Flight.Bird(g,Flight.A.Plain[0],937,273,2.05,1,6,0,0,Art.Mechanical,0,1200);
     }
     var close=new RenderTargetBitmap(1240,540,96,96,PixelFormats.Pbgra32);
     close.Render(detail);Flight.Write(close,"Lens.png");
     Flight.Write(Frame(7,4880,opt,new Reservoir()),"Impact.png");
     if(args.Length==0)return 0;
     var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 1280x720 -framerate 60 -i pipe:0 -an -c:v libx264 -crf 15 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart December.mp4");
     info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
     using(var f=Process.Start(info)){
       byte[] pixels=new byte[W*H*4];
       using(var output=f.StandardInput.BaseStream){
         foreach(int shot in new[]{1,2,3,4,5,6,7,0}){
           var pool=new Reservoir();
           for(int tick=0;tick<(shot==0?720:shot==7?620:shot==4?312:shot==5?450:shot==6?910:360);tick++){
             var b=Frame(shot,tick*1000.0/60*(shot==4?1:opt.Rate),opt,pool);
             b.CopyPixels(pixels,W*4,0);output.Write(pixels,0,pixels.Length);
           }
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
