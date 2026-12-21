using System;
using System.Windows;
using System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Flight {
   // Lane 3 keeps its ordinary course, shell and wingbeat until contact.
   internal partial struct HuntPass {
     readonly double w,h,time,dir,scale,alt,unit;
     readonly int id,family,season;
     internal readonly long Crossing;
     internal readonly double Age;
     const double Crush=1.52;
     internal HuntPass(double width,double height,double start,double ms,int guest,Options o,int month){
       w=width;h=height;time=ms;id=guest;season=month;
       Age=(ms-start-11750)/1000;
       Crossing=(long)((start+11750+LaneOffset(3))/Duration(3));
       family=WingStyle(3,Crossing);dir=Dir(3,o.Direction);
       unit=Math.Min(h/860,w/810);
       scale=Math.Min(h/240,w/320)*1.13*o.EggSize/400*(1+.046*Math.Sin(3*5.13+Crossing));
       alt=Alt(3,Crossing,.5,o.Angles)*h;
       isCracked=o.Cracked&&Cracks(3,Crossing);
     }
     readonly bool isCracked;
     internal bool Owns(long crossing){return id>=12&&crossing==Crossing&&Age>=0;}
     static double Ease(double t){
       t=Math.Min(1,Math.Max(0,t));return t*t*(3-2*t);
     }
     internal void Back(DrawingContext g){
       if(id==13)Hull(g);
     }
     internal void Front(DrawingContext g,Reservoir lake,double bottom){
       if(id==12)Hunt(g,lake,bottom);
       if(id==13)Cannon(g,lake,bottom);
     }
     internal static void Demo(DrawingContext g,double w,double h,double t,int guest){
       double now=100000+(t-.5)*15000;
       var shot=new HuntPass(w,h,88250,now,guest,new Options(),0);
       g.PushClip(new RectangleGeometry(new Rect(0,0,w,h)));
       shot.Back(g);
       if(shot.Age<0)Bird(g,A.Plain[ShellKind(3,shot.Crossing)],w*(.5-shot.Age/14),shot.alt,shot.scale,-1,Beat(now,3,shot.family),0,0,shot.family);
       shot.Front(g,null,h);
       g.Pop();
     }
   }
 }
}
