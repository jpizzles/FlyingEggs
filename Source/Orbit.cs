using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using W=System.Windows;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal readonly BitmapSource[] Guests=new BitmapSource[12];
   internal BitmapSource Helmet,Skull,Hull;
   internal readonly BitmapSource[] Aliens=new BitmapSource[16],Floaters=new BitmapSource[2];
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
   static BitmapSource Mask(){
     return Pixels(46,46,null,delegate(Graphics g){
       // Bone plates, uneven teeth and a glowing hairline fracture in the visor.
       Orb(g,0x151124,2,1,42,43);
       Orb(g,0x877888,5,4,36,27);
       Poly(g,0x877888,8,23,37,21,31,40,25,44,17,42);
       Orb(g,0xf8eacb,6,3,33,23);
       Poly(g,0xffefdb,8,20,34,21,35,26,30,28,28,40,18,40,14,27,8,26);
       Stroke(g,0xffffff,2,9,12,15,7,22,6);
       Stroke(g,0x885e60,1,27,3,22,8,25,9,22,15);
       Poly(g,0x23172e,9,13,14,11,20,16,18,21,12,22,9,20);
       Poly(g,0x23172e,25,16,31,11,36,13,34,21,28,22,25,20);
       Orb(g,0xff593a,11,15,3,3);Orb(g,0xff593a,27,15,3,3);
       Poly(g,0x342432,22,19,19,25,24,25);
       Orb(g,0x1b1025,15,26,15,14);Orb(g,0x813144,19,35,8,4);
       for(int x=18;x<=26;x+=4){Box(g,0xd3b486,x,26,2,3);Box(g,0xfff7e5,x,38,2,2);}
     });
   }
   static BitmapSource Breach(){
     return Pixels(76,40,null,delegate(Graphics g){
       Box(g,ink,2,10,72,23);Box(g,shadow,3,11,70,21);
       Box(g,mid,4,12,68,15);Box(g,white,5,13,66,8);
       for(int i=6;i<75;i+=57){Box(g,ink,i,8,6,26);Box(g,mid,i+1,9,3,21);}
       for(int i=14;i<63;i+=5)Box(g,shadow,i,23,2,2);
       Stroke(g,0xffffff,4,56,11,40,17,47,20,37,23,40,28,25,32);
       Stroke(g,0x23192a,3,55,10,40,16,47,19,37,22,40,27,25,32);
       Stroke(g,0x211830,2,40,16,31,17,32,14,24,12);
       Poly(g,0x2f202f,47,10,55,6,60,12,44,17);
       Stroke(g,0x92ddfb,2,45,13,56,9);
     });
   }
   static BitmapSource AlienHead(bool other,int jaw){
     // Two armoured burrowers, with separate jaw poses for the snarl.
     return Pixels(58,64,null,delegate(Graphics g){
       int edge=0x110f20,plate=other?0x484356:0x253957,rim=other?0xd17965:0x79adbf;
       int glow=other?0xffb733:0xff363c;
       for(int i=0;i<5;i++){
         int x=5+i*10,y=Math.Abs(2-i)*4;
         Poly(g,edge,x,2+y,x+9,14+y,x+11,26,x,25);
         Stroke(g,rim,1,x,2+y,x+6,15+y);
       }
       Orb(g,edge,5,12,48,44);
       for(int side=-1;side<=1;side+=2){
         var state=g.Save();g.TranslateTransform(29,0);g.ScaleTransform(side,1);
         Poly(g,plate,0,12,11,14,23,20,20,28,9,26,2,32);
         for(int i=0;i<3;i++){
           int d=4*i;
           Stroke(g,rim,1,1,13+d,9,15+d,19,20+d);
           Stroke(g,edge,2,1,15+d,8,18+d,16,22+d);
         }
         Poly(g,0x090818,1,33,11,26,24,25,18,35,6,37);
         Poly(g,glow,6,33,18,27,15,32,9,34);
         Box(g,0xffedbe,10,31,3,2);
         Poly(g,plate,13,37,27,30,22,46,11,53,16,43);
         Stroke(g,rim,2,15,38,25,33,20,45);
         Poly(g,0xbba696,18,41,20,45,16,51+jaw,9,53+jaw,14,49+jaw);
         Stroke(g,0xffedbd,1,19,43,16,49+jaw,11,52+jaw);
         g.Restore(state);
       }
       Poly(g,0x16101e,19,34,38,34,41,44,34,51+jaw,24,51+jaw,17,43);
       Orb(g,0x781931,21,37,16,10+jaw);
       Orb(g,0x150817,23,38,12,7+jaw);
       for(int i=0;i<5;i++){
         int x=19+i*4,h=4+Math.Abs(i-2);
         Poly(g,0xf5e6bc,x,36,x+4,36,x+2,36+h);
         Poly(g,0xd6b795,x+1,46+jaw,x+4,46+jaw,x+2,47+jaw-h);
       }
       Stroke(g,plate,3,20,47+jaw,29,50+jaw,38,47+jaw);
       Stroke(g,rim,1,21,47+jaw,29,49+jaw,37,47+jaw);
     });
   }
   static BitmapSource Drifter(bool foot){
     return Pixels(48,66,null,delegate(Graphics g){
       int border=0x522d3c,shade=0xb56853,skin=0xf1a77b,light=0xffce9e;
       if(foot){
         // Dorsal view with an arched instep and individually painted nails.
         Poly(g,border,7,17,11,8,23,9,41,19,42,28,32,41,30,58,24,63,14,61,12,56,13,42);
         Poly(g,shade,9,16,15,10,38,19,40,27,29,42,29,57,24,61,15,59,14,54,15,42);
         Poly(g,skin,10,16,15,10,35,20,37,27,26,41,26,55,22,59,15,56,16,39);
         Stroke(g,light,3,13,22,18,35,19,52);
         Stroke(g,0xd58a67,1,27,25,22,41);
         Orb(g,light,14,49,5,6);
         for(int i=4;i>=0;i--){
           int x=new[]{5,16,24,31,37}[i],y=new[]{3,4,7,11,16}[i],w=new[]{12,9,8,7,7}[i];
           Orb(g,border,x,y,w,17-i*2);Orb(g,skin,x+1,y+1,w-2,17-i*2);
           Orb(g,0x8d1237,x+1,y+2,w-2,10-i);
           Orb(g,0xea1837,x+2,y+2,w-3,8-i);
           Box(g,0xffbba5,x+3,y+3,i==0?4:1,1);
         }
       }else{
         for(int j=0;j<4;j++){
           int x=12+9*j,y=new[]{11,4,7,15}[j];
           Stroke(g,border,9,17+6*j,34,x,y+4);Orb(g,border,x-4,y,9,10);
           Stroke(g,skin,6,17+6*j,34,x,y+4);Orb(g,light,x-3,y+1,6,9);
           Stroke(g,shade,1,x-2,y+10,x+2,y+9);
         }
         Orb(g,border,10,25,33,31);Orb(g,skin,12,24,29,29);
         Stroke(g,border,11,18,45,7,31);Stroke(g,skin,8,20,46,6,30);
         Orb(g,light,3,27,7,8);Box(g,shade,19,48,17,12);Box(g,skin,20,46,13,13);
         Stroke(g,shade,2,19,33,26,37,29,46);Stroke(g,light,2,34,33,36,42,32,48);
       }
     });
   }
   void SpaceArt(){
     Guests[6]=BattleStation();Guests[7]=Starship();Guests[8]=Leviathan();
     Guests[9]=Collector();Guests[10]=CircuitCube();Guests[11]=Interceptor();Skull=Mask();Hull=Breach();
     for(int j=0;j<Aliens.Length;j++)Aliens[j]=AlienHead(j>=8,j%8);
     Floaters[0]=Drifter(true);Floaters[1]=Drifter(false);
     for(int j=0;j<Swimmer.Length;j++)Swimmer[j]=Suit(false,j*Math.PI*2/Swimmer.Length);
     for(int j=0;j<Wheels.Length;j++)Wheels[j]=Car(j*Math.PI*2/Wheels.Length);
     Guests[0]=Station();Guests[1]=Satellite();Guests[2]=Swimmer[0];Guests[3]=Wheels[0];Guests[4]=Suit(true);
     Helmet=Pixels(50,48,null,delegate(Graphics g){Visor(g,0,0);});
   }
 }
 internal sealed partial class Flight {
   internal static readonly string[] Visitors={"International Space Station","Starlink satellite","Spacewalking astronaut","Tesla Roadster","Frozen astronaut","Frankie","Death Star","Starship Enterprise","Leviathan","Collector","Circuit cube","Twin-panel fighter","Yolk hunter","Mothership"};
   static readonly M.Brush[,] Light=MakeLight();
   static M.Brush[,] MakeLight(){
     var colors=new[]{M.Colors.LightSteelBlue,M.Colors.AliceBlue,M.Colors.Wheat};
     var lights=new M.Brush[3,32];
     for(int c=0;c<3;c++)for(int b=0;b<32;b++){
       var rgb=colors[c];rgb.A=(byte)(10+b*7);var brush=new M.SolidColorBrush(rgb);brush.Freeze();lights[c,b]=brush;
     }
     return lights;
   }
   internal static void Sky(M.DrawingContext g,double w,double h,double ms,Gravity field=null){
     double scale=Math.Max(.64,Math.Min(h/940,w/1560));
     int count=(int)Math.Max(60,Math.Min(460,w*h/(9700*scale*scale)));
     for(int i=0;i<count;i++){
       double x=Rand(i,0,112)*w,y=Rand(i,0,113)*h;
       double size=Rand(i,0,114),time=ms*.001,ph=Rand(i,0,116)*6.28;
       double wave=.5+.5*Math.Sin(time*(.39+.64*Rand(i,0,117))+ph);
       if(i%5==0)wave=.45*wave+.55*Math.Pow(.5+.5*Math.Sin(time*4.42+ph),4);
       double s=scale*(1.04+size*size*1.96);
       if(field!=null&&field.Open>0)field.Star(ref x,ref y,ref s);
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
   // One turn per event. October adds two entries to the same shuffle.
   internal const int Hole=14,Witch=15,Crawler=16;
   internal static int EventCount(int season){return season==10?Crawler+1:Hole+1;}
   static readonly int[] bag=new int[Crawler+1];
   static int bagCount;
   static int bagSeed;
   static long bagRound=-1;
   internal static int GuestIndex(long pass,int season=0){
     int count=EventCount(season);
     long round=pass/count;
     if(bagRound!=round||bagSeed!=Seed||bagCount!=count){
       bagCount=count;
       for(int i=0;i<count;i++)bag[i]=i;
       for(int i=count-1;i>0;i--){
         int j=(int)(Rand(i,round,932)*(i+1));
         int old=bag[j];bag[j]=bag[i];bag[i]=old;
       }
       if(round>0&&bag[0]==(int)(Rand(count-1,round-1,932)*count)){
         int old=bag[0];bag[0]=bag[1];bag[1]=old;
       }
       bagSeed=Seed;bagRound=round;
     }
     return bag[pass%count];
   }
   static void Signal(M.DrawingContext g,double x,double y,M.SolidColorBrush color,double power){
     if(power<.03)return;
     g.DrawEllipse(Tint(color,power*.12),null,new W.Point(x,y),7,7);
     g.DrawEllipse(Tint(color,power*.29),null,new W.Point(x,y),4,4);
     g.DrawEllipse(Tint(color,power),null,new W.Point(x,y),2,2);
     g.DrawEllipse(Tint(M.Brushes.White,power),null,new W.Point(x,y),1,1);
   }
   static void Peek(M.DrawingContext g,double x,double y,double sec,int which){
     double u=(sec+(which==0?.22:2.68))%(which==0?4.7:5.4);
     double t=Math.Max(0,Math.Min(1,Math.Min((u-.18)/.85,(3.78-u)/.47)));
     double rise=t*t*(3-2*t);
     var port=new W.Point(x,y);
     g.DrawEllipse(M.Brushes.SlateGray,null,port,17,6);
     g.DrawEllipse(M.Brushes.Black,null,port,15,4);
     if(rise<=0)return;
     int jaw=(int)(7.9*Math.Pow(.5-.5*Math.Cos(3.9*u),4));
     g.PushClip(new M.RectangleGeometry(new W.Rect(x-22,y-49,44,50)));
     g.PushTransform(new M.RotateTransform((which==0?-1:1)*(7+9*Math.Sin(u*2.4)),x,y));
     Sprite(g,A.Aliens[which*8+jaw],x,y+22-39*rise,.71);
     g.Pop();g.Pop();
     if(t>.38)for(int side=-1;side<=1;side+=2)
       for(int j=0;j<3;j++){
         double tip=x+side*(10+3*j);
         g.DrawLine(new M.Pen(M.Brushes.SlateGray,2.6),new W.Point(tip-side*2,y-5),new W.Point(tip,y));
         g.DrawLine(new M.Pen(M.Brushes.Wheat,1.4),new W.Point(tip,y),new W.Point(tip-side,y+4-j));
       }
   }
   static void Castaway(M.DrawingContext g,double sec,bool demo,double x,double y,double angle,double scale){
     // Release in station coordinates, then coast independently in screen
     // space with the transverse velocity inherited at the moment of escape.
     for(int i=0;i<2;i++){
       double age=sec-(i==0?.46:demo?2.57:9.1);
       double life=demo?2.54:5.8;
       if(age<0||age>life)continue;
       double elapsed=age/life,theta=(angle-9*age/(demo?5.2:23.5))*Math.PI/180;
       double dx=15*Math.Cos(theta)+10*Math.Sin(theta),dy=15*Math.Sin(theta)-10*Math.Cos(theta);
       double vx=i==0?158:-154,vy=i==0?-81:-95;
       double fade=Math.Min(1,Math.Min(10*elapsed,(1-elapsed)*6));
       DrawPiece(g,A.Floaters[i],x+scale*(dx+vx*elapsed),y+scale*(dy+vy*elapsed),
         scale*.63,scale*.63,(i==0?-26:114)+(i==0?219:-313)*elapsed,fade);
     }
   }
   static void Vent(M.DrawingContext g,double sec){
     Sprite(g,A.Hull,0,0,1);
     Peek(g,-33,-8,sec,0);Peek(g,29,18,sec,1);
     // The vent is fixed to the breach. Ice crystals spread, then fade.
     for(int i=0;i<30;i++){
       double age=(sec*(1.27+.52*Rand(i,0,535))+i*.618)%1;
       double x=15+age*(26+Rand(i,0,536)*29),y=-10-age*(40+Rand(i,0,538)*36);
       double r=1.2+age*(1.5+Rand(i,0,541)*6);
       var point=new W.Point(x,y);
       g.DrawEllipse(Tint(M.Brushes.LightCyan,.32*(1-age)),null,point,r,r*1.24);
       if(i%3==0)g.DrawEllipse(Tint(M.Brushes.White,1-age),null,point,.9,1.5);
     }
     Signal(g,15,-10,M.Brushes.LightCyan,.81+.17*Math.Sin(17*sec));
     Signal(g,-41,1,M.Brushes.Red,Pulse(sec,1,0));
   }
   static void ChristmasLights(M.DrawingContext g,double sec){
     // Alternate two circuits, retaining a little colour between flashes.
     int n=0;
     for(int end=-1;end<=1;end+=2){
       for(int side=-1;side<=1;side+=2){
         for(int i=0;i<5;i++)Bulb(g,side*(41+i*16),end*67-2,sec,n++);
         for(int i=1;i<=3;i++)Bulb(g,side*110,end*16*i-2,sec,n++);
       }
       Bulb(g,-1,end*50,sec,n++);
     }
   }
   static void Bulb(M.DrawingContext g,int x,int y,double sec,int index){
     bool red=index%2==0;
     double wave=Math.Cos(sec*Math.PI*1.12);
     double power=.58+.42*Math.Tanh(3*(red?wave:-wave));
     var color=red?M.Brushes.Red:M.Brushes.SpringGreen;
     var pos=new W.Point(x,y);
     g.DrawEllipse(Tint(color,.16*power),null,pos,8,8);
     g.DrawEllipse(Tint(color,.35*power),null,pos,5,5);
     g.DrawEllipse(Tint(color,.32+.68*power),null,pos,2.8,3.2);
     g.DrawEllipse(Tint(M.Brushes.White,power),null,new W.Point(x-.4,y-.75),1.3,1.5);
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
   internal static double Arrival(long pass,double rate=1,int season=0){
     double date=(pass*VisitorPeriod+65000+Rand(2,pass,178)*88000)/rate;
     int id=GuestIndex(pass,season);
     if(id!=12&&id!=13)return date;
     // Center the action on the exact instant a low egg crosses the cannon.
     double period=Duration(3),offset=LaneOffset(3);
     long c=(long)((date+11750+offset)/period);
     return c*period-offset+(period+Rand(3,c,73)*1020)*.5-11750;
   }
   internal static void Orbit(M.DrawingContext g,double w,double h,double ms,int preview=-1,int season=0,Gravity field=null,Reservoir lake=null,double bottom=0,double rate=1,int substitute=-1){
     long pass=(long)(ms*rate/VisitorPeriod);
     int id=preview>=0?preview:substitute>=0?substitute:GuestIndex(pass,season);
     if(id>=Hole)return;
     double t=preview>=0?ms/5200:(ms-Arrival(pass,rate,season))/23500;
     if(t<0||t>1)return;
     double scale=preview>=0?Math.Min(h/235,w/420):Math.Min(h/1080,w/1800)*(id==0?.92:id==1?1:.84);
     if(id==1&&preview>=0)scale*=1.32;
     double dir=Rand(id,pass,176)<.5?-1:1;
     double x=preview>=0?w*(.35+.28*t):w*.5+dir*(t-.5)*(w+scale*430);
     double y=preview>=0?h*.5:h*(.22+Rand(9,pass,144)*.43+(t-.5)*.2);
     double angle=id==0?-18+9*t:id==1?19+t*8:id==3?-9+17*t:-17+41*t;
     double sec=t*(preview>=0?5.2:23.5);
     if(id>=12){
       HuntPass.Demo(g,w,h,t,id);return;
     }
     if(id==6){
       x=w*.74;y=h*(preview>=0?.45:.34);
       if(preview<0){
         double v=Math.Max(0,1-3*Math.Min(t,1-t));
         x+=v*v*(w*.26+scale*154);
         y+=h*(t-.5)*.18;
       }
       angle=-6+10*t;

     }
     if(id==9||id==10){
       double start=Arrival(pass,rate,season),now=preview>=0?start+23500*t:ms;
       var tow=new Tow(w,h,now,start,new Options());
       tow.Paint(g,w,h,now,pass,id==10,season);return;
     }
     if(id==11){
       Intercept(g,w,h,(t-.5)*(preview>=0?9.6:23.5),pass,dir,lake,bottom>0?bottom:h);
       return;
     }
     if(id==8){
       angle=(preview>=0?-1:dir)*(6-10*t+2*Math.Sin(6*t));
       if(preview>=0){scale*=.87;x=w*(.55-.10*t);}
     }
     double jump=-1;
     if(id==7){
       // Level the hull, hold briefly, then accelerate on its new heading.
       if(preview>=0)dir=-1;
       double align=Math.Max(0,Math.Min(1,(t-.49)/.18));
       align=align*align*(3-2*align);
       angle=(preview>=0?-1:dir)*(-14+34*t+3*Math.Sin(9*t))*(1-align);
       jump=(t-.76)*(preview>=0?5.2:23.5);
       double glide=Math.Min(.69,t);
       if(preview>=0)x=w*(.61-.23*glide);
       else{
         x=w*.5+dir*(glide-.5)*(w+scale*430);
         y=h*(.22+Rand(9,pass,144)*.43+(glide-.5)*.2);
       }
       if(jump>=.82)return;
       if(jump>0)x+=dir*(w*.71+scale*230)*Math.Pow(Math.Min(1,jump/.4),3);
     }
     bool bent=false;
     if(field!=null&&field.Bend(g,300,pass,x,y,out bent))return;
     if(id==5){
       if(preview>=0)g.PushClip(new M.RectangleGeometry(new W.Rect(0,0,w,h)));
       g.PushTransform(new M.TranslateTransform(x,y));
       g.PushTransform(new M.RotateTransform(-4+7*t));
       g.PushTransform(new M.ScaleTransform(scale,scale));
       if(season==12){
         g.PushTransform(new M.TranslateTransform(0,21));g.PushTransform(new M.ScaleTransform(.82,.82));
       }
       Frankie(g,sec,season,preview>=0?5.2:23.5);
       if(season==12){g.Pop();g.Pop();}
       g.Pop();g.Pop();g.Pop();if(preview>=0)g.Pop();if(bent)g.Pop();return;
     }
     var picture=id==2?A.Swimmer[(int)(sec*12)%48]:id==3?A.Wheels[WheelFrame(sec)]:A.Guests[id];
     g.PushTransform(new M.TranslateTransform(x,y));
     g.PushTransform(new M.RotateTransform(angle));
     g.PushTransform(new M.ScaleTransform((id==3||id==7||id==8)&&dir>0&&preview<0?-scale:scale,scale));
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
     if(id==7&&jump>-.38){
       double distance=jump<=0?0:(w*.71/scale+230)*Math.Pow(Math.Min(1,jump/.4),3);
       Warp(g,jump,distance);
       if(jump>=.4){g.Pop();g.Pop();g.Pop();if(bent)g.Pop();return;}
     }
     Sprite(g,picture,0,0,1,preview<0?.79:1);
     if(id==6||id==7)Beacons(g,id,sec);
     if(id==8){
       // Light travels under the ribs, followed by a slow pulse at the vent.
       for(int i=0;i<12;i++){
         double wave=.5+.5*Math.Cos(sec*2.4-i*.54);
         Signal(g,-76+i*10,-10+7*Math.Sin(i*.28-2.7),M.Brushes.DarkOrange,.12+.84*Math.Pow(wave,5));
       }
       Signal(g,83,-4,M.Brushes.LightCyan,.38+.57*Math.Sin(sec*1.8)*Math.Sin(sec*1.8));
       Signal(g,155,5,M.Brushes.CadetBlue,Pulse(sec,3.2,0));
     }
     if(season==10&&id==2)Sprite(g,A.Skull,-8,-55,.89);
     if(season==12&&id==2){
       // Anchor the brim to the top of the visor, inside the suit transform.
       g.PushTransform(new M.TranslateTransform(-6.5,-42));
       g.PushTransform(new M.ScaleTransform(.62,.62));
       Hat(g,1,sec*1000);
       g.Pop();g.Pop();
     }
     if(id==0&&season==10){
       Vent(g,sec);
     }else if(id==0&&season==12){
       ChristmasLights(g,sec);
     }else if(id==0){
       Signal(g,-106,-65,M.Brushes.OrangeRed,Pulse(sec,2.3,0));
       Signal(g,104,61,M.Brushes.AliceBlue,Pulse(sec,2.3,1.15));
       Signal(g,-105,61,M.Brushes.AliceBlue,Pulse(sec,3.1,.7));
       Signal(g,104,-65,M.Brushes.Red,Pulse(sec,3.1,2.3));
       Signal(g,-2,-54,M.Brushes.LightSkyBlue,Pulse(sec,3.7,1.7));
       Signal(g,-1,47,M.Brushes.White,Pulse(sec,4.17,2.1));
     }else if(id==1){
       Reflect(g,t,sec,season==12);
       Signal(g,42,-50,M.Brushes.LightCyan,Math.Pow(.5+.5*Math.Sin(sec*1.67),8));
     }else if(id==3){
       Signal(g,-81,9,M.Brushes.LemonChiffon,bright);Signal(g,-89,12,M.Brushes.Ivory,bright);
       Signal(g,87,-7,M.Brushes.Red,bright*.7);
     }
     g.Pop();g.Pop();g.Pop();
     if(id==0&&season==10)Castaway(g,sec,preview>=0,x,y,angle,scale);
     if(id==4)DrawPiece(g,A.Helmet,x+scale*(72+42*t),y-scale*(39+29*t),scale,scale,-42-125*t,preview<0?.7:1);
     if(id==6)Strike(g,w,h,t,x,y,scale,angle,pass,preview>=0,lake,bottom>0?bottom:h);
     if(bent)g.Pop();
   }
 }
}
