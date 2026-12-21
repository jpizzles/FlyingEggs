using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   // Three loose wraps. Each pair of points describes a socket on the front
   // or the side of the case, with a small sag in the flex between bulbs.
   static readonly int[][] Cords={
     new[]{-65,-20,-50,-12,-31,-7,-10,-3,10,-8,30,-10,50,-20,66,-30},
     new[]{-65,24,-49,29,-30,35,-10,29,10,34,28,26,46,12,66,4},
     new[]{-65,-14,-48,-8,-30,-9,-10,4,10,18,29,20,47,10,66,-6},
     new[]{-65,26,-48,31,-30,30,-10,21,8,1,28,-9,49,-11,66,-25},
     new[]{-65,-22,-50,-17,-31,-13,-11,-6,10,7,29,6,48,-9,66,-23},
     new[]{-65,22,-48,27,-29,22,-10,30,10,35,28,32,47,18,66,14}
   };
   static readonly int[] Gems=Colors("ff2734 00e2fa ffb20b bd52ff 4cec46 ff4f96 397aff ff6417");
   static readonly BitmapSource[,,] Lights=new BitmapSource[2,3,8];
   internal static BitmapSource LightString(bool wide,int wrap,double time){
     int frame=(int)(time/155)%8;
     int size=wide?1:0;
     var cached=Lights[size,wrap-1,frame];
     if(cached!=null)return cached;
     return Lights[size,wrap-1,frame]=Pixels(252,186,null,delegate(Graphics g){
       g.TranslateTransform(126,93);
       for(int row=0;row<2;row++){
         int[] path=Cords[(wrap-1)*2+row];
         var knots=new Point[8];
         for(int i=0;i<8;i++){
           int x=path[2*i],y=path[2*i+1];
           knots[i]=wide?new Point((int)(x*1.43),y+(int)(x*.09)-3+row*6):new Point(x,y);
         }
         using(var wire=new System.Drawing.Drawing2D.GraphicsPath()){
           for(int i=1;i<knots.Length;i++){
             var a=knots[i-1];var b=knots[i];
             wire.AddBezier(a.X,a.Y,a.X+5,a.Y+4,b.X-6,b.Y+2,b.X,b.Y);
           }
           using(var outline=new Pen(C(0x121525),4))g.DrawPath(outline,wire);
           using(var sheen=new Pen(C(0x34725c),1.5f))g.DrawPath(sheen,wire);
         }
         for(int i=0;i<knots.Length;i++){
           var state=g.Save();
           g.TranslateTransform(knots[i].X,knots[i].Y);
           g.RotateTransform((float)(Math.Sin(i*3.7+wrap+row)*33));
           int jewel=Gems[(i*3+wrap+row*5)%8];
           double strength=.5+.5*Math.Cos((frame+i*3+row)*Math.PI/4);
           using(var aura=new SolidBrush(Color.FromArgb(28+(int)(32*strength),C(jewel)))){
             g.FillEllipse(aura,-10,-3,20,20);g.FillEllipse(aura,-7,0,14,14);
           }
           Stroke(g,0x112421,6,0,0,0,5);Stroke(g,0x94b691,1,-2,2,2,2);
           Orb(g,0x281931,-5,3,10,12);
           Orb(g,jewel,-4,4,8,10);
           using(var shine=new SolidBrush(Color.FromArgb(60+(int)(175*strength),Color.White)))
             g.FillEllipse(shine,-2,5,4,6);
           Orb(g,0xffffff,-3,5,2,3);
           g.Restore(state);
         }
       }
     },true);
   }
   internal BitmapSource[] Caps=new BitmapSource[3],Monster=new BitmapSource[2],
     SlimeDrip=new BitmapSource[12],SlimeShell=new BitmapSource[12],SlimeSpread=new BitmapSource[30];
   internal BitmapSource Slime,Pom,Rotten;
   internal readonly BitmapSource[] Witch=new BitmapSource[64];
   static readonly int[] venom=Colors("0c1110 102315 153119 1b4119 274b13 3b5e10 527716 709516 91b81a bbdc22 dbf54c f1ffb1");
   static readonly int[] rot=Colors("160f18 2d191e 493325 64412b 735735 898045 a49a5a ceb674 e6d18e f4e7b7");
   static BitmapSource Spoiled(){
     return Pixels(112,144,delegate(int x,int y){
       double v=(y-71.0)/62,u=(x-55.5)/(47+v*7.4),r=Sq(u)+Sq(v);
       if(r>1)return 0;
       double z=Math.Sqrt(1-r),n=Noise(x,y),stain=Noise(x/3,y/4);
       double tone=.35+.38*z-.18*u-.21*v+.11*(n-.45)+.09*Math.Sin(x*.22+Math.Cos(y*.29));
       double hole=Sq((x-37)/22.0)+Sq((y-78)/33.0)+.15*Math.Sin(x*.7)+.18*Math.Cos(y*.45)+.16*stain;
       if(hole<1.02){
         if(hole>.83)return Pick(rot,n*.22+.09+(y>76?.34:0));
         if(y<74+Math.Cos(x*.3)*6)return Pick(rot,n*.16);
         return Pick(venom,.34+.29*Math.Sin(y*.29+x*.07)+.16*n);
       }
       if(hole<1.27)return Pick(rot,.56+.38*stain);
       if(r>.93)return Pick(rot,.15);
       double mold=Math.Sin(x*.21)+Math.Cos(y*.24+x*.11)+Math.Cos(y*.11)+stain;
       if(mold>1.43)return Pick(moss,n*.59+.14*z);
       return Pick(rot,tone-.14*stain);
     },delegate(Graphics g){
       Stroke(g,0x291520,3,38,50,46,41,39,33,54,27,52,13);
       Stroke(g,0x381920,2,46,41,58,43,64,37,74,35);
       Stroke(g,0x361b1b,3,55,86,72,91,68,96,84,102,92,100);
       Stroke(g,0xe4c78d,1,55,89,69,93,66,97,84,104);
       for(int j=0;j<38;j++){
         int x=61+(int)(Noise(j,43)*22),y=43+(int)(Noise(j,8)*45);
         Orb(g,0x433427,x-1,y,4,4);Orb(g,j%2==1?0x65713b:0xa9b56e,x,y,3,2);
       }
       Leak(g,32,79,46);Leak(g,45,76,25);Leak(g,23,75,16);
       Orb(g,0xefffa2,26,77,8,3);
     });
   }
   static void Leak(Graphics g,int x,int y,int h){
     Stroke(g,0x142515,9,x,y,x+1,y+8,x,y+h);
     Stroke(g,0x5d8210,6,x,y,x+1,y+8,x,y+h);
     Stroke(g,0xb6d82a,2,x-1,y+2,x-1,y+h-3);
     Orb(g,0x4b6b0d,x-5,y+h-5,11,9);
     Orb(g,0xcce54b,x-3,y+h-3,4,3);
   }
   static BitmapSource Mutate(BitmapSource src,bool shell){
     int w=src.PixelWidth,h=src.PixelHeight;
     int[] pixels=new int[w*h];src.CopyPixels(pixels,w*4,0);
     for(int i=0;i<pixels.Length;i++){
       int c=pixels[i],r=c>>16&255,g=c>>8&255,b=c&255;
       if(c==0||shell&&(b>90||g-b<49||r<175))continue;
       int a=(int)((uint)c>>24);
       double level=b>170?1:b>113?.92:.04+(g*.68+r*.15+b*.11)/255;
       pixels[i]=Clear(Pick(venom,level),a);
     }
     var bm=BitmapSource.Create(w,h,96,96,src.Format,null,pixels,w*4);bm.Freeze();return bm;
   }
   static BitmapSource CostumeShell(bool mummy){
     return Pixels(112,144,delegate(int x,int y){
       double v=(y-71.0)/62,u=(x-55.5)/(47+v*7.4),r=Sq(u)+Sq(v);
       if(r>1)return 0;
       if(r>.935)return C(0x21172d).ToArgb();
       double z=Math.Sqrt(1-r),f=.27+.55*z-.22*u-.14*v+.1*Noise(x,y);
       if(!mummy){
         if(Noise(x/2,y/2)>.94)f-=.14;
         return Pick(moss,f-.18*Math.Exp(-Sq((y-46)/9.0)));
       }
       double band=(y+u*12+z*5+44)%17;
       f+=.046*Math.Sin(band*3)+.03*Math.Cos(x*1.8);
       if(band<2)f-=.51;else if(band<5)f+=.13;
       return Pick(linen,f);
     },delegate(Graphics g){
       if(mummy){
         // A continuous wrap crosses the face and tucks under the top band.
         Stroke(g,0x70523b,18,14,72,49,64,89,51);
         Stroke(g,0xd9bc8f,15,14,71,49,63,89,50);
         Stroke(g,0xfdebc2,4,15,66,49,58,86,46);
         Stroke(g,0xb79169,1,16,74,50,66,89,53);
         Stroke(g,0xf6dbad,2,18,70,52,62,83,52);
         for(int j=0;j<15;j++){
           int x=23+j*4,y=74-j;
           Stroke(g,0xffedc8,1,x,y,x+1,y+2+j%3);
         }
         Stroke(g,0x91715c,17,14,84,54,99,94,105);
         Stroke(g,0xe1c79c,13,14,84,54,99,94,105);
         Stroke(g,0xffedc0,3,14,81,54,96,94,102);
         Stroke(g,0xffedc0,2,24,75,82,63);
         Stroke(g,0x775440,12,31,31,51,42,85,49);
         Stroke(g,0xceac83,10,31,30,51,41,85,48);
         Stroke(g,0xffedbb,2,32,27,51,38,84,45);
         Stroke(g,0x856752,1,29,31,53,44,85,51);
         for(int j=0;j<19;j++){
           int x=18+j*4,y=86+Math.Min(15,j*2);
           Stroke(g,0xffedc8,1,x,y,x-1,y+3+j%4);
         }
       }else{
         Poly(g,0x24172f,13,54,17,22,32,13,72,11,91,24,98,55,82,38,78,48,68,32,62,41,53,35,41,47,38,38,24,50,23,41);
         Stroke(g,0x4f3956,4,23,23,36,18,71,17,85,26);
         for(int i=0;i<11;i++)Stroke(g,0x523856,2,28+i*5,18,24+i*5,31+i%4);
         // The shell faces left. Bird mirrors the entire profile on the return flight.
         Stroke(g,0x423248,3,52,42,61,55,58,65,65,73);
         Stroke(g,0xc0d87c,1,54,41,63,55,60,65,67,73);
         for(int i=0;i<4;i++)Stroke(g,0x291530,2,51+i*2,50+i*7,61+i*2,46+i*7);
         Box(g,0x221c35,90,80,20,13);Box(g,0x7a80a0,91,82,18,9);
         Box(g,0xf2f2fb,91,83,18,3);Box(g,0x363552,97,81,2,12);

         // A heavy brow, a single forward pupil and a short, stitched lip.
         Orb(g,0x47542d,14,49,32,30);
         Orb(g,0x29172a,15,51,29,26);
         Orb(g,0xffe796,18,54,23,20);
         Orb(g,0xfff6c6,18,55,21,16);
         Orb(g,0x1c1727,18,55,12,18);
         Orb(g,0xffffff,20,59,4,4);
         Poly(g,0x382034,12,53,42,45,48,49,29,57,13,60);
         Stroke(g,0x657d3c,2,17,50,39,43);
         Poly(g,0x263024,12,69,3,79,5,83,18,83);
         Poly(g,0x9bb951,14,70,7,79,19,80);
         Stroke(g,0xd0e784,2,16,95,34,94,43,98);
         Stroke(g,0x352336,3,14,92,35,91,45,95);
         for(int i=0;i<3;i++)Stroke(g,0x342139,2,21+i*8,87,19+i*8,96);
       }
     });
   }
   static readonly int[] moss=Colors("172536 2b4038 477642 699f42 8dbc52 b8db6c e5f992");
   static readonly int[] linen=Colors("402c39 6b4942 987458 aa895f d3b485 e4cfab fcedc2 fff7df");
   static BitmapSource Cap(int n){
     return Pixels(134,86,null,delegate(Graphics g){
       if(n==0){
         Poly(g,0x75172c,8,68,23,29,44,15,67,10,89,17,115,45,85,32,77,60);
         Poly(g,0xd92633,10,61,27,29,49,16,70,13,88,19,108,39,79,26,68,54);
         Stroke(g,0xff6959,5,19,48,33,27,56,17,71,17);
         Stroke(g,0xa82135,4,46,55,60,33,73,28);
       }else if(n==1){
         Poly(g,0x113938,9,68,21,42,42,26,86,18,111,27,79,33,76,60);
         Poly(g,0x24865c,11,63,23,43,43,28,85,20,106,26,74,32,68,60);
         Stroke(g,0xf3b73f,5,22,45,45,42,70,47);
         Stroke(g,0xe54532,6,36,34,51,35,73,39);
         Stroke(g,0xffec9b,3,61,25,78,30);
       }else{
         Orb(g,0x7a1831,11,19,68,48);Orb(g,0xc4203e,14,20,61,45);
         for(int x=22;x<75;x+=7)Stroke(g,0xf55655,2,x,59,x,39,(x+45)/2,25);
         Stroke(g,0x1f6543,14,16,48,37,43,74,46);
         for(int x=15;x<72;x+=13)Stroke(g,0xffecd4,2,x,48,x+6,42,x+12,48,x+6,52,x,48);
       }
       for(int i=0;i<11;i++){
         int x=i*7+8,y=63+(i-5)*(i-5)/4;
         Orb(g,0x938797,x-7,y-8,19,18);Orb(g,0xffeed9,x-6,y-9,17,16);Orb(g,0xffffff,x-4,y-9,12,11);
       }
     });
   }
   internal void Seasons(){
     for(int i=0;i<3;i++)Caps[i]=Cap(i);
     Pom=Pixels(40,40,null,delegate(Graphics g){Tuft(g,20,18,11,11,wool);});
     Monster[0]=CostumeShell(false);Monster[1]=CostumeShell(true);
     Rotten=Spoiled();Slime=Mutate(Bead,false);
     for(int i=0;i<12;i++){SlimeDrip[i]=Mutate(Drips[i],false);SlimeShell[i]=Mutate(Cracks[i],true);}
     for(int i=0;i<30;i++)SlimeSpread[i]=Mutate(Spread[i],false);
     for(int i=0;i<Witch.Length;i++)Witch[i]=Ride(i*Math.PI*2/Witch.Length);
   }
   // Each strip is fixed at the seam. A wave takes longer to reach the hem
   // than the collar, and a second, shorter ripple runs along the lining.
   static int Billow(double u,double phase){
     double wave=2*phase-5*u;
     return (int)Math.Round(u*(13*Math.Sin(wave)+4*Math.Sin(3*phase-8*u)+3*Math.Cos(phase-3*u)));
   }
   static void Cape(Graphics g,double phase){
     Point[] hem=new Point[54];
     for(int i=0;i<=26;i++){
       double u=i/26.0;
       int x=87+i*5;
       hem[i]=new Point(x,47-(int)(19*u)+Billow(u,phase));
       hem[53-i]=new Point(x,95-(int)(66*u)+Billow(u,phase-.22)+(int)(7*Math.Sin(10*u)*u));
     }
     using(var b=new SolidBrush(C(0x281739)))g.FillPolygon(b,hem);
     for(int layer=0;layer<4;layer++){
       int length=new[]{24,21,25,18}[layer];
       var strip=new Point[2*(length+1)];
       for(int i=0;i<=length;i++){
         double u=i/26.0,fade=1-i/(double)length;
         int y=49-(int)(18*u)+Billow(u,phase-.08*layer)+(int)((1-u)*8*layer);
         strip[i]=new Point(87+5*i,y);
         strip[strip.Length-1-i]=new Point(87+5*i,y+(int)((layer==0?24:14)*fade));
       }
       using(var b=new SolidBrush(C(new[]{0x71379a,0x4f266d,0xa23e83,0x542363}[layer])))g.FillPolygon(b,strip);
     }
     var seam=new Point[27];Array.Copy(hem,seam,27);
     using(var p=new Pen(C(0xcf78e0),2))g.DrawLines(p,seam);
   }
   static BitmapSource Ride(double phase){
     return Pixels(234,166,null,delegate(Graphics g){
       g.TranslateTransform(2,22);
       Poly(g,0x994020,148,86,218,56,201,74,227,68,208,84,219,92,169,101);
       for(int n=0;n<8;n++)Stroke(g,n%2==0?0xffc446:0xe17e2c,2,159,87,182,79+n*2,210+n%3*4,64+n*4+(int)(3*Math.Sin(phase*3+n*.3)));
       Stroke(g,0x633326,9,5,112,168,85);Stroke(g,0xffac49,2,5,110,168,83);
       Stroke(g,0xa93423,9,163,78,166,95);Stroke(g,0xffcf75,3,164,78,167,95);
       Cape(g,phase);
       Poly(g,0x3d1e57,58,69,93,46,118,65,135,87,88,100);
       Poly(g,0x71379a,66,76,93,52,111,64,122,86,87,92);
       Stroke(g,0xc763b9,3,94,55,106,63,117,82);
       Stroke(g,0x2a163d,7,77,79,103,64);
       Box(g,0xffc554,89,66,11,10);Box(g,0x713047,92,68,5,5);
       Orb(g,0xa5bc48,51,38,37,37);Poly(g,0xa5bc48,58,53,34,63,39,54,37,68,62,65);
       Orb(g,0xffefb2,53,49,10,10);Orb(g,0x201128,54,51,5,6);
       Stroke(g,0x302032,2,45,45,65,50);Stroke(g,0x302032,2,48,66,57,64,62,62);
       for(int i=0;i<6;i++){
         int tip=(int)(8*Math.Sin(phase*3-2+i*.53)+3*Math.Sin(phase*4));
         using(var p=new Pen(C(i%2==0?0xe25b22:0xffac35),4))
           g.DrawBezier(p,76+i,39,87,71-i*3,110,38-i*3-tip/2,127+i*3,45-i*2+tip);
       }
       // Tall crown with a flexible trailing point. Keep the brim on her head.
       int bend=(int)(5*Math.Sin(phase*2+.7)),end=(int)(10*Math.Sin(phase*2-.55)+3*Math.Sin(phase*3));
       Poly(g,0x251438,21,47,52,29,65,2,85,-7+bend,108,-3+end,127,9+end,101,7+end,82,9+bend,94,30,122,37,81,46);
       Poly(g,0x753899,47,36,61,23,68,4,85,-4+bend,106,end,120,6+end,99,4+end,76,8+bend,79,34);
       Stroke(g,0xcd8bd4,2,59,21,68,4,85,-5+bend,105,end);
       Stroke(g,0x824797,3,24,46,58,35,94,31,118,36);
       Stroke(g,0xe96a20,6,54,31,87,25);Box(g,0xffc323,63,23,12,11);Box(g,0x522244,66,25,6,6);
       Stroke(g,0x40225a,12,90,66,53,80,38,104);Orb(g,0xb3c651,30,97,14,12);
       Stroke(g,0x9663ac,3,89,60,52,76,34,96);
       Stroke(g,0xe26924,8,99,91,111,114);Stroke(g,0x382142,4,104,105,111,101);
       Poly(g,0x341e42,114,108,118,119,92,124,87,115,96,119);
     });
   }
 }
 internal sealed partial class Flight {
   // Stagger the toasters so the lights never depend on which case is flying.
   internal static int Garland(int month,long pass){
     if(month!=12||pass%3!=(int)(Rand(17,pass/3,757)*3))return 0;
     return 1+(int)(Rand(17,pass,758)*3);
   }
   internal static int Costume(int month,int i,long pass,bool cracked){
     double p=Rand(i,pass,213);
     if(month==12){
       // One of every four foreground passes per lane. The two approaching
       // eggs share a draw so they never both arrive wearing hats.
       bool hat;
       if(i==10||i==11){
         double pair=Rand(10,pass,216);
         hat=i==10?pair<.25:pair>=.25&&pair<.5;
       }else if(i<20){
         int lane=i==0?0:i==3?1:i==4?2:3;
         hat=(pass+(int)(Rand(0,pass/4,215)*4))%4==lane;
       }else hat=p<.14;
       return hat?1+(int)(Rand(i,pass,214)*3):0;
     }
     if(month==10){
       if(cracked)return p<.18?7:p<.44?6:0;
       if(p<.22)return p<.11?4:5;
     }
     return 0;
   }
   internal static int ShellKind(int i,long pass){
     return (int)(Rand(i,pass,712)*3)+(Rand(i,pass,713)<.3?3:0);
   }
   internal static BitmapSource Shell(int look,bool cracked,int pattern,int kind){

     if(look==7)return A.Rotten;
     if(look==4||look==5)return A.Monster[look-4];
     return look==6?A.SlimeShell[pattern]:cracked?A.Split[kind,pattern]:A.Plain[kind];
   }
   internal static void Hat(M.DrawingContext g,int look,double ms){
     double t=ms*.006+look,tip=Math.Sin(t-.64);
     g.PushTransform(new M.RotateTransform(4+Math.Sin(t)*3,0,-46));
     Sprite(g,A.Caps[look-1],23,-67,1);
     double x=look==3?3:look==2?65:69,y=look==3?-95:look==2?-82:-64;
     Sprite(g,A.Pom,x+(look==3?4:2)*tip,y+4*tip,1);
     g.Pop();
   }
   internal static double WitchStart(long pass){return pass*115000+27000+47000*Rand(1,pass,433);}
   internal static double WitchDuration(long pass){return 4250+950*Rand(4,pass,435);}
   // A dive followed by a longer pull-out. Pitch follows the tangent to the
   // path. A little extra speed near the bottom carries her up the far side.
   internal static void FlyBy(M.DrawingContext g,double w,double h,double t,long pass,double zoom=1,Gravity field=null){
     if(t<0||t>1)return;
     double s=Math.Min(w/1640,h/850)*zoom;
     double u=t-.024*Math.Sin(2*Math.PI*t);
     double entry=.19+.17*Rand(2,pass,434),exit=.17+.21*Rand(3,pass,434);
     double dip=.23+.27*Rand(5,pass,434),low=.37+.23*Rand(6,pass,434);
     double q=(u-low)/(u<low?low:1-low);
     double altitude=entry+(exit-entry)*u+dip*(1-q*q)*(1-q*q);
     double slope=exit-entry-4*dip*q*(1-q*q)/(u<low?low:1-low);
     double x=w+150*s-(w+300*s)*u,y=h*altitude;
     double pitch=-Math.Atan2(h*slope,w+300*s)*180/Math.PI;
     double seconds=t*WitchDuration(pass)/1000;
     int frame=(int)((seconds*.65+.24*u+Rand(7,pass,436))*A.Witch.Length)%A.Witch.Length;
     bool bent=false;
     if(field!=null&&field.Bend(g,303,pass,x,y,out bent))return;
     DrawPiece(g,A.Witch[frame],x,y,s,s,.82*pitch+2.5,1);
     if(bent)g.Pop();
   }
   internal static void WitchPass(M.DrawingContext g,double w,double h,double time,Gravity field=null){
     long pass=(long)(time/115000);
     FlyBy(g,w,h,(time-WitchStart(pass))/WitchDuration(pass),pass,1,field);
   }
 }
}
