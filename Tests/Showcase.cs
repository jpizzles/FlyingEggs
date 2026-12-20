using System;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Showcase {
   [STAThread] static int Main(string[] args){
     Flight.Seed=175;
     var o=new Options{Direction=2,EggSize=138};
     var stills=new DrawingVisual();
     using(var sheet=stills.RenderOpen()){
       sheet.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1350,920));
       for(int j=0;j<11;j++){
         var v=new DrawingVisual();
         using(var g=v.RenderOpen())Flight.Scene(g,450,230,7790+(j%3)*65,o,true,j);
         var b=new RenderTargetBitmap(450,230,96,96,PixelFormats.Pbgra32);b.Render(v);
         sheet.DrawImage(b,new System.Windows.Rect(j%3*450,j/3*230,450,230));
       }
     }
     var proof=new RenderTargetBitmap(1350,920,96,96,PixelFormats.Pbgra32);proof.Render(stills);Flight.Write(proof,"impacts.png");
     var lake=new Reservoir();
     var scene=new DrawingVisual();
     using(var g=scene.RenderOpen()){
       for(int sec=0;sec<590;sec+=5){lake.Begin(1200,520,sec*1000,true);lake.Land(111+sec*7%1050,0,1);}
       Flight.Scene(g,1200,520,8610,o,true,6,lake,590000);
     }
     var film=new RenderTargetBitmap(1200,520,96,96,PixelFormats.Pbgra32);film.Render(scene);Flight.Write(film,"puddle.png");
     if(args.Length==0)return 0;
     var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 960x432 -framerate 30 -i pipe:0 -an -vcodec libx264 -crf 16 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart Crashes.mp4");
     info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
     using(var f=Process.Start(info)){
       byte[] pixels=new byte[960*432*4];
       using(var output=f.StandardInput.BaseStream){
         for(int j=0;j<11;j++){
           o.Direction=j%3;
           var shore=new Reservoir();shore.Begin(960,432,0,true);shore.Prime(.26+.045*j);
           for(int tick=0;tick<120;tick++){
             var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
             using(var g=v.RenderOpen())Flight.Scene(g,960,432,6440+tick*1000.0/30,o,true,j,shore,tick*1000.0/30,6);
             var b=new RenderTargetBitmap(960,432,96,96,PixelFormats.Pbgra32);
             b.Render(v);b.CopyPixels(pixels,960*4,0);output.Write(pixels,0,pixels.Length);
           }
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
