using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;
using P=System.Windows.Point;

namespace FlyingEggs {
 internal sealed partial class Art {
   // Raked prow to the left. Vary the rim light along the vaulted spine,
   // then wrap the ventral ribs around the recessed bronze engine chamber.
   static void Tube(Graphics g,int size,int metal,int edge,int x,int y,int a,int b,int c,int d,int u,int v){
     using(var p=new Pen(C(0x090c18),size+2))g.DrawBezier(p,x,y,a,b,c,d,u,v);
     using(var p=new Pen(C(metal),size))g.DrawBezier(p,x,y,a,b,c,d,u,v);
     int e=size/3;
     using(var p=new Pen(C(edge),Math.Max(1,size/5)))g.DrawBezier(p,x,y-e,a,b-e,c,d-e,u,v-e);
   }
   static BitmapSource Leviathan(){
     return Pixels(396,160,null,delegate(Graphics g){
       using(var body=new System.Drawing.Drawing2D.GraphicsPath()){
         body.AddBezier(22,103,15,24,218,-16,321,46);
         body.AddBezier(321,46,358,35,381,75,364,111);
         body.AddBezier(364,111,344,161,271,129,219,121);
         body.AddBezier(219,121,164,118,131,109,111,90);
         body.AddBezier(111,90,62,86,27,132,5,101);
         body.CloseFigure();
         using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0,10),new Point(0,143),
           C(0x485670),C(0x121120)))g.FillPath(b,body);
         using(var p=new Pen(C(0x94aacc),2))g.DrawPath(p,body);
       }
       Tube(g,20,0x202335,0x687999,106,79,181,33,273,88,339,55);
       for(int i=0;i<28;i++){
         int x=115+i*6,y=70+(int)(Math.Sin(i*.17-2.7)*8);
         Tube(g,4,0x392731,0xc2814b,x,y+13,x+2,y-11,x+6,y-11,x+5,y+7);
       }
       for(int i=0;i<18;i++){
         int x=112+i*8,y=80+(int)(i*.45),end=94+(int)(Math.Sin(i*.096)*26);
         Tube(g,9,0x242536,0x71819b,x,y,x+3,y+10,x-4,end-3,x-12,end);
         Stroke(g,0xb29b7d,1,x-3,y,x-2,y+6,x-4,y+10);
       }
       for(int i=0;i<14;i++){
         int x=221+i*9,y=92+(int)(9*Math.Sin(i*.31)),end=120+(int)(17*Math.Sin(i*.205));
         Tube(g,11,0x272938,0x97a3b5,x,y-3,x+25,y+8,x+21,end-2,x+10,end);
         Stroke(g,0x7889a2,1,x+10,y+1,x+15,y+7,x+17,y+12);
       }
       Tube(g,14,0x242838,0x8695b2,21,103,40,27,213,-9,315,47);
       for(int i=0;i<18;i++){
         int x=62+i*12,y=22+(int)(.00162*(x-181)*(x-181));
         Tube(g,7,0x171a2b,0x566584,x,y+5,x+1,y,x+4,y-2,x+11,y);
       }
       Tube(g,9,0x101528,0x6784a7,56,84,68,38,246,10,318,54);
       Tube(g,3,0x323d5d,0x9aabba,67,77,117,39,249,19,309,53);
       Tube(g,6,0x141423,0x5a6482,44,89,145,36,255,43,310,58);
       Tube(g,4,0x1a2236,0xb7c8dc,144,62,201,47,252,46,297,57);
       for(int i=0;i<4;i++)Tube(g,4,0x222232,0x645d65,12,104+i*3,46,126+i,55,70+i*3,158,69+i*3);
       Tube(g,8,0x1d1a28,0x7d8192,181,77,224,90,262,65,321,66);
       Tube(g,5,0x232734,0x929aaf,186,83,220,97,264,71,315,72);
       for(int i=0;i<4;i++)Tube(g,5,0x202230,0x97a5bc,274,89+i*4,300,109+i,299,62+i*5,343,65+i*5);
       Tube(g,10,0x202538,0xacb4ba,306,60,322,33,344,51,363,66);
       for(int i=0;i<3;i++){
         Tube(g,3,0x25283b,0x91a1b7,340,64+i*5,365,67+i*4,355+i*8,44+i*7,371+i*6,42+i*6);
         Tube(g,5,0x151b2a,0xaab8cf,326,95+i*5,342,85+i*8,369,92+i*7,384+i*4,99+i*6);
       }
       Orb(g,0x667389,274,66,13,19);Orb(g,0x060916,277,69,9,14);
       for(int j=0;j<23;j++)Orb(g,j%4==0?0xffcb8c:0x738590,115+j*6,50-(int)(Math.Sin(j*.115)*10),2,1);
     });
   }
   static BitmapSource Collector(){
     var alloy=Colors("07161b 10242a 19343a 28444a 425958 59716c 80948a b4c8b4 e1efd9");
     return Pixels(360,212,delegate(int x,int y){
       int d=Math.Abs(x-180);
       double rib=y-115-.0027*d*d;
       if(d>159||rib<0||rib>39-.19*d)return 0;
       double s=.24+.45*Math.Exp(-rib*.18)+.14*Noise(x/8,y/6)+.06*Noise(x,y);
       if(d>116)s-=.11;
       if(rib<2)s=.85;
       if((x+y/3)%17<2||rib>28)s*=.53;
       return Pick(alloy,s);
     },delegate(Graphics g){
       for(int k=-1;k<=1;k+=2){
         var save=g.Save();g.TranslateTransform(180,0);g.ScaleTransform(k,1);
         Poly(g,0x506666,52,104,101,118,144,158,91,143,64,146);
         Poly(g,0x273740,61,109,96,119,115,137,92,134);
         Stroke(g,0x99aaa2,2,51,104,101,118,165,181);
         Stroke(g,0x101d25,4,90,144,115,144,161,184);
         for(int j=0;j<9;j++)Stroke(g,0x283f43,2,72+j*3,121+j,78+j*3,134+j/2);
         Poly(g,0x0b171f,141,176,175,181,172,207,139,201);
         Stroke(g,0x65827d,2,140,201,141,176,175,181,172,207);
         for(int j=0;j<6;j++)Stroke(g,j%2==0?0x399a89:0x95f7c0,2,146+j*4,182+j/2,145+j*4,197+j/2);
         g.Restore(save);
       }
       for(int y=53;y<142;y++)for(int x=126;x<235;x++){
         double a=(x-180)/54.0,b=(y-97)/43.0,q=1-a*a-b*b;
         if(q<0)continue;
         double angle=Math.Atan2(b,a),metal=.25+.3*Math.Sqrt(q)+.22*a-.18*b;
         if(Math.Abs(Math.Sin(14*angle))<.12)metal*=.55;
         if(q<.05)metal=.65;
         if(Math.Abs(y-94+a*a*7)<3)metal=x%5<3?.97:.1;
         Orb(g,Pick(alloy,metal+.12*Noise(x/5,y/7)),x,y,1,1);
       }
       for(int i=0;i<4;i++){
         int r=17-4*i;Orb(g,alloy[new[]{1,4,2,0}[i]],180-r,108-r,r*2,r*2);
       }
       for(int i=0;i<13;i++){
         double t=i*Math.PI*2/13;
         Stroke(g,0x1a262c,2,180+(int)(18*Math.Cos(t)),108+(int)(18*Math.Sin(t)),180+(int)(24*Math.Cos(t)),108+(int)(24*Math.Sin(t)));
       }
       Stroke(g,0x859389,2,180,26,180,6);Orb(g,0xffd48b,178,4,4,3);
       Orb(g,0x253c3f,139,13,82,52);Orb(g,0x5f7972,145,15,68,37);
       Orb(g,0x2a4344,148,17,56,32);
       for(int i=0;i<14;i++)Stroke(g,0x14262c,1,161+i*3,19,146+i*5,38);
       Orb(g,0x101c22,86,39,188,31);
       for(int x=87;x<=273;x++){
         int y=32+(x-180)*(x-180)/950;
         Stroke(g,alloy[3+(x/11)%3],1,x,y,x,y+18);
         Stroke(g,0x94ada5,1,x,y,x,y+1);
         for(int i=0;i<2;i++){
           int c=(x%6<=2&&x%29>4)?0xe2fff4:0x11242b;
           Stroke(g,c,1,x,y+5+i*8,x,y+7+i*8);
         }
       }
       Orb(g,0xff5538,177,89,6,2);
     });
   }
   // The near corner and the three receding faces share the same mapping
   // for the inset circuit boards and the running lights.
   internal static System.Windows.Point Facet(int face,double u,double v){
     if(face==2)return new System.Windows.Point(132*(v-u),99+28*(u+v));
     double f=face==0?-1:1;
     return new System.Windows.Point(f*(111+21*v)*u,-148+247*v+(68-40*v)*u);
   }
   static BitmapSource CircuitCube(){
     var metal=Colors("060c0e 101b1b 1e2d2b 31433f 485b52 6e8071 95ab90 cfe7c3");
     return Pixels(320,320,delegate(int x,int y){
       double dx=Math.Abs(x-160),dy=y-160;
       if(dx>132||dy>155-28*dx/132)return 0;
       int face=dx==0?0:x<160?0:1;
       double u=0,v=(dy+148)/247;
       for(int n=0;n<3;n++){
         u=dx/(111+21*v);v=(dy+148-68*u)/(247-40*u);
       }
       if(v>1){face=2;v=((dy-99)/28+(x-160)/132.0)/2;u=(dy-99)/28-v;}
       if(u<0||u>1||v<0||v>1)return 0;
       int a=(int)(u*168),b=(int)(v*248);
       double p=Noise(a/18+71*face,b/22);
       double light=.09+.30*p+.19*Noise(a/6,b/5)+.1*Noise(a,b);
       if(a%21<3||b%31<3)light=.07;
       else if(a%21==3||b%31==3)light=.74;
       else if(a%6==1||b%8==1)light+=.18;
       else if(p<.23)light*=.42;
       if(face!=0)light*=face==1?.67:.51;
       if(a==0||a>=166||b<2||b>=246)light=.7;
       if((a%21==1||b%31==1)&&Noise(a/8,b/12)>.72)return C(0x3b994e).ToArgb();
       return Pick(metal,light);
     },null);
   }
   // Side view, with a single forward-facing glass optic. Keep the
   // shell underneath visible between the individual metal plates.
   internal readonly BitmapSource Implant=Pixels(268,376,null,delegate(Graphics g){
     g.ScaleTransform(2,2);g.TranslateTransform(11,22);
     g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
     for(int i=0;i<3;i++){
       Tube(g,5,0x24272b,0x8a908c,27+i*13,29,26+i*12,-14-i*3,72+i*10,-14,77+i*12,43);
       Tube(g,4,0x181a1e,0x6c746c,59+i*8,142,97+i*9,152,116,91,94,79-i*4);
     }
     // Fine crazing in the exposed shell between the brow and lower shield.
     using(var cut=new Pen(Color.FromArgb(95,113,97,81),.65f)){
       g.DrawLines(cut,new[]{new Point(32,99),new Point(35,85),new Point(41,80),new Point(40,76),new Point(48,69),new Point(48,64),new Point(65,52)});
       g.DrawLines(cut,new[]{new Point(41,80),new Point(34,74),new Point(35,69),new Point(30,65)});
       g.DrawLines(cut,new[]{new Point(19,51),new Point(26,48),new Point(28,44),new Point(35,42),new Point(40,33),new Point(43,32),new Point(48,19)});
     }
     Poly(g,0x101419,8,63,15,36,33,17,52,8,73,12,97,38,104,75,95,114,67,135,58,156,44,135,21,116,12,91,30,98,51,85,67,66,63,40,53,26,45,22,23,44,21,66);
     Poly(g,0x484d50,18,35,35,16,55,10,76,15,90,36,80,57,69,50,72,28,52,17,36,22);
     Stroke(g,0xd7d4c6,1,21,33,36,16,58,11,73,16,86,30);
     for(int i=0;i<6;i++){
       var st=g.Save();
       g.TranslateTransform(53,59);g.RotateTransform(i*22-62);
       Poly(g,0x16191c,-8,-40,-8,-46,3,-50,10,-48,9,-39,3,-39,1,-36,-4,-36);
       Poly(g,0x575b5b,-7,-42,-6,-46,4,-49,9,-47,6,-43,-2,-39);
       Stroke(g,0xbec0b4,1,-6,-45,3,-48,8,-47);
       Stroke(g,0x8bd52a,1,-4,-43,1,-45);Orb(g,0x121318,3,-44,2,2);
       g.Restore(st);
     }
     Stroke(g,0x131c14,9,52,32,75,29,84,41,88,54);
     Stroke(g,0x9ded33,2,55,32,75,29,83,42,87,54);
     for(int i=0;i<4;i++)Stroke(g,0x394044,2,72+i*3,34+i*5,79+i*3,31+i*5);
     Tube(g,5,0x35393c,0x979a96,13,60,16,47,17,35,34,27);
     Tube(g,4,0x232728,0xb2b6a8,11,79,9,92,19,100,34,112);
     for(int j=0;j<5;j++){
       int x=19+j*11,y=99-j*j;
       Poly(g,0x24272d,x,y,x+10,y-5,x+16,y+2,x+12,y+21,x+6,y+15);
       Poly(g,0x636768,x+1,y,x+10,y-4,x+14,y,x+8,y+4,x+2,y+5);
       Stroke(g,0xb1aea2,1,x,y,x+10,y-5,x+14,y);
       Stroke(g,0x0c1312,5,x+6,y+7,x+11,y+4);
       Stroke(g,0x93ee28,2,x+6,y+7,x+11,y+4);
       Orb(g,0xb9b9a4,x+8,y+11,1.5f,1.5f);
     }
     Tube(g,6,0x27282b,0x77827b,32,115,49,127,83,106,84,80);
     Tube(g,4,0x282d2c,0x7dea30,44,126,73,140,86,102,90,77);
     Poly(g,0x444a48,42,122,68,120,58,157);
     Stroke(g,0x101917,9,55,127,57,145);Stroke(g,0xa3fc41,2,55,126,57,144);
     Stroke(g,0xc2c2b3,1,44,125,54,151);
     Hinge(g,81,70,15);
     // An oblique bezel with an inset rubber gasket and machined teeth.
     Orb(g,0x0a0e14,-1,45,31,38);Orb(g,0x696e6c,0,46,29,35);
     Orb(g,0x292e32,1,48,27,34);
     for(int i=0;i<12;i++){
       var st=g.Save();g.TranslateTransform(14,64);g.ScaleTransform(.81f,1);g.RotateTransform(30*i);
       Stroke(g,i<4||i>8?0x969f9c:0x484f4f,4,-3,-15,3,-15);
       Stroke(g,0xe0e1ce,.8f,-2,-17,2,-17);g.Restore(st);
     }
     Orb(g,0x0c1013,1,49,24,30);Orb(g,0x6b8058,2,50,22,28);
     Orb(g,0x03160d,3,51,20,26);
   },true);
   // Flat faces are projected separately as the fighter turns. The cockpit
   // glass, cannons and pylons all use the same local coordinates.
   internal readonly BitmapSource SolarWing=Pixels(224,276,null,delegate(Graphics g){
     g.TranslateTransform(112,138);
     int[] panel={-65,-131,65,-131,107,0,65,131,-65,131,-107,0,-65,-131};
     Poly(g,0x090c17,panel);
     for(int i=-103;i<=103;i+=4){
       int reach=Math.Min(128,(106-Math.Abs(i))*3);
       Stroke(g,0x202437,1,i,-reach,i,reach);
     }
     for(int i=0;i<12;i+=2){
       int x=panel[i],y=panel[i+1];
       Stroke(g,0x343c50,10,0,0,x,y);
       Stroke(g,0x838d9c,5,0,-1,x,y-1);
       Stroke(g,0xe1e7ed,1,0,-3,x,y-3);
     }
     Stroke(g,0x4c5766,7,panel);Stroke(g,0xcad2d9,2,panel);
     Orb(g,0x8595a2,-26,-26,52,52);Orb(g,0x29313e,-22,-22,44,44);
     Orb(g,0x6c7487,-18,-18,36,36);
     for(int j=0;j<6;j++){
       g.RotateTransform(60);Stroke(g,0x262c38,3,-6,-12,6,-12);
     }
   });
   internal readonly BitmapSource Canopy=Pixels(80,80,null,delegate(Graphics g){
     Orb(g,0x171e2c,2,2,76,76);Orb(g,0x9da7b3,4,4,72,72);
     Orb(g,0x090d16,7,7,66,66);
     g.TranslateTransform(40,40);
     for(int i=0;i<8;i++){
       Poly(g,i<2?0x303c50:0x141a29,-4,-14,-10,-28,9,-28,4,-14);
       Stroke(g,0x88929f,2,-5,-12,-13,-31);
       Stroke(g,0x999fa5,2,-5,-12,5,-12);
       g.RotateTransform(45);
     }
   });
   static BitmapSource Interceptor(){
     var steel=Colors("101322 22273a 343f56 53617a 788aa3 9eacc1 cdd9df f4f5ee");
     return Pixels(108,108,delegate(int x,int y){
       double a=(x-54)/53.0,b=(y-54)/53.0,q=1-a*a-b*b;
       if(q<0)return 0;
       double v=.29+.44*Math.Sqrt(q)+.21*a-.30*b+.14*(Noise(x/6,y/5)-.5);
       if(Math.Abs(b)<.04||Math.Abs(a-.63+.23*b*b)<.04)v*=.58;
       if(q<.06)v+=.24;
       return Pick(steel,v);
     },null);
   }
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
   // Lock onto a real crossing in the low lane. Plan from the event time,
   // so a skipped frame cannot create a second egg or change the target.
   internal struct Tow {
     internal long Crossing;
     internal double Lock,Age,X,Y,Scale,Course,Unit;
     readonly double start;
     internal bool Holding;
     internal bool Returning(bool cube){return cube&&Age>5.4&&Age<=12.35;}
     static double Ramp(double t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
     internal Tow(double w,double h,double ms,double arrival,Options o):this(){
       Unit=Math.Min(h/240,w/320)*1.13*o.EggSize/100;
       Course=Dir(3,o.Direction);
       start=arrival;
       double period=Duration(3),offset=LaneOffset(3);
       Crossing=(long)((start+7400+offset)/period);
       double delay=Rand(3,Crossing,73)*1020;
       double first=Crossing*period-offset+delay;
       Lock=Math.Max(start+3700,Math.Min(start+11100,first+(period-delay)*.5));
       double progress=(Lock-first)/(period-delay);
       X=Flight.X(w,Unit*42,Course,progress);
       Y=Alt(3,Crossing,progress,o.Angles)*h;
       Scale=Unit*(1+.046*Math.Sin(3*5.13+Crossing))/4;
       Age=(ms-Lock)/1000;
       Holding=Age>=0;cracked=o.Cracked&&Cracks(3,Crossing);
     }
     static void Beam(M.DrawingContext g,P root,P egg,double radius,double sec,double brightness){
       var d=egg-root;
       if(d.Length<1||brightness<=0)return;
       d.Normalize();var side=new System.Windows.Vector(-d.Y,d.X);
       g.PushOpacity(brightness);
       for(int i=0;i<4;i++){
         double span=radius*(1.25-i*.28);
         var fan=new M.StreamGeometry();
         using(var c=fan.Open()){
           c.BeginFigure(root,true,true);
           c.LineTo(egg-side*span,false,false);
           c.QuadraticBezierTo(egg+d*span*.67,egg+side*span,false,false);
         }
         g.DrawGeometry(Tint(M.Brushes.SpringGreen,.075+i*.017),null,fan);
       }
       for(int i=-1;i<=1;i++)
         g.DrawLine(new M.Pen(Tint(M.Brushes.PaleGreen,.36),radius*.026),root,egg+side*(i*radius));
       var glow=new M.RadialGradientBrush(M.Color.FromArgb(215,115,255,148),M.Color.FromArgb(0,10,240,90));
       g.DrawEllipse(glow,null,root,radius*.52,radius*.52);
       g.DrawEllipse(glow,null,egg,radius*1.48,radius*1.48);
       for(int i=0;i<7;i++){
         double t=1-(sec*.7+i/7.0)%1;
         var pos=root+(egg-root)*t;
         double r=radius*t;
         double power=.41*Math.Sin(t*Math.PI);
         var arc=new M.StreamGeometry();
         using(var c=arc.Open()){
           c.BeginFigure(pos-side*r,false,false);
           c.QuadraticBezierTo(pos+d*(.53*r),pos+side*r,true,false);
         }
         g.DrawGeometry(null,new M.Pen(Tint(M.Brushes.PaleGreen,power),Math.Max(.4,r*.05)),arc);
         for(int j=0;j<4;j++){
           double angle=i*5+j*1.5+sec*3.5;
           var mote=pos+side*(.86*r*Math.Sin(angle))+d*(radius*.41*Math.Cos(angle));
           double k=radius*(.012+.012*Math.Sin(angle));
           g.DrawEllipse(Tint(M.Brushes.LightGreen,power*2),null,mote,k,k);
         }
       }

       Signal(g,root.X,root.Y,M.Brushes.LimeGreen,1);
       g.Pop();
     }
     internal void Paint(M.DrawingContext g,double w,double h,double ms,long pass,bool cube,int season){
       double sec=(ms-start)/1000;
       double shipScale=Math.Min(w/1280,h/720)*(cube?.82:1);
       double retreat=1-Ramp(sec/3.6)+Ramp((sec-19.7)/3.8);
       double sx=w*(.5+.19*Course)+Math.Sin(sec*.68)*w*.009+Course*retreat*(w*.36+shipScale*220);
       double sy=h*(.263+.014*Math.Cos(sec*.95));
       double roll=5*Math.Sin(sec*.54);
       g.PushTransform(new M.TranslateTransform(sx,sy));
       g.PushTransform(new M.ScaleTransform(shipScale,shipScale));
       g.PushTransform(new M.RotateTransform(roll));
       Sprite(g,A.Guests[cube?10:9],0,0,1);
       if(cube)CircuitLights(g,sec);
       else{
         Signal(g,156,84,M.Brushes.Aquamarine,.65+.3*Math.Cos(sec*3));
         Signal(g,-156,84,M.Brushes.Aquamarine,.65+.3*Math.Cos(sec*3));
         Signal(g,0,-17,M.Brushes.Red,Pulse(sec,2.4,0));
       }
       g.Pop();g.Pop();g.Pop();
       if(Age<0||Age>(cube?12.35:5.4))return;
       bool changed=Returning(cube);
       double height=(cube?93:2)*shipScale,angle=roll*Math.PI/180;
       var port=new P(sx-height*Math.Sin(angle),sy+height*Math.Cos(angle));
       if(changed)port.X-=Course*retreat*(w*.36+shipScale*220);
       double travel=Ramp(Age/5.4),emerge=Ramp((Age-5.4)/.78);
       double speed=Course*(w+84*Unit)/(Duration(3)-Rand(3,Crossing,73)*1020)*1000;
       var point=new P(X+speed*.58*(1-Math.Exp(-Age/.58)),Y);
       double size=Scale*(1-.97*travel);
       point+=(port-point)*travel;
       if(changed){
         double q=(Age-5.4)/6.95;
         point=new P(port.X-Course*q*(.36+.64*q)*(w+250*Scale),
                     port.Y+h*(.29*Ramp(q*4)+.04*Math.Sin(q*6)-.12*q*q)+Scale*6*Math.Sin((Age-5.4)*8.55));
         size=Scale*emerge*1.14;
       }else Beam(g,port,point,Scale*76*(1-.8*travel),Age,Ramp(Age/.35)*Ramp((5.4-Age)/.47));
       if(size<.01)return;
       int family=changed?Art.Mechanical:WingStyle(3,Crossing),kind=ShellKind(3,Crossing);
       bool cracks=!changed&&cracked;
       int look=changed?0:Costume(season,3,Crossing,cracks);
       int pattern=(int)((21+Crossing*5+((uint)Seed%12))%12);
       Bird(g,Shell(look,cracks,pattern,kind),point.X,point.Y,size,changed?-Course:Course,
            Beat(ms,3,family),0,0,family,look,ms);
     }
     bool cracked;
   }
   static void CircuitLights(M.DrawingContext g,double sec){
     for(int face=0;face<3;face++)for(int j=0;j<5;j++){
       double row=(1+(j*3+face)%7)/8.0;
       double phase=(sec*(.11+.02*j)+.15*j+.32*face)%1;
       for(int n=0;n<8;n++){
         double u=phase-n*.014;
         if(u<=0)continue;
         double v=u<.42?row:row+.125;
         double a=u<.42?u:u<.545?.42:u-.125;
         if(u>=.42&&u<.545)v=row+u-.42;
         var p=Art.Facet(face,j%2==0?a:v,j%2==0?v:a);
         double b=Math.Min(1,(1-u)*13)*(1-n*.12);
         g.DrawRectangle(Tint(M.Brushes.LawnGreen,b),null,new System.Windows.Rect(p.X-1,p.Y-1,2.5,2.5));
         if(n==0)Signal(g,p.X,p.Y,M.Brushes.LimeGreen,b);
       }
     }
   }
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
   // A diving approach, a level firing pass and a climbing turn. Project
   // each plane from the same moving frame as the two gun barrels.
   struct FighterPose {
     readonly double x,y,k,cy,sy,cp,sp,cr,sr;
     internal FighterPose(double w,double h,double t){
       double pull=Math.Max(0,t-1.05),near=Math.Max(0,t);
       x=w*(.735-.082*t+.002*t*t-.009*near*near*near);
       y=h*(.38+.096*t-.011*t*Math.Abs(t)-.115*pull*pull);
       k=Math.Min(w/1280,h/720)*(.37+.58/(1+Math.Exp(-1.15*(t-.5))));
       double bank=.52*Math.Exp(-Math.Pow((t+2.65)/.98,2))-.86*Math.Exp(-Math.Pow((t-2.07)/.82,2));
       double yaw=-.51+.20*Math.Sin((t+.5)*1.17)-.38*Math.Min(1,near*.53);
       double pitch=.22-.49*Math.Tanh(1.9*pull);
       cy=Math.Cos(yaw);sy=Math.Sin(yaw);cp=Math.Cos(pitch);sp=Math.Sin(pitch);cr=Math.Cos(bank);sr=Math.Sin(bank);
     }
     internal P Project(double u,double v,double z){
       double lateral=cr*u-sr*v,vertical=sr*u+cr*v;
       double depth=cp*z-sp*vertical;
       double scale=k*850/(850+sy*lateral-cy*depth);
       return new P(x+scale*(cy*lateral+sy*depth),y+scale*(cp*vertical+sp*z));
     }
     internal P Muzzle(int side){return Project(side*14,32,49);}
     void Panel(M.DrawingContext g,int side){
       P c=Project(side*121,0,0);
       var dx=(Project(side*121,0,-110)-Project(side*121,0,110))/220;
       var dy=(Project(side*121,132,0)-Project(side*121,-132,0))/264;
       g.PushTransform(new M.MatrixTransform(dx.X,dx.Y,dy.X,dy.Y,c.X,c.Y));
       Sprite(g,A.SolarWing,0,0,1,side<0?.82:1);
       g.Pop();
     }
     internal void Draw(M.DrawingContext g){
       Panel(g,-1);
       for(int i=-1;i<=1;i+=2){
         g.DrawLine(new M.Pen(M.Brushes.DarkSlateGray,30*k),Project(i*24,0,0),Project(i*121,0,0));
         g.DrawLine(new M.Pen(M.Brushes.SlateGray,18*k),Project(i*24,-4,0),Project(i*121,-4,0));
         g.DrawLine(new M.Pen(M.Brushes.LightSteelBlue,3*k),Project(i*26,-12,0),Project(i*121,-12,0));
         for(int j=56;j<120;j+=12)
           g.DrawLine(new M.Pen(M.Brushes.Black,2*k),Project(i*j,-12,0),Project(i*j,12,0));
       }
       Sprite(g,A.Guests[11],x,y,k);
       var c=Project(0,0,39);
       var dx=(Project(40,0,39)-Project(-40,0,39))/80;
       var dy=(Project(0,40,39)-Project(0,-40,39))/80;
       g.PushTransform(new M.MatrixTransform(dx.X,dx.Y,dy.X,dy.Y,c.X,c.Y));
       Sprite(g,A.Canopy,0,0,1);
       g.Pop();
       for(int i=-1;i<=1;i+=2){
         g.DrawLine(new M.Pen(M.Brushes.Black,10*k),Project(i*14,32,29),Muzzle(i));
         g.DrawEllipse(M.Brushes.DarkOliveGreen,null,Muzzle(i),4*k,4*k);
       }
       Panel(g,1);
     }
   }
   static readonly M.Brush Flash=LensGradient(0xffffffff,0xfffff49b,0xeeffb417,0x88ff5204,0x00fc3601);
   static void Detonation(M.DrawingContext g,P center,double t,double h,long pass){
     if(t<0||t>.9)return;
     double f=t/.9,fade=(1-f)*(1-f);
     double radius=h*(.065+.17*Math.Sin(Math.Min(1,f*3)*Math.PI/2));
     g.PushOpacity(fade);
     g.DrawEllipse(Flash,null,center,radius,radius);
     for(int i=0;i<36;i++){
       double a=i*2.4,extent=h*(.1+.31*Rand(i,pass,966))*Math.Sqrt(f);
       var ray=new System.Windows.Vector(Math.Cos(a),Math.Sin(a));
       P tip=center+ray*extent;
       double r=h*(.009+.039*Rand(i,pass,967))*(1-f);
       if(i%3==0)g.DrawEllipse(Flash,null,tip,r*1.7,r*1.7);
       g.DrawLine(new M.Pen(M.Brushes.Orange,r*.19),tip-ray*extent*.22,tip);
       g.DrawEllipse(M.Brushes.LightYellow,null,tip,r*.14,r*.14);
     }
     g.Pop();
   }
   internal static void Intercept(M.DrawingContext g,double w,double h,double dt,long pass,double dir,Reservoir lake,double floor){
     if(dt< -5||dt>4.2)return;
     // Mirror the entire encounter so weapon fire stays registered to the hull.
     if(dir>0)g.PushTransform(new M.ScaleTransform(-1,1,w*.5,h*.5));
     double scale=Math.Min(w/1280,h/720),span=scale*.73;
     var target=new P(.315*w,.59*h);
     var velocity=new System.Windows.Vector(-.17*w,.024*h);
     int family=WingStyle(8,pass);
     if(dt<0){
       var egg=target+velocity*dt;
       Bird(g,A.Plain[ShellKind(8,pass)],egg.X,egg.Y,span,-1,Beat(6000+dt*1000,8,family),0,0,family);
     }
     if(dt<3.85)new FighterPose(w,h,dt).Draw(g);
     // Each bolt keeps the muzzle position at launch. The first two
     // pairs bracket the moving target and the third pair converges.
     // Missed rounds can leave a short preview window before they fade.
     g.PushClip(new M.RectangleGeometry(new System.Windows.Rect(0,0,w,h)));
     for(int burst=0;burst<3;burst++){
       double hit=(burst-2)*.47,fire=hit-.39,age=dt-fire;
       if(age<0||age>.94||burst==2&&dt>0)continue;
       var pose=new FighterPose(w,h,fire);
       for(int side=-1;side<=1;side+=2){
         P start=pose.Muzzle(side);
         P aim=target+velocity*hit;
         if(burst<2)aim.Y+=(burst==0?-1:1)*h*.18+side*scale*9;
         else aim.Y+=side*5*scale;
         if(age<.094){
           double power=1-age/.094;
           g.DrawEllipse(Spill,null,start,23*scale*power,23*scale*power);
           g.DrawEllipse(M.Brushes.White,null,start,5*scale*power,5*scale*power);
         }
         var ray=aim-start;
         Laser(g,start+ray*Math.Max(0,(age-.063)/.39),start+ray*(age/.39),scale*.82,1);
       }
     }
     g.Pop();
     if(dir>0)g.Pop();
     if(dt>=0){
       // Splash coordinates belong to the screen-space reservoir.
       if(dir>0)target.X=w-target.X;
       Break(g,target.X,target.Y,dir*w*.0646,span*4,h,dt,pass,0,10,floor,lake,dir,Beat(6000,8,family),true);
       Detonation(g,target,dt,h,pass);
     }
   }
   internal static void Strike(M.DrawingContext g,double w,double h,double t,double x,double y,double scale,double angle,long pass,bool demo,Reservoir lake,double floor){
     double dt=(t-.565)*(demo?5.2:23.5);
     double px=w*.315,py=h*.54,span=scale*(demo?.58:.78);
     double approach=(w*.315+span*170)/(demo?2.92:6);
     if(dt<0&&dt>-(demo?3:6)){
       int family=WingStyle(8,pass);
       Bird(g,A.Plain[ShellKind(8,pass)],px+dt*approach,py-dt*h*.026,span,1,Beat(8000+dt*1000,8,family),0,0,family);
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
