using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal static BitmapSource Disk(){
     return Pixels(352,210,delegate(int x,int y){
       double u=(x-175.5)/47,v=(y-104.5)/47,r=Math.Sqrt(u*u+v*v);
       double a=Math.Atan2(v,u),ring=Math.Abs(r-1),n=Noise(x,y);
       double glow=.58*Math.Exp(-ring*3.6)+.21*Math.Exp(-ring*1.4);
       double arch=Math.Abs(Math.Sqrt(u*u+Sq((v-.12)/(v<0?1.15:.93)))-1.1);
       double z=v-.20*Math.Exp(-u*u*.51),d=Math.Sqrt(u*u+z*z*31);
       double phase=32*d+2*Math.Atan2(z*5,u);
       double disk=Math.Exp(-Sq((d-1.52)/1.14))*(.65+.2*Math.Sin(phase)+.15*Math.Sin(phase*2.4)+.23*n);
       if(r<1&&z<0)disk=0;
       if(r<.96)glow=0;
       if(r<.98&&v<.06)return unchecked((int)0xff01010a);
       double arc=Math.Exp(-arch*6)*(.55+.18*Math.Sin(90*arch+4*a)+.17*n);
       if(r<1)arc=0;
       double hot=1.7*Math.Exp(-ring*55)+1.2*Math.Exp(-arch*36);
       double intensity=glow+disk*1.42+arc+hot;
       double edge=Math.Min(1,Math.Min(3.7-Math.Abs(u),2.21-Math.Abs(v))*3);
       int alpha=(int)(255*Math.Min(1,Math.Max(0,edge)*(intensity*3+(r<1?1:0))));
       double warm=.5+.48*Math.Tanh(u*1.8);
       int red=(int)Math.Min(255,255*intensity*(.57+.67*warm));
       int green=(int)Math.Min(255,255*(intensity*.42+hot*.45+Math.Max(0,intensity-.85)*.38));
       int blue=(int)Math.Min(255,255*(intensity*(1.14-.92*warm)+hot*.48));
       return Clear(red<<16|green<<8|blue,alpha);
     },null);
   }
 }
 internal sealed partial class Flight {
   // Per-display state. A crossing, rather than a sprite type, is swallowed.
   internal sealed class Gravity {
     internal sealed class Catch {
       internal double Start,X,Y;
       internal long Pass;
     }
     readonly Dictionary<int,Catch> caught=new Dictionary<int,Catch>();
     internal double X,Y,R,Now,Age,Open;
     internal int Eggs;
     long cycle=-1;
     static readonly BitmapSource disk=Art.Disk();
     internal static double Start(long n){
       double start=n*217000+45000+116000*Rand(0,n,802);
       long orbit=(long)(start/270000);
       if(GuestIndex(orbit)==6&&start<Arrival(orbit)+24000&&start+13000>Arrival(orbit))start=Arrival(orbit)+26000;
       return start;
     }
     static double Smooth(double v){v=Math.Max(0,Math.Min(1,v));return v*v*(3-2*v);}
     internal void Begin(double w,double h,double time,double unit,Options o,bool preview=false){
       long n=preview?0:(long)(time/217000);
       if(time<Now||cycle!=n){caught.Clear();Eggs=0;cycle=n;}
       Now=time;Age=time-(preview?450:Start(n));
       Open=Smooth(Age/900)*Smooth((11000-Age)/1150);
       R=Math.Min(h,w)*.172;
       if(Open<=0)return;
       X=.5*w;Y=.5*h;
       if(preview)return;
       // Place the disk near the path of a free egg, away from the screen edge.
       double best=double.MaxValue,off=42*unit;
       for(int i=0;i<=5;i++){
         if(i==1||i==2||i>=4&&i-1>=o.Count-2)continue;
         double period=Duration(i);
         for(int j=0;j<6;j++){
           double age=Start(n)+2200+j*1000+Track(i)*2201+(i>=4?period*.5:0)+Rand(i,0,7)*2400;
           long c=(long)(age/period);
           double delay=Rand(i,c,73)*1020;
           double u=(age%period-delay)/(period-delay);
           double px=Flight.X(w,off,Dir(i,o.Direction),u),py=Alt(i,c,u,o.Angles)*h;
           double score=Math.Abs(px/w-(.32+.36*Rand(1,n,805)))+Math.Abs(py/h-.5)*.45;
           if(score>=best)continue;
           best=score;X=px;Y=py;
         }
       }
       X=Math.Max(w*.21,Math.Min(w*.79,X));Y=Math.Max(h*.20,Math.Min(h*.80,Y));
     }
     internal bool Has(int id,long pass){
       Catch item;return caught.TryGetValue(id,out item)&&item.Pass==pass;
     }
     internal void Paint(DrawingContext g){
       if(Open<=0)return;
       double s=R*Open/152;
       g.PushTransform(new TranslateTransform(X,Y));
       g.PushTransform(new RotateTransform(-14+4*Math.Sin(Age*.00083)));
       g.PushTransform(new ScaleTransform(s,s));
       Sprite(g,disk,0,0,1);
       for(int i=0;i<108;i++){
         double progress=(Age*.00047+Rand(i,cycle,882))%1;
         double radius=151-98*progress,angle=i*2.4+Age*.002+progress*progress*5;
         double x=Math.Cos(angle)*radius,y=Math.Sin(angle)*radius*.17;
         if(y<0&&Math.Abs(x)<48)continue;
         var color=x<0?Brushes.LightCyan:Brushes.PeachPuff;
         g.DrawEllipse(Tint(color,Math.Sin(progress*Math.PI)*.85),null,new Point(x,y+5),1+progress*2,1.1);
       }
       g.Pop();g.Pop();g.Pop();
     }
     internal void Star(ref double x,ref double y,ref double size){
       double dx=x-X,dy=y-Y,r=Math.Sqrt(dx*dx+dy*dy);
       if(r>=R)return;
       double f=Open*(1-r/R),a=f*Age*.002;
       x=X+(dx*Math.Cos(a)-dy*Math.Sin(a))*(1-f);
       y=Y+(dx*Math.Sin(a)+dy*Math.Cos(a))*(1-f);
       size*=1-f;
     }
     internal bool Swallow(DrawingContext g,int id,long pass,double x,double y,double scale=0,int family=0,double dir=-1){
       Catch item;
       if(!caught.TryGetValue(id,out item)||item.Pass!=pass){
         if(Age<750||Age>8750||Open<=0)return false;
         double dx=x-X,dy=y-Y;
         if(dx*dx+dy*dy>R*R*Open*Open)return false;
         item=new Catch{Start=Now,X=dx,Y=dy,Pass=pass};caught[id]=item;
         if(scale>0)Eggs++;
       }
       double t=(Now-item.Start)/1460;
       if(scale>0&&t<1.32){
         // The skin fractures under tension. Shell halves and viscous beads
         // keep their angular momentum on different, delayed inward arcs.
         if(t<.27){
           Point p=Inward(item,t,0,0);
           g.PushTransform(new RotateTransform(220*t,p.X,p.Y));
           Bird(g,t<.11?A.Whole:A.Cracks[id%12],p.X,p.Y,scale*(1-.51*t),dir,Beat(Now,id,family),0,0,family);
           g.Pop();
         }else{
           for(int i=0;i<18;i++){
             double q=t-(i<4?0:(i-4)*.021);
             if(q<.27||q>=1)continue;
             double side=i%2==0?1:-1;
             Point p=Inward(item,q,side*(i<4?.38:.12),side*scale*(i<4?22:8));
             double k=scale*(1-q)*1.13;
             if(i<4){
               var part=i<2?(i==0?A.LeftShell:A.RightShell):A.Wing[family*32+8];
               DrawPiece(g,part,p.X,p.Y,k*(i<2?1:side),k,side*365*q,1);
             }else{
               double s=k*(i==4?.73:.13+.25*Rand(i,pass,812));
               DrawPiece(g,A.Bead,p.X,p.Y,s*.8,s*1.25,q*300,1);
             }
           }
         }
       }
       return true;
     }
     Point Inward(Catch item,double q,double delta,double extra){
       double a=4.15*q*q+delta*Math.Sin(Math.PI*Math.Max(0,q-.27));
       double d=1-q*q,b=extra*Math.Sin(Math.PI*Math.Max(0,q-.27)/.73);
       return new Point(X+d*(item.X*Math.Cos(a)-item.Y*Math.Sin(a))+b,Y+d*(item.X*Math.Sin(a)+item.Y*Math.Cos(a))-b*.5);
     }
     // Draw a captured visitor with all of its attached details intact.
     internal bool Bend(DrawingContext g,int id,long pass,double x,double y,out bool pushed){
       pushed=false;
       if(!Swallow(g,id,pass,x,y))return false;
       var item=caught[id];double t=(Now-item.Start)/1450;
       if(t>=1)return true;
       Point p=Inward(item,t,0,0);
       var transform=Matrix.Identity;
       transform.Translate(-x,-y);transform.Scale(1-t*t,1-t*t);
       transform.Rotate(280*t*t);transform.Translate(p.X,p.Y);
       g.PushTransform(new MatrixTransform(transform));pushed=true;return false;
     }
   }
   readonly Gravity gravity=new Gravity(),exampleHole=new Gravity();
   internal void PreviewHole(){DemoUntil=0;FocusItem=3;FocusUntil=Watch.Elapsed.TotalMilliseconds+11600;InvalidateVisual();}
   internal static void HoleExample(DrawingContext g,double w,double h,double ms,Gravity field,Options opt){
     field.Begin(w,h,ms,1,opt,true);
     if(opt.Night)Sky(g,w,h,ms,field);
     field.Paint(g);
     double unit=Math.Min(h/540,w/1000);
     for(int i=0;i<5;i++){
       double dir=(i%2==0?-1:1);
       double x=w*.5+dir*(ms-2600-1740*i)*w/6500,y=h*new[]{.44,.75,.58,.38,.19}[i];
       bool bent=false;
       if(i==3){
         if(field.Bend(g,400,0,x,y,out bent))continue;
         Sprite(g,A.Guests[1],x,y,unit*.47);
         if(bent)g.Pop();
       }else if(!field.Swallow(g,i,0,x,y,unit*.59,i,dir)){
         Bird(g,A.Whole,x,y,unit*.59,dir,Beat(ms,i,i),0,0,i);
       }
     }
   }
 }
}
