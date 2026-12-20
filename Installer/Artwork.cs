using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
  internal static class Artwork {
    [System.STAThread] static void Main(){
      Flight.Seed=4835;
      var v=new DrawingVisual();
      using(var g=v.RenderOpen()){
        g.DrawRectangle(new LinearGradientBrush(Color.FromRgb(12,13,25),Color.FromRgb(38,34,58),90),null,new Rect(0,0,1110,300));
        Flight.Sky(g,1110,300,1430);
        Flight.Bird(g,Flight.A.Four,231,164,1.15,-1,5,0,0,8);
        Flight.Bird(g,Flight.A.Cracks[2],535,147,1.44,-1,4,0,0,0);
        Flight.Bird(g,Flight.A.Whole,861,129,.94,-1,3,0,0,7);
      }
      var frame=new RenderTargetBitmap(1110,300,96,96,PixelFormats.Pbgra32);frame.Render(v);
      var bmp=new BmpBitmapEncoder();bmp.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(frame,PixelFormats.Bgr24,null,0)));
      using(var f=File.Create("Banner.bmp"))bmp.Save(f);
    }
  }
}
