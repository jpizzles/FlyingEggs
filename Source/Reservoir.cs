using System;
using System.Windows;
using System.Windows.Media;

namespace FlyingEggs {
 // Each screen keeps its own small shoreline. Real elapsed time keeps the
 // 15-minute cycle independent of monitor refresh rate and flight speed.
 internal sealed partial class Reservoir {
   const int N=192;
   const double Capacity=114, MaxDepth=.08, Lifetime=900000;
   internal bool Ready(double sceneAge,double rate){
     // Keep the decision stable for the entire visit, even near the reset.
     double born=now-sceneAge/rate;
     return active&&start>=0&&born>=start&&born+23500/rate<start+Lifetime-6700;
   }
   // Depth is measured in fractions of the eight-percent band. Flux lives
   // between samples, with closed ends so a wave cannot lose any liquid.
   readonly double[] water=new double[N+1],flux=new double[N];
   readonly Point[] lip=new Point[N+1];
   struct Contact { internal long Pass; internal double Time; internal bool Hit; }
   // Eight flight lanes and three banks of 64 particles (pair and beam), and toast.
   readonly Contact[] contacts=new Contact[201];
   internal double Level,Peak;
   double width,height,now,motion,start=-1,fade,previous,volume;
   bool active,slime,fun;
   internal double CrawlerAge=-1;
   internal int CrawlerTurn;
   internal bool Green {get{return active&&slime;}}
   internal double Volume {get{return volume;}}
   internal void Begin(double w,double h,double ms,bool enabled,bool october=false,bool visitors=true,double rate=1){
     CrawlerAge=-1;
     slime=october;fun=visitors;Running=false;
     width=w;height=h;now=ms;Level=Peak=0;
     if(ms<previous||enabled!=active)Array.Clear(contacts,0,contacts.Length);
     active=enabled;
     if(start>=0&&(!enabled||ms<previous||ms-start>=Lifetime)){
       Array.Clear(water,0,water.Length);Array.Clear(flux,0,flux.Length);
       volume=0;start=-1;sounded=-1;
     }
     double dt=Math.Max(0,ms-previous)*.001*rate;previous=ms;
     if(start<0)return;
     motion+=dt;
     fade=Ease((Lifetime-(ms-start))/6700);
     if(dt>12){
       // Resume after a long pause with settled water.
       for(int i=0;i<=N;i++)water[i]=volume/Capacity;
       Array.Clear(flux,0,flux.Length);
     }else if(dt>0){
       int steps=(int)Math.Ceiling(dt*90);
       double step=dt/steps,c=step*N*.212,drag=Math.Exp(-step*1.8);
       for(int j=0;j<steps;j++){
         for(int i=0;i<N;i++){
           double v=flux[i]*drag+c*(water[i]-water[i+1]);
           // Each side may release at most half the available liquid.
           flux[i]=Math.Max(-water[i+1]*.49/c,Math.Min(water[i]*.49/c,v));
         }
         for(int i=0;i<N;i++){
           double move=c*flux[i];
           water[i]-=move;water[i+1]+=move;
         }
       }
     }
     UpdateLip();
   }
   internal void Prime(double fraction){
     if(!active)return;
     start=now;motion=0;fade=1;volume=Capacity*Math.Min(.945,Math.Max(0,fraction));
     for(int i=0;i<=N;i++)water[i]=volume/Capacity;
     Array.Clear(flux,0,flux.Length);UpdateLip();
   }
   internal double Surface(double x){
     if(!active||start<0||width<=0)return height;
     double u=Math.Max(0,Math.Min(N,x*N/width));int i=Math.Min(N-1,(int)u);
     return lip[i].Y+(lip[i+1].Y-lip[i].Y)*(u-i);
   }
   // Solve against the local waterline, then lock contact for the lifetime
   // of this drop. Following a ripple must never restart a splash.
   internal double Impact(int slot,long pass,double clock,double guess,double x,double y,double vx,double vy,double gravity,double radius,double amount){
     if(!active)return guess;
     if(contacts[slot].Hit&&contacts[slot].Pass==pass)return contacts[slot].Time;
     double floor=Surface(x+vx*guess)-radius;
     double hit=(Math.Sqrt(vy*vy+4*gravity*Math.Max(0,floor-y))-vy)/(2*gravity);
     if(clock>=hit){
       contacts[slot]=new Contact{Hit=true,Pass=pass,Time=hit};
       if(clock-hit<.35){
         if(amount>0)Land(x+hit*vx,0,amount);
         else if(volume>0)Ripple(x+hit*vx,0,1.8);
       }
     }
     return hit;
   }
   readonly long[] shocks=new long[11];
   internal void Shock(int band,long crossing,double x,double age,double force){
     if(!active||age<0||age>.2||shocks[band]==crossing+1)return;
     shocks[band]=crossing+1;
     if(band==4)Land(x,0,1.6);
     Ripple(x,0,3.8*force);
   }
   internal void Land(double x,double age,double amount){
     if(!active||age>.12||age<0||x<0||x>width||amount<=0)return;
     if(start<0){start=now;motion=0;fade=1;UpdateLip();}
     double add=Math.Min(amount,Capacity*.945-volume);
     volume+=add;
     Ripple(x,add,amount);
     Level=height*MaxDepth*fade*volume/Capacity;
   }
   void Ripple(double x,double add,double amount){
     double center=x*N/width,span=3+3*Math.Sqrt(amount),weight=0;
     int lo=Math.Max(0,(int)(center-span)),hi=Math.Min(N,(int)(center+span));
     for(int i=lo;i<=hi;i++)weight+=1+Math.Cos(Math.PI*(i-center)/span);
     if(weight<=0)return;
     for(int i=lo;i<=hi;i++){
       double u=(i-center)/span;
       double profile=(1+Math.Cos(Math.PI*u))/weight;
       water[i]+=profile*add*(N+1)/Capacity;
       if(i<N)flux[i]+=profile*u*(add==0?6:2)*Math.Min(1,amount);
     }
   }
   void UpdateLip(){
     double cap=height*MaxDepth,s=motion;
     Level=cap*fade*volume/Capacity;Peak=0;
     for(int i=0;i<=N;i++){
       double wave=.012*Math.Sin(i*.28+s*1.2)+.005*Math.Cos(i*.61-s*2.6);
       double depth=water[i]+wave*Math.Min(1,water[i]*6);
       double thick=cap*fade*Math.Max(0,Math.Min(1,depth));
       Peak=Math.Max(Peak,thick);
       lip[i]=new Point(width*i/N,height-thick);
     }
   }
   static SolidColorBrush ColorOf(byte r,byte g,byte b){
     var s=new SolidColorBrush(Color.FromRgb(r,g,b));s.Freeze();return s;
   }
   static readonly Brush[] syrup={ColorOf(255,237,116),ColorOf(255,198,23),ColorOf(255,165,6),ColorOf(242,123,5),ColorOf(195,73,7)};
   internal static Brush[] YolkColors {get{return syrup;}}
   internal static Brush[] SlimeColors {get{return bile;}}
   static readonly double[] depths={1,.94,.76,.40,.11};
   internal void Paint(DrawingContext g){
     if(!active||start<0||fade<=0)return;
     var palette=slime?bile:syrup;
     double s=motion,cap=height*MaxDepth;
     UpdateLip();
     for(int band=0;band<5;band++){
       var shape=new StreamGeometry();
       using(var path=shape.Open()){
         path.BeginFigure(new Point(0,height),true,true);
         for(int i=0;i<=N;i++)path.LineTo(new Point(lip[i].X,height-(height-lip[i].Y)*depths[band]),true,false);
         path.LineTo(new Point(width,height),true,false);
       }
       shape.Freeze();g.DrawGeometry(palette[band],null,shape);
     }
     if(slime){
       g.PushOpacity(fade);
       Swamp(g);
       g.Pop();
     }
     if(Level<3)return;
     for(int i=0;i<23;i++){
       double u=(.73*i+.016*Math.Sin(s*.74+i))%1;
       if(u<0)u++;
       double x=u*width,y=Surface(x);
       double q=(s*.36+i*.618)%1;
       double r=Level*(.035+.043*Math.Sin(Math.PI*q));
       double cy=height-Level*(.18+.61*q);
       if(cy-r>y){
         g.DrawEllipse(palette[3],null,new Point(x,cy),r,r);
         g.DrawEllipse(palette[1],null,new Point(x,cy+r*.18),r*.77,r*.7);
         g.DrawEllipse(slime?glint:Brushes.LemonChiffon,null,new Point(x-r*.3,cy-r*.29),r*.34,r*.21);
       }
       double shine=Level*(.05+.05*Math.Cos(i+s*2.3));
       if(shine>.65&&y+Level*.09<height&&y+Level*.09-shine*.25>=height-cap)g.DrawEllipse(slime?glint:Brushes.LightYellow,null,new Point(x,y+Level*.09),shine*6,shine*.25);
     }
   }
 }
}
