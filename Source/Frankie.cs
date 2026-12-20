using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource Head,Back,Tail,Paw,Bacon;
   internal readonly BitmapSource[] Jaws=new BitmapSource[20];
   internal readonly M.Geometry[] BiteMasks=new M.Geometry[20];
   static readonly int[] wool=Colors("615669 948b91 bbaea6 e2d2bf f2e6d7 fff4df fffef4");
   static readonly int[] silver=Colors("2e2839 434352 5f606b 80818c a0a1a6 c3c1bc e6ded2");
   static readonly int[] charcoal=Colors("16141f 23202c 333039 49434a 5c565a 716769 8c8380");
   static void Tuft(Graphics g,int x,int y,int w,int h,int[] coat){
     Orb(g,coat[1],x-w,y-h,w*2,h*2);
     for(int k=0;k<2;k++){
       int n=4*(w+h);
       for(int i=0;i<n;i++){
         double a=i*2.39996,r=k==0?.95:Math.Sqrt(Noise(i,y))*.93;
         double dx=r*Math.Cos(a),dy=r*Math.Sin(a);
         float px=(float)(x+w*dx),py=(float)(y+h*dy),sz=(float)(2+Noise(x,i)*Math.Min(6,w*.42));
         int shade=(int)(3.2-1.65*dy-dx*.58+2*Noise(i,x)-1.3*r*r);
         shade=Math.Min(5,Math.Max(1,shade));
         float u=sz*(float)(dx*.65+.29*Math.Sin(i));
         Orb(g,coat[shade-1],px-sz*.53f+u,py,sz,sz*1.36f);
         Orb(g,coat[shade],px-sz*.55f+u*.5f,py-sz*.5f,sz,sz*1.32f);
         Orb(g,coat[shade+1],px-sz*.45f,py-sz*.46f,sz*.7f,sz*.49f);
       }
     }
   }
   // Local origin is the center of the upper lip, just below the nose.
   // Keep the corners in the cheeks as the lower lip drops and rolls back.
   static BitmapSource LowerJaw(int gap){
     return Pixels(84,60,null,delegate(Graphics g){
       g.TranslateTransform(42,18);
       int chin=gap+6,shift=gap/6;
       g.TranslateTransform(0,gap*.43f);
       Tuft(g,-17,1,7,8,wool);Tuft(g,19,1,9,8,wool);
       g.TranslateTransform(shift,chin-gap*.43f);
       Tuft(g,0,0,20,7,wool);
       Tuft(g,-14,-3,7,6,wool);
       Tuft(g,16,-4,9,6,wool);
       g.TranslateTransform(-shift,-chin);
       using(var cavity=new System.Drawing.Drawing2D.GraphicsPath()){
         cavity.AddBezier(-23,-6,-12,1,12,1,26,-7);
         cavity.AddBezier(26,-7,22,4+gap,9,gap+3,shift,gap+3);
         cavity.AddBezier(shift,gap+3,-11,gap+3,-21,gap,-23,-6);
         cavity.CloseFigure();
         using(var b=new SolidBrush(C(0x281725)))g.FillPath(b,cavity);
         g.SetClip(cavity);
         if(gap>6){
           Orb(g,0x733044,-19,3+gap*.39f,38,13);
           Orb(g,0xbd5366,shift-15,gap-5,28,9);
           Orb(g,0xf28a91,shift-14,gap-5,23,7);
           Orb(g,0xffb4aa,shift-11,gap-4,8,2);
           Stroke(g,0xb54b61,1,shift-2,gap-5,shift-3,gap-2);
         }
         if(gap>=10){
           int tip=Math.Min(3,(gap-10)/2);
           Poly(g,0xc5a790,-19,-3,-14,-1,-15,tip,-17,tip);
           Poly(g,0xfff1d2,-18,-2,-15,-1,-16,tip);
         }
       }
     });
   }
   // The snack is compressed between the lips, then widens toward the paw.
   static M.Geometry BiteMask(int gap){
     var mask=new M.StreamGeometry();
     using(var path=mask.Open()){
       double top=Math.Min(3,gap*.15),bottom=gap*.86;
       path.BeginFigure(new System.Windows.Point(0,top),true,true);
       path.BezierTo(new System.Windows.Point(21,top),new System.Windows.Point(28,-4),new System.Windows.Point(52,-55),false,false);
       path.LineTo(new System.Windows.Point(210,-55),false,false);
       path.LineTo(new System.Windows.Point(210,100),false,false);
       path.LineTo(new System.Windows.Point(55,100),false,false);
       path.BezierTo(new System.Windows.Point(39,bottom+3),new System.Windows.Point(12,bottom),new System.Windows.Point(0,bottom),false,false);
       path.BezierTo(new System.Windows.Point(-11,bottom-1),new System.Windows.Point(-10,top+1),new System.Windows.Point(0,top),false,false);
     }
     mask.Freeze();return mask;
   }
   internal void Puppy(){
     Tail=Pixels(82,94,null,delegate(Graphics g){
       for(int i=0;i<9;i++)Tuft(g,19+5*i,74-7*i,10+i,11,wool);
       Tuft(g,48,20,15,11,wool);
     });
     Back=Pixels(214,130,null,delegate(Graphics g){
       Tuft(g,122,56,80,45,wool);Tuft(g,125,37,57,24,silver);
       Tuft(g,170,57,23,28,wool);Tuft(g,146,45,16,14,charcoal);
       Tuft(g,77,62,51,41,wool);Tuft(g,36,85,21,25,silver);
       Tuft(g,27,101,17,13,wool);Tuft(g,163,98,28,14,wool);
       Tuft(g,112,83,21,24,silver);Tuft(g,108,92,21,20,wool);
     });
     Head=Pixels(160,142,null,delegate(Graphics g){
       Tuft(g,81,64,54,51,silver);
       Tuft(g,32,64,19,36,charcoal);Tuft(g,26,77,13,24,silver);
       Tuft(g,128,64,20,38,charcoal);Tuft(g,130,78,15,25,silver);
       Tuft(g,74,67,41,41,wool);Tuft(g,52,63,21,20,silver);Tuft(g,92,62,21,25,charcoal);
       Tuft(g,104,40,14,19,charcoal);Tuft(g,81,33,26,18,silver);
       Tuft(g,58,34,14,12,wool);Tuft(g,69,51,8,14,wool);
       foreach(int x in new[]{50,88}){
         Orb(g,0x241721,x-9,58,19,16);Orb(g,0x583933,x-8,61,16,12);
         Orb(g,0x0e0e18,x-8,59,14,12);Orb(g,0xfffff9,x-6,60,4,4);
         Orb(g,0xffe3c9,x+3,67,2,2);
         Tuft(g,x+1,48,12,4,silver);
       }
       Tuft(g,68,76,12,15,wool);
       Tuft(g,53,91,15,11,wool);Tuft(g,80,91,18,11,wool);
       Tuft(g,62,96,11,5,wool);
       Poly(g,0x15131b,48,87,51,81,62,79,74,82,78,88,74,95,64,101,53,96);
       Orb(g,0x373039,50,81,26,12);Orb(g,0x706975,54,82,13,4);
       Orb(g,0x13111a,51,87,7,5);Orb(g,0x13111a,68,88,7,5);
       Orb(g,0xe5e5db,57,82,5,2);
     });
     for(int gap=0;gap<Jaws.Length;gap++){
       Jaws[gap]=LowerJaw(gap);BiteMasks[gap]=BiteMask(gap);
     }
     Bacon=Pixels(210,66,delegate(int x,int y){
       if(x<4||x>205||x<7+4*Math.Sin(y*.38))return 0;
       double u=y-31-5*Math.Sin(.108*x)-3*Math.Sin(.19*x+.2)-.032*(x-120);
       double p=u+2.2*Math.Sin(x*.2+u*.17)+Noise(x,y)*2;
       if(Math.Abs(u)>16+Math.Sin(x*.3)*1.75)return 0;
       int color=Math.Abs(u)>14?0x702327:u<-11?0xffac59:u>11?0x9b3421:
           p<-6||Math.Abs(p-6)<2.6?0xffdf9e:p<-4||p>7?0xf1793c:p<0?0xcc3423:0xac2529;
       if(Noise(x/2,y)>.92&&Math.Abs(u)<10)color=0xffb76b;
       return C(color).ToArgb();
     },null);
     Paw=Pixels(69,61,null,delegate(Graphics g){
       Tuft(g,34,23,20,14,wool);for(int j=0;j<3;j++)Tuft(g,17+j*15,33+(j==1?3:0),8,11,wool);
     });
   }
 }
 internal sealed partial class Flight {
   static double Chew(double phase){
     double u=Math.Min(1,Math.Max(0,(phase-Math.Floor(phase)-.41)/.38));
     return Math.Floor(phase)+u*u*(3-2*u);
   }
   internal static double Eaten(double t,double duration){
     double p=Math.Max(0,t-duration*.09)*2.15;
     return Math.Min(1,Chew(p)/Math.Floor(duration*.79*2.15));
   }
   internal static double Wag(double t){return 33*Math.Sin(14.4*t+.52*Math.Sin(4*t))+7*Math.Sin(6*t);}
   static readonly M.Brush LipShadow=MakeLipShadow();
   static M.Brush MakeLipShadow(){
     var mask=new M.LinearGradientBrush(M.Colors.Transparent,M.Colors.White,0);
     mask.MappingMode=M.BrushMappingMode.Absolute;
     mask.StartPoint=new System.Windows.Point(-10,0);
     mask.EndPoint=new System.Windows.Point(11,0);
     mask.Freeze();return mask;
   }
   internal struct Bite {
     internal double x,y,angle,open,eaten;
     internal int gap;
     internal Bite(double t,double duration){
       double phase=(t-duration*.09)*2.15;
       double cycle=phase-Math.Floor(phase);
       double tug=Math.Pow(.5+.5*Math.Sin(phase*2.4),3);
       eaten=Eaten(t,duration);
       double finish=Math.Max(0,Math.Min(1,(phase-Math.Floor(duration*.79*2.15)+.21)*.7));
       double lift=.5-.5*Math.Cos(Math.PI*Math.Min(1,Math.Max(0,(cycle-.07)/.34)));
       double close=.5+.5*Math.Cos(Math.PI*Math.Min(1,Math.Max(0,(cycle-.41)/.38)));
       open=lift*close*(1-finish);
       gap=(int)Math.Round(6*(1-finish)+13*open);
       x=-59+4*tug+4*open;
       y=21-5*tug-4*open-3*finish;
       angle=-4+8*tug+2*Math.Sin(5*t);
     }
   }
   internal static void Frankie(M.DrawingContext g,double t,int season,double duration){
     bool green=season==10;
     double phase=(t-duration*.09)*2.15;
     Bite bite=new Bite(t,duration);
     g.PushTransform(new M.RotateTransform(Wag(t),88,-21));
     Sprite(g,A.Tail,110,-48,1);g.Pop();
     Sprite(g,A.Back,52,Math.Sin(t*5)*1.15,1);
     // Nose, mouth, chin and the bite point turn as a single unit.
     g.PushTransform(new M.TranslateTransform(bite.x,bite.y));
     g.PushTransform(new M.RotateTransform(bite.angle));
     Sprite(g,A.Head,15,-32,1);
     Sprite(g,A.Jaws[bite.gap],0,12,1);
     if(bite.eaten<1){
       double length=(green?152:166)*(1-bite.eaten);
       double pitch=Math.Atan2(47-bite.y-bite.gap*.5,96-22*bite.eaten)*180/Math.PI;
       g.PushClip(A.BiteMasks[bite.gap]);
       g.PushOpacityMask(LipShadow);
       g.PushTransform(new M.TranslateTransform(0,bite.gap*.5));
       g.PushTransform(new M.RotateTransform(pitch-bite.angle));
       if(green){
         g.PushTransform(new M.ScaleTransform(-1,1));
         Sprite(g,Art.Snack.Value[(int)(t*23)%16],82-length,0,.97);
         g.Pop();
       }else{
         Sprite(g,A.Bacon,length-89,0,.89);
       }
       g.Pop();g.Pop();g.Pop();g.Pop();
     }
     if(season==12){
       g.PushTransform(new M.TranslateTransform(15,-36));
       g.PushTransform(new M.ScaleTransform(1.27,1.27));
       Hat(g,1,t*1000);
       g.Pop();g.Pop();
     }
     g.Pop();g.Pop();
     Sprite(g,A.Paw,37-22*bite.eaten,46-3*bite.open,1);
     // The bite happens at the jaw. Release each fragment once, then
     // leave it on a ballistic path independent of subsequent head motion.
     for(int n=(int)Math.Floor(phase-.76);n>=0&&n>phase-4;n--){
       double snap=duration*.09+(n+.76)/2.15;
       if(Eaten(snap-.12,duration)>=1)continue;
       double age=t-snap;
       if(green)Reservoir.Hiss(g,bite.x+3,bite.y+bite.gap,.58,age);
       for(int i=0;i<4;i++){
         double a=age-i*.026;
         if(a<0||a>1.12)continue;
         var release=new Bite(t-a,duration);
         double px=release.x+3+(-43+Rand(i,n,701)*93)*a;
         double py=release.y+release.gap+(Rand(i,n,702)*60-12)*a+270*a*a;
         double r=1.5+Rand(i,n,703)*2.2;
         if(green){
           g.DrawEllipse(M.Brushes.YellowGreen,null,new System.Windows.Point(px,py),r,r*1.7);
           g.DrawEllipse(M.Brushes.GreenYellow,null,new System.Windows.Point(px-r*.21,py-r*.4),r*.6,r*.7);
           if(i==1||i==3)Reservoir.Hiss(g,px,py,.61,a);
         }else{
           g.PushTransform(new M.RotateTransform(a*440+i*34,px,py));
           g.DrawRectangle(M.Brushes.Firebrick,null,new System.Windows.Rect(px-r,py-r*.74,2*r,r*1.5));
           g.DrawRectangle(i==2?M.Brushes.Bisque:M.Brushes.Coral,null,new System.Windows.Rect(px-r,py-r*.74,r*1.5,r*.61));
           g.Pop();
         }
       }
     }
   }
 }
}
