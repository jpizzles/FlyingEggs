using System;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource Bead,Core;
   internal BitmapSource[] Spread=new BitmapSource[30];
   static readonly int[] Gold=Colors("81300b 9e3404 b73c02 cd4802 e35702 f36500 f97401 ff8201 ff9000 ff9e00 ffac04 ffb50c ffbe13 ffcc26 ffdb44 ffea75 fff2a2");
   // Pixels uses premultiplied BGRA. Albumen stays translucent on black
   // and over flying shell fragments.
   static int Clear(int c,int a){
     return unchecked(a<<24|((c>>16&255)*a/255)<<16|((c>>8&255)*a/255)<<8|(c&255)*a/255);
   }
   static int Gel(double u,double v,double z){
     double r=u*u+v*v;
     double soft=.54+.22*z-.11*u-.23*v-.25*r+.36*Math.Exp(-Sq((v-.62)/.23)-u*u*2.8);
     if(r>.87)soft+=.14;
     if(r>.97)soft=.15;
     if(Sq((u+.36+.32*v*v)/.21)+Sq((v+.5)/.16)<1||Sq((u+.61)/.07)+Sq((v+.24)/.06)<1)return -1;
     if(Sq((u-.5)/.15)+Sq((v-.57)/.08)<1)return C(0xffe991).ToArgb();
     return Pick(Gold,soft);
   }
   static BitmapSource Honey(int n){
     // A narrowing neck and a heavier, round lower lobe.
     return Pixels(52,84,delegate(int x,int y){
       double t=(y-6)/73.0;
       if(t<0||t>1)return 0;
       double bend=(n%5-2)*1.35*Math.Sin(t*Math.PI*2);
       double v=(t-.73)/.27;
       double radius=(14.8+n%4)*Math.Sqrt(Math.Max(0,1-v*v));
       double neck=(3.3+.63*(n%3)+4*Math.Exp(-t*16)+t*t*23);
       double w=t<.72?Math.Max(radius,neck):radius;
       if(w<.01)return 0;
       double u=(x-25.5-bend)/w;
       if(Math.Abs(u)>1)return 0;
       if(t<.58){
         if(u<-.28&&u>-.63&&t>.05+.018*n)return C(0xffefa8).ToArgb();
         return Pick(Gold,.3+.41*(1-u*u)+.11*t-.1*u);
       }
       double f=(t-.73)/.27;
       return Gel(u*Math.Sqrt(1-f*f),f,Math.Sqrt(Math.Max(0,(1-u*u)*(1-f*f))));
     },null);
   }
   static BitmapSource Pearl(bool white){
     return Pixels(96,96,delegate(int x,int y){
       double u=(x-47.5)/31,v=(y-47.5)/30,r=Sq(u)+Sq(v);
       if(r<1)return Gel(u,v,Math.Sqrt(1-r));
       if(!white)return 0;
       double a=Math.Atan2(v,u);
       double d=Math.Sqrt(r)-1.29-.09*Math.Sin(a*3+.8)-.05*Math.Cos(5*a);
       if(d>0)return 0;
       if(d>-.04)return Clear(0xfff4ce,126);
       if(d>-.1&&u<-.32&&v<-.6)return Clear(0xfffdf0,192);
       return Clear(0xffebaf,46+(int)(64*(1+v*.46)));
     },null);
   }
   // The edge expands quickly. The domed middle settles more slowly.
   static BitmapSource Puddle(int n){
     double t=n/29.0,extent=1-Math.Pow(1-t,4);
     return Pixels(208,100,delegate(int x,int y){
       double u=(x-104)/(22+68*extent),v=(y-77)/(16-7*extent);
       double angle=Math.Atan2(v,u);
       double rim=Math.Sqrt(u*u+v*v)-.98-.07*Math.Sin(6*angle)-.04*Math.Cos(11*angle);
       double a=u/(.62+.19*extent);
       double b=(y-74)/(9+27*Sq(1-t))+.042*Math.Sin(11*u)*extent;
       double r=a*a+b*b;
       if(r<1){
          if(Math.Abs(b+.58)<.12 && a<-.04&&a>-.59)return C(0xfff8c9).ToArgb();
          return Gel(a,b,Math.Sqrt(1-r));
       }
       if(rim>0)return 0;
       return rim>-.087?Clear(0xfff4d2,164):Clear(0xffdf97,104);
     },null);
   }
 }
}
