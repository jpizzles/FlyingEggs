using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using M=System.Windows.Media;
using P=System.Windows.Point;
namespace FlyingEggs {
 internal sealed partial class Art {
   // Cache the curling vapor so a whole spray costs only a few sprites.
   internal static readonly Lazy<BitmapSource[]> Steam=new Lazy<BitmapSource[]>(delegate{
     var frames=new BitmapSource[30];
     for(int i=0;i<30;i++){
       double t=i/30.0;
       frames[i]=Pixels(64,82,null,delegate(Graphics g){
         for(int strand=0;strand<3;strand++){
           for(int j=0;j<15;j++){
             double age=t-strand*.067-j*.018;
             if(age<=0)break;
             float x=(float)(32+(strand-1)*(3+18*age)+9*Math.Sin(11*age+strand)*age);
             float y=(float)(80-age*(49+strand*18));
             float r=(float)((1.6+4.8*age)*(1-j*.05));
             int alpha=(int)(156*(1-t)*(1-j*.062));
             using(var b=new SolidBrush(Color.FromArgb(alpha,204,255,118)))
               g.FillEllipse(b,x-r,y-r,r*2,r*2);
           }
         }
       },true);
     }
     return frames;
   });
   // A segmented tide crawler. Two alternating tripods of legs share
   // the load. The antennae and the tail follow the body's movement.
   internal static readonly Lazy<BitmapSource[]> Brood=new Lazy<BitmapSource[]>(()=>Crawler(false));
   internal static readonly Lazy<BitmapSource[]> Snack=new Lazy<BitmapSource[]>(()=>Crawler(true));
   static BitmapSource[] Crawler(bool held){
     var cycle=new BitmapSource[16];
     for(int frame=0;frame<16;frame++){
       double t=frame*Math.PI/8;
       cycle[frame]=Pixels(192,100,null,delegate(Graphics g){
         for(int side=0;side<2;side++){
           if(side==1){
             for(int i=28;i>=0;i--){
               int x=91+3*i,r=13-i*2/5;
               // A tail held in the mouth flexes along the bite axis.
               int y=50+(int)(Math.Sin(i*.20-t)*(held?1.6:i*.63))-(held?0:i/2);
               Orb(g,0x1d142e,x-r,y-r,r*2,r*2);Orb(g,0x594378,x-r,y-r+1,r*2-2,r);
               Orb(g,0xb9df5f,x-1,y-r+1,3,2);
             }
             for(int i=4;i>=0;i--){
               int x=54+i*10,y=35+(i-2)*(i-2);
               Poly(g,0x2a193d,x-5,y,x+1,y-21,x+10,y-3,x+12,y+18,x-5,y+25);
               Stroke(g,0xc696ee,2,x-4,y+3,x+1,y-18,x+2,y-8);
               Orb(g,0x142033,x-11,y-5,25,33);Orb(g,0x376172,x-10,y-3,22,26);
               Orb(g,0x654f86,x-9,y,18,22);Stroke(g,0xbfeceb,2,x-9,y+3,x-7,y,x,y-2);
               Orb(g,0xaff030,x-4,y+10,4,6);
             }
           }
           for(int i=0;i<3;i++){
             double a=t+Math.PI*(side+i);
             int x=51+i*19,dx=(i-1)*15,k=x+dx+(int)(7*Math.Cos(a)),y=45+(int)(6*Math.Sin(a));
             int foot=x+2*dx+(int)(13*Math.Cos(a)),toe=85-(int)(15*Math.Max(0,Math.Sin(a)));
             Stroke(g,0x110e21,9,x,54,k,y,foot,toe-5,foot-6,toe);
             Stroke(g,side==0?0x413457:0x826397,5,x,54,k,y,foot,toe-5,foot-6,toe);
             if(side==1){
               Stroke(g,0xa9cedf,2,x,52,k,y-3,foot,toe-8);
               Orb(g,0xedceff,k-3,y-4,6,4);Stroke(g,0xdef797,2,foot,toe-5,foot-8,toe);
             }
           }
         }
         int bob=(int)(3*Math.Sin(t));
         for(int j=0;j<2;j++){
           Stroke(g,0xae77be,2,40,38,24+15*j,17,9+21*j,10+bob);
           Orb(g,0xd0ff3d,7+21*j,7+bob,5,5);
         }
         Orb(g,0x17142c,12,27,50,38);Orb(g,0x47305d,12,25,48,32);
         Orb(g,0x8662a7,15,25,42,23);Orb(g,0xb091cd,18,26,31,12);
         Orb(g,0xe6fcf8,22,27,15,4);
         for(int j=0;j<3;j++){
           int x=16+10*j,y=39-2*j;
           Orb(g,0x200f2b,x-2,y-2,13,14);Orb(g,0xcfff27,x,y,9,9);
           Orb(g,0x263115,x+2,y,3,8);Orb(g,0xffffff,x+4,y,3,3);
         }
         Poly(g,0xf3ded5,16,52,24,54,10,68,16,58);
         Poly(g,0xd8bdf1,34,54,41,56,33,69,20,71,30,63);
         Orb(g,0x8bd01a,23,58,4,9+bob);Orb(g,0xd9ff57,23,64+bob,4,5);
       });
     }
     return cycle;
   }
 }
 internal sealed partial class Flight {
   Reservoir samplePool;
   internal void ShowSlime(){
     DemoUntil=0;FocusItem=4;FocusUntil=Watch.Elapsed.TotalMilliseconds+6500;
     samplePool=null;InvalidateVisual();
   }
   internal void SlimeExample(M.DrawingContext g,double w,double h,double ms){
     if(samplePool==null){
       samplePool=new Reservoir();
       samplePool.Sound=delegate{if(Opt.Sizzle&&Opt.Collect&&Opt.Holidays)Fizzle.Play();};
       samplePool.Begin(w,h*5,0,true,true);samplePool.Land(w*.5,0,1);
     }
     if(Opt.Night)Sky(g,w,h,ms);
     double time=Reservoir.Emerge(2)*1000-2080+ms;
     samplePool.closeUp=ms*.001;
     samplePool.Begin(w,h*5,time,true,true);samplePool.Land(w*.5,0,.05);
     g.PushTransform(new M.TranslateTransform(0,-4*h));
     samplePool.Paint(g);g.Pop();
   }
 }
 // Short, quiet filtered noise with small, irregular crackles. No disk I/O.
 internal static class Fizzle {
   internal static byte[] Wave(){
     const int rate=22050,count=14112;
     using(var stream=new System.IO.MemoryStream())
     using(var writer=new System.IO.BinaryWriter(stream)){
       writer.Write(0x46464952);writer.Write(36+count*2);writer.Write(0x45564157);
       writer.Write(0x20746d66);writer.Write(16);writer.Write(0x10001);
       writer.Write(rate);writer.Write(rate*2);writer.Write(0x100002);
       writer.Write(0x61746164);writer.Write(count*2);
       var random=new Random(765);double prev=0,pop=0;
       for(int i=0;i<count;i++){
         double t=(double)i/rate,n=random.NextDouble()*2-1;
         if(random.NextDouble()<.0011)pop=1.1;
         pop*=.985;
         double air=(n-prev)*(.45+pop)*Math.Min(1,t*82)*Math.Exp(-4.7*t)*Math.Min(1,(.64-t)*14);
         double blip=.65*Math.Sin(t*(1350+23900*t))*Math.Exp(-t*90);
         writer.Write((short)(1900*(air+blip)));prev=n;
       }
       return stream.ToArray();
     }
   }
   static System.Media.SoundPlayer player;
   static double last=-1000;
   internal static void Play(){
     double time=Flight.Watch.Elapsed.TotalMilliseconds;
     if(time-last<850)return;
     last=time;
     try{
       if(player==null)player=new System.Media.SoundPlayer(new System.IO.MemoryStream(Wave()));
       player.Play();
     }catch(InvalidOperationException){}catch(System.IO.IOException){}
   }
 }
 internal sealed partial class Reservoir {
   static readonly M.Brush[] bile={ColorOf(206,255,76),ColorOf(126,204,13),ColorOf(70,145,11),ColorOf(32,92,19),ColorOf(13,51,22)};
   static readonly M.Brush glint=ColorOf(246,255,193);
   static readonly M.Pen ripple=new M.Pen(bile[0],1.25);
   static double Pick(int slot,int n){return Flight.Rand(slot,0,902+n);}
   static double Ease(double t){t=Math.Min(1,Math.Max(0,t));return t*t*(3-2*t);}
   double Surface(double x){
     double u=Math.Max(0,Math.Min(N,x*N/width));int i=Math.Min(N-1,(int)u);
     return lip[i].Y+(lip[i+1].Y-lip[i].Y)*(u-i);
   }
   // Curled vapor and hot droplets start at the same point as the pop.
   internal static void Hiss(M.DrawingContext g,double x,double y,double k,double t){
     if(t<0||t>=1)return;
     Flight.Sprite(g,Art.Steam.Value[(int)(t*30)],x,y-39*k,k);
   }
   void Bubble(M.DrawingContext g,double x,double r,double age){
     double y=Surface(x);
     if(age<-.94||age>.94)return;
     if(age<0){
       double a=Ease((age+.94)/.94),size=r*(.32+.68*a);
       double cy=y+(1-a)*Math.Min(Level*.8,2*r)-size*.16;
       var c=new P(x,cy);
       g.DrawEllipse(bile[0],null,c,size,size*.94);
       g.DrawEllipse(bile[3],null,c,size*.87,size*.83);
       g.DrawEllipse(bile[2],null,new P(x,cy-size*.16),size*.78,size*.62);
       g.DrawEllipse(bile[1],null,new P(x,cy+size*.5),size*.57,size*.22);
       g.DrawEllipse(glint,null,new P(x-size*.32,cy-size*.5),size*.26,size*.18);
       g.DrawEllipse(glint,null,new P(x+size*.2,cy-size*.59),size*.08,size*.09);
     }else{
       g.PushOpacity(1-age);
       g.DrawEllipse(null,ripple,new P(x,y+r*.13),r*(1+age*3.5),r*(.14+age*.23));
       for(int j=-3;j<=3;j++){
         double u=age*(1.4+Math.Abs(j)*.4);
         if(u>1)continue;
         double dx=x+j*r*(.19+u*1.25),dy=y-r*(.5+u*(17-2*Math.Abs(j)))*(1-u);
         double sz=r*(.14+.05*Math.Cos(j*3));
         g.DrawEllipse(bile[1],null,new P(dx,dy),sz,sz*1.5);
         g.DrawEllipse(glint,null,new P(dx,dy-sz*.7),sz*.6,sz*.6);
       }
       g.Pop();Hiss(g,x,y,r/10,age);
     }
   }
   internal static double Emerge(int slot){return slot*155+71+Pick(slot,12)*60;}
   internal static double PopTime(int slot){return slot*5.8+2+Pick(slot,1)*2.4;}
   internal bool Running;
   internal Action Sound;
   int sounded=-1;
   internal double closeUp=-1;
   void Swamp(M.DrawingContext g){
     double s=(now-start)/1000,unit=Math.Min(height/1080,width/1080);
     int slot=(int)(s/5.8);
     double age=s-PopTime(slot);
     double x=width*(.09+.82*Pick(slot,2)),size=unit*(11+8*Pick(slot,3));
     if(closeUp>=0){
       slot=closeUp<3?0:1;age=closeUp-(slot==0?1.27:5.29);
       x=width*(slot==0?.24:.72);size=unit*16;
     }
     if(age>=0&&age<.16&&sounded!=slot){
       sounded=slot;if(Sound!=null)Sound();
     }
     if(age>=-1&&age<1.36){
       Bubble(g,x,size,age);
       Bubble(g,x+size*1.68,size*.56,age-.21);
       Bubble(g,x-size*1.53,size*.39,age-.37);
     }
     if(!fun||Level<height*.003)return;
     int turn=(int)(s/155);
     double t=s-Emerge(turn);
     if(t<0||t>3.5)return;
     int dir=Pick(turn,7)<.5?1:-1;
     double origin=width*(.5-dir*(.06+.13*Pick(turn,8)));
     double sprint=Math.Max(0,t-1.52);
     double run=sprint*sprint/(sprint+.17);
     double cx=origin+dir*run*(width*.48+unit*90);
     if(cx< -unit*195||cx>width+unit*195)return;
     Running=true;
     double cy=Surface(cx),a=Ease((t-.21)/1.07);
     double stride=run*19;
     double step=4*Math.Abs(Math.Sin(stride*Math.PI/8));
     g.PushClip(new M.RectangleGeometry(new System.Windows.Rect(0,0,width,cy+unit*3)));
     g.PushTransform(new M.TranslateTransform(cx,cy+unit*(59-93*a-step)));
     g.PushTransform(new M.ScaleTransform(-dir*unit,unit));
     g.PushTransform(new M.RotateTransform((1-a)*21+Math.Sin(t*6)*2));
     Flight.Sprite(g,Art.Brood.Value[(int)stride%16],0,0,1);
     g.Pop();g.Pop();g.Pop();g.Pop();
     Bubble(g,origin-17*unit,14*unit,t-.59);
     Bubble(g,origin+23*unit,10*unit,t-.91);
     for(int j=0;j<7;j++){
       double u=t-.87-j*.14;
       if(u<0||u>.7)continue;
       double p=origin+dir*unit*(j%2==0?-1:1)*(24+u*94);
       g.DrawEllipse(bile[1],null,new P(p,Surface(p)-unit*180*u*(.7-u)),unit*3,unit*5);
     }
   }
 }
}
