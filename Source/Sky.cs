using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal sealed partial class Flight {
   internal static int WingStyle(int i,long pass){return (int)(((uint)Seed+i*5L+pass*7)%Art.Families);}
   static void FeatherLayer(DrawingContext g,int index,bool far,double x,double y,double alpha){
     var bmp=far?A.Far[index]:A.Wing[index];
     Sprite(g,bmp,x-20+A.OriginX[index]+bmp.PixelWidth*.5,y-150+A.OriginY[index]+bmp.PixelHeight*.5,1,alpha);
   }
   static RadialGradientBrush LensGradient(params uint[] colors){
     var brush=new RadialGradientBrush();
     for(int i=0;i<colors.Length;i++){
       uint c=colors[i];
       brush.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c),i/(colors.Length-1.0)));
     }
     brush.Freeze();return brush;
   }
   static readonly Brush Emerald=LensGradient(0xff56c442,0xff156433,0xff12391e,0xff061b0a);
   static readonly Brush Lime=LensGradient(0xffffffcf,0xffc6ff3b,0xff62ee02,0xff3fba08,0xff8eff22,0xff296406);
   static readonly Brush Spill=LensGradient(0xb0acff2c,0x736dff00,0x324dff00,0x1053ff08,0x0042ff00);
   static void Optic(DrawingContext g,double time){
     var center=new Point(-43,-8);
     double light=.5+.5*Math.Cos(time*Math.PI/1200);
     g.DrawEllipse(Emerald,null,center,9,12);
     g.PushOpacity(light);
     g.DrawEllipse(Spill,null,center,27,32);
     g.DrawEllipse(Lime,null,center,9,12);
     g.DrawEllipse(Brushes.LightYellow,null,center,2.7,3.5);
     g.Pop();
     g.DrawEllipse(Brushes.Honeydew,null,new Point(-46,-14),1.25,1.8);
   }
   internal static void Bird(DrawingContext g,BitmapSource body,double x,double y,double scale,double course,int beat,double pop=0,int shade=0,int family=0,int look=0,double time=0,double alpha=1,int garland=0){
     beat+=family*32;
     bool machine=body==A.Machine||body==A.Modern||body==A.Four||body==A.Rusty||body==A.RustyModern;
     g.PushTransform(new TranslateTransform(x,y));
     g.PushTransform(new ScaleTransform(-course*scale,scale));
     // Far wing below the body layer. The nearer wing crosses the shell.
     g.PushTransform(new ScaleTransform(-.77,.88));
     FeatherLayer(g,beat,true,body==A.Four?49:machine?35:19,-25,alpha);
     g.Pop();
     Sprite(g,body,0,0,1,alpha);
     if(family==Art.Mechanical){
       Sprite(g,A.Implant,0,0,.5);
       Optic(g,time);
     }
     if(machine&&garland!=0)Sprite(g,Art.LightString(body==A.Four,garland,time),0,0,1,alpha);
     if(machine && pop>0){
       if(body==A.Four)g.PushTransform(new TranslateTransform(5,-2));
       g.PushTransform(new RotateTransform(-17,-6,-34));
       g.PushTransform(new ScaleTransform(1,.88,-6,-34));
       g.PushClip(new RectangleGeometry(new Rect(-64,-220,116,187)));
       Sprite(g,A.Toast[shade],-6,8-145*pop,.57);
       g.Pop();g.Pop();g.Pop();
       if(body==A.Four)g.Pop();
     }
     if(look>=1&&look<=3)Hat(g,look,time);
     FeatherLayer(g,beat,false,body==A.Four?43:machine?26:look==4||look==5?25:12,machine?7:look==4||look==5?12:2,alpha);
     g.Pop();g.Pop();
   }
   internal static readonly int[] Cycle={775,230,730,1180,265,615,212,1120,925,530,1080,475,1390,158,358,920,284,425,735};
   internal static int Beat(double time,int i,int family){
     double turns=time/(Cycle[family]*(.95+.1*Rand(i,0,84)))+i*.403;
     if(family==3||family==7||family==8)turns-=.087*Math.Sin(turns*2*Math.PI);
     // Glide with the wing extended after a burst. Compress the pause
     // out of the motion clock so neither end of the glide jumps a frame.
     if(family==10||family==11||family==12||family==17){
       int beats=family==10?3:family==11?5:family==12?2:7;
       double glide=family==12?2.5:family==10?1.24:family==11?1.6:.46;
       double t=turns%(beats+glide);
       turns=.25+Math.Min(t,beats);
     }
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
     double launchAge=field==null?0:field.Age-t*1050;
     bool aimed=preview||field!=null&&launchAge>=580&&launchAge<8680;
     // Leave an occasional quiet interval, except during a gravity event.
     if(!aimed&&!captured&&pass%8==5)return;
     bool far=!preview&&pass%4==2;
     double k=Math.Max(.65,Math.Min(w/900,h/520))*(far?.42:1);
     double distance=Math.Min(.54*w,h*.96)*(far?.44:1);
     double dx=dir*distance,dy=h*(.14+.17*Rand(6,pass,94))*(far?.44:1);
     double x=w*.5+(.5-Rand(4,pass,94))*(w-distance)*.76+(t-.5)*dx;
     double y=h*(.08+Rand(3,pass,94)*.55)+t*dy;
     if(aimed){
       dx=h*(far?.75:1.15);dy=h*(far?.25:.4);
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
   internal static int DeepCount(Options o){return Math.Max(0,(o.Count-6)/3);}
   static void Distance(DrawingContext g,double w,double h,double time,double unit,Options o,int season,Gravity field,bool deep=false){
     int count=deep?DeepCount(o):Math.Max(0,o.Count-8)-DeepCount(o);
     for(int j=0;j<count;j++){
       int i=(deep?500:20)+j;
       double period=(deep?38700:18500)+Rand(i,0,52)*12900,age=time+period*(j+.74*Rand(i,0,34))/count;
       long pass=(long)(age/period);
       double u=age/period-pass,dir=Dir(i,o.Direction);
       double x=X(w,unit*30,dir,u),y=h*(.06+(j%4+.15+Rand(i,pass,59)*.7)*.22);
       if(o.Angles)y+=h*(u-.5)*(Rand(i,pass,23)-.5)*.24;
       double scale=unit*(deep?.042+.020*Rand(i,pass,39):.086+.075*Rand(i,pass,39));
       if(deep||j%2==0){
         bool cracked=o.Cracked&&Rand(i,pass,711)<.33;
         int look=Costume(season,i,pass,cracked),family=WingStyle(i,pass);
         if(field!=null&&field.Swallow(g,i,pass,x,y,scale,family,dir,look))continue;
         Bird(g,Shell(look,cracked,(int)((i+pass*5)%12),ShellKind(i,pass)),x,y,scale,dir,Beat(time,i,family),0,0,family,look,time,deep?.68:1);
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
     if(o.Style==3||o.Style==2&&pass%4==3)return A.Four;
     bool modern=o.Style==1||o.Style==2&&pass%2==1;
     if(pass%3==2)return modern?A.RustyModern:A.Rusty;
     return modern?A.Modern:A.Machine;
   }
   // Choose a launch once per crossing. Some toasters don't eject a slice.
   internal static double Launch(long pass){
     if(Rand(13,pass,641)<.30)return double.PositiveInfinity;
     return 4640+Rand(13,pass,642)*3230;
   }
   internal static void Visitor(DrawingContext g,double w,double h,double time,double unit,Options o,Gravity field=null,Reservoir lake=null,int season=0){
     if(!o.Toasters)return;
     long pass=(long)(time/43000);
     double t=time%43000;
     if(t>=13500)return;
     double dir=Dir(13,o.Direction),u=t/13500;
     double x=X(w,45*unit,dir,u),y=h*(.28+.44*Rand(2,pass,89)+(o.Angles?.21*(u-.5):0));
     double launch=Launch(pass),age=(t-launch)/1000;
     double pop=age<0?.64*Math.Max(0,1+age/.22):0;
     bool bent=false;
     int shade=o.Char(0,pass)?2:1,family=WingStyle(17,pass);
     var model=Model(o,pass);
     if(model==A.Four&&(family==1||family==4||family==6))family=8;
     bool gone=field!=null&&field.Bend(g,302,pass,x,y,out bent);
     if(!gone){
       double recoil=age>=0&&age<.32?Math.Sin(age*Math.PI/.32)*unit*1.3:0;
       Bird(g,model,x,y+recoil,unit*.245,dir,Beat(time,17,family),pop,shade,family,0,time,1,Garland(season,pass));
       if(bent)g.Pop();
     }
     if(age<0||age>4)return;
     if(field!=null&&field.CapturedBefore(302,pass,launch+pass*43000))return;
     // Continue from the tilted slot in world space, carrying part of
     // the toaster's momentum. The toaster can fly away independently.
     double ox=X(w,45*unit,dir,launch/13500)+dir*(model==A.Four?3.46:4.68)*unit;
     double oy=h*(.28+.44*Rand(2,pass,89)+(o.Angles?.21*(launch/13500-.5):0))-(model==A.Four?19.30:18.81)*unit;
     double kick=unit*(37+Rand(13,pass,644)*8);
     double radius=unit*8.6,a=h*.89;
     double vy=-Math.Min(h*(.50+.18*Rand(13,pass,643)),2*Math.Sqrt(a*Math.Max(0,oy-radius*1.25)));
     double hit=(Math.Sqrt(vy*vy+4*a*Math.Max(0,h-oy-radius))-vy)/(2*a);
     // Allow room for the last bit of drift on narrow screens.
     double room=(dir<0?ox:w-ox)-1.4*radius;
     double vx=dir*Math.Min((w+90*unit)/13.5+kick,Math.Max(0,room)/(hit+.12));
     if(field!=null){
       double px=ox+vx*age,py=oy+age*(vy+a*age);
       if(field.Bend(g,303,pass,px,py,out bent))return;
       if(bent){
         DrawPiece(g,A.Toast[shade],px,py,unit*.14,unit*.123,dir*17,1);
         g.Pop();return;
       }
     }
     if(lake!=null)hit=lake.Impact(200,pass,age,hit,ox,oy,vx,vy,a,radius,0);
     double wet=age-hit;
     double angle=dir*(17+(Rand(13,pass,645)-.5)*220*Math.Min(age,hit));
     if(wet<0||lake==null||lake.Level<=0){
       if(wet<.18)DrawPiece(g,A.Toast[shade],ox+vx*age,oy+age*(vy+a*age),unit*.14,unit*.123,angle,1);
       return;
     }
     if(wet>=1.8)return;
     x=ox+vx*hit;
     Land(g,x,h,wet,unit*1.18,dir,pass,lake);
     x+=vx*.12*(1-Math.Exp(-wet*7));
     double soak=Math.Min(1,wet/1.18);
     double sink=Math.Min(1,wet/1.72);
     double bob=-.39*Math.Sin(13*wet)*Math.Exp(-wet*3);
     y=lake.Surface(x)-radius*(1-.83*(1-Math.Exp(-wet*13))-bob-1.64*sink*sink);
     angle=angle*Math.Exp(-wet*3)+dir*bob*36;
     DrawPiece(g,A.Toast[shade],x,y,unit*.14,unit*.123,angle,1);
     // The stain rises in short uneven steps, regardless of the slice's tilt.
     double line=y+radius*(1-2.35*Math.Sqrt(soak));
     var stain=new StreamGeometry();
     using(var p=stain.Open()){
       p.BeginFigure(new Point(x-2*radius,y+2*radius),true,true);
       for(int i=-16;i<=16;i++)
         p.LineTo(new Point(x+i*radius/8,line-unit*Rand(i,pass,650)),true,false);
       p.LineTo(new Point(x+2*radius,y+2*radius),true,false);
     }
     stain.Freeze();g.PushClip(stain);
     DrawPiece(g,A.Soaked[lake.Green?1:0,shade],x,y,unit*.14,unit*.123,angle,1);
     g.Pop();
   }
 }
}
