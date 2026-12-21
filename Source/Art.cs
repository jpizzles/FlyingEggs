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
   internal BitmapSource[] Toast=new BitmapSource[3],Wing=new BitmapSource[AllWings*32],Far=new BitmapSource[AllWings*32];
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
   static readonly int[][] Porcelain={
     Colors("533545 825059 a96552 c5825b d89763 e6ad73 f1bf87 f9d19a ffdfac ffeaba fff0c9 fff6d9 fffbe8 fffff9"),
     Colors("504054 75616b 9c8781 b8a498 cdbdac ded1be eadfce f4eddd f9f4e7 fff9f1 fffdf8 fffffa ffffff ffffff"),
     Colors("452135 693830 8a452e a75734 bd6b40 cb7e50 d89160 e6a571 edb97e f4ca99 fad8af ffe5c3 fff0d6 fffbed")
   };
   internal const int Varieties=6;
   internal readonly BitmapSource[] Plain=new BitmapSource[Varieties],Left=new BitmapSource[Varieties],Right=new BitmapSource[Varieties];
   internal readonly BitmapSource[,] Split=new BitmapSource[Varieties,12];
   static BitmapSource Egg(bool broken,int side=0,int pattern=0,int kind=0){
     var shell=Porcelain[kind%3];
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
       if(kind>=3){
         // Tiny freckles on the crown, larger irregular flecks at the broad end.
         int a=x/7+kind*23,b=y/7;
         double dx=x%7-1-4*Noise(a,b+13),dy=y%7-1-4*Noise(a+17,b);
         double radius=.72+1.7*Noise(a-43,b);
         if(Noise(a,b)<.21+.13*v && dx*dx+dy*dy*1.3<radius*radius*(.5+n))
           val-=.23+.28*Noise(a,b+6);
         if(n<.008)val-=.24;
       }
       return Pick(shell,val);
     },delegate(Graphics g){
       if(side<=0){Orb(g,0xffffff,33,29,8,10); Orb(g,0xfffffe,30,41,4,4);}
       if(side>=0){Orb(g,shell[5],75,89,3,2);Orb(g,shell[7],78,86,2,2);}
       if(!broken)return;
       Fracture(g,pattern,kind%3);
     });
   }
   internal readonly BitmapSource[] Cracks=new BitmapSource[12],Drips=new BitmapSource[12];
   internal static readonly int[] Lip={33,49,23,67,38,76,28,54,45,64,31,57};
   internal static int LipY(int n){return n==0?124:130-(Lip[n]-56)*(Lip[n]-56)/74;}
   // Each path follows a different shell fault. Branches and liquid join
   // the path at its actual corners, including on rightward flights.
   static readonly int[][] Faults={
     new[]{65,34,57,42,58,48,51,57,51,64,42,73,43,79,38,86,39,92,36,97},
     new[]{38,68,43,75,42,81,48,86,51,94,49,99,50,104},
     new[]{26,46,24,53,27,60,24,68,24,79,20,87,24,95,23,101},
     new[]{83,60,72,69,75,73,67,81,70,87,64,94,65,98},
     new[]{48,57,43,69,38,72,38,79,28,85,31,89,29,94},
     new[]{37,64,49,69,53,77,65,80,69,89,74,92,73,101},
     new[]{28,34,32,49,28,58,31,69,27,78,30,81,28,90},
     new[]{18,89,30,87,34,93,45,92,52,99,57,98,59,105},
     new[]{54,26,50,41,53,48,49,64,41,71,44,79,40,86},
     new[]{77,51,66,67,66,72,61,79,65,84,65,94,69,99},
     new[]{12,70,23,75,24,85,31,90,29,95,32,100},
     new[]{46,78,51,84,50,89,58,94,55,100,59,109}
   };
   static void Fracture(Graphics g,int n,int tone){
     // Thin, local shell relief. Render the cut and the sunlit lip against
     // the underlying shell instead of outlining the whole path in ink.
     var path=(int[])Faults[n].Clone();
     int endX=path[path.Length-2],endY=path[path.Length-1];
     for(int i=0;i<path.Length-2;i+=2){
       path[i]=endX+(path[i]-endX)*2/3;
       path[i+1]=endY+(path[i+1]-endY)*3/5;
     }
     var state=g.Save();
     g.SmoothingMode=SmoothingMode.AntiAlias;
     using(var glint=new Pen(Color.FromArgb(174,255,249,225),1.2f))
     using(var shadow=new Pen(Color.FromArgb(126,C(Porcelain[tone][2])),1.1f)){
       for(int i=2;i<path.Length;i+=2){
         int x=path[i-2],y=path[i-1],u=path[i],v=path[i+1];
         g.DrawLine(glint,x+1,y+1,u+1,v+1);
         shadow.Width=.48f+.91f*i/path.Length;
         g.DrawLine(shadow,x,y,u,v);
         if(i==4||i==path.Length-4&&i>8){
           int sign=(n+i/2)%2==0?1:-1;
           if(x<30)sign=1;
           shadow.Width=.72f;
           g.DrawLines(shadow,new[]{new Point(x,y),new Point(x+sign*6,y-3),new Point(x+sign*9,y-2),new Point(x+sign*(10+n%4),y-7)});
         }
       }
     }
     int sx=path[path.Length-2],sy=path[path.Length-1],end=Lip[n],bottom=LipY(n);
     int bend=n%2==0?-2:2;
     using(var liquid=new System.Drawing.Drawing2D.GraphicsPath()){
       liquid.AddBezier(sx,sy,sx+bend,sy+6,end-bend,bottom-8,end,bottom);
       using(var edge=new Pen(C(0xe99831),5))g.DrawPath(edge,liquid);
       using(var honey=new Pen(C(0xffc11b),3.5f))g.DrawPath(honey,liquid);
       g.TranslateTransform(-1,0);
       using(var gloss=new Pen(C(0xffee90),1))g.DrawPath(gloss,liquid);
     }
     g.Restore(state);
     Orb(g,0xee931a,sx-3,sy-2,6,7);Orb(g,0xffc618,sx-2,sy-1,4,5);
     Orb(g,0xfff0aa,sx-2,sy,2,2);
     Orb(g,0xee9414,end-5,bottom-4,10,7);
     Orb(g,0xffc019,end-4,bottom-4,8,6);Orb(g,0xffffbb,end-3,bottom-3,3,2);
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
     for(int j=0;j<Varieties;j++){
       Plain[j]=Egg(false,0,0,j);Left[j]=Egg(false,-1,0,j);Right[j]=Egg(false,1,0,j);
       for(int n=0;n<12;n++)Split[j,n]=Egg(true,0,n,j);
     }
     for(int n=0;n<12;n++){Cracks[n]=Split[0,n];Drips[n]=Honey(n);}
     Whole=Plain[0];Broken=Cracks[0];Drop=Drips[0];Icon=Broken;Machine=Toaster();Modern=Toaster(true);Rusty=Toaster(false,true);RustyModern=Toaster(true,true);Four=FourSlot();Slice=FlatToast();Charred=FlatToast(true);
     LeftShell=Left[0];RightShell=Right[0];
     for(int i=0;i<3;i++){
       Toast[i]=Bread(i);Soaked[0,i]=Soak(Toast[i],false);Soaked[1,i]=Soak(Toast[i],true);
     }
     var atlas=typeof(Art).Assembly.GetManifestResourceStream("Wings.bin");
     if(atlas!=null)ReadWings(atlas);
     else for(int i=0;i<Wing.Length;i++)Bake(i);
     for(int i=0;i<Spread.Length;i++)Spread[i]=Puddle(i);
     Seasons();
   }
 }
}
