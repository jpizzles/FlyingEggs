using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource[] Caps=new BitmapSource[3],Monster=new BitmapSource[2],
     SlimeDrip=new BitmapSource[12],SlimeShell=new BitmapSource[12],SlimeSpread=new BitmapSource[30];
   internal BitmapSource Slime,Witch,Pom,Rotten;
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
         Poly(g,0x221629,16,63,84,42,87,65,21,81);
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
         Stroke(g,0xd0e784,2,26,93,44,99,65,95);
         Stroke(g,0x352336,2,23,90,44,96,63,92);
         for(int i=0;i<5;i++)Stroke(g,0x342139,2,28+i*7,89,25+i*7,99);
         Stroke(g,0x423248,2,66,46,85,82);
         for(int i=0;i<4;i++)Stroke(g,0x291530,2,66+4*i,54+7*i,75+4*i,49+7*i);
         foreach(int x in new[]{1,90}){
           Box(g,0x221c35,x,80,20,13);Box(g,0x7a80a0,x+1,82,18,9);
           Box(g,0xf2f2fb,x+1,83,18,3);Box(g,0x363552,x+7,81,2,12);
         }
       }
       foreach(int x in new[]{31,60}){
         int y=mummy?(x==31?61:54):59;
         Orb(g,0x46302a,x-5,y-5,24,22);
         Orb(g,0x29172a,x-3,y-3,20,18);Orb(g,mummy?0xffab1c:0xfff3b9,x,y,13,12);
         Orb(g,0x1c1727,x+2,y+2,7,9);Orb(g,0xffffff,x+1,y+2,3,3);
       }
       if(!mummy)Stroke(g,0x382034,5,22,53,44,58,53,58,71,50);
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
     Witch=Pixels(230,128,null,delegate(Graphics g){
       Poly(g,0x994020,148,86,218,56,201,74,227,68,208,84,219,92,169,101);
       for(int n=0;n<8;n++)Stroke(g,n%2==0?0xffc446:0xe17e2c,2,159,87,182,79+n*2,210+n%3*4,64+n*4);
       Stroke(g,0x633326,9,5,112,168,85);Stroke(g,0xffac49,2,5,110,168,83);
       Stroke(g,0xa93423,9,163,78,166,95);Stroke(g,0xffcf75,3,164,78,167,95);
       Poly(g,0x3d1e57,58,69,98,52,131,43,175,48,208,25,193,52,152,74,136,86,88,100);
       Poly(g,0x783583,66,76,93,52,165,52,195,36,180,52,130,68,122,86,87,92);
       Stroke(g,0xc763b9,3,100,57,144,58,173,52);
       Orb(g,0xa5bc48,51,38,37,37);Poly(g,0xa5bc48,58,53,34,63,39,54,37,68,62,65);
       Orb(g,0xffefb2,53,49,10,10);Orb(g,0x201128,54,51,5,6);
       Stroke(g,0x302032,2,45,45,65,50);Stroke(g,0x302032,2,48,66,57,64,62,62);
       for(int i=0;i<6;i++)Stroke(g,i%2==0?0xe25b22:0xff9c24,5,77+i,40,89+i*3,60-i*2,121+i*3,49-i*2);
       Poly(g,0x352153,21,47,52,29,64,5,98,6,109,15,80,14,94,30,122,37,81,46);
       Poly(g,0x753899,47,36,61,23,68,8,91,7,75,13,79,34);
       Stroke(g,0xe96a20,6,54,31,87,25);Box(g,0xffc323,63,23,12,11);Box(g,0x522244,66,25,6,6);
       Stroke(g,0x40225a,12,90,66,53,80,38,104);Orb(g,0xb3c651,30,97,14,12);
       Stroke(g,0x9663ac,3,89,60,52,76,34,96);
       Stroke(g,0xe26924,8,99,91,111,114);Stroke(g,0x382142,4,104,105,111,101);
       Poly(g,0x341e42,114,108,118,119,92,124,87,115,96,119);
     });
   }
 }
 internal sealed partial class Flight {
   internal static int Costume(int month,int i,long pass,bool cracked){
     double p=Rand(i,pass,213);
     if(month==12&&p<.105)return 1+(int)(30*p)%3;
     if(month==10){
       if(cracked)return p<.18?7:p<.44?6:0;
       if(p<.22)return p<.11?4:5;
     }
     return 0;
   }
   static BitmapSource Shell(int look,bool cracked,int pattern){
     if(look==7)return A.Rotten;
     if(look==4||look==5)return A.Monster[look-4];
     return look==6?A.SlimeShell[pattern]:cracked?A.Cracks[pattern]:A.Whole;
   }
   internal static void Hat(M.DrawingContext g,int look,double ms){
     double t=ms*.006+look,tip=Math.Sin(t-.64);
     g.PushTransform(new M.RotateTransform(4+Math.Sin(t)*3,0,-46));
     Sprite(g,A.Caps[look-1],23,-67,1);
     double x=look==3?3:look==2?65:69,y=look==3?-95:look==2?-82:-64;
     Sprite(g,A.Pom,x+(look==3?4:2)*tip,y+4*tip,1);
     g.Pop();
   }
   internal static void WitchPass(M.DrawingContext g,double w,double h,double time){
     long pass=(long)(time/115000);
     double t=(time-pass*115000-27000-47000*Rand(1,pass,433))/3550;
     if(t<0||t>1)return;
     double s=Math.Min(w/1640,h/850),x=w+125*s-(w+250*s)*t;
     double y=h*(.17+.12*Rand(2,pass,434)+.046*Math.Sin(8*t));
     DrawPiece(g,A.Witch,x,y,s,s,-6*Math.Cos(8*t),1);
   }
 }
}
