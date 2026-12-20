using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Media.Imaging;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource Machine,Modern,Rusty,RustyModern,Four,Slice,Charred;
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
   // Span, joint height, recoil, primary length and overlap give each
   // family a distinct flight profile, even with colour turned off.
   static readonly string[] Palettes={
      "363553 595a88 787eae 98a2d3 bdc9ef dbe5ff eff3ff fffffc",
      "593925 905633 c97d42 e59e54 f9c76f ffdc91 ffeabe fff9e3",
      "192037 253551 364e6b 486a89 769eb1 9bbdcc c9e2ea fffffc",
      "303555 535d80 757f9e a8b1c4 d7d9dd f4ede5 fff9eb ffffff",
      "13354c 17486c 1b6894 408cbb 64b7d6 8bdded b9f6f6 f1fffe",
      "412731 693239 9d5045 c8775a ea9770 fab787 f8d6b5 fff8ea",
      "352344 584372 79518e 9674b2 b892cd e4bce2 f1ddf7 fff0fc",
      "25413e 295c5d 407978 549890 75b6a1 9fd2ad d1edca f6ffee",
      "322632 53393b 7b5350 a57865 c6a280 e7c7a0 f9e6c2 fff9e7",
      "182540 303657 485285 646ea4 94a5de cad6fa e0eafa ffffff"};
   internal readonly BitmapSource[] Torn=new BitmapSource[10],Loose=new BitmapSource[10];
   internal readonly int[] OriginX=new int[320],OriginY=new int[320];
   internal void Bake(int index){
     int family=index/32;
     var src=Feathers(index%32,family);
     int w=src.PixelWidth,h=src.PixelHeight,x0=w,x1=0,y0=h,y1=0;
     var buf=new int[w*h];src.CopyPixels(buf,w*4,0);
     for(int i=0;i<buf.Length;i++)if(buf[i]!=0){
       x0=Math.Min(x0,i%w);x1=Math.Max(x1,i%w);y0=Math.Min(y0,i/w);y1=Math.Max(y1,i/w);
     }
     if(x0<1||x1>=w-1||y0<1||y1>=h-1)throw new InvalidOperationException("Wing edge "+index);
     OriginX[index]=x0;OriginY[index]=y0;
     int tw=x1+1-x0,th=y1+1-y0;
     var colors=new int[tw*th];
     for(int y=0;y<th;y++)Array.Copy(buf,w*(y0+y)+x0,colors,tw*y,tw);
     Wing[index]=BitmapSource.Create(tw,th,96,96,src.Format,null,colors,tw*4);Wing[index].Freeze();
     for(int i=0;i<colors.Length;i++){
       int c=colors[i];if(c==0)continue;
       colors[i]=unchecked((int)0xff000000)|(((c>>16&255)*78/100)<<16)|(((c>>8&255)*80/100)<<8)|(c&255)*87/100;
     }
     Far[index]=BitmapSource.Create(tw,th,96,96,src.Format,null,colors,tw*4);Far[index].Freeze();
     if(index%32==9){
       Torn[family]=Pixels(104,148,delegate(int x,int y){
         y+=76;
         return x>(x1-20)*.44+13+Math.Abs(y%18-9)+(int)(Noise(x/3,y/6)*7)?0:buf[y*w+x];
       },null);
       // Detached tips keep the markings of the original wing.
       int center=0;
       for(int y=y0;y<=y1;y++)if(buf[y*w+x1]!=0)center=y;
       int reach=Math.Min(59,(x1-20)*2/3);
       Loose[family]=Pixels(reach+1,44,delegate(int x,int y){
         int sy=center+y-22;
         if(sy<0||sy>=h||x<Math.Abs(y-22)*1.35+Noise(y,5)*6)return 0;
         return buf[sy*w+x1-reach+x];
       },delegate(Graphics g){
         if(family!=2&&family!=4&&family!=5)Stroke(g,0xffedd3,1,1,22,reach/2,22,reach-3,22);
       });
     }
   }
   // The insect wings beat in two planes. Each pair has a short lag
   // between the front and rear lobe. On the return the fan narrows.
   static void SpreadWing(Graphics g,int family,double phase,int[] pal){
     double lift=Math.Cos(phase),lag=Math.Cos(phase-.42),fold=Math.Max(0,-Math.Sin(phase));
     int[] arc={0,27,39,43,23,35,35,34,36,50};
     g.RotateTransform((float)(-arc[family]*lift-6));
     g.ScaleTransform((float)(1-.13*fold),(float)(1-.51*fold));
     if(family==1){
       for(int i=0;i<4;i++){
         double x=54-i*7,y=-15+i*13-(lag-lift)*19;
         Vane(g,1,0,x,y,13,-3,pal,1);
         Orb(g,pal[4],(float)x-8,(float)y-5,10,10);
         Orb(g,pal[6],(float)x-6,(float)y-4,6,6);
       }
       for(int i=0;i<3;i++)Vane(g,-3,1,30-i*4,-9+i*11,9,2,pal,2);
     }else if(family==2){
       int elbow=(int)(-40+11*(lag-lift));
       int[] edge={121,90,56,30,3},end={-14,19,38,41,9};
       for(int i=0;i<4;i++){
         int u=edge[i],v=end[i],x=edge[i+1],y=end[i+1];
         using(var p=new GraphicsPath()){
           p.AddLine(53,elbow,u,v);
           p.AddBezier(u,v,u-4,v-19,x+1,y-25,x,y);
           p.CloseFigure();
           using(var b=new LinearGradientBrush(new Point(53,elbow),new Point(x,y),C(0x482040),C(0xd77182)))g.FillPath(b,p);
           using(var pen=new Pen(C(0x251c37),2))g.DrawPath(pen,p);
         }
         Stroke(g,0x975070,1,51,elbow+1,(u+x)/2,(y+v)/2-20);
         Stroke(g,0xe59683,2,52,elbow,u-1,v-4);
       }
       Stroke(g,0x241930,10,0,3,23,-26,52,elbow,86,elbow+5,119,-16);
       Stroke(g,0x80405a,6,0,3,23,-26,52,elbow,86,elbow+5,119,-16);
       Stroke(g,0xfab49c,2,0,1,22,-29,52,elbow-3,86,elbow+2,117,-18);
       Poly(g,0xffdbb8,49,elbow,53,elbow-12,57,elbow);
     }else if(family==3){
       // Swan. Long white fingers lead into a high arched shoulder.
       for(int i=0;i<10;i++){
         double x=122-i*9,y=-41+15*i-1.02*i*i+(lag-lift)*33;
         Vane(g,14,1,x,y,20,17-i*1.5,pal,i%2);
       }
       for(int i=0;i<7;i++)Vane(g,-1,1,82-7*i,-21+i*9,19,13-i*2,pal,1);
       for(int i=0;i<5;i++)Vane(g,-4,1,52-6*i,-21+i*10,14,6,pal,2);
     }else if(family==4){
       for(int j=1;j>=0;j--){
         var save=g.Save();
         g.RotateTransform((float)(j==1?23+11*(lag-lift):-13));
         g.ScaleTransform(j==1?.77f:1,j==1?1.25f:.82f);
         using(var wing=new GraphicsPath()){
           wing.AddBezier(0,0,52,-11,138,-24,132,-2);
           wing.AddBezier(132,-2,124,25,61,12,0,0);
           using(var brush=new LinearGradientBrush(new Point(10,-10),new Point(10,14),C(0x629bc5),C(0x183048)))g.FillPath(brush,wing);
           using(var pen=new Pen(C(0xc2f8ff),2))g.DrawPath(pen,wing);
           g.SetClip(wing);
           for(int x=12;x<140;x+=7){
             Stroke(g,0x92d7e3,1,x-5,-16,x,-3,x-3,4,x+3,16);
             Stroke(g,0x31597c,1,x,-3,x+7,-3);
           }
           Stroke(g,0x93ecff,1,1,0,66,3,105,4,130,-1);
           Stroke(g,0xffb673,3,107,-12,120,-11);
           Stroke(g,0xeaffff,2,27,-3,92,-10);
         }
         g.Restore(save);
       }
     }else if(family==5){
       for(int l=1;l>=0;l--){
         var save=g.Save();g.RotateTransform((float)(l==1?32+(lag-lift)*16:-20));
         if(l==1)g.ScaleTransform(.71f,1.06f);
         int dark=0x20162a;
         Poly(g,dark,0,0,28,-20,73,-36,99,-35,107,-31,109,-20,99,3,84,23,70,29,51,27,24,15);
         Poly(g,0xe45121,5,0,32,-17,76,-29,91,-24,78,8,64,20,45,16);
         Poly(g,0xff9b23,8,0,47,-18,77,-22,58,13,47,12);
         for(int i=0;i<6;i++)Stroke(g,dark,2,5,0,48,-13+4*i,83-i*i,-29+11*i);
         Stroke(g,dark,3,8,0,51,-14,57,-9,50,1,23,4);
         for(int i=0;i<9;i++){
           Orb(g,0xfff2d8,98-i*i*.52f,-29+6*i,3,3);
           Orb(g,0xffc979,89-i*i*.5f,-26+5*i,4,3);
         }
         for(int i=0;i<5;i++)Orb(g,0xfff9dd,49+i*9,-26-i*1.9f,4,2);
         g.Restore(save);
       }
     }else if(family==6){
       // Hummingbird. Compact, angled arm and long, narrow primaries.
       for(int i=0;i<7;i++)Vane(g,17,-8,97-i*10,-19+i*7+(lag-lift)*17,9,5,pal,i%2);
       Stroke(g,0x136356,5,0,0,19,-12,57,-15);
       for(int i=5;i>=0;i--)for(int j=0;j<3;j++){
         Orb(g,0x12374e,7*i,-12+j*7-i,12,10);
         Orb(g,j==0?0x81ecaa:j==1?0x2dbba8:0x226d88,7*i,-12+j*7-i,11,8);
         Orb(g,0xd5ffca,7*i+1,-11+j*7-i,4,2);
       }
     }else if(family==7){
       for(int i=-3;i<=3;i++){
         var save=g.Save();g.RotateTransform((float)(i*(13-3*fold)+6*(lag-lift)));
         int d=114-i*i*3;
         Vane(g,0,0,d+15,0,19,2,pal,0);
         Stroke(g,0xe6c679,1,1,1,d,0);
         for(int n=35;n<d-10;n+=4){
           Stroke(g,0x17706a,1,n+8,-10,n,0,n+8,10);
           Stroke(g,0x9ed883,1,n+1,0,n+10,8);
         }
         Orb(g,0x1d4e54,d-25,-12,34,25);Orb(g,0xe99c39,d-22,-11,29,22);
         Orb(g,0xfbe47a,d-20,-10,26,20);Orb(g,0x146e73,d-18,-9,22,18);
         Orb(g,0x23dbea,d-16,-8,17,15);Orb(g,0x1857af,d-14,-6,14,12);
         Orb(g,0x13164e,d-14,-5,10,10);Orb(g,0xa8fffa,d-8,-6,4,3);
         g.Restore(save);
       }
       for(int i=-2;i<=2;i++)Vane(g,-2,0,54-4*i*i,14*i,16,2,pal,1);
     }else if(family==8){
       for(int i=6;i>=-6;i--){
         var save=g.Save();g.TranslateTransform(19,0);g.RotateTransform((float)(i*9+lag*3));
         int d=85-i*i;
         Vane(g,-9,0,d,0,18,2,pal,1);
         for(int n=0;n<3;n++){
           int a=d-14-11*n;
           Stroke(g,0x694237,3,a+3,-3,a,1,a+4,6);
           Stroke(g,0xffedd0,2,a+6,-3,a+3,1,a+7,6);
         }
         g.Restore(save);
       }
       for(int i=-3;i<=3;i++){
         Vane(g,0,0,55-i*i*2,11*i,17,1,pal,0);
         Orb(g,0x53342c,39-i*i*2,9*i-1,5,3);
       }
     }else{
       // Swift. A scythe edge and long taper behind the wrist.
       for(int i=0;i<7;i++)Vane(g,32,-20,133-12*i,-48+12*i+(lag-lift)*31,12,16,pal,i%2);
       for(int i=0;i<5;i++)Vane(g,-3,1,68-i*8,-22+i*10,19,4,pal,0);
       Stroke(g,0x8fc3f7,3,0,-2,31,-25,48,-26);
       Stroke(g,0xecf6ff,3,14,0,34,-12,48,-14);
     }
   }
   static BitmapSource Feathers(int frame,int family){
     double phase=frame*Math.PI/16,lift=Math.Cos(phase),fold=Math.Max(0,-Math.Sin(phase));
     double tip=Math.Cos(phase-.24),extend=1-.09*fold;
     double wx=44-9*lift*lift-7*fold,wy=-36*lift;
     int[] pal=Colors(Palettes[family]);
     if(lift<-.3)for(int j=6;j>0;j--)pal[j]=pal[j-1];
     double[] topX={78,92,98,98,94,88,77,63},topY={-110,-96,-81,-66,-51,-37,-25,-17};
     double[] midX={126,125,119,110,98,84,70,57},midY={30,16,3,-8,-16,-21,-24,-25};
     double[] lowX={62,76,86,91,92,87,78,64},lowY={110,100,87,73,61,47,36,25};
     return Pixels(192,300,null,delegate(Graphics g){
       g.TranslateTransform(20,150);
       if(family!=0){SpreadWing(g,family,phase,pal);return;}
       for(int tier=0;tier<3;tier++){
         int last=8-1-tier;
         for(int n=last;n>=0;n--){
           double u=n/(double)last,f=tier==0?tip:tier==1?(tip+lift)*.5:lift;
           int j=(int)Math.Round(u*(7-tier));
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
   // A wide enamel case with a cream deck, four heating elements and
   // two independent lever banks. The two middle slots straddle the ridge.
   static BitmapSource FourSlot(){
     return Pixels(220,160,null,delegate(Graphics g){
       Orb(g,0x312437,22,99,22,17);Orb(g,0x372339,106,130,24,20);Orb(g,0x372339,174,102,22,17);
       Poly(g,0x321c32,11,48,16,35,85,7,103,7,198,39,206,51,206,104,201,114,130,144,115,144,18,112,11,104);
       int[] paint=Colors("743049 c83732 ff5c41 ff9571 f65941 e63929 e63929 d32928 bc2026 b41e29 98132c 84142a 5f1830 501832");
       int[] side=Colors("692437 b02a29 de4429 ed5739 cf382f b32a28 9f1e2a 911728 87172a 71132d 611831 52152d 421434");
       for(int x=14;x<=202;x++){
         bool front=x<=123;
         int y=(int)(76-(front?.34:.395)*Math.Abs(x-123));
         double edge=Math.Min(1,Math.Min(x-14,202-x)/7.0);
         for(int j=0;j<64;j++){
           double f=j/63.0+.15*(1-edge)+.02*Math.Sin(x*.08);
           int color=Pick(front?paint:side,f);
           if(j>51&&j<60)color=Pick(ColorsTrim,(j-52)*.125);
           using(var b=new SolidBrush(Color.FromArgb(color)))g.FillRectangle(b,x,y+j,1,1);
         }
       }
       Poly(g,0x8e6151,14,44,19,36,88,9,103,9,199,41,202,50,131,81,116,81);
       Poly(g,0xffebbf,15,41,21,35,89,10,101,10,196,41,201,48,130,76,116,76);
       Stroke(g,0xfffdf3,3,16,41,117,75,129,75,193,50);
       for(int i=0;i<4;i++){
         int x=29+25*i,y=40+8*i;
         Stroke(g,0xb67c56,11,x,y,x+61,y-23);
         Stroke(g,0x312133,8,x,y,x+61,y-23);
         Stroke(g,0xa52523,5,x+1,y+1,x+60,y-21);
         Stroke(g,0xff7e28,2,x+2,y+2,x+60,y-20);
         for(int n=0;n<7;n++)Stroke(g,0xffda64,1,x+5+n*8,y+1-n*3,x+6+n*8,y+3-n*3);
       }
       for(int j=0;j<2;j++){
         int x=40+j*48,y=61+j*16;
         Stroke(g,0xffb472,8,x,y,x,y+31);Stroke(g,0x392033,6,x,y,x,y+30);
         Stroke(g,0x171428,4,x,y+9,x-11,y+14);
         Orb(g,0x261e31,x-27,y+10,23,12);Orb(g,0x555068,x-27,y+8,22,10);
         Orb(g,0xb7afad,x-26,y+8,19,5);Stroke(g,0xfff3d6,2,x-23,y+9,x-15,y+9);
         Orb(g,0x6c1622,x+6,y+17,17,17);Orb(g,0xffc66a,x+7,y+16,15,15);
         Orb(g,0xffedbf,x+7,y+16,12,12);Stroke(g,0x67303a,2,x+13,y+22,x+16,y+18);
       }
       Stroke(g,0xffdcc2,2,120,81,120,122);
       for(int j=0;j<4;j++)Stroke(g,0xfdbc75,2,179+j*5,88-j*2,179+j*5,102-j*2);
       Stroke(g,0xffffff,2,20,46,34,50);Stroke(g,0xfff7cc,2,27,41,27,55);
     });
   }
   static readonly int[] ColorsTrim=Colors("352740 846975 d09f75 fff9ce e1d1b7 b69481 75617a 372942");
   static BitmapSource Toaster(bool modern=false,bool rusty=false){
     int[] oxide=Colors("321e26 4e2823 692e1d 84361d a74c24 bf5a25 de7739 eda55c");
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
           if(rusty){
             // Broad islands along rolled edges, with rough pits and rain streaks.
             double sx=x+(modern?107:0),n=Noise(x,y);
             double seam=Math.Min(Math.Abs(x-69),Math.Min(Math.Abs(x-141),Math.Abs(x-16)));
             double corrosion=.54*Cloud(sx/14,y/10.0)+.22*Cloud(sx/4,y/4.0)+
               .13*Cloud(sx/2,y/22.0)+.11*n+.19*Math.Pow(t,4)+.16*Math.Exp(-seam*.33);
             if(corrosion>.627)c=Pick(oxide,.13+.36*n+.3*Cloud(sx/3,y*.38)+(.72-corrosion)*1.65);
             else if(corrosion>.605&&n>.54)c=0xffb66a;
           }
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
