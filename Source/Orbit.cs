using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using W=System.Windows;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal readonly BitmapSource[] Guests=new BitmapSource[5];
   internal BitmapSource Helmet;
   internal readonly BitmapSource[] Swimmer=new BitmapSource[48], Wheels=new BitmapSource[24];
   static void Box(Graphics g,int c,int x,int y,int w,int h){
     using(var b=new SolidBrush(C(c)))g.FillRectangle(b,x,y,w,h);
   }
   const int ink=0x17213a,white=0xfff5df,shadow=0x606e89,mid=0xb4c5d7;
   static void ArrayPanel(Graphics g,int x,int y,int w,int h,bool gold){
     Box(g,ink,x-1,y-1,w+2,h+2);
     Box(g,gold?0xa25e3e:0x335394,x,y,w,h);
     for(int j=2;j<h-2;j+=6)for(int i=1;i<w-2;i+=5)
       Box(g,gold?(j%4==0?0x623845:0x774037):0x1a2d64,x+i,y+j,4,5);
     Box(g,gold?0xffc671:0x75cbef,x,y,w,1);
     Box(g,gold?0xff9f54:0x86acdb,x+w/2,y,1,h);
   }
   static BitmapSource Station(){
     return Pixels(228,142,null,delegate(Graphics g){
       Box(g,shadow,10,65,208,10);Box(g,white,10,65,208,2);
       for(int x=10;x<218;x+=7)Stroke(g,mid,1,x,74,x+3,67,x+7,74);
       foreach(int x in new[]{7,43,151,187}){
         Box(g,mid,x+14,8,4,122);
         foreach(int y in new[]{5,78}){
           ArrayPanel(g,x,y,14,56,true);ArrayPanel(g,x+18,y,14,56,true);
         }
       }
       foreach(int x in new[]{79,128}){
         ArrayPanel(g,x,36,15,29,false);
         Box(g,shadow,x,76,15,26);Box(g,mid,x,77,14,23);
         for(int y=79;y<99;y+=4)Box(g,white,x,y,13,1);
       }
       Box(g,shadow,106,24,14,96);Box(g,mid,107,25,9,95);Box(g,white,108,27,3,91);
       for(int y=32;y<116;y+=17){Box(g,ink,104,y,18,4);Box(g,white,104,y,17,1);}
       for(int j=0;j<2;j++){
         int x=87+j*28;
         Box(g,shadow,x,76,26,14);Box(g,mid,x,76,25,10);Box(g,white,x,77,24,4);
         Box(g,ink,x+9,75,3,15);
       }
       Orb(g,shadow,102,55,22,21);Orb(g,mid,102,54,19,18);Orb(g,ink,105,57,13,11);Orb(g,white,106,58,5,4);
       Stroke(g,mid,3,97,75,83,52,99,35,97,23);Stroke(g,white,1,97,74,83,51,99,34);
       // Cooling radiators, truss bracing, docking ports and a parked arm.
       foreach(int b in new[]{7,43,151,187}){
         foreach(int y in new[]{5,78})for(int r=1;r<4;r++){
           Box(g,0xe4a15a,b,y+r*14,14,1);Box(g,0xe4a15a,b+18,y+r*14,14,1);
         }
         Box(g,ink,b+10,61,11,15);Box(g,shadow,b+11,63,9,12);Box(g,0xffcea1,b+11,65,9,2);
       }
       Stroke(g,0x879eb4,4,123,86,153,103,169,90);
       Stroke(g,white,1,123,84,153,101,169,88);
       Orb(g,mid,148,99,9,8);Orb(g,white,150,99,5,5);
       Orb(g,ink,95,92,11,10);Orb(g,mid,95,92,9,9);Orb(g,white,96,92,7,5);
       Box(g,0xdeb260,125,73,12,4);Box(g,0x456ab0,104,94,18,8);
       for(int i=0;i<4;i++)Box(g,0xa3b9db,106+4*i,94,1,8);
       Orb(g,white,93,18,9,7);Orb(g,mid,104,113,18,10);
       Stroke(g,white,1,112,14,112,28);Stroke(g,white,1,106,22,121,22);
     });
   }
   static BitmapSource Satellite(){
     return Pixels(140,114,null,delegate(Graphics g){
       ArrayPanel(g,28,6,85,70,false);
       for(int i=1;i<5;i++)Box(g,shadow,28+17*i,6,1,70);
       Box(g,mid,59,76,22,10);
       Poly(g,shadow,8,88,109,80,132,93,128,101,28,108,8,96);
       Poly(g,white,8,88,109,80,132,93,29,101);
       Poly(g,mid,16,89,109,82,126,92,30,99);
       for(int j=0;j<4;j++){Orb(g,shadow,30+j*19,89-j,15,6);Orb(g,white,31+j*19,89-j,11,4);}
       for(int y=12;y<74;y+=13)Stroke(g,0x568bc5,1,28,y,112,y);
       Stroke(g,0x8094a6,2,36,82,56,75,63,82);
       Box(g,ink,41,100,37,4);Box(g,0xeca73d,46,100,21,2);
       Stroke(g,mid,1,111,83,135,79);Orb(g,white,133,77,3,3);
       Box(g,0xffb545,89,98,11,4);Stroke(g,white,1,112,1,112,12);Stroke(g,white,1,105,6,119,6);
     });
   }
   static void Visor(Graphics g,int x,int y){
     Orb(g,ink,x,y,49,46);Orb(g,shadow,x+1,y+1,47,44);Orb(g,white,x+2,y,43,41);
     Box(g,mid,x+1,y+15,47,13);
     Orb(g,ink,x+4,y+5,38,33);Orb(g,0x98501a,x+5,y+6,35,30);
     Orb(g,0xf5a839,x+6,y+6,32,25);Orb(g,0x48252b,x+6,y+6,32,20);
     Orb(g,0x191a30,x+8,y+7,28,16);Orb(g,white,x+11,y+9,10,5);
     Stroke(g,0xffeca4,2,x+7,y+25,x+17,y+28,x+33,y+25);
     Orb(g,shadow,x+40,y+15,7,11);Orb(g,mid,x+41,y+16,4,6);
   }
   static void Limb(Graphics g,int x,int y,int ex,int ey,int tx,int ty,int w){
     Stroke(g,ink,w+3,x,y,ex,ey,tx,ty);Stroke(g,shadow,w,x,y,ex,ey,tx,ty);
     Stroke(g,mid,w-4,x-1,y-1,ex-1,ey-1,tx-1,ty-1);Stroke(g,white,w/3,x-3,y-3,ex-3,ey-3,tx-3,ty-3);
     Orb(g,shadow,ex-w/2,ey-w/2,w,w);Orb(g,mid,ex-w/2,ey-w/2,w-4,w-4);
     Orb(g,0xc24932,tx-w/2,ty-w/2,w,w);Orb(g,white,tx-w/2,ty-w/2,w-3,w-3);
   }
   static BitmapSource Suit(bool cold,double phase=0){
     return Pixels(132,158,null,delegate(Graphics g){
       Box(g,shadow,56,35,40,61);Box(g,mid,58,35,33,57);Box(g,white,64,38,26,30);
       int kick=cold?0:(int)(10*Math.Sin(phase+.6)),step=cold?0:(int)(7*Math.Cos(phase-.23));
       int wave=cold?0:(int)(9*Math.Sin(phase*2)),reach=cold?0:(int)(7*Math.Cos(phase));
       Limb(g,54,87,39+kick/2,114+step/2,22+kick,126+step,21);
       Limb(g,73,87,84-kick/2,113-step/2,77-kick,137-step,23);
       Stroke(g,ink,10,21+kick,118+step,24+kick,135+step);Stroke(g,shadow,9,61-kick,141-step,82-kick,141-step);
       Stroke(g,white,3,25+kick,118+step,26+kick,129+step);
       Stroke(g,ink,4,62-kick,145-step,80-kick,145-step);
       Stroke(g,0xbc3b27,4,75-kick/2,121-step/2,90-kick/2,125-step/2);
       int lx=18+reach,ly=cold?92:47+(int)(8*Math.Sin(phase)),rx=110+wave,ry=cold?77:33+reach;
       Limb(g,43,59,27+reach/2,70+reach,lx,ly,17);Limb(g,86,59,106-reach/2,60+reach,rx,ry,17);
       if(!cold){
         for(int j=0;j<4;j++)Stroke(g,white,2,rx-6+j*3,ry-3,rx-7+j*4+wave/3,ry-11+(j-2)*(j-2));
         Stroke(g,white,4,rx-6,ry,rx-11,ry-5);
         Stroke(g,mid,2,88,84,98,95,101,110,95,120,87,119);
       }
       Box(g,ink,87,51,10,7);Box(g,white,87,51,9,5);Box(g,0xc22020,87,51,9,1);Box(g,0xc22020,87,54,9,1);Box(g,0x2d4f84,87,51,4,3);
       Box(g,shadow,37,47,49,52);Box(g,mid,37,46,45,48);Box(g,white,38,49,39,32);
       Box(g,ink,37,84,48,6);Box(g,0xdf4732,42,84,13,6);Box(g,shadow,43,57,27,20);
       Box(g,mid,45,58,22,14);Box(g,0x2d4755,46,61,17,6);
       Box(g,0x87fdd8,48,62,9,2);Box(g,0xe8542b,61,69,4,3);
       Stroke(g,white,3,74,65,83,79,80,92,65,90);
       Box(g,0x537799,69,61,8,10);Box(g,white,71,63,4,3);
       Stroke(g,0x535f79,2,40,76,50,80,67,78);Box(g,mid,60,85,11,5);
       if(cold){
         Orb(g,ink,41,10,37,40);Orb(g,0x638fae,42,12,33,36);
         Orb(g,0x9ac5dd,42,13,29,31);
         Poly(g,0xceeef3,41,30,42,18,48,10,63,9,75,15,77,26,69,23,65,17,57,22,49,20);
         Stroke(g,ink,2,45,28,51,29);Stroke(g,ink,2,58,29,65,28);Stroke(g,shadow,2,52,38,60,38);
         Poly(g,0xe1ffff,47,38,52,40,55,46,61,39,65,40,61,55,56,47,52,54);
         for(int i=0;i<12;i++)Orb(g,white,40+i*7%33,12+i*11%29,2,2);
         Poly(g,0x99e0ff,37,51,40,63,43,55,46,59,49,50);
         Stroke(g,0xb3e6ff,2,42,10,49,8,64,11,72,15);
         for(int i=0;i<13;i++)Orb(g,0xbbeaff,39+(i*41)%47,58+i*17%31,2,3);
       }else Visor(g,35,3);
     });
   }
   static BitmapSource Car(double turn){
     return Pixels(200,86,null,delegate(Graphics g){
       Poly(g,0x8eb9d7,50,42,74,11,111,11,131,37);
       Poly(g,ink,65,37,82,14,110,14,126,35);Stroke(g,white,2,54,37,75,12,86,11);
       Poly(g,0x811320,4,53,34,41,57,38,77,31,114,30,137,21,178,24,190,33,196,59,174,69,20,72,4,65);
       Poly(g,0xe31d28,5,53,51,39,118,33,137,21,179,24,190,36,186,49,33,59,5,64);
       Poly(g,0xff5947,9,51,52,39,105,35,82,41,45,44,22,51);
       Stroke(g,0xffb38a,2,16,53,93,45,143,34,176,31);
       Poly(g,ink,91,60,129,49,133,53,120,61);
       Poly(g,white,10,54,25,48,36,48,26,53);
       Stroke(g,ink,4,4,66,23,69,177,66);
       Box(g,0xffb442,183,35,8,4);Box(g,ink,67,31,14,5);
       Stroke(g,0x631227,2,76,39,80,59,112,59,130,37);
       Stroke(g,0xff9071,1,84,58,107,58);
       Stroke(g,0x7387a6,2,63,35,82,14,105,13);Stroke(g,white,1,75,29,83,16);
       Poly(g,0x455779,87,16,104,16,107,27,80,30);
       Stroke(g,0xc1dcef,1,95,16,87,24);Stroke(g,0x88acce,2,99,16,90,26);
       Box(g,ink,112,39,10,2);Box(g,0xff8565,109,38,11,1);
       Stroke(g,0xffc593,1,134,25,165,25,181,28);
       Poly(g,ink,4,61,17,60,22,65,5,65);Orb(g,white,8,61,4,2);
       for(int i=0;i<2;i++){
         int x=44+i*113;
         Orb(g,0x170f20,x-21,42,42,42);Orb(g,shadow,x-14,48,28,28);Orb(g,ink,x-11,51,22,22);
         for(int a=0;a<5;a++)Stroke(g,mid,3,x,62,x+(int)(11*Math.Sin(a*1.257+turn)),62+(int)(11*Math.Cos(a*1.257+turn)));
         Orb(g,mid,x-4,58,8,8);Orb(g,white,x-2,60,4,4);
         Stroke(g,0x4b3b4c,2,x-15,55,x-12,50,x-6,46);
         Orb(g,0xffc23a,x+14*(float)Math.Sin(turn)-1,61+14*(float)Math.Cos(turn),2,2);
       }
     });
   }
   void SpaceArt(){
     for(int j=0;j<Swimmer.Length;j++)Swimmer[j]=Suit(false,j*Math.PI*2/Swimmer.Length);
     for(int j=0;j<Wheels.Length;j++)Wheels[j]=Car(j*Math.PI*2/Wheels.Length);
     Guests[0]=Station();Guests[1]=Satellite();Guests[2]=Swimmer[0];Guests[3]=Wheels[0];Guests[4]=Suit(true);
     Helmet=Pixels(50,48,null,delegate(Graphics g){Visor(g,0,0);});
   }
 }
 internal sealed partial class Flight {
   internal static readonly string[] Visitors={"International Space Station","Starlink satellite","Spacewalking astronaut","Tesla Roadster","Frozen astronaut","Frankie"};
   static readonly M.Brush[,] Light=MakeLight();
   static M.Brush[,] MakeLight(){
     var colors=new[]{M.Colors.LightSteelBlue,M.Colors.AliceBlue,M.Colors.Wheat};
     var lights=new M.Brush[3,32];
     for(int c=0;c<3;c++)for(int b=0;b<32;b++){
       var rgb=colors[c];rgb.A=(byte)(10+b*7);var brush=new M.SolidColorBrush(rgb);brush.Freeze();lights[c,b]=brush;
     }
     return lights;
   }
   internal static void Sky(M.DrawingContext g,double w,double h,double ms){
     double scale=Math.Max(.64,Math.Min(h/940,w/1560));
     int count=(int)Math.Max(60,Math.Min(460,w*h/(9700*scale*scale)));
     for(int i=0;i<count;i++){
       double x=Rand(i,0,112)*w,y=Rand(i,0,113)*h;
       double size=Rand(i,0,114),time=ms*.001,ph=Rand(i,0,116)*6.28;
       double wave=.5+.5*Math.Sin(time*(.39+.64*Rand(i,0,117))+ph);
       if(i%5==0)wave=.45*wave+.55*Math.Pow(.5+.5*Math.Sin(time*4.42+ph),4);
       double s=scale*(1.04+size*size*1.96);
       int light=(int)((6+24*size)*(.31+.69*wave));
       int tint=i%9==0?2:i%3==1?1:0;
       g.DrawRectangle(Light[tint,light],null,new W.Rect(x-s/2,y-s/2,s,s));
       if(i%5==0&&size>.6){
         var faint=Light[tint,light/3];double r=s*(1+1.94*wave);
         g.DrawRectangle(faint,null,new W.Rect(x-.37*s,y-r,.74*s,2*r));
         g.DrawRectangle(faint,null,new W.Rect(x-r,y-.37*s,2*r,.74*s));
       }
     }
   }
   internal static int GuestIndex(long pass){return (int)((pass*5+(uint)Seed)%Visitors.Length);}
   static void Signal(M.DrawingContext g,double x,double y,M.SolidColorBrush color,double power){
     if(power<.03)return;
     g.DrawEllipse(Tint(color,power*.12),null,new W.Point(x,y),7,7);
     g.DrawEllipse(Tint(color,power*.29),null,new W.Point(x,y),4,4);
     g.DrawEllipse(Tint(color,power),null,new W.Point(x,y),2,2);
     g.DrawEllipse(Tint(M.Brushes.White,power),null,new W.Point(x,y),1,1);
   }
   static double Pulse(double sec,double period,double offset){
     double v=(sec+offset)%period;
     return Math.Max(0,1-Math.Abs(v-.17)/.17);
   }
   internal static double Lamps(double sec){
     double v=sec%10;
     if(v<.65)return 0;
     if(v<3.1)return Math.Min(1,(v-.65)*8);
     if(v<3.4)return (3.4-v)/.3;
     return Math.Max(Pulse(v,10,6.05),Pulse(v,10,5.55));
   }
   internal static int WheelFrame(double sec){
     double v=Math.Max(0,Math.Min(1,(sec%8-.92)/3.22));
     return (int)(72*v*v*(3-2*v))%24;
   }
   internal static double Arrival(long pass){return pass*270000+65000+Rand(2,pass,178)*88000;}
   internal static void Orbit(M.DrawingContext g,double w,double h,double ms,int preview=-1){
     long pass=(long)(ms/270000);
     int id=preview>=0?preview:GuestIndex(pass);
     double t=preview>=0?ms/5200:(ms-Arrival(pass))/23500;
     if(t<0||t>1)return;
     double scale=preview>=0?Math.Min(h/235,w/420):Math.Min(h/1080,w/1800)*(id==0?.92:id==1?.68:.84);
     double dir=Rand(id,pass,176)<.5?-1:1;
     double x=preview>=0?w*(.35+.28*t):w*.5+dir*(t-.5)*(w+scale*430);
     double y=preview>=0?h*.5:h*(.22+Rand(9,pass,144)*.43+(t-.5)*.2);
     double angle=id==0?-18+9*t:id==1?19+t*8:id==3?-9+17*t:-17+41*t;
     double sec=t*(preview>=0?5.2:23.5);
     if(id==5){
       g.PushTransform(new M.TranslateTransform(x,y));
       g.PushTransform(new M.RotateTransform(-4+7*t));
       g.PushTransform(new M.ScaleTransform(scale,scale));
       Frankie(g,sec);
       g.Pop();g.Pop();g.Pop();return;
     }
     var picture=id==2?A.Swimmer[(int)(sec*12)%48]:id==3?A.Wheels[WheelFrame(sec)]:A.Guests[id];
     g.PushTransform(new M.TranslateTransform(x,y));
     g.PushTransform(new M.RotateTransform(angle));
     g.PushTransform(new M.ScaleTransform(id==3&&dir>0&&preview<0?-scale:scale,scale));
     double bright=Lamps(sec);
     if(id==3&&bright>.02){
       var beam=new M.LinearGradientBrush(M.Color.FromArgb(0,255,245,212),M.Color.FromArgb((byte)(90*bright),255,246,198),0);
       var cone=new M.StreamGeometry();
       using(var ctx=cone.Open()){
         ctx.BeginFigure(new W.Point(-86,9),true,true);
         ctx.LineTo(new W.Point(-180,-1),false,false);ctx.LineTo(new W.Point(-180,31),false,false);
       }
       g.DrawGeometry(beam,null,cone);
     }
     Sprite(g,picture,0,0,1,preview<0?.79:1);
     if(id==0){
       Signal(g,-106,-65,M.Brushes.OrangeRed,Pulse(sec,2.3,0));
       Signal(g,104,61,M.Brushes.AliceBlue,Pulse(sec,2.3,1.15));
       Signal(g,-105,61,M.Brushes.AliceBlue,Pulse(sec,3.1,.7));
       Signal(g,104,-65,M.Brushes.Red,Pulse(sec,3.1,2.3));
       Signal(g,-2,-54,M.Brushes.LightSkyBlue,Pulse(sec,3.7,1.7));
       Signal(g,-1,47,M.Brushes.White,Pulse(sec,4.17,2.1));
     }else if(id==1){
       Signal(g,42,-50,M.Brushes.LightCyan,Math.Pow(.5+.5*Math.Sin(sec*1.67),8));
     }else if(id==3){
       Signal(g,-81,9,M.Brushes.LemonChiffon,bright);Signal(g,-89,12,M.Brushes.Ivory,bright);
       Signal(g,87,-7,M.Brushes.Red,bright*.7);
     }
     g.Pop();g.Pop();g.Pop();
     if(id==4)DrawPiece(g,A.Helmet,x+scale*(72+42*t),y-scale*(39+29*t),scale,scale,-42-125*t,preview<0?.7:1);
   }
 }
}
