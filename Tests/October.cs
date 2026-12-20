using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class October {
   [STAThread] static int Main(string[] args){
     Flight.Seed=175;
     var preview=new Flight(new Options(),true,0);
     File.WriteAllBytes("hiss.wav",Fizzle.Wave());
     var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 960x400 -framerate 30 -i pipe:0 -i hiss.wav -filter_complex \"[1:a]asplit=2[a][b];[a]adelay=1270[a1];[b]adelay=5290[b1];[a1][b1]amix=inputs=2:normalize=0,apad\" -shortest -c:a aac -b:a 96k -vcodec libx264 -crf 16 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart October.mp4");
     info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
     using(var f=Process.Start(info)){
       byte[] pixels=new byte[960*400*4];
       using(var output=f.StandardInput.BaseStream){
         for(int j=0;j<5;j++)for(int tick=0;tick<(j==0?195:156);tick++){
           var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
           using(var g=v.RenderOpen()){
             g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,960,400));
             double ms=tick*1000.0/30;
             if(j==0)preview.SlimeExample(g,960,400,ms);
             else{
               Flight.Sky(g,960,400,ms);
               Flight.Orbit(g,960,400,ms,j==4?7:5,j==1?10:j==2?12:0);
             }
           }
           var b=new RenderTargetBitmap(960,400,96,96,PixelFormats.Pbgra32);b.Render(v);
           if(tick==33||tick==42||tick==105||tick==124||tick==135)Flight.Write(b,"take"+j+"-"+tick+".png");
           b.CopyPixels(pixels,960*4,0);output.Write(pixels,0,pixels.Length);
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
