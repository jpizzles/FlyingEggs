using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal sealed partial class Flight {
   internal static int WingStyle(int i,long pass){return (int)(((uint)Seed+i*3L+pass*7)%10);}
   static void FeatherLayer(DrawingContext g,int index,bool far,double x,double y){
     var bmp=far?A.Far[index]:A.Wing[index];
     Sprite(g,bmp,x-20+A.OriginX[index]+bmp.PixelWidth*.5,y-150+A.OriginY[index]+bmp.PixelHeight*.5,1);
   }
   internal static void Bird(DrawingContext g,BitmapSource body,double x,double y,double scale,double course,int beat,double pop=0,int shade=0,int family=0,int look=0,double time=0){
     beat+=family*32;
     bool machine=body==A.Machine||body==A.Modern;
     g.PushTransform(new TranslateTransform(x,y));
     g.PushTransform(new ScaleTransform(-course*scale,scale));
     // Far wing below the body layer. The nearer wing crosses the shell.
     g.PushTransform(new ScaleTransform(-.77,.88));
     FeatherLayer(g,beat,true,machine?35:19,-25);
     g.Pop();
     Sprite(g,body,0,0,1);
     if(machine && pop>0){
       g.PushTransform(new RotateTransform(-17,-6,-34));
       g.PushTransform(new ScaleTransform(1,.88,-6,-34));
       g.PushClip(new RectangleGeometry(new Rect(-64,-220,116,187)));
       Sprite(g,A.Toast[shade],-6,8-145*pop,.57);
       g.Pop();g.Pop();g.Pop();
       if(pop>.86){
         double glow=Math.Min(1,(pop-.86)*8);
         for(int i=0;i<6;i++){
           double a=i*1.12;
           g.DrawRectangle(Tint(i%2==0?Brushes.Gold:Brushes.PeachPuff,glow),null,new Rect(-36+Math.Cos(a)*49,-118+Math.Sin(a)*40,4,4));
         }
       }
     }
     if(look>=1&&look<=3)Hat(g,look,time);
     FeatherLayer(g,beat,false,machine?26:look==4||look==5?25:12,machine?7:look==4||look==5?12:2);
     g.Pop();g.Pop();
   }
   internal static readonly int[] Cycle={775,230,730,1180,265,615,212,1120,925,530};
   internal static int Beat(double time,int i,int family){
     double turns=time/(Cycle[family]*(.95+.1*Rand(i,0,84)))+i*.403;
     if(family==3||family==7||family==8)turns-=.087*Math.Sin(turns*2*Math.PI);
     return (int)(turns*32)%32;
   }
   internal static double StarTime(long pass){return pass*5300+740+Rand(1,pass,98)*2800;}
   static SolidColorBrush Tint(SolidColorBrush brush,double alpha){
     var c=brush.Color;c.A=(byte)(255*Math.Max(0,Math.Min(1,alpha)));return new SolidColorBrush(c);
   }
   static void Meteor(DrawingContext g,double w,double h,double time,Gravity field,bool preview=false){
     long pass=preview?0:(long)(time/5300);
     // A late capture can finish after the next shooting-star interval starts.
     if(!preview&&field!=null&&field.Has(301,pass-1)&&time<StarTime(pass))pass--;
     double t=(time-(preview?3270:StarTime(pass)))/1050;
     bool captured=field!=null&&field.Has(301,pass);
     if(!captured&&(t<0||t>=1))return;
     double dir=Rand(2,pass,94)<.5?-1:1;
     double k=Math.Max(.65,Math.Min(w/900,h/520));
     double distance=Math.Min(.54*w,h*.96);
     double dx=dir*distance,dy=h*(.14+.17*Rand(6,pass,94));
     double x=w*.5+(.5-Rand(4,pass,94))*(w-distance)*.76+(t-.5)*dx;
     double y=h*(.08+Rand(3,pass,94)*.55)+t*dy;
     // The longest gap between scheduled meteors is 8.1 seconds. Select
     // a path at launch so a meteor already in flight never jumps.
     double launchAge=field==null?0:field.Age-t*1050;
     if(preview||field!=null&&launchAge>=580&&launchAge<8680){
       dx=h*1.15;dy=h*.4;
       x=field.X+(t-.57)*dx;y=field.Y+(t-.57)*dy-h*.085;
     }
     if(!captured&&field!=null)captured=field.Swallow(g,301,pass,x,y);
     double fade=Math.Min(1,Math.Min(t*7,(1-t)*4));
     Point point;double size;
     if(captured){
       field.MeteorPoint(pass,0,dx/1050,dy/1050,out point,out size);
       if(size<=0)return;
       x=point.X;y=point.Y;fade=Math.Min(1,Math.Min(t*7,size*4));k*=Math.Sqrt(size);
     }
     for(int i=0;i<42;i++){
        double f=i/42.0,px=x-f*dx*.29,py=y-f*dy*.29;
        if(captured){
         field.MeteorPoint(pass,f*305,dx/1050,dy/1050,out point,out size);
         px=point.X;py=point.Y;
       }
       double s=k*(1.8-f);
        double alpha=fade*(1-f)*(1-f);
        g.DrawRectangle(Tint(Brushes.LightSkyBlue,alpha),null,new Rect(px-s,py-s,2*s,2*s));
        if(i%7==3)g.DrawRectangle(Tint(Brushes.AliceBlue,alpha),null,new Rect(px,py+Math.Sin(i)*k*6,k,k));
     }
     double r=k*(4+Math.Sin(23*t));
     g.DrawRectangle(Tint(Brushes.LightBlue,fade),null,new Rect(x-1.5*r,y-.55*k,3*r,1.1*k));
     g.DrawRectangle(Tint(Brushes.LightBlue,fade),null,new Rect(x-.55*k,y-1.5*r,1.1*k,3*r));
     g.DrawRectangle(Tint(Brushes.White,fade),null,new Rect(x-2*k,y-2*k,k*4,k*4));
   }
   internal static double Pop(double t){
     double u=(t-6200)/1130;
     return u<=0||u>=1?0:4*u*(1-u);
   }
   static void Distance(DrawingContext g,double w,double h,double time,double unit,Options o,int season,Gravity field){
     // Spaced layers of smaller eggs and toast move more slowly in the distance.
     int count=Math.Max(0,o.Count-8);
     for(int j=0;j<count;j++){
       int i=20+j;
       double period=18500+Rand(i,0,52)*12900,age=time+period*(j+.74*Rand(i,0,34))/count;
       long pass=(long)(age/period);
       double u=age/period-pass,dir=Dir(i,o.Direction);
       double x=X(w,unit*30,dir,u),y=h*(.06+(j%4+.15+Rand(i,pass,59)*.7)*.22);
       if(o.Angles)y+=h*(u-.5)*(Rand(i,pass,23)-.5)*.24;
       double scale=unit*(.086+.075*Rand(i,pass,39));
       if(j%2==0){
         bool cracked=o.Cracked&&(j+pass)%3==0;
         int look=Costume(season,i,pass,cracked),family=WingStyle(i,pass);
         if(field!=null&&field.Swallow(g,i,pass,x,y,scale,family,dir))continue;
         Bird(g,Shell(look,cracked,(int)((i+pass*5)%12)),x,y,scale,dir,Beat(time,i,family),0,0,family,look,time);
       }
       else{
         bool bent=false;
         if(field!=null&&field.Bend(g,i,pass,x,y,out bent))continue;
         Sprite(g,o.Char(j,pass)?A.Charred:A.Slice,x,y,scale);
         if(bent)g.Pop();
       }
     }
   }
   internal static BitmapSource Model(Options o,long pass){
     return o.Style==1||o.Style==2&&pass%2==1?A.Modern:A.Machine;
   }
   internal static void Visitor(DrawingContext g,double w,double h,double time,double unit,Options o,Gravity field=null){
     if(!o.Toasters)return;
     long pass=(long)(time/43000);
     double t=time%43000;
     if(t>=13500)return;
     double dir=Dir(13,o.Direction),u=t/13500;
     double x=X(w,45*unit,dir,u),y=h*(.28+.44*Rand(2,pass,89)+(o.Angles?.21*(u-.5):0));
     double pop=Pop(t);bool bent=false;
     if(field!=null&&field.Bend(g,302,pass,x,y,out bent))return;
     Bird(g,Model(o,pass),x,y+unit*1.8*pop,unit*.245,dir,Beat(time,17,WingStyle(17,pass)),pop,o.Char(0,pass)?2:1,WingStyle(17,pass));
     if(bent)g.Pop();
   }
 }
}
