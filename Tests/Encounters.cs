using System;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Encounters {
   const int W=1280,H=720;
   static BitmapSource Frame(int id,double sec,bool detail,Reservoir lake,Flight.Gravity field){
     long pass=0;while(Flight.GuestIndex(pass)!=id)pass++;
     var opt=new Options{Count=5,Direction=0,Toasters=false,Collisions=false};
     double when=Flight.Arrival(pass,opt.BackgroundRate)+11750+sec*1000;
     var visual=new DrawingVisual();
     RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.NearestNeighbor);
     using(var g=visual.RenderOpen()){
       if(detail){
         g.PushTransform(new TranslateTransform(-510,-755));
         g.PushTransform(new ScaleTransform(2.1,2.1));
       }
       Flight.Scene(g,W,H,when,opt,false,0,lake,60000+sec*1000/opt.Rate,6,field);
       if(detail){g.Pop();g.Pop();}
     }
     var b=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
     b.Render(visual);return b;
   }
   static BitmapSource Wings(double ms,bool still=false){
     var visual=new DrawingVisual();
     using(var g=visual.RenderOpen()){
       g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,W,H));
       for(int i=0;i<4;i++){
         int family=i<2?6:7;
         double x=310+i%2*640,y=182+i/2*368;
         int beat=still?(i%2==0?6:3):Flight.Beat(ms,i,family);
         Flight.Bird(g,i%2==0?Flight.A.Whole:Flight.A.Modern,x,y,i<2?1.69:1.43,-1,beat,0,0,family);
       }
     }
     var b=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
     b.Render(visual);return b;
   }
   static Reservoir Pool(){
     var lake=new Reservoir();lake.Begin(W,H,0,true);lake.Prime(.63);return lake;
   }
   [STAThread] static int Main(string[] args){
     Flight.Seed=592;
     Flight.Write(Wings(0,true),"Feathers.png");
     for(int id=12;id<=14;id++){
       var field=new Flight.Gravity();
       if(id==12){
         long p=0;while(Flight.GuestIndex(p)!=12)p++;
         double start=Flight.Arrival(p);
         var hunt=new Flight.HuntPass(W,H,start,start+11750,12,new Options{Count=5,Direction=0},6);
         Console.WriteLine("Tail hits at "+(6.4+hunt.TailTime)*1.15+" seconds");
         Flight.Write(Frame(id,hunt.TailTime+.21,true,Pool(),field),"Tail.png");
       }
       if(id!=14)foreach(double t in id==12?new[]{-3.5,-1.0,-.15,.44,1.1,1.8,4.2}:new[]{-1.2,.18,.55}){
         Flight.Write(Frame(id,t,id==12,Pool(),field),"shot"+id+"-"+(int)Math.Round(t*100)+".png");
       }
       if(args.Length==0)continue;
       string name=id==12?"Hunter":id==14?"Wings":"Mothership";
       var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 1280x720 -framerate 60 -i pipe:0 -an -c:v libx264 -crf 15 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart "+name+".mp4");
       info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
       using(var f=Process.Start(info)){
         byte[] pixels=new byte[W*H*4];
         using(var output=f.StandardInput.BaseStream){
           var pool=Pool();
           for(int tick=0;tick<(id==12?960:id==14?480:1344);tick++){
             var b=id==14?Wings(tick*1000.0/69):Frame(id,tick/69.0-(id==12?6.4:11.25),id==12,pool,field);
             b.CopyPixels(pixels,W*4,0);output.Write(pixels,0,pixels.Length);
           }
         }
         f.WaitForExit();if(f.ExitCode!=0)return f.ExitCode;
       }
     }
     return 0;
   }
 }
}
