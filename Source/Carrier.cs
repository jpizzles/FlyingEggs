using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using P=System.Windows.Point;

namespace FlyingEggs {
 internal sealed partial class Art {
   // Concentric service decks seen in steep perspective. Sector-local panel
   // seams and light strips stay fixed on the hull as it moves overhead.
   internal static BitmapSource Carrier(){
     return Pixels(2880,720,delegate(int x,int y){
       double u=(x-1440)/2020.0,v=(y-385)/(y<385?595.0:316.0);
       double r=Math.Sqrt(u*u+v*v);
       if(r>1)return 0;
       double theta=Math.Atan2(v,u)/Math.PI+1;
       double spoke=theta*12,edge=Math.Abs(spoke-Math.Round(spoke));
       int row=(int)(r*98),count=24+row*9;
       double cell=theta*count+Noise(row,3)*40;
       int panel=(int)cell;
       double grain=Noise(x,y),metal=Noise(panel,row);
       double a=.16+.31*metal+.17*grain-.13*v+.16*(1-r);
       if(cell%1<.11||r*98%1<.12)a*=.4;
       if(cell%1>.88||r*98%1>.88)a+=.19;
       if(row%8==0)a*=.44;
       if(row%8==1)a+=.16;
       if(edge<.057){
         a=.15+.12*grain+.23*metal;
         if(edge<.008||edge>.049)a+=.37;
         if(edge>.023&&edge<.03)a*=.27;
       }
       if(r>.96)a=.18+.39*grain+(r>.992?.52:0);
       if(r<.26){
         a=.14+.15*grain;
         if(r>.244||r<.226)a+=.34;
         if(r<.223)a=.39+.22*grain+.21*Math.Cos(spoke*6.283);
         if(edge<.04||r<.114)a*=.42;
         if(Math.Abs(r-.19)<.009||Math.Abs(r-.123)<.007)a+=.28;
         if(r<.08)a=.06+.1*grain;
       }
       if(r>.28&&metal>.955&&grain>.61)return metal>.985?unchecked((int)0xffc6faff):unchecked((int)0xff659fdf);
       double rim=Math.Max(0,v)*Math.Pow(r,4);
       int red=(int)(99*a+rim*19),green=(int)(130*a+rim*44),blue=(int)(191*a+rim*61);
       return unchecked((int)0xff000000)|(red<<16)|(green<<8)|Math.Min(255,blue);
     },null);
   }
 }
 internal sealed partial class Flight {
   internal partial struct HuntPass {
     static class Reactor {
       internal static readonly BitmapSource Hull=Art.Carrier();
       internal static readonly Brush Glow=LensGradient(0xffffffff,0xee8effff,0x8639cfff,0x44165dfc,0x00174bab);
     }
     double Deck {get{return h*.328;}}
     double Entry {get{return Ease((Age+10.8)/4.84)*(1-Ease((Age-2.83)/4.66));}}
     double Port {get{return (Entry-1)*Deck+Deck*385/720;}}
     void Hull(DrawingContext g){
       double t=Age,entry=Entry;
       if(entry<=0)return;
       double y=Port;
       g.DrawImage(Reactor.Hull,new Rect(-w*.02,y-385*Deck/720,w*1.04,Deck));
       double power=Ease((t+5.4)/3.84)*(1-Ease((t-.19)/1.52));
       double pulse=.94+.06*Math.Sin(11*t);
       double x=w*.5;
       var origin=new P(x,y);
       g.DrawEllipse(Reactor.Glow,null,origin,w*(.015+power*.23),h*(.012+power*.21)*pulse);
       for(int i=0;i<40;i++){
         double a=i*Math.PI/20;
         double s=unit*(1.7+1.6*Math.Cos(i*2+t*4));
         var p=new P(x+w*.172*Math.Cos(a),y+Deck*.104*Math.Sin(a));
         g.DrawEllipse(Brushes.LightCyan,null,p,s,s*.62);
       }
       for(int i=0;i<12;i++){
         double a=i*Math.PI/6;
         var d=new Vector(w*.145*Math.Cos(a),Deck*.089*Math.Sin(a));
         var end=origin+d;
         g.DrawLine(new Pen(Brushes.MidnightBlue,unit*4),origin,end);
         if(power<=0)continue;
         g.DrawLine(new Pen(Tint(Brushes.DeepSkyBlue,power),unit*2),origin,end);
         double q=1-(t+12+i*.074)%1;
         g.DrawLine(new Pen(Tint(Brushes.LightCyan,power),unit*3),origin+d*Math.Max(0,q-.19),origin+d*q);
       }
       if(power<=0)return;
       g.DrawEllipse(Reactor.Glow,null,origin,w*.12*power,h*.084*power);
       g.DrawEllipse(Brushes.Azure,null,origin,w*.022*power*pulse,h*.014*power*pulse);
       for(int i=0;i<45;i++){
         double a=i*2.4+t*.63,r=(t+14+i*.214)%1;
         var d=new Vector(Math.Cos(a)*w*.22,Math.Sin(a)*h*.18);
         g.DrawLine(new Pen(Tint(Brushes.Cyan,(1-r)*power),unit*(2-r)),origin+d*r*r,origin+d*(r*r+.017));
       }
     }
     void Cannon(DrawingContext g,Reservoir lake,double bottom){
       double t=Age,x=w*.5;
       if(t<0||t>4.1)return;
       double fade=1-Ease((t-.27)/.67);
       if(fade>0){
         var start=new P(x,Port);
         var end=new P(x,alt+(bottom-alt)*Ease(t/.074));
         g.PushOpacity(fade);
         var glow=new LinearGradientBrush();
         glow.StartPoint=new P(0,.5);glow.EndPoint=new P(1,.5);
         glow.GradientStops.Add(new GradientStop(Colors.Transparent,0));
         glow.GradientStops.Add(new GradientStop(Colors.DodgerBlue,.43));
         glow.GradientStops.Add(new GradientStop(Colors.White,.5));
         glow.GradientStops.Add(new GradientStop(Colors.DodgerBlue,.57));
         glow.GradientStops.Add(new GradientStop(Colors.Transparent,1));
         g.DrawRectangle(glow,null,new Rect(x-unit*71,Port,142*unit,end.Y-Port));
         for(int i=2;i<4;i++){
           Brush b=i==2?Brushes.Cyan:Brushes.White;
           g.DrawLine(new Pen(b,unit*(i==2?24:14)*(.94+.06*Math.Cos(92*t))),start,end);
         }
         for(int sign=-1;sign<=1;sign+=2){
           P previous=start;
           for(int j=1;j<=30;j++){
             double f=j/30.0;
             double jitter=10*Math.Sin(56*f+49*t)+6*Math.Sin(114*f-80*t);
             P next=Mix(start,end,f)+new Vector(sign*unit*(22+jitter)*Math.Sin(f*Math.PI),0);
             g.DrawLine(new Pen(Brushes.AliceBlue,1.6*unit),previous,next);
             previous=next;
           }
         }
         for(int i=0;i<8;i++){
           double z=(i*.125+t*2.7)%1;
           g.DrawEllipse(null,new Pen(Brushes.LightCyan,unit*2),Mix(start,end,z),unit*(15+z*23),unit*(3+z*5));
         }
         g.DrawEllipse(Reactor.Glow,null,start,w*.13,h*.1);
         g.DrawEllipse(Reactor.Glow,null,end,w*.18,h*.18);
         g.Pop();
       }
       Break(g,x,alt,0,scale*4,h,t,Crossing,0,10,bottom,lake,dir,Beat(time-t*1000,3,family),true,true);
       Detonation(g,new P(x,alt),t,h,Crossing);
       // Pressure propagates out from the strike. Each wave disturbs the
       // local surface once, even if the display skips an animation frame.
       for(int i=-4;i<=4;i++){
         double delay=i==0?0:Math.Abs(i)*.097+.061*Rand(i,Crossing,955);
         double f=t-.074-delay;
         if(f<0||f>1.95)continue;
         double px=x+i*w*(.088+.016*Rand(i,Crossing,956)),force=(1-Math.Abs(i)*.143)*(.8+.2*Rand(i,Crossing,957));
         if(lake!=null)lake.Shock(i+4,Crossing,px,f,force);
         Land(g,px,bottom,f,unit*13*force,Math.Sign(i),Crossing*11+i,lake);
       }
     }
   }
 }
}
