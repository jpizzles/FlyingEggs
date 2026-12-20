using System;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal class Visitors {
   [STAThread] static int Main(string[] args){
     Flight.Seed=175;
     var info=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 860x432 -framerate 30 -i pipe:0 -an -vcodec libx264 -crf 16 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart Visitors.mp4");
     info.UseShellExecute=false;info.CreateNoWindow=true;info.RedirectStandardInput=true;
     using(var f=Process.Start(info)){
       byte[] pixels=new byte[860*432*4];
       using(var output=f.StandardInput.BaseStream){
         var field=new Flight.Gravity();
         var opt=new Options();
         for(int j=0;j<=Flight.Visitors.Length;j++)for(int tick=0;tick<(j==Flight.Visitors.Length?348:156);tick++){
           var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
           using(var g=v.RenderOpen()){
             g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,860,432));
             if(j==Flight.Visitors.Length)Flight.HoleExample(g,860,432,tick*1000.0/30,field,opt);
             else{
               Flight.Sky(g,860,432,(156*j+tick)*1000.0/30);
               Flight.Orbit(g,860,432,tick*1000.0/30,j);
             }
           }
           var b=new RenderTargetBitmap(860,432,96,96,PixelFormats.Pbgra32);b.Render(v);
           if(j==6&&tick==88)Flight.Write(b,"laser.png");
           if(j==8&&tick==73)Flight.Write(b,"gravity.png");
           b.CopyPixels(pixels,860*4,0);output.Write(pixels,0,pixels.Length);
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
