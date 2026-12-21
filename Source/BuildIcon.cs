using System;
using System.Windows.Media.Imaging;
using System.IO;
namespace FlyingEggs {
 internal class BuildIcon {
   [STAThread] public static void Generate(string name){
      var art=new Art();
      var img=art.Broken;
#if ICON
      art.WriteWings(File.Create("Wings.bin"));
#endif
      var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(img));
      using(var ms=new MemoryStream())using(var w=new BinaryWriter(File.Create(name))){
        png.Save(ms);
        w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)1);
        w.Write((byte)img.PixelWidth);w.Write((byte)img.PixelHeight);
        w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)32);
        w.Write((int)ms.Length);w.Write(22);w.Write(ms.ToArray());
      }
   }
#if ICON
   [STAThread] public static void Main(){Generate("FlyingEggs.ico");}
#endif
 }
}
