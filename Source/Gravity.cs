using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;

namespace FlyingEggs {
 internal sealed partial class Art {
   static double Cloud(double x,double y){
     int i=(int)Math.Floor(x),j=(int)Math.Floor(y);
     double a=x-i,b=y-j;
     a=a*a*(3-2*a);b=b*b*(3-2*b);
     return (1-b)*((1-a)*Noise(i,j)+a*Noise(i+1,j))+b*((1-a)*Noise(i,j+1)+a*Noise(i+1,j+1));
   }
   // Bend a mottled star field around the shadow. The strongest shear is
   // near the horizon, where points stretch out into narrow blue arcs.
   internal static BitmapSource Disk(){
     return Pixels(512,512,delegate(int x,int y){
       double u=(x-255.5)/192,v=(y-255.5)/179;
       double r=Math.Sqrt(u*u+v*v);
       if(r>=1.31)return 0;
       if(r<.272)return unchecked((int)0xff000002);
       double a=Math.Atan2(v,u);
       double angle=a-1.58/(r-.112);
       double dx=r*Math.Cos(angle),dy=r*Math.Sin(angle);
       double cloud=Cloud(dx*6,dy*6)*.48+Cloud(dx*16,dy*16)*.27+
         Cloud(dx*39,dy*39)*.16+Cloud(dx*92,dy*92)*.09;
       double dust=Cloud(dx*3-14,dy*4+8)*.66+Cloud(dx*9-3,dy*8)*.34;
       double ring=.66+.09*Math.Cos(2*a+1.7)+.06*Math.Cos(3*a);
       double band=Math.Exp(-Sq((r-ring)/.31));
       double span=Math.Min(1,(1.31-r)*3.4)*Math.Min(1,(r-.272)*6);
       double ray=.16*Math.Sin(216*r+5*a)+.08*Math.Sin(470*r+3*a);
       double fog=span*(.17+band*.83)*(.44+.88*cloud+ray*Math.Exp(-Sq((r-.42)/.19)));
       double strength=fog*Math.Max(.09,cloud*1.75-.16)*(.22+1.1*dust);
       double sparks=Noise(x,y);
       double star=span*(.24+band*.86)*Math.Pow(sparks,62)*(.84+cloud);
       double red=118*strength+star*250;
       double green=144*strength+star*242;
       double blue=255*strength+star*220+55*fog;
       int rgb=(int)Math.Min(255,red)<<16|(int)Math.Min(255,green)<<8|(int)Math.Min(255,blue);
       return Clear(rgb,(int)(255*Math.Max(0,Math.Min(1,(1.31-r)*2.4))));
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
       int guest=GuestIndex(orbit);
       if((guest==6||guest==9||guest==10||guest==11)&&start<Arrival(orbit)+24000&&start+13000>Arrival(orbit))start=Arrival(orbit)+26000;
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
           double age=Start(n)+2200+j*1000+LaneOffset(i);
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
     internal bool CapturedBefore(int id,long pass,double time){return Has(id,pass)&&caught[id].Start<=time;}
     static double Twist(double t){return t*(1.15+t*(3.3+4.45*t));}
     static double Radius(double t){return Math.Max(0,1-.43*t-.57*t*t);}
     static Point Stream(double q,double a,double radius){
       double theta=a+Twist(q),d=radius*Radius(q);
       return new Point(Math.Cos(theta)*d,Math.Sin(theta)*d);
     }
     internal void Paint(DrawingContext g){
       if(Open<=0)return;
       double s=R*Open/192;
       g.PushTransform(new TranslateTransform(X,Y));
       g.PushTransform(new RotateTransform(-23+Age*.008));
       g.PushTransform(new ScaleTransform(s,s));
       Sprite(g,disk,0,0,1);
       // Distant pinpricks become short curved streaks, then fade into
       // the shadow. Use the same accelerating orbit as the falling eggs.
       for(int i=0;i<166;i++){
         double q=(Age*(.00016+.00014*Rand(i,cycle,881))+Rand(i,cycle,882))%1;
         if(q>.87)continue;
         double a=i*2.4,r=158+86*Rand(i,cycle,883);
         double alpha=Smooth(q*7)*Smooth((r*Radius(q)-51)/31);
         if(alpha<.03)continue;
         double size=.72+2*Rand(i,cycle,884);
         int tint=i%7==0?2:i%3==0?0:1;
         int count=i%3==0?7:1;
         for(int j=count-1;j>=0;j--){
           Point p=Stream(q-j*.0038,a,r);
           var brush=Light[tint,(int)(alpha*(31-j*4))];
           double length=size*(j==0?1.1:.77);
           g.DrawRectangle(brush,null,new Rect(p.X-length*.5,p.Y-length*.5,length,length));
           if(j==0&&size>2.5){
             var dim=Light[tint,(int)(alpha*9)];
             g.DrawRectangle(dim,null,new Rect(p.X-6,p.Y-.7,12,1.4));
             g.DrawRectangle(dim,null,new Rect(p.X-.7,p.Y-6,1.4,12));
           }
         }
       }
       g.Pop();g.Pop();g.Pop();
     }
     internal void Star(ref double x,ref double y,ref double size){
       double dx=x-X,dy=y-Y,r=Math.Sqrt(dx*dx+dy*dy);
       if(r>=R||Open<=0)return;
       if(Age>9850){size*=1-Open;return;}
       double q=Math.Max(0,Math.Min(1,(Age-600*r/R)/(2200+4300*r/R)));
       Point p=Stream(q,Math.Atan2(dy,dx),r);
       double weight=Open*Smooth(8*(1-r/R));
       x+=weight*(p.X-dx);y+=weight*(p.Y-dy);
       double range=Math.Sqrt((x-X)*(x-X)+(y-Y)*(y-Y));
       size*=(1-weight*q)*Smooth((range/R-.26*Open)*13);
     }
     internal bool Swallow(DrawingContext g,int id,long pass,double x,double y,double scale=0,int family=0,double dir=-1,int look=0){
       Catch item;
       if(!caught.TryGetValue(id,out item)||item.Pass!=pass){
         if(Age<750||Age>(id==301?9350:8750)||Open<=0)return false;
         double dx=x-X,dy=y-Y;
         if(dx*dx+dy*dy>R*R*Open*Open)return false;
         item=new Catch{Start=Now,X=dx,Y=dy,Pass=pass};caught[id]=item;
         if(scale>0)Eggs++;
       }
       double t=(Now-item.Start)/1460;
       if(scale>0&&t<1.32){
         // The skin fractures under tension. Shell halves and viscous beads
         // keep their angular momentum on different, delayed inward arcs.
         if(t<.4){
           Point p=Inward(item,t,0,0);
           g.PushTransform(new RotateTransform(220*t,p.X,p.Y));
           Bird(g,Shell(0,t>=.18,id%12,ShellKind(id,pass)),p.X,p.Y,scale*(1-.51*t),dir,Beat(Now,id,family),0,0,family,look<=3?look:0,Now);
           g.Pop();
         }else{
           for(int i=0;i<18;i++){
             double q=t-(i<4?0:(i-4)*.021);
             if(q<.4||q>=1)continue;
             double side=i%2==0?1:-1;
             Point p=Inward(item,q,side*(i<4?.38:.12),side*scale*(i<4?22:8));
             double k=scale*(1-q)*1.13;
             if(i<4){
               var part=i<2?(i==0?A.Left[ShellKind(id,pass)]:A.Right[ShellKind(id,pass)]):A.Wing[family*32+8];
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
       double a=Twist(q)+delta*Math.Sin(Math.PI*Math.Max(0,q-.4));
       double d=Radius(q),b=extra*Math.Sin(Math.PI*Math.Max(0,q-.4)/.6);
       return new Point(X+d*(item.X*Math.Cos(a)-item.Y*Math.Sin(a))+b,Y+d*(item.X*Math.Sin(a)+item.Y*Math.Cos(a))-b*.5);
     }
     // Remember where a meteor met the pull. Its tail samples earlier
     // positions, including the straight incoming path before capture.
     internal bool MeteorPoint(long pass,double lag,double vx,double vy,out Point point,out double remaining){
       point=new Point();remaining=0;
       if(!Has(301,pass))return false;
       var item=caught[301];
       double q=(Now-item.Start-lag)/1540;
       remaining=Radius(Math.Max(0,q));
       point=Inward(item,Math.Max(0,q),0,0);
       if(q<.16){
         double blend=Smooth(q/.16);
         point.X+=(X+item.X+vx*q*1540-point.X)*(1-blend);
         point.Y+=(Y+item.Y+vy*q*1540-point.Y)*(1-blend);
       }
       return true;
     }
     // Draw a captured visitor with all of its attached details intact.
     internal bool Bend(DrawingContext g,int id,long pass,double x,double y,out bool pushed){
       pushed=false;
       if(!Swallow(g,id,pass,x,y))return false;
       var item=caught[id];double t=(Now-item.Start)/1450;
       if(t>=1)return true;
       Point p=Inward(item,t,0,0);
       var transform=Matrix.Identity;
       transform.Translate(-x,-y);transform.Scale(Radius(t),Radius(t));
       transform.Rotate(280*t*t);transform.Translate(p.X,p.Y);
       g.PushTransform(new MatrixTransform(transform));pushed=true;return false;
     }
   }
   readonly Gravity gravity=new Gravity();
   internal static void HoleExample(DrawingContext g,double w,double h,double ms,Gravity field,Options opt){
     field.Begin(w,h,ms,1,opt,true);
     field.Paint(g);
     if(opt.Night)Sky(g,w,h,ms,field);
     if(opt.Stars)Meteor(g,w,h,ms,field,true);
     double unit=Math.Min(h/540,w/1000);
     for(int i=0;i<5;i++){
       double dir=(i%2==0?-1:1);
       double x=w*.5+dir*(ms-2600-1740*i)*w/6500,y=h*new[]{.44,.75,.58,.38,.19}[i];
       bool bent=false;
       if(i==3){
         if(field.Bend(g,400,0,x,y,out bent))continue;
         g.PushTransform(new TranslateTransform(x,y));
         g.PushTransform(new ScaleTransform(unit*.47,unit*.47));
         Sprite(g,A.Guests[1],0,0,1);
         Reflect(g,Math.Max(0,Math.Min(1,(ms-4200)/4500)),ms*.001,opt.Holidays&&DateTime.Now.Month==12);
         g.Pop();g.Pop();
         if(bent)g.Pop();
       }else if(!field.Swallow(g,i,0,x,y,unit*.59,i,dir)){
         Bird(g,A.Whole,x,y,unit*.59,dir,Beat(ms,i,i),0,0,i);
       }
     }
   }
 }
}
