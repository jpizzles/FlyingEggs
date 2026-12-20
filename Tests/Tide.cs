using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Tide {
   [STAThread] static int Main(string[] args){
     Flight.Seed=4835;
     const int w=960,h=540;
     var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 960x540 -framerate 30 -i pipe:0 -an -c:v libx264 -crf 15 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart Tide.mp4");
     info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
     using(var f=Process.Start(info)){
       byte[] pixels=new byte[w*h*4];
       using(var output=f.StandardInput.BaseStream){
         for(int clip=0;clip<3;clip++){
           var opt=new Options{Speed=clip==1?50:70,ToasterSize=160,Style=clip==2?3:2,Direction=clip==2?1:0,ToastMode=clip==2?1:0};
           var lake=new Reservoir();lake.Begin(w,h,0,true);lake.Prime(clip==1?.46:.76);
           int pass=clip==2?5:2;
           for(int tick=0;tick<240;tick++){
             var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
             double real=tick*1000.0/30,ms=real*opt.Rate;
             using(var g=v.RenderOpen()){
               if(clip==1)Flight.Scene(g,w,h,6890+ms,opt,true,1,lake,real,6);
               else{
                 g.DrawRectangle(Brushes.Black,null,new Rect(0,0,w,h));
                 double time=pass*43000+Flight.Launch(pass)-1430+ms;
                 lake.Begin(w,h,real,true,clip==2,false,opt.Rate);
                 Flight.Sky(g,w,h,time);
                 Flight.Visitor(g,w,h,time,h/240.0*1.13*opt.ToasterSize/100,opt,null,lake);
                 lake.Paint(g);
               }
             }
             var b=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);b.Render(v);
             b.CopyPixels(pixels,w*4,0);output.Write(pixels,0,pixels.Length);
           }
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
