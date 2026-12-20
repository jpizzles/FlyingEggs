using System;
using System.Windows;
using System.Windows.Media;

namespace FlyingEggs {
 // Each screen keeps its own small shoreline. Real elapsed time keeps the
 // ten-minute cycle independent of monitor refresh rate and flight speed.
 internal sealed partial class Reservoir {
   const int N=144;
   readonly double[] hits=new double[N+1];
   readonly Point[] lip=new Point[N+1];
   internal double Level,Peak;
   double width,height,now,start=-1,last,fade,phase,previous;
   bool active,slime,fun;
   internal void Begin(double w,double h,double ms,bool enabled,bool october=false,bool visitors=true){
     slime=october;fun=visitors;Running=false;
     active=enabled;width=w;height=h;now=ms;Level=Peak=0;
     if(!enabled||ms<previous||start>=0&&ms-start>=600000){
       Array.Clear(hits,0,hits.Length);start=-1;sounded=-1;
     }
     double dt=Math.Max(0,ms-previous);previous=ms;
     if(start<0)return;
     phase=(ms-start)/600000;
     fade=Math.Min(1,(1-phase)*90);
     double age=Math.Min(ms-start,last-start+35000);
     Level=h*.05*fade*(.014+.92*Math.Max(0,age/600000));
     double loss=Math.Exp(-dt/42000);
     for(int i=0;i<=N;i++)hits[i]*=loss;
   }
   internal void Land(double x,double age,double amount){
     if(!active||age>.12||age<0||x<0||x>width)return;
     if(start<0){start=now;phase=0;fade=1;}
     last=now;
     double loc=x*N/width;
     for(int i=0;i<=N;i++){
       double d=(i-loc)/3.3;
       hits[i]=Math.Max(hits[i],amount*Math.Exp(-d*d)*Math.Exp(-age*6));
     }
   }
   static SolidColorBrush ColorOf(byte r,byte g,byte b){
     var s=new SolidColorBrush(Color.FromRgb(r,g,b));s.Freeze();return s;
   }
   static readonly Brush[] syrup={ColorOf(255,237,116),ColorOf(255,198,23),ColorOf(255,165,6),ColorOf(242,123,5),ColorOf(195,73,7)};
   static readonly double[] depths={1,.94,.76,.40,.11};
   internal void Paint(DrawingContext g){
     if(!active||start<0||fade<=0)return;
     var palette=slime?bile:syrup;
     double s=now*.001,cap=height*.05;
     for(int i=0;i<=N;i++){
       double wave=.23*Math.Sin(i*.38+s*1.2)+.10*Math.Cos(i*.85-s*2.6);
       double a=Math.Min(1,phase*14);
       double thick=Level*a+cap*fade*((.044+.03*(1-a))*Math.Min(1,hits[i])+wave*.062*a);
       thick=Math.Max(0,Math.Min(cap,thick));Peak=Math.Max(Peak,thick);
       lip[i]=new Point(width*i/N,height-thick);
     }
     for(int band=0;band<5;band++){
       var shape=new StreamGeometry();
       using(var path=shape.Open()){
         path.BeginFigure(new Point(0,height),true,true);
         for(int i=0;i<=N;i++)path.LineTo(new Point(lip[i].X,height-(height-lip[i].Y)*depths[band]),true,false);
         path.LineTo(new Point(width,height),true,false);
       }
       shape.Freeze();g.DrawGeometry(palette[band],null,shape);
     }
     if(slime){
       g.PushOpacity(fade);
       Swamp(g);
       g.Pop();
     }
     if(Level<3)return;
     for(int i=0;i<23;i++){
       double u=(.73*i+.016*Math.Sin(s*.74+i))%1;
       if(u<0)u++;
       double x=u*width,y=lip[(int)(u*N)].Y;
       double q=(s*.36+i*.618)%1;
       double r=Level*(.035+.043*Math.Sin(Math.PI*q));
       double cy=height-Level*(.18+.61*q);
       if(cy-r>y){
         g.DrawEllipse(palette[3],null,new Point(x,cy),r,r);
         g.DrawEllipse(palette[1],null,new Point(x,cy+r*.18),r*.77,r*.7);
         g.DrawEllipse(slime?glint:Brushes.LemonChiffon,null,new Point(x-r*.3,cy-r*.29),r*.34,r*.21);
       }
       double shine=Level*(.05+.05*Math.Cos(i+s*2.3));
       if(shine>.65&&y+Level*.09<height&&y+Level*.09-shine*.25>=height-cap)g.DrawEllipse(slime?glint:Brushes.LightYellow,null,new Point(x,y+Level*.09),shine*6,shine*.25);
     }
   }
 }
}
