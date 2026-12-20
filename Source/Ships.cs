using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;
using P=System.Windows.Point;

namespace FlyingEggs {
 internal sealed partial class Art {
   static BitmapSource BattleStation(){
     var steel=Colors("101222 181c31 23283c 32394e 434d64 515e76 66738c 7c8ba3 95a2b8 abb8ce d2dbe5 e6ecfc");
     return Pixels(184,184,delegate(int x,int y){
       double u=(x-92)/86.0,v=(y-92)/86.0,r=u*u+v*v;
       if(r>1)return 0;
       double z=Math.Sqrt(1-r),lon=Math.Atan2(u,z)*86,lat=Math.Asin(v)*86;
       double lit=.24+.46*z-.30*u-.42*v;
       int sx=(int)(lon+150),sy=(int)(lat+150);
       double plate=Noise((sx+sy/7*13)/11,sy/7);
       double tone=lit+.21*(plate-.65)+.16*(Noise(sx/4,sy/2)-.48);
       if(sy%14==0||sx%34==0)tone-=.14;
       if(sy%21==3||sy%17==1)tone-=.08;
       if(r>.94)tone+=.25;
       if(r>.979)tone=.45+.34*(1-v);
       if(Noise(sx/2,sy)>.977)return C(0xffedbe).ToArgb();
       if(Math.Abs(v)<.038)tone=Math.Abs(v)<.025?.05:.83;
       if(Math.Abs(v)<.01&&Noise(sx/2,sy)>.46)return C(0xffd59c).ToArgb();
       double a=(x-61)/27.0,b=(y-60)/25.0,d=Math.Sqrt(a*a+b*b-.38*a*b);
       if(d<1.1){
         tone=d>1?.92:d>.91?.14:d<.16?.06:.35+.31*a+.32*b+.08*Math.Cos(d*27);
         if(d<.9&&Math.Cos(12*Math.Atan2(b,a))>.94)tone-=.13;
       }
       return Pick(steel,tone);
     },null);
   }
   static BitmapSource Starship(){
     return Pixels(292,146,null,delegate(Graphics g){
       // Twin nacelles at different depths, raised pylons, elliptical saucer.
       for(int j=0;j<2;j++){
         int dx=j*29,dy=j*17;
         Poly(g,ink,119+dx,98,190+dx,16+dy,216+dx,16+dy,149+dx,100);
         Stroke(g,mid,10,133+dx,95,197+dx,23+dy);
         Stroke(g,white,2,126+dx,95,189+dx,24+dy);
         Poly(g,ink,139+dx,9+dy,246+dx,12+dy,256+dx,21+dy,243+dx,31+dy,137+dx,33+dy,127+dx,21+dy);
         Box(g,shadow,139+dx,11+dy,105,18);
         Box(g,mid,141+dx,11+dy,103,8);Box(g,white,142+dx,11+dy,100,3);
         Box(g,0x124984,155+dx,20+dy,85,7);Box(g,0x58e3ff,156+dx,20+dy,82,3);
         for(int k=163;k<238;k+=8)Box(g,0x2da2eb,k+dx,20+dy,2,6);
         Orb(g,ink,126+dx,9+dy,23,24);Orb(g,0xbb3023,128+dx,10+dy,18,20);
         Orb(g,0xff7530,128+dx,12+dy,14,14);Orb(g,0xffda75,129+dx,13+dy,9,7);
       }
       Poly(g,ink,48,66,82,62,142,98,103,111);
       Stroke(g,mid,15,64,67,112,102);Stroke(g,white,3,52,66,100,103);
       Poly(g,ink,84,96,116,80,179,82,233,94,177,115,145,121,90,121);
       Poly(g,shadow,88,96,117,82,177,84,224,94,174,112,138,119,92,118);
       Poly(g,mid,87,100,120,82,176,85,218,93,167,104);
       Stroke(g,white,3,105,90,155,86,194,91);
       Stroke(g,0x993b3b,3,129,102,182,99);
       Orb(g,ink,78,87,37,41);Orb(g,mid,81,88,30,37);
       Orb(g,0x553141,80,92,23,28);Orb(g,0xf18743,81,94,18,23);
       Orb(g,0xffd680,84,98,12,14);Orb(g,white,87,102,5,7);
       Orb(g,ink,4,38,141,42);Orb(g,shadow,6,41,137,37);
       Orb(g,mid,6,35,136,34);Orb(g,white,9,36,126,27);
       Orb(g,shadow,22,39,100,22);Orb(g,mid,24,40,96,19);
       Orb(g,white,35,41,75,16);
       for(int i=0;i<28;i++){
         double a=i*Math.PI/14;
         Stroke(g,shadow,1,72+(int)(30*Math.Cos(a)),49+(int)(6*Math.Sin(a)),72+(int)(57*Math.Cos(a)),49+(int)(11*Math.Sin(a)));
       }
       Orb(g,shadow,49,39,46,16);Orb(g,white,50,37,42,14);Orb(g,mid,60,34,22,12);Orb(g,white,61,33,18,8);
       for(int x=17;x<132;x+=5)Box(g,x%4==0?ink:0xffec94,x,68-(x-74)*(x-74)/530,3,2);
       for(int x=116;x<179;x+=6)Box(g,0xffe598,x,93,3,2);
     });
   }
 }
 internal sealed partial class Flight {
   static void Beacons(M.DrawingContext g,int id,double sec){
     for(int i=0;i<16;i++){
       double x=id==6?i*10-75:i<8?-120+i*14:15+(i-8)*14;
       double y=id==6?0:i<8?-4-(x+72)*(x+72)/530:-44;
       Signal(g,x,y,i%3==0?M.Brushes.Orange:M.Brushes.LightCyan,Pulse(sec,1.5+i%3*.35,i*.27));
     }
     if(id==7){
       Signal(g,-139,-17,M.Brushes.Red,Pulse(sec,1,0));
       Signal(g,-11,-16,M.Brushes.SpringGreen,Pulse(sec,1,.5));
       Signal(g,130,-36,M.Brushes.AliceBlue,Pulse(sec,1.45,.1));
       Signal(g,-75,-36,M.Brushes.White,Pulse(sec,1.3,.4));
       for(int j=0;j<2;j++)Signal(g,-13+j*29,-54+j*17,M.Brushes.OrangeRed,.55+.38*Math.Sin(7*sec+j));
     }
   }
   static void Warp(M.DrawingContext g,double t,double distance){
     double power=Math.Min(1,1+t/.38)*Math.Min(1,(.82-t)/.45);
     if(power<=0)return;
     g.PushOpacity(power);
     // Two nacelle trails anchored at the point of departure.
     for(int j=0;j<2;j++){
       double x=108+j*29,y=-52+j*17;
       double length=25+distance+power*45;
       double front=x;
       if(t>.4){front+=(distance+52)*(t-.4)/.42;length=Math.Max(1,25+distance+power*45-(front-x));}
       var beam=new M.LinearGradientBrush(M.Colors.DeepSkyBlue,M.Color.FromArgb(0,32,71,240),0);
       g.DrawRectangle(beam,null,new System.Windows.Rect(front,y-5,length,10));
       g.DrawRectangle(M.Brushes.LightCyan,null,new System.Windows.Rect(front,y-1,length*.85,2));
       if(t<.4)Signal(g,x,y,M.Brushes.Cyan,power);
     }
     if(t>0){
       double size=Math.Pow(Math.Sin(t/.82*Math.PI),2);
       g.PushTransform(new M.TranslateTransform(distance-25,-35));
       g.DrawEllipse(M.Brushes.Cyan,null,new P(0,0),7*size,7*size);
       g.DrawEllipse(M.Brushes.White,null,new P(0,0),2*size,55*size);
       g.DrawEllipse(M.Brushes.White,null,new P(0,0),100*size,1.8*size);
       g.Pop();
     }
     g.Pop();
   }
   static void Laser(M.DrawingContext g,P a,P b,double scale,double power){
     g.DrawLine(new M.Pen(Tint(M.Brushes.Lime,.22*power),scale*12),a,b);
     g.DrawLine(new M.Pen(Tint(M.Brushes.Lime,.92*power),scale*5),a,b);
     g.DrawLine(new M.Pen(Tint(M.Brushes.White,power),scale*1.9),a,b);
   }
   internal static void Strike(M.DrawingContext g,double w,double h,double t,double x,double y,double scale,double angle,long pass,bool demo,Reservoir lake,double floor){
     double dt=(t-.565)*(demo?5.2:23.5);
     double px=w*.315,py=h*.54,span=scale*(demo?.58:.78);
     double approach=(w*.315+span*170)/(demo?2.92:6);
     if(dt<0&&dt>-(demo?3:6)){
       int family=WingStyle(8,pass);
       Bird(g,A.Whole,px+dt*approach,py-dt*h*.026,span,1,Beat(8000+dt*1000,8,family),0,0,family);
     }
     double rad=angle*Math.PI/180;
     var source=new P(x+scale*(-31*Math.Cos(rad)+32*Math.Sin(rad)),y+scale*(-31*Math.Sin(rad)-32*Math.Cos(rad)));
     if(dt>-.91&&dt<.22){
       P focus=new P(source.X-46*scale,source.Y+20*scale);
       double power=Math.Min(1,Math.Min(1+dt/.91,(.22-dt)*7));
       if(dt>-.085) Laser(g,focus,new P(px,py),scale,power);
       else{
         double ex=px+dt*approach,ey=py-dt*h*.026;
         for(int j=0;j<4;j++){
           double a=j*Math.PI/2+dt*1.25;
           P a1=new P(ex+span*85*Math.Cos(a),ey+span*85*Math.Sin(a));
           P a2=new P(ex+span*85*Math.Cos(a+.77),ey+span*85*Math.Sin(a+.77));
           g.DrawLine(new M.Pen(Tint(M.Brushes.Lime,power),2*scale),a1,a2);
         }
       }
       for(int j=0;j<8;j++){
         double a=j*Math.PI/4;
         Laser(g,new P(source.X+scale*21*Math.Cos(a),source.Y+scale*20*Math.Sin(a)),focus,scale*.43,power);
       }
     }
     if(dt<0||dt>4)return;
     double k=Math.Min(h/160,span*5.2);
     Break(g,px,py,0,k,h,dt,pass,0,10,floor,lake,1,9,true);
     if(dt<.73){
       double q=dt/.73,fade=(1-q)*(1-q);
       g.DrawEllipse(null,new M.Pen(Tint(M.Brushes.Gold,fade),7*scale),new P(px,py),h*.39*Math.Sqrt(q),h*.39*Math.Sqrt(q));
       for(int j=0;j<34;j++){
         double a=j*2.4,r=h*(.09+.28*Rand(j,pass,931))*Math.Sqrt(q);
         P p=new P(px+r*Math.Cos(a),py+r*Math.Sin(a));
         double size=(.035+.09*Rand(j,pass,930))*h*fade;
         g.DrawEllipse(Tint(j%3==0?M.Brushes.OrangeRed:M.Brushes.Gold,fade),null,p,size,size);
         g.DrawEllipse(Tint(M.Brushes.LemonChiffon,fade),null,p,size*.56,size*.56);
       }
     }
   }
 }
}
