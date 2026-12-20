using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;
using W=System.Windows;

namespace FlyingEggs {
 internal sealed partial class Art {
   // Build at a larger scale so the runners and antlers hold up in close-up.
   internal static readonly Lazy<BitmapSource[]> Sleigh=new Lazy<BitmapSource[]>(delegate{
     var frames=new BitmapSource[16];
     for(int i=0;i<frames.Length;i++){
       double phase=i*Math.PI/8;
       frames[i]=Pixels(276,112,null,delegate(Graphics g){
         const int gold=0xffce56,cream=0xfff9cf,red=0xf42939;
         // Harness, sack, presents and gold runners.
         Stroke(g,gold,3,80,54,117,68,158,55,196,61,238,51);
         Stroke(g,cream,2,80,53,121,60,157,54,198,55,238,50);
         Orb(g,0x36816d,9,35,45,46);Orb(g,0x61bb70,10,35,38,27);
         Box(g,0x46a6ee,14,26,21,23);Box(g,gold,22,26,5,23);
         Box(g,red,31,18,19,29);Box(g,cream,38,18,4,29);
         Stroke(g,gold,4,32,80,42,97,79,97,86,80);
         Stroke(g,0xbd5a23,7,9,98,93,98,108,91,110,83,105,84);
         Stroke(g,cream,3,8,96,93,96,106,90,109,83,105,83);
         // Santa with a trailing cap and a waving mitten.
         Orb(g,0xb81534,41,39,42,45);Orb(g,red,42,38,32,35);
         int hand=89+(int)(6*Math.Sin(phase));
         Stroke(g,red,12,62,47,80,52,hand,34);
         Orb(g,white,hand-8,30,15,10);Orb(g,0x37be83,hand-5,20,13,14);
         Orb(g,white,42,17,30,31);Orb(g,0xffbe89,54,21,21,20);
         Orb(g,ink,65,25,5,6);Orb(g,0xff7251,70,29,9,8);
         Poly(g,white,52,27,61,37,76,36,72,53,55,57,47,40);
         Poly(g,red,40,21,46,10,56,6,69,9,74,19,52,17,34,22);
         Orb(g,white,30,16,11,11);Stroke(g,white,6,44,21,57,17,73,19);
         Poly(g,0xb1092f,5,47,24,52,49,69,82,69,94,57,103,58,93,85,29,85);
         Poly(g,red,12,52,46,67,87,68,96,63,88,79,31,79);
         Stroke(g,gold,5,4,46,27,54,44,66,81,66,94,56,103,59);
         Stroke(g,gold,4,28,84,92,84);Orb(g,cream,48,69,10,10);
         for(int j=0;j<2;j++){
           double a=phase+j*1.7;
           int x=138+j*78,y=63-j*7+(int)(3*Math.Cos(a));
           for(int k=0;k<2;k++){
             int side=k==0?-1:1,coat=k==0?0x99502d:0xe89442;
             int swing=(int)(side*13*Math.Sin(a)),lift=(int)(side*6*Math.Cos(a));
             Stroke(g,coat,6,x-11,y,x-16-swing/2,y+12,x-27-swing,y+21+lift);
             Stroke(g,coat,5,x+13,y,x+21+swing/2,y+14,x+30+swing,y+8-lift);
             Orb(g,cream,x-30-swing,y+18+lift,6,6);Orb(g,cream,x+28+swing,y+6-lift,5,6);
           }
           Orb(g,white,x-25,y-11,13,10);Orb(g,0xb76538,x-20,y-9,43,21);
           Orb(g,0xf9b24f,x-20,y-10,38,13);
           Stroke(g,0xdd873d,14,x+12,y,x+22,y-20);
           Stroke(g,cream,5,x+18,y,x+26,y-17);
           Stroke(g,red,5,x+12,y-12,x+26,y-7);Orb(g,gold,x+21,y-9,8,8);
           Stroke(g,cream,4,x+23,y-26,x+9,y-34,x+5,y-46);
           Stroke(g,cream,3,x+12,y-34,x+16,y-46);
           Stroke(g,cream,4,x+24,y-25,x+30,y-37,x+29,y-45);
           Stroke(g,cream,3,x+28,y-34,x+38,y-40);
           Orb(g,0xc26d32,x+14,y-32,24,18);Orb(g,0xfeb868,x+17,y-33,18,13);
           Orb(g,cream,x+30,y-24,15,10);Orb(g,ink,x+28,y-29,5,6);
           Orb(g,j==1?red:ink,x+39,y-25,9,9);
         }
       });
     }
     return frames;
   });
 }
 internal sealed partial class Flight {
   static readonly W.Rect Glass=new W.Rect(-42,-51,85,70);
   static readonly M.RectangleGeometry PanelClip=new M.RectangleGeometry(Glass);
   static readonly M.Pen CellEdge=new M.Pen(new M.SolidColorBrush(M.Color.FromArgb(68,129,192,248)),.65);
   static readonly M.RadialGradientBrush Glare=SunGlare();
   static M.RadialGradientBrush SunGlare(){
     var sun=new M.RadialGradientBrush();
     sun.GradientStops.Add(new M.GradientStop(M.Colors.White,0));
     sun.GradientStops.Add(new M.GradientStop(M.Colors.LemonChiffon,.105));
     sun.GradientStops.Add(new M.GradientStop(M.Color.FromArgb(176,255,194,86),.23));
     sun.GradientStops.Add(new M.GradientStop(M.Color.FromArgb(72,255,149,74),.49));
     sun.GradientStops.Add(new M.GradientStop(M.Color.FromArgb(0,167,218,255),1));
     sun.Freeze();return sun;
   }
   static void SunPass(M.DrawingContext g,double t){
     if(t<0||t>1)return;
     double x=-85+170*t,y=-31+29*t;
     g.PushTransform(new M.TranslateTransform(x,y));
     g.PushTransform(new M.RotateTransform(12));
     g.DrawEllipse(Glare,null,new W.Point(),43,100);
     g.DrawEllipse(Glare,null,new W.Point(),35,32);
     g.DrawEllipse(M.Brushes.Ivory,null,new W.Point(),.91,29);
     g.DrawEllipse(M.Brushes.White,null,new W.Point(),19,.8);
     g.Pop();g.Pop();
   }
   internal static void Reflect(M.DrawingContext g,double t,double sec,bool christmas){
     g.PushClip(PanelClip);
     if(christmas){
       // Ease through the middle of the glass. Keep everything in the
       // satellite's local coordinates, including the reflected runners.
       double p=(t-.5)*2;
       double x=40*p+129*p*p*p;
       if(Math.Abs(x)<101){
         g.PushTransform(new M.TranslateTransform(x,-16-.49*x+1.3*Math.Sin(sec*4)));
         g.PushTransform(new M.RotateTransform(-27));
         Sprite(g,Art.Sleigh.Value[(int)(sec*12)%16],0,0,.35,.95);
         g.Pop();g.Pop();
       }
     }
     SunPass(g,(t-.05)/.34);
     SunPass(g,(t-.61)/.34);
     for(int x=-41;x<43;x+=5)g.DrawLine(CellEdge,new W.Point(x,-51),new W.Point(x,19));
     for(int y=-50;y<19;y+=6)g.DrawLine(CellEdge,new W.Point(-42,y),new W.Point(43,y));
     g.Pop();
   }
 }
}
