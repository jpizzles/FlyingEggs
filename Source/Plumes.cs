using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource Machine,Modern,Slice,Charred;
   // The wrist leads. Long primaries catch up after the turn, while the inner
   // coverts stay close to the shoulder. Draw from the trailing edge inward.
   static void Vane(Graphics g,double x,double y,double tx,double ty,double width,double bend,int[] pal,int light) {
     double dx=tx-x,dy=ty-y,len=Math.Sqrt(dx*dx+dy*dy);
     var state=g.Save();
     g.TranslateTransform((float)x,(float)y);
     g.RotateTransform((float)(Math.Atan2(dy,dx)*180/Math.PI));
     float l=(float)len,b=(float)bend,w=(float)width;
     using(var p=new GraphicsPath()){
       p.AddBezier(0,0,l*.12f,b-w,l*.62f,b-w*.48f,l,0);
       p.AddBezier(l,0,l*.69f,b+w*.82f,l*.06f,b+w*1.1f,0,0);
       p.CloseFigure();
       using(var pen=new Pen(C(pal[0]),2.3f)){pen.LineJoin=LineJoin.Round;g.DrawPath(pen,p);}
       g.SetClip(p);
       for(int i=1;i<=5;i++){
         using(var brush=new SolidBrush(C(pal[Math.Min(7,i+light)])))g.FillPath(brush,p);
         g.TranslateTransform(-.45f,w*(i==1?.13f:i==2?.18f:i==3?.34f:.25f));
       }
       using(var pen=new Pen(C(pal[7]),1.25f))g.DrawBezier(pen,l*.14f,-w*.84f,l*.38f,b-w*.89f,l*.60f,b-w*.86f,l*.9f,-w*.9f+b*.41f);
     }
     g.Restore(state);
   }
   static BitmapSource Feathers(int frame){
     double phase=frame*Math.PI/16, lift=Math.Cos(phase),fold=Math.Max(0,-Math.Sin(phase));
     double tip=Math.Cos(phase-.43),extend=1-.19*fold;
     double wx=44-9*lift*lift-7*fold,wy=-36*lift;
     int[] pal=Colors(lift<-.3?"353659 505380 686da1 858abe a4afe2 c0cafa dce6ff f8fbff":
         "363553 595a88 787eae 98a2d3 bdc9ef dbe5ff eff3ff fffffc");
     // Fan through distinct silhouettes. The wing bends again at the wrist
     // on recovery, so the leading feathers turn before their tips.
     double[] topX={78,92,98,98,94,88,77,63},topY={-110,-96,-81,-66,-51,-37,-25,-17};
     double[] midX={126,125,119,110,98,84,70,57},midY={30,16,3,-8,-16,-21,-24,-25};
     double[] lowX={62,76,86,91,92,87,78,64},lowY={110,100,87,73,61,47,36,25};
     return Pixels(164,264,null,delegate(Graphics g){
       g.TranslateTransform(15,132);
       for(int tier=0;tier<3;tier++){
         for(int j=7-tier;j>=0;j--){
           double u=j/(7.0-tier),f=tier==0?tip:tier==1?(tip+lift)*.5:lift;
           double tx=midX[j]*(1-Math.Abs(f))+(f>0?topX[j]:lowX[j])*Math.Abs(f);
           double ty=midY[j]*(1-Math.Abs(f))+(f>0?topY[j]:lowY[j])*Math.Abs(f);
           tx=wx+(tx-wx)*extend;
           double ratio=tier==0?1:tier==1?.55:.22;
           double ax=tier==0?wx*.58:tier==1?5:-5,ay=tier==0?wy*.54:0;
           Vane(g,ax,ay-6*u,wx+(tx-wx)*ratio-6*tier*u,wy+(ty-wy)*ratio-7*tier*u,
             15-4*u,8-4*u+5*f,pal,j==0||tier==2?1:0);
         }
       }
     });
   }
   // Isometric, golden crust with a softly toasted middle.
   static BitmapSource FlatToast(bool burnt=false){
     int[] crust=Colors("371623 562327 813320 a9491e cc6828 e98432 f1a039 f9be56");
     int[] crumb=Colors("8d401e a85420 c06920 d7832b e79d3d f6b653 ffc862 ffd375 ffe190 fff0b1");
     if(burnt)crumb=Colors("201426 32171d 461e19 59231a 702d18 8d3917 a7461b c96327 da8234 f6b243");
     return Pixels(144,100,delegate(int x,int y){
       double u=(x-72)/65.0,v=(y-43)/36.0;
       double d=Math.Pow(Math.Pow(Math.Abs(u+v),8)+Math.Pow(Math.Abs(u-v),8),.125);
       double n=Noise(x,y),f=Noise(x/3,y/3);
       if(d>1){
          if(v<0||Math.Abs(u)>.917||Math.Pow(u+v-.35,8)+Math.Pow(u-v+.35,8)>1 && v>.35)return 0;
          return Pick(crust,.62-(u>0?.26:0)-.33*(d-1)/.35+.22*n);
       }
       if(d>.955)return Pick(crust,.67-.23*v+.15*n);
       return Pick(crumb,.17+.72*d+.26*(n-.5)+.14*(f-.5)+(d>.88?.12:0));
     },null);
   }
   static void Poly(Graphics g,int color,params int[] xy){
     var pts=new Point[xy.Length/2];
     for(int i=0;i<pts.Length;i++)pts[i]=new Point(xy[i*2],xy[i*2+1]);
     using(var brush=new SolidBrush(C(color)))g.FillPolygon(brush,pts);
   }
   static BitmapSource Toaster(bool modern=false){
     return Pixels(156,134,null,delegate(Graphics g){
       // Bakelite feet and polished steel. The two reflection bands follow
       // the rolled shoulder of the case around its curved end.
       Orb(g,0x393043,29,101,20,15);Orb(g,0x625466,62,113,21,15);Orb(g,0x3f3c55,120,88,18,15);
       Poly(g,0x332c44,11,54,21,34,88,7,110,7,136,18,146,36,146,91,139,99,78,123,62,123,15,105);
       int[] steel=Colors("343147 575370 85839a c2c3d0 ebedf5 ffffff fdfbff d1d9e4 b0bece 9aaac3 5a617c 444963 202135 36354d 59516a 897075 c79b78 f3c180 685160 302941");
       if(modern)steel=Colors("2b383e 4f6973 819a9e b1ced4 d9faff ffffff fdfbff 90c8d3 39a6b3 197b88 115265 104361 0e344d 0f3045 1d5362 2c797c 37a19d 80ebe3 387076 153644");
       for(int x=14;x<144;x++){
         double u=Math.Min(1,Math.Max(0,(x-34)/34.0));
         int top=(int)(10+.39*Math.Abs(x-97)+Math.Max(0,28-x)*.56+Math.Max(0,x-132)*1.02);
         int bot=(int)(121-.39*Math.Abs(x-68));
         for(int y=top;y<bot;y++){
           double t=(y-top)/(double)(bot-top);
           double refl=t+.028*Math.Sin(x*.079)+.012*(Noise(x,y)-.5);
           int c=Pick(steel,refl);
           if(x<68 && y>top+20+u*5){
             c=Pick(steel,.58+t*.31-.045*Math.Sin(x*.132));
             if(x<18||x>63)c=0x504457;
           }
           if(x>=68 && (x==69||x==141))c=0xcec6b5;
           using(var brush=new SolidBrush(Color.FromArgb(c)))g.FillRectangle(brush,x,y,1,1);
         }
       }
       for(int i=0;i<2;i++){
         int x=29+i*19,y=39+i*8;
         Stroke(g,0xffffee,10,x,y+2,x+65,y-23);
         Stroke(g,0x292236,9,x,y,x+65,y-25);
         Stroke(g,0x9a2223,5,x+1,y+1,x+64,y-23);
         Stroke(g,0xff6326,3,x+2,y+2,x+64,y-22);
         for(int n=0;n<8;n++)Stroke(g,0xffc54b,1,x+5+n*8,y+1-n*3,x+6+n*8,y+3-n*3);
       }
       Stroke(g,0xffedd4,2,66,59,67,110,72,115,139,89);
       if(modern){
         Poly(g,0x122134,20,61,54,74,54,100,20,88);
         Stroke(g,0x91ffff,2,24,69,48,78);
         for(int n=0;n<3;n++)Orb(g,0x5af5ee,25+n*8,77+n*3,5,5);
         Stroke(g,0xffffee,2,73,43,93,35);Stroke(g,0xffffff,2,83,32,83,46);
         return;
       }
       Stroke(g,0x251e32,6,35,59,35,92);Stroke(g,0xbcb1ac,2,39,60,39,92);
       Orb(g,0x2b1428,12,72,28,15);Orb(g,0xb51927,11,70,26,13);
       Orb(g,0xf74a21,12,70,23,8);Orb(g,0xffdd94,14,71,11,3);
       Orb(g,0x392140,47,94,12,12);Orb(g,0xff952b,49,95,8,7);
       Orb(g,0xffffbc,50,95,4,4);
       Stroke(g,0xffffee,2,73,43,93,35);Stroke(g,0xffffff,2,83,32,83,46);
     });
   }
 }
}
