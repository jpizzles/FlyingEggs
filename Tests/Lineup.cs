using System;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Lineup {
   static BitmapSource Frame(int tick){
     double ms=tick*1000.0/30;
     var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
     using(var g=v.RenderOpen()){
       g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1440,580));
       Flight.Sky(g,1440,580,ms);
       if(tick<180){
         for(int i=0;i<10;i++)Flight.Bird(g,Flight.A.Whole,126+i%5*288,157+i/5*280,.92,-1,Flight.Beat(ms,i,i),0,0,i);
       }else if(tick>=672){
         Flight.Orbit(g,1440,580,(tick-672)*1000.0/30,1,12);
       }else if(tick>=360){
         int month=tick>=516?10:12;
         double moment=(tick-(month==12?360:516))*1000.0/30;
         Flight.Orbit(g,730,556,moment,0,month);
         g.PushTransform(new TranslateTransform(720,10));
         Flight.Orbit(g,720,556,moment,2,month);
         g.Pop();
       }else{
         for(int i=0;i<3;i++){
           double x=230+460*i;
           int id=i==0?0:i==1?7:8;
           Flight.Bird(g,Flight.A.Whole,x,167,1.24,-1,Flight.Beat(ms,i,id),0,0,id,i+1,ms);
           int f=i==0?2:i==1?5:3;
           int ix=154+370*i;
           Flight.Bird(g,i==2?Flight.A.SlimeShell[0]:Flight.A.Monster[i],ix,410,1.12,-1,Flight.Beat(ms,i,f),0,0,f,4+i,ms);
           if(i==2){
             double a=(ms%1450)/1450;
             Flight.Sprite(g,Flight.A.SlimeDrip[0],ix-26,410+88,1);
             Flight.Sprite(g,Flight.A.Slime,ix-26,520+87*a*a,.52);
           }
         }
         {
           Flight.Bird(g,Flight.A.Rotten,1264,410,1.18,-1,Flight.Beat(ms,7,4),0,0,4);
           g.PushTransform(new TranslateTransform(0,145));
           Flight.FlyBy(g,1440,210,(ms-6190)/Flight.WitchDuration(0),0,4.15);
           g.Pop();
         }
       }
     }
     var b=new RenderTargetBitmap(1440,580,96,96,PixelFormats.Pbgra32);b.Render(v);return b;
   }
   [STAThread] static int Main(string[] args){
     Flight.Seed=175;
     Flight.Write(Frame(244),"holidays.png");
     Flight.Write(Frame(750),"solar.png");
     Flight.Write(Frame(436),"orbit-december.png");
     Flight.Write(Frame(564),"orbit-october.png");
     if(args.Length==0)return 0;
     var p=new ProcessStartInfo(args[0],"-v error -y -f rawvideo -pixel_format bgra -video_size 1440x580 -framerate 30 -i pipe:0 -an -vcodec libx264 -crf 15 -pix_fmt yuv420p -preset veryfast -threads 4 -movflags +faststart Wings.mp4");
     p.UseShellExecute=false;p.CreateNoWindow=true;p.RedirectStandardInput=true;
     using(var f=Process.Start(p)){
       byte[] pixels=new byte[1440*580*4];
       using(var output=f.StandardInput.BaseStream){
         for(int i=0;i<828;i++){
           Frame(i).CopyPixels(pixels,1440*4,0);output.Write(pixels,0,pixels.Length);
         }
       }
       f.WaitForExit();return f.ExitCode;
     }
   }
 }
}
