using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Movie {
  [STAThread] static int Main(string[] args){
    Flight.Seed=175;
    var o=new Options{Chance=100,Direction=2};
    var p=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 1920x810 -framerate 30 -i pipe:0 -an -vcodec libx264 -crf 15 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart FlyingEggs.mp4");
    p.UseShellExecute=false;p.CreateNoWindow=true;p.RedirectStandardInput=true;
    var f=Process.Start(p);
    byte[] pixels=new byte[1920*810*4];
    using(var output=f.StandardInput.BaseStream){
      for(int i=0;i<390;i++){
        var b=Flight.Shot(1920,810,1000+i*1000.0/30,o);b.CopyPixels(pixels,1920*4,0);output.Write(pixels,0,pixels.Length);
        if(i==147||i==225)Flight.Write(b,"scene"+i+".png");
      }
    }
    f.WaitForExit();return f.ExitCode;
  }
 }
}
