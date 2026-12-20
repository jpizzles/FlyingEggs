using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;
using System.Runtime.InteropServices;

namespace FlyingEggs {
 // Artwork is built at launch on a fixed pixel grid. All sprites have their own
 // silhouettes. Only the feathers change shape through a wing beat.
 internal sealed partial class Art {
   internal BitmapSource Whole, Broken, Drop, Icon,LeftShell,RightShell;
   internal BitmapSource[] Toast=new BitmapSource[3],Wing=new BitmapSource[320],Far=new BitmapSource[320];
   static int[] Colors(string row) { return Array.ConvertAll(row.Split(' '),s=>unchecked((int)0xff000000)|Convert.ToInt32(s,16)); }
   static int Pick(int[] p,double f){return p[Math.Max(0,Math.Min(p.Length-1,(int)(f*p.Length)))];}
   static double Sq(double x){return x*x;}
   static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
   static double Noise(int x,int y){
     unchecked {uint a=(uint)(x*374761393+y*668265263);a=(a^(a>>13))*1274126177;return ((a^(a>>16))&65535)/65535.0;}
   }
   static BitmapSource Pixels(int w,int h,Func<int,int,int> color,Action<Graphics> paint,bool translucent=false){
     using(var bm=new Bitmap(w,h,PixelFormat.Format32bppArgb)){
       if(color!=null){
         var d=bm.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
         var a=new int[w*h];
         for(int y=0;y<h;y++)for(int x=0;x<w;x++)a[y*w+x]=color(x,y);
         Marshal.Copy(a,0,d.Scan0,a.Length);bm.UnlockBits(d);
       }
       if(paint!=null)using(Graphics g=Graphics.FromImage(bm)){g.SmoothingMode=SmoothingMode.None;g.PixelOffsetMode=PixelOffsetMode.Half;paint(g);}
       var data=bm.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
       var src=BitmapSource.Create(w,h,96,96,translucent?System.Windows.Media.PixelFormats.Bgra32:System.Windows.Media.PixelFormats.Pbgra32,null,data.Scan0,h*data.Stride,data.Stride);
       bm.UnlockBits(data);src.Freeze();return src;
     }
   }
   static void Orb(Graphics g,int c,float x,float y,float w,float h){
     using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x,y,w,h);
   }
   static void Stroke(Graphics g,int c,float width,params int[] xy){
     var points=new Point[xy.Length/2];
     for(int j=0;j<points.Length;j++)points[j]=new Point(xy[j*2],xy[j*2+1]);
     using(var p=new Pen(C(c),width)){p.LineJoin=LineJoin.Bevel;g.DrawLines(p,points);}
   }
   static BitmapSource Egg(bool broken,int side=0,int pattern=0){
     var shell=Colors("533545 825059 a96552 c5825b d89763 e6ad73 f1bf87 f9d19a ffdfac ffeaba fff0c9 fff6d9 fffbe8 fffff9");
     return Pixels(112,144,delegate(int x,int y){
       double v=(y-71.0)/62, u=(x-55.5)/(47+v*7.4), r=Sq(u)+Sq(v);
       if(r>1)return 0;
       if(side!=0){
         int[] edge={73,66,59,68,49,55,40,33};
         int seg=Math.Min(6,y/20);
         int border=edge[seg]+(edge[seg+1]-edge[seg])*(y%20)/20+Math.Abs((y%20)-10)-5;
         if((x-border)*side<0)return 0;
         if(Math.Abs(x-border)<2)return C(0xfff6cb).ToArgb();
         if(Math.Abs(x-border)<5)return C(0x9a4b37).ToArgb();
       }
       if(r>.946)return C(0x412338).ToArgb();
       double z=Math.Sqrt(1-r), n=Noise(x,y), bevel=(u*-.54+v*-.53+z*.69);
       double val=.408+.50*bevel+.046*(n-.5)+.021*(Noise(x/2,y/2)-.5);
       if(r>.84 && (u+v)>.25)val+=.14;
       if(r>.87 && u+v<-.4)val+=.14;
       if(r>.925 && u+v<.1)val=.83;
       if(Sq((u+.42)/.195)+Sq((v+.53)/.23)<1)val+=.11;
       if(r<.83 && Noise(x/2+552,y/2)<.018 && n>.14)val-=.126;
       if(r<.71 && n<.009)val-=.12;
       return Pick(shell,val);
     },delegate(Graphics g){
       if(side<=0){Orb(g,0xffffff,33,29,8,10); Orb(g,0xfffffe,30,41,4,4);}
       if(side>=0){Orb(g,0xe6ae77,75,89,3,2);Orb(g,0xf9cf91,78,86,2,2);}
       if(!broken)return;
       if(pattern>0){Fracture(g,pattern);return;}
       // Warm rim light above the near lip, deep plum shadow inside the fracture.
       int[] chasm={72,18,64,35,69,34,53,55,64,60,60,62,76,76,55,81,58,85,43,89,51,102,34,114,37,122,31,124};
       int[] lip=(int[])chasm.Clone();for(int i=1;i<lip.Length;i+=2)lip[i]+=3;
       Stroke(g,0xffedb4,5,lip);Stroke(g,0xbc6c44,5,chasm);
       Stroke(g,0x542538,3,chasm);
       Stroke(g,0x2d1b32,2,66,37,53,55,63,60,60,62,76,76,56,81,58,85,43,89,51,102,34,114);
       Stroke(g,0x793637,2,54,54,42,52,38,45,32,47);
       Stroke(g,0x8b493c,1,42,52,36,58,26,57,20,64);
       Stroke(g,0x68343b,2,72,73,81,67,86,70,93,63);
       Stroke(g,0x82393b,1,80,68,79,60,84,55);
       Stroke(g,0x63313b,2,46,95,33,93,27,99,24,96,17,99);
       Stroke(g,0x733b3e,1,51,103,63,110,61,114,67,119);
       Stroke(g,0x803538,1,62,39,58,34,59,26,56,22);
       Stroke(g,0x622235,6,46,106,34,114,36,121,32,125);
       Stroke(g,0xe8780b,5,46,106,34,114,36,121,32,125);
       Stroke(g,0xffc219,3,43,108,33,114,35,121,32,125);
       Stroke(g,0xffed75,1,42,108,33,114,34,119);
       Orb(g,0xffa600,41,108,4,7);Orb(g,0xffe945,41,109,2,4);
       Orb(g,0xe77209,28,121,11,6);Orb(g,0xffc722,28,121,9,5);
     });
   }
   internal readonly BitmapSource[] Cracks=new BitmapSource[12],Drips=new BitmapSource[12];
   internal static readonly int[] Lip={33,49,23,67,38,76,28,54,45,64,31,57};
   internal static int LipY(int n){return n==0?124:130-(Lip[n]-56)*(Lip[n]-56)/74;}
   // Each path follows a different shell fault. Branches and liquid join
   // the path at its actual corners, including on rightward flights.
   static readonly int[][] Faults={
     new int[0],
     new[]{47,14,55,35,39,42,53,60,34,68,54,79,41,94,53,105,45,116},
     new[]{21,39,34,56,27,64,49,80,35,82,39,89,21,95,27,104},
     new[]{76,21,74,43,61,39,55,53,36,65,58,67,49,84,62,92,51,102,72,114},
     new[]{26,28,44,53,28,55,37,67,19,74,46,84,31,91,45,98,32,113},
     new[]{14,60,28,69,40,57,52,73,60,71,55,88,73,98,62,108,78,114},
     new[]{52,12,42,38,30,42,44,45,26,63,38,74,23,80,32,92,22,108},
     new[]{16,96,29,88,39,99,44,88,64,101,51,105,65,114,50,119},
     new[]{66,18,57,24,57,37,35,49,51,62,29,73,43,73,35,87,54,97,40,106},
     new[]{40,18,32,40,52,42,44,58,52,72,35,86,58,94,50,99,67,110},
     new[]{12,77,22,78,42,62,36,80,52,92,35,96,40,106,26,114},
     new[]{62,14,46,46,54,44,30,72,54,75,36,96,62,88,44,109,55,118}
   };
   static void Fracture(Graphics g,int n){
     int[] path=Faults[n],rim=(int[])path.Clone();
     for(int i=1;i<rim.Length;i+=2)rim[i]+=2;
     Stroke(g,0xffedb4,5,rim);Stroke(g,0xa85837,5,path);Stroke(g,0x472134,3,path);
     for(int i=4;i<path.Length-2;i+=4){
       int x=path[i],y=path[i+1],s=x>41?-1:1;
       Stroke(g,0x743538,2,x,y,x+9*s,y-10,x+15*s,y-6,x+21*s,y-13);
       Stroke(g,0x8c4534,1,x+9*s,y-10,x+8*s,y-18,x+12*s,y-21);
     }
     int start=path.Length-2*(2+n%3),end=Lip[n],bottom=LipY(n);
     int[] stream=new int[path.Length-start+4];Array.Copy(path,start,stream,0,path.Length-start);
     stream[stream.Length-4]=end;stream[stream.Length-3]=bottom-6;
     stream[stream.Length-2]=end;stream[stream.Length-1]=bottom;
     Stroke(g,0x822d11,6,stream);Stroke(g,0xf27808,5,stream);Stroke(g,0xffc10b,3,stream);
     Stroke(g,0xffef8b,1,stream);Orb(g,0xd15c0a,end-5,bottom-4,10,7);
     Orb(g,0xffc019,end-4,bottom-4,8,6);Orb(g,0xffffbb,end-3,bottom-3,3,2);
     if(n%2==1){
       int x=stream[0],y=stream[1];Orb(g,0xea7607,x-3,y-2,6,13);Orb(g,0xffd021,x-2,y,4,9);
       Orb(g,0xfffee1,x-2,y,2,4);
     }
   }
   static double BreadEdge(double u,double v){
       double dx=Math.Abs(u)-36,dy=Math.Abs(v-9)-39;
       return Math.Min(Math.Min(Math.Max(dx,dy),0)+Math.Sqrt(Sq(Math.Max(dx,0))+Sq(Math.Max(dy,0)))-12,
                    (Math.Sqrt(Sq(u/58)+Sq((v+28)/31))-1)*33);
   }
   internal readonly BitmapSource[,] Soaked=new BitmapSource[2,3];
   static BitmapSource Soak(BitmapSource bread,bool green){
     int w=bread.PixelWidth,h=bread.PixelHeight;
     var source=new int[w*h];bread.CopyPixels(source,w*4,0);
     var stains=Colors(green?"152221 303b14 485613 65751e 8ca126 b6d03c ddee72":"42182a 753015 a93d04 d86704 f69704 ffba0b ffee86");
     return Pixels(w,h,delegate(int x,int y){
       int pixel=source[x+w*y];
       if(pixel==0)return 0;
       double light=((pixel>>16&255)*.68+(pixel>>8&255)*.32)/255;
       return Pick(stains,.68*light+.14*Noise(x/2,y/2));
     },null);
   }
   static BitmapSource Bread(int burnt){
     int[] crumb=Colors(new[]{"bd6430 d68437 e69242 efa64a f6b955 f8c769 ffda78 ffe58c ffefa0 fff3bd",
       "864022 a64e22 b75c21 cd7529 d9862d e99835 f6ac44 ffbd54 ffcd64 ffdf8a",
       "291827 3e2023 522822 683022 813f23 984e26 b16630 cf8242 e29c59 f8bc6a"}[burnt]);
     int[] edge=Colors(burnt==2?"211223 351921 542622 763421 9c5028 bf6e34 d99041":"3b1c2d 57232a 803326 a54522 c36220 dd8025 e99734 f5b442 ffd574");
     return Pixels(132,144,delegate(int x,int y){
       double u=x-63,v=y-67;
       // Signed distance to a pillowy loaf, a raised crown and two ears.
       double d=BreadEdge(u,v);
       double n=Noise(x,y), flour=Noise(x/3,y/3),coarse=Noise(x/7+8,y/7);
       d+=(flour-.5)*.95;
       if(d>0){
         if(BreadEdge(u-5,v-6)>0)return 0;
         return Pick(edge,.35-d*.035+.1*n);
       }
       if(d>-2.4)return C(0x351927).ToArgb();
       if(d>-10)return Pick(edge,.48-(u+v)*.003+.12*n+.07*flour+(d>-5?.135:-.12));
       if(d>-12)return Pick(edge,.22+.2*flour);
       double light=.21+Math.Min(1,(-d-12)/14)*.18+.17*n+.21*flour+.12*coarse-(u+v)*.0016;
       if(d>-14)light+=.27;
       if(burnt>0)light-=.16*Math.Max(0,1-(Sq(u/35)+Sq(v/48))*.68);
       if(burnt==2)light-=.18*Math.Max(0,1-(Sq((u-9)/28)+Sq(v/38))*.55);
       if(Noise(x/2+5,y/2+4)<.09)light-=.18;
       return Pick(crumb,light);
     },delegate(Graphics g){
       for(int i=0;i<84;i++){
         int x=28+(int)(Noise(21,i)*72), y=25+(int)(Noise(i,12)*86);
         int w=2+(int)(Noise(i,2)*4);
         Orb(g,crumb[burnt==2?4:8],x,y+1,w,w-1);Orb(g,crumb[burnt==2?0:2],x,y,w,w-1);
       }
     });
   }
   internal BitmapSource[] Chips=new BitmapSource[8];
   static BitmapSource Chip(int n){
     int[] ivory=Colors("7f4634 a6613c d88c4f e9ac67 ffd69c ffeabe fff4d7 fffce6 fffff8");
     return Pixels(60,60,delegate(int x,int y){
       double u=x-30,v=y-30,theta=Math.Atan2(v,u);
       double radius=19+5*Math.Cos(theta*3+n)+2*Math.Sin(theta*(5+n%3))-.22*Math.Abs(u+v);
       double d=radius-Math.Sqrt(u*u+v*v);
       if(d<0)return 0;
       if(d<1.6)return C(0x472332).ToArgb();
       if(d<4)return Pick(ivory,v<0?.9:.18);
       return Pick(ivory,.72-(u+v)*.013+.12*Noise(x,y+n)+.1*Math.Sin(n));
     },null);
   }
   internal Art(){
     SpaceArt();Puppy();Bead=Pearl(false);Core=Pearl(true);for(int i=0;i<Chips.Length;i++)Chips[i]=Chip(i);
     for(int n=0;n<12;n++){Cracks[n]=Egg(true,0,n);Drips[n]=Honey(n);}
     Whole=Egg(false);Broken=Cracks[0];Drop=Drips[0];Icon=Broken;Machine=Toaster();Modern=Toaster(true);Rusty=Toaster(false,true);RustyModern=Toaster(true,true);Four=FourSlot();Slice=FlatToast();Charred=FlatToast(true);
     LeftShell=Egg(false,-1);RightShell=Egg(false,1);
     for(int i=0;i<3;i++){
       Toast[i]=Bread(i);Soaked[0,i]=Soak(Toast[i],false);Soaked[1,i]=Soak(Toast[i],true);
     }
     for(int i=0;i<Wing.Length;i++)Bake(i);
     for(int i=0;i<Spread.Length;i++)Spread[i]=Puddle(i);
     Seasons();
   }
 }
}
