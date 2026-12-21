using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal sealed partial class Flight {
   internal static bool Encounter(long pass,int chance){
     // Randomly swap neighbouring slots. Every 100 passes still contain
     // exactly the selected number of crashes, without long unlucky runs.
     long slot=pass^(Rand(11,pass/2,61)<.5?1L:0L);
     return (slot*chance+(uint)Seed%100)%100<chance;
   }
   internal static readonly string[] Titles={"Clean split","High spray","Glancing blow","Soft rupture","Side spill","Shattered rims","Delayed split","Lifted shells","Heavy yolks","Angled break","Full fracture"};
   internal static int CrashIndex(long pass,int chance){
     // Count only actual crashes. Complete pairs preserve the rate exactly.
     long slots=pass&~1L;
     long total=(slots*chance+((uint)Seed%100+100-chance)%100)/100;
     if(pass%2==1&&Encounter(pass-1,chance))total++;
     return (int)((total*5+(uint)Seed%11)%11);
   }
   static void Pair(DrawingContext g,double w,double h,double ms,long pass,double k,Options o,bool crash,bool demo,int sample,Reservoir lake,double bottom,Gravity field=null,int season=0){
     int style=demo?sample:CrashIndex(pass,o.Chance);
     // Plan the approach backwards from tangency. A faster egg overtakes
     // the leader in one-way mode. In two-way mode they meet head on.
     double t=ms*.001-(demo?7.35:7.55+Rand(3,pass,6)*1.2);
     int dir=o.Direction==1?1:-1;
     double meet=w*(.38+.24*Rand(3,pass,7));
     double level=h*(.35+Rand(4,pass,14)*.30);
     if(demo){meet=w*.5;level=h*.44;}
     double carry=o.Direction==2?0:dir*(w+86*k)/11.6;
     for(int j=0;j<2;j++){
       int hat=season==12?Costume(season,j+10,pass,false):0;
       double sign=j==0?-1:1;
       double course=o.Direction==2?-sign:dir;
       bool ahead=course*sign>0;
       double start=course<0?w+43*k:-43*k;
       double end=meet+sign*k*11.5;
       double vx=(end-start)/(ahead?6.8:4.1+Rand(j,pass,9));
       double vy=o.Angles?sign*h*(.017+Rand(j,pass,31)*.028):0;
       double x=end+t*vx, y=level+t*vy;
       if(!crash){
         double u=(ms-j*2250-Rand(j,pass,45)*1150)/(12450+Rand(j,pass,72)*120);
         x=X(w,42*k,course,u);
         y=Alt(j==0?1:7,pass,u,o.Angles)*h;
       }
       if(field!=null){
         bool held=field.Has(10+j,pass);
         if((held||!crash||t<0)&&field.Swallow(g,j+10,pass,x,y,k/4,WingStyle(j+10,pass),course,hat))continue;
         if(crash&&t>=0&&field.Has(11-j,pass)){
           Bird(g,A.Plain[ShellKind(j+10,pass)],x,y,k/4,course,Beat(ms,j+10,WingStyle(j+10,pass)),0,0,WingStyle(j+10,pass),hat,ms);
           continue;
         }
       }
       if(crash&&t>=0){
         Break(g,end,level,carry,k,h,t,pass,j,style,bottom,lake,course,Beat(ms-1000*t,j+10,WingStyle(j+10,pass)));continue;
       }
       if(x< -42*k||x>w+42*k)continue;
       Bird(g,A.Plain[ShellKind(j+10,pass)],x,y,k/4,course,Beat(ms,j+10,WingStyle(j+10,pass)),0,0,WingStyle(j+10,pass),hat,ms);
     }
   }
   // Shell fragments and droplets inherit the pair's incoming motion.
   // Each particle has a single initial impulse, then gravity and contact
   // with the floor. A wet shell skids a little before settling.
   static void DrawPiece(DrawingContext g,BitmapSource image,double x,double y,double w,double h,double angle,double alpha){
     if(alpha<=0)return;
     g.PushTransform(new RotateTransform(angle,x,y));
     g.PushTransform(new ScaleTransform(w,h,x,y));
     Sprite(g,image,x,y,1,alpha);
     g.Pop();g.Pop();
   }
   // A hollow crown rises around the impact, then folds back into the pool.
   // Pin the two roots to the water and let the asymmetric tips spread apart.
   static void Crown(DrawingContext g,double x,double y,double age,double size,double side,long noise,bool green){
     if(age>=.48)return;
     double t=age/.48,rise=Math.Sin(Math.PI*Math.Pow(t,.67))*(1-t*.45);
     var colors=green?Reservoir.SlimeColors:Reservoir.YolkColors;
     for(int j=0;j<2;j++){
       double dir=j==0?-1:1;
       double reach=dir*size*(3+14*(1-Math.Pow(1-t,3)))*(1+.17*side*dir);
       double height=size*(9+8*Rand(j,noise,621))*rise;
       for(int band=0;band<3;band++){
         double dx=reach*(1-.085*band),dy=height*(1-.11*band);
         var crest=new StreamGeometry();
         using(var p=crest.Open()){
           p.BeginFigure(new Point(x,y+size),true,true);
           p.BezierTo(new Point(x+dx*.56,y+size),new Point(x+dx*.60,y-dy*.85),new Point(x+dx,y-dy),true,false);
           p.BezierTo(new Point(x+dx*.84,y-dy*.43),new Point(x+dx*.84,y),new Point(x+dx*1.73,y+size*.45),true,false);
         }
         crest.Freeze();g.DrawGeometry(colors[3-band],null,crest);
       }
       g.DrawEllipse(colors[0],null,new Point(x+reach,y-height),size*.82*rise,size*rise);
     }
   }
   internal static void Land(DrawingContext g,double x,double bottom,double age,double size,double side,long noise,Reservoir lake,bool green=false){
     if(age<0||age>=1.95)return;
     if(lake!=null){bottom=lake.Surface(x);green|=lake.Green;}
     bool wet=lake!=null&&lake.Volume>0;
     double fade=Math.Min(1,(1.95-age)/.83);
     double s=size/4.1,flow=side*size*3*(1-Math.Exp(-age*5));
     var spread=green?A.SlimeSpread:A.Spread;
     if(!wet||age<.46)
       Sprite(g,spread[Math.Min(29,(int)(age*49))],x+flow,bottom-34*s,s,wet?1-age/.46:fade);
     Crown(g,x,bottom,age,size,side,noise,green);
     if(age>.89)return;
     for(int i=0;i<13;i++){
       double q=Rand(i,noise,53),p=Rand(i,noise,83);
       double f=age-.025-.045*p;
       if(f<0)continue;
       double speed=36+q*85,acc=195+39*p;
       double dt=speed/acc,dir=i%2==0?1:-1;
       double xx=x+size*(dir*4+(dir*(23+41*p)+side*10)*Math.Min(f,dt));
       double surface=lake==null?bottom:lake.Surface(xx);
       double vy=2*acc*f-speed,a=.019+.048*Rand(i,noise,88);
       if(f<dt){
         double yy=surface-size*(1.8+speed*f-acc*f*f);
         double stretch=1+Math.Abs(vy)*.004;
         DrawPiece(g,green?A.Slime:A.Bead,xx,yy,size*a/stretch,size*a*stretch,dir*vy*.27,1);
       }else if(f-dt<.20){
         double u=(f-dt)/.20;
         Sprite(g,spread[29],xx,surface-6*size*a,size*a*(.16+.23*u),1-u);
       }
     }
   }
   static readonly int[] Pieces={6,12,5,4,7,14,4,8,11,17,22};
   static readonly double[] SpreadSpeed={.84,1.24,.68,.52,1.1,1.16,.62,1.02,.96,1.28,1.42};
   static readonly double[] LiftSpeed={.78,1.18,.69,.47,.56,.94,.58,1.32,1.06,1.16,1.29};
   static void Break(DrawingContext g,double x,double y,double carry,double k,double h,double t,long pass,int j,int style,double bottom,Reservoir lake,double course,int beat,bool beam=false,bool caught=false){
     double sign=j==0?-1:1;
     int id=caught?3:beam?8:j+10,family=WingStyle(id,pass),kind=ShellKind(id,pass);
     long seed=pass*71+style*23+j;
     double delay=.055+(style==6&&j==1?.16:.04*Rand(j,seed,39));
     double acceleration=h*.87;
     if(t<delay){
       Bird(g,A.Split[kind,(style+j*7)%12],x+carry*t,y+acceleration*t*t,k/4,course,beat,0,0,family);return;
     }
     x+=carry*delay;y+=acceleration*delay*delay;t-=delay;
     if(t>4)return;
     double force=SpreadSpeed[style],lift=LiftSpeed[style];
     if(style==2||style==6){force*=j==0?.57:1.42;lift*=j==0?.67:1.22;}
     int pieces=Pieces[style],spray=8+pieces;
     bool tear=style==10||style==1&&j==1||style==5&&j==0||style==9;
     int end=4+pieces+spray;
     for(int i=0;i<end+(tear?5:0);i++){
       double r=Rand(i,seed,11),p=Rand(i,seed,4),q=Rand(i,seed,65);
       double side=(i&1)==0?-1:1;
       bool wing=i<2,half=i==2||i==3,chip=i>=4&&i<4+pieces;
       bool plume=i>=end,liquid=i>=4+pieces&&!plume,main=i==4+pieces;
       bool large=half&&style!=10&&!(style==9&&j==0);
       double size=k/4,dx=0,dy=0,spin=0,ground=0,tilt=0;
       double ox=x,oy=y,clock=t;
       BitmapSource img;
       if(wing){
         img=tear&&(i==j||style==10)?A.Torn[family]:A.Wing[family*32+beat];
         ox+=side*k*16;dx=side*(23+22*p);dy=-14-22*q;spin=side*(42+62*p);ground=7;
         size*=.88;
       }else if(plume){
         img=A.Loose[family];
         double edge=style==10?side:sign;
         ox+=edge*k*21;oy+=k*(q-.5)*18;
         dx=edge*(32+61*p);dy=-24-58*r;spin=(q-.5)*520;
         size*=.36+.5*r;ground=2;
       }else if(large){
         img=side<0?A.Left[kind]:A.Right[kind];
         dx=sign*33+side*(19+24*r);dy=-18-54*q;
         spin=side*(115+212*p);ground=10;
         if(style==3){dx*=.48;dy=10+12*q;}
         if(style==7){dy-=28;spin*=1.45;}
       }else if(!liquid){
         img=A.Chips[(i+j*3)%8];size*=half?1.32:.14+.61*r;
         dx=sign*26+(p-.5)*148;dy=-96+132*q;spin=(q-.5)*880;ground=1.7+2.4*r;
         ox+=k*(r-.5)*13;oy+=k*(p-.5)*16;
       }else{
         bool intact=main&&(style==0||style==2||style==3||style==6||style==8||style==7&&j==1);
         img=intact?A.Core:A.Bead;
         if(main){
           size=k*(intact?.246:.18);dx=sign*(11+20*p);dy=8-27*r;
           if(style==4){dx+=sign*37;dy=-27;}
         }else{
           double glob=r*r;
           size=k*(.012+glob*(intact?.039:.081));
           ox+=k*(r-.5)*12;oy+=k*(p-.5)*10;
           dx=sign*(5+78*p)+(q-.5)*40;
           dy=-88+125*q;
           if(style==1){dy=-109+63*q;dx*=.58;}
           if(style==3){dy=15+21*q;dx*=.27;}
           if(style==4){dx*=1.34;dy*=.41;}
           if(style==5){dx=sign*(p*96-24);dy=-72+111*q;}
           if(style==8){dx=sign*(25+32*p);dy=-36+31*q;}
           if(style==9){dx+=33;dy-=12;}
           if(style==10){dx=sign*12+(p-.5)*127;dy=-110+151*q;}
         }
         ground=30*size/k;
       }
       double vx=carry+k*dx*force,vy=k*dy*lift+2*acceleration*delay;
       double gravity=acceleration*(plume?.35:wing?.53:1);
       double floor=bottom-ground*k;
       double hit=(Math.Sqrt(vy*vy+4*gravity*Math.Max(0,floor-oy))-vy)/(2*gravity);
       if(liquid&&lake!=null)hit=lake.Impact(8+(beam?2:j)*64+i,pass,clock,hit,ox,oy,vx,vy,gravity,ground*k,main?1.5:.009+.41*size/k);
       double f=Math.Min(clock,hit),age=clock-hit;
       if(age>=1.95)continue;
       double px=ox+vx*f,py=oy+vy*f+gravity*f*f;
       if(liquid){
         if(age>=0){
           if(main)Land(g,px,bottom,age,k*1.41,Math.Sign(vx),seed,lake);
           else{
             double s=size*.58,surface=lake==null?bottom:lake.Surface(px);
             var spread=lake!=null&&lake.Green?A.SlimeSpread:A.Spread;
             Sprite(g,spread[Math.Min(29,(int)(age*97))],px,surface-34*s,s,Math.Min(1,(.62-age)*2.6));
           }
           continue;
         }
         double stretch=main?1+.14*Math.Exp(-f*5)*Math.Cos(f*21):1+.55*Math.Exp(-f*3);
         tilt=-Math.Atan2(vx,vy+2*gravity*f)*180/Math.PI;
         if(main)tilt*=.10;
         DrawPiece(g,img,px,py,size/Math.Sqrt(stretch),size*stretch,tilt,1);
         if(f<.21&&main){
           // Albumen pulls into a translucent filament, then separates.
           var strand=new Pen(Tint(Brushes.Cornsilk,.49*(1-f/.21)),k*1.32*(1-f/.21));
           g.DrawLine(strand,new Point(px,py),new Point(x+carry*f+sign*k*4,y+gravity*f*f-k*15*f));
         }
         continue;
       }
       double spinTime=f;
       if(age>0){
         double hop=wing?.14:large?.19+.07*q:.1+.14*r;
         px+=vx*.05*(1-Math.Exp(-age*6));
         py-=gravity*Math.Max(0,(hop-age)*age);
         spinTime+=.135*(1-Math.Exp(-age*7));
       }
       double alpha=Math.Min(1,(1.95-Math.Max(0,age))/.91);
       double foreshorten=large||chip||plume?.35+.65*Math.Abs(Math.Cos(spinTime*spin*.009)):1;
       DrawPiece(g,img,px,py,(wing?side:1)*size*foreshorten,size,spin*spinTime,alpha);
     }
   }
 }
}
