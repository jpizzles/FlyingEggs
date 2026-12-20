using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;

namespace FlyingEggs {
 internal sealed partial class Art {
   internal BitmapSource Head,Back,Tail,Paw,Jaw,Bacon;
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
       Tuft(g,68,76,13,15,wool);Tuft(g,59,94,17,14,wool);Tuft(g,80,94,18,14,wool);
       Stroke(g,0x3e2e2c,2,54,103,65,99,80,104);
       Poly(g,0x15131b,48,87,51,81,62,79,74,82,78,88,74,95,64,101,53,96);
       Orb(g,0x373039,50,81,26,12);Orb(g,0x706975,54,82,13,4);
       Orb(g,0x13111a,51,87,7,5);Orb(g,0x13111a,68,88,7,5);
       Orb(g,0xe5e5db,57,82,5,2);
     });
     Jaw=Pixels(70,47,null,delegate(Graphics g){
       Tuft(g,35,24,24,10,wool);Orb(g,0x3b1a24,14,8,40,17);Orb(g,0xe78983,20,14,23,10);
     });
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
     double u=Math.Min(1,Math.Max(0,(phase-Math.Floor(phase)-.32)/.36));
     return Math.Floor(phase)+u*u*(3-2*u);
   }
   internal static double Eaten(double t,double duration){
     double p=Math.Max(0,t-duration*.09)*2.15;
     return Math.Min(1,Chew(p)/Math.Floor(duration*.79*2.15));
   }
   internal static double Wag(double t){return 33*Math.Sin(14.4*t+.52*Math.Sin(4*t))+7*Math.Sin(6*t);}
   internal static void Frankie(M.DrawingContext g,double t,int season,double duration){
     bool green=season==10;
     double phase=(t-duration*.09)*2.15;
     double open=.5-.5*Math.Cos(2*Math.PI*(phase-.02));
     double tug=Math.Pow(.5+.5*Math.Sin(phase*2.4),3);
     double eaten=Eaten(t,duration);
     if(eaten>=1)open*=Math.Max(.08,(.94-t/duration)*16);
     double x=-56+5*tug-4*open,y=29-7*tug-4*open;
     g.PushTransform(new M.RotateTransform(Wag(t),88,-21));
     Sprite(g,A.Tail,110,-48,1);g.Pop();
     Sprite(g,A.Back,52,Math.Sin(t*5)*1.15,1);
     Sprite(g,A.Jaw,x,y+5+14*open,1);
     if(eaten<1){
       // Advance fresh strip into the mouth during the closing stroke.
       g.PushTransform(new M.TranslateTransform(x,y+4+5*open));
       g.PushTransform(new M.RotateTransform(9+tug*4-open*3));
       double length=166*(1-eaten);
       g.PushClip(new M.RectangleGeometry(new System.Windows.Rect(-12,-60,length+12,120)));
       if(green){
         g.PushTransform(new M.ScaleTransform(-1,1));
         Sprite(g,Art.Brood.Value[(int)(t*23)%16],82-length,5,.97);
         g.Pop();
       }else{
         Sprite(g,A.Bacon,length-89,0,.89);
       }
       g.Pop();g.Pop();g.Pop();
     }
     g.PushTransform(new M.RotateTransform(-5+10*tug+2*Math.Sin(5*t),x,y));
     Sprite(g,A.Head,x+12,y-39,1);
     if(season==12){
       g.PushTransform(new M.TranslateTransform(x+12,y-42));
       g.PushTransform(new M.ScaleTransform(1.27,1.27));
       Hat(g,1,t*1000);
       g.Pop();g.Pop();
     }
     g.Pop();
     Sprite(g,A.Paw,37-22*eaten,46-3*open,1);
     // The bite happens at the jaw. Release each fragment once, then
     // leave it on a ballistic path independent of subsequent head motion.
     for(int n=(int)Math.Floor(phase-.63);n>=0&&n>phase-4;n--){
       double bite=duration*.09+(n+.63)/2.15;
       if(Eaten(bite-.12,duration)>=1)continue;
       double age=t-bite;
       if(green)Reservoir.Hiss(g,-61,46,.81,age);
       for(int i=0;i<4;i++){
         double a=age-i*.026;
         if(a<0||a>1.12)continue;
         double px=-64+(-43+Rand(i,n,701)*93)*a,py=41+(Rand(i,n,702)*60-35)*a+270*a*a;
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
