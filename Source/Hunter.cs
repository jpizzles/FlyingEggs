using System;
using System.Windows;
using System.Windows.Media;
using P=System.Windows.Point;

namespace FlyingEggs {
 internal sealed partial class Flight {
   internal partial struct HuntPass {
     // Lit from high left, with warm reflected light along the underside.
     // Reuse the relief drawings across frames, retaining independent pivots.
     static class Chitin {
       internal static readonly DrawingGroup Fan=Build(0),Face=Build(1),Chest=Build(2),Arm=Build(3);
       static Brush Paint(int rgb){return new SolidColorBrush(Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb));}
       static Brush Shade(double angle,params int[] palette){
         var b=new LinearGradientBrush(Colors.Black,Colors.Black,angle);
         b.GradientStops.Clear();
         for(int i=0;i<palette.Length;i++)b.GradientStops.Add(new GradientStop(((SolidColorBrush)Paint(palette[i])).Color,i/(palette.Length-1.0)));
         return b;
       }
       static void Plate(DrawingContext g,Brush b,string path,int outline=0x1d1420){
         g.DrawGeometry(b,new Pen(Paint(outline),1.6),Geometry.Parse(path));
       }
       static void Arc(DrawingContext g,int rgb,double width,double x,double y,double a,double b,double c,double d,double end,double f){
         var shape=new StreamGeometry();
         using(var p=shape.Open()){
           p.BeginFigure(new P(x,y),false,false);
           p.BezierTo(new P(a,b),new P(c,d),new P(end,f),true,false);
         }
         g.DrawGeometry(null,new Pen(Paint(rgb),width),shape);
       }
       static DrawingGroup Build(int layer){
         var group=new DrawingGroup();
         var bone=Shade(9,0xffedd5,0xb9a489,0x867261,0x52423c,0x30232c,0xab8051);
         var rim=Shade(80,0xffecd1,0xcdab80,0x776255,0x534037,0x37232a,0xb07a41);
         var under=Shade(88,0x211723,0x4a3938,0x291e28,0x986337);
         using(var g=group.Open()){
           if(layer==0){
             // High central keel and twin fluted fans behind the skull.
             Plate(g,rim,"M0,-298 C12,-298 18,-242 94,-201 Q96,-196 88,-174 Q82,-145 45,-117 L0,-129 -45,-117 Q-82,-145 -88,-174 Q-96,-196 -94,-201 C-18,-242 -12,-298 0,-298Z");
             for(int side=-1;side<=1;side+=2){
               g.PushTransform(new ScaleTransform(side,1));
               Plate(g,Shade(67,0xd9bd96,0x7e6248,0x382d2f,0x947558,0x332630),"M0,-293 Q21,-236 92,-198 Q80,-150 44,-122 L9,-148Z",0x705340);
               for(int i=0;i<33;i++){
                 double t=i/32.0,x=3+89*Math.Pow(t,1.37),y=-294+96*t;
                 double bend=Math.Sin(t*3.142);
                 Arc(g,0x362529,1.45,x,y,x-3,y+24*bend,15+36*t,-216+47*t,5+17*t,-171+30*t);
                 Arc(g,i%5==0?0xe5c398:0xae8c67,.87,x-1,y,x-4,y+24*bend,14+36*t,-217+47*t,4+17*t,-171+30*t);
               }
               for(int j=0;j<11;j++)
                 Arc(g,0x786055,1.3,31,-165+j*3,56,-176+j*4,79-j*2,-177+j*3,86-j*3,-186+j*5);
               Arc(g,side<0?0xfff1d6:0xc69e72,2,1,-297,12,-292,24,-238,93,-200);
               Arc(g,0xd8bb90,1.3,93,-200,88,-173,69,-147,44,-128);
               g.Pop();
             }
           }else if(layer==1){
             Plate(g,bone,"M0,-252 C24,-247 31,-204 25,-173 L17,-153 L7,-139 L0,-136 L-9,-140 L-21,-159 Q-32,-177 -25,-213 Q-20,-241 0,-252Z");
             Plate(g,under,"M-23,-179 Q0,-172 23,-179 L17,-157 L0,-134 L-17,-156Z");
             for(int i=-1;i<=1;i+=2){
               g.PushTransform(new ScaleTransform(i,1));
               Arc(g,0x211620,3,0,-247,5,-219,-3,-193,0,-172);
               Arc(g,0xdec299,1,1,-247,6,-217,-2,-193,1,-174);
               Arc(g,i<0?0xfff3d6:0x917566,2,5,-249,20,-236,32,-194,22,-180);
               for(int j=0;j<8;j++)Arc(g,0x584541,.8,10+j*1.5,-222+j*4,17+j,-218+j*4,19+j*.7,-208+j*3,21+j*.55,-206+j*3);
               Plate(g,Paint(0x100e19),"M1,-171 Q13,-183 25,-181 Q21,-165 6,-165Z");
               Arc(g,0xeac48f,2.4,1,-172,7,-178,19,-184,25,-183);
               Arc(g,0xbb5a27,2,8,-170,11,-171,13,-174,17,-174);
               g.DrawEllipse(Paint(0xffde76),null,new P(12,-172),1.25,1);
               Plate(g,rim,"M22,-171 L17,-155 L2,-137 L8,-155Z");
               for(int j=0;j<5;j++){
                 double y=-163+5*j;
                 Arc(g,0xae9480,1.65,0,y,6,y-1,13-j*2,y-5,15-j*2,y-7);
                 Arc(g,0x120c16,1.6,0,y+2,5,y+1,13-j*2,y-3,15-j*2,y-5);
               }
               g.Pop();
             }
           }else if(layer==2){
             Plate(g,bone,"M-23,-169 Q-17,-129 -62,-115 L-58,-81 C-46,-43 -15,-54 -19,-6 L-40,31 H40 L19,-6 C15,-54 46,-43 58,-81 L62,-115 Q17,-129 23,-169Z");
             for(int i=-1;i<=1;i+=2){
               g.PushTransform(new ScaleTransform(i,1));
               for(int n=0;n<14;n++){
                 double y=-76+n*5;
                 Arc(g,0x271b24,3.5,0,y,14,y-2,19,y-13,Math.Max(17,53-n*4),y-18);
                 Arc(g,0xab8969,1.35,0,y-2,14,y-4,19,y-15,Math.Max(17,53-n*4),y-20);
               }
               Plate(g,rim,"M0,-106 C24,-118 25,-140 53,-127 Q77,-120 56,-75 Q30,-91 0,-71Z");
               for(int n=0;n<8;n++)Arc(g,0x483635,1,4+n*3,-97-n*1.1,22+n*3,-92-n*3,33+n*3,-99-n*2,41+n*2,-92);
               Arc(g,0xffe0ac,1.8,1,-75,19,-86,39,-87,55,-79);
               Arc(g,0xc7aa83,3,5,-106,18,-121,35,-138,50,-126);
               g.Pop();
             }
             Plate(g,bone,"M0,-118 L9,-85 0,-62 -9,-85 Z");
           }else{
             Plate(g,bone,"M-17,-6 Q-10,-32 11,-20 Q24,-11 15,15 L25,55 Q45,81 38,113 L28,127 L18,109 Q11,78 13,61 L-11,22Z");
             Plate(g,rim,"M-19,4 Q-19,-20 0,-25 Q15,-25 18,3 L9,16 L0,1 L-12,22Z");
             for(int j=0;j<6;j++)Arc(g,0x594037,1.3,j*3-13,3,j*2-11,-16,j*2+1,-22,12,-13+j*2);
             Plate(g,bone,"M13,66 Q24,41 38,78 L35,118 L24,101Z");
             Arc(g,0xf3d3a4,1.6,18,66,21,56,32,71,34,96);
             for(int i=0;i<3;i++){
               int x=23+8*i;
               Arc(g,0x1b131b,8,x,110,x+6,126,x+16,135,x+4,150-i*4);
               Arc(g,0x8a7056,5,x,109,x+6,126,x+16,135,x+4,150-i*4);
               Arc(g,0xd9af76,1.6,x-1,110,x+5,126,x+15,135,x+3,150-i*4);
             }
           }
         }
         group.Freeze();return group;
       }
     }
     static readonly Pen[] skin={Cord(0x1c1420,9),Cord(0x69463a,7),Cord(0xc09162,4),Cord(0xffe3ac,1.15)};
     static Pen Cord(int rgb,double thickness){
       var pen=new Pen(new SolidColorBrush(Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb)),thickness);
       pen.StartLineCap=pen.EndLineCap=PenLineCap.Round;pen.Freeze();return pen;
     }
     static P Mix(P a,P b,double t){return a+(b-a)*t;}
     static void Tendril(DrawingContext g,P a,P b,P c,P d,double width=1){
       var curve=new StreamGeometry();
       using(var p=curve.Open()){p.BeginFigure(a,false,false);p.BezierTo(b,c,d,true,false);}
       curve.Freeze();
       for(int i=0;i<4;i++){
         g.PushTransform(new TranslateTransform(0,-i*.61*width));
         g.DrawGeometry(null,width==1?skin[i]:new Pen(skin[i].Brush,width*skin[i].Thickness){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},curve);
         g.Pop();
       }
     }
     static void Weep(DrawingContext g,double x,double y,double clock,double surface,double size,bool green){
       if(y>=surface||clock<=0)return;
       var colors=green?Reservoir.SlimeColors:Reservoir.YolkColors;
       double t=clock%1.38,grow=Ease(t/.79),fall=Math.Max(0,t-.84);
       double length=(5+19*grow)*size;
       double stretch=length*(1-Ease(fall/.24));
       double dx=2*Math.Sin(5*clock);
       g.DrawEllipse(colors[1],null,new P(x,y),size*5,size*2.7);
       if(stretch>.1){
         var end=new P(x+dx,y+stretch);
         g.DrawLine(new Pen(colors[1],size*3.4),new P(x,y),end);
         g.DrawLine(new Pen(colors[3],size*1.6),new P(x-1,y),new P(end.X-1,end.Y));
       }
       double drop=y+length+fall*710*fall;
       double radius=(1.7+2.6*grow)*size;
       if(drop<surface){
         g.DrawEllipse(colors[1],null,new P(x+dx,drop),radius,radius*1.41);
         g.DrawEllipse(colors[3],null,new P(x+dx,drop-.6),radius*.8,radius);
         g.DrawEllipse(Brushes.Cornsilk,null,new P(x+dx-radius*.34,drop-2),radius*.31,radius*.47);
       }else{
         double hit=Math.Sqrt(Math.Max(0,surface-y-length)/710);
         if(fall-hit<.17)g.DrawEllipse(null,new Pen(colors[3],1.7),new P(x+dx,surface),5+Math.Abs(fall-hit)*58,2.5);
       }
     }
     // One stroke per visit. The same crossing fixes the timing and the
     // landing point on every frame, regardless of refresh rate.
     internal double TailTime {get{return (Rand(3,Crossing,970)<.5?-2.58:2.67)+.36*(Rand(3,Crossing,971)-.5);}}
     internal double TailX {get{return w*.5+dir*unit*(147+TailReach);}}
     double TailReach {get{return 187+32*Rand(3,Crossing,972);}}
     void Tail(DrawingContext g,double t,double sink,double sway,double surface){
       double age=t-TailTime;
       double wind=Ease((age+.96)/.57)*(1-Ease((age+.36)/.38));
       double snap=Ease((age+.4)/.5)/Ease(.8)*(1-Ease((age-.1)/.72));
       double rebound=Ease((age-.14)/.59)*(1-Ease((age-.73)/.54));
       double drag=Ease((t-2.92)/1.63);
       double trail=sink-65*drag*(1-Ease((t-4.4)/1.75));
       P root=new P(sway-11,sink-21);
       P bend=new P(-201-17*Math.Sin(t*2)-26*wind-23*snap+36*drag,
                    trail-91+23*Math.Cos(t*1.7)-28*wind+29*snap);
       P rest=new P(-141+24*Math.Sin(2.5*t)-20*rebound+24*drag,
                    trail-119+33*Math.Sin(t*2)-56*wind-24*rebound);
       P tip=Mix(rest,new P(-TailReach,surface),snap);
       var neck=tip+new Vector(9+16*wind-21*snap,-37-7*rebound);
       Tendril(g,root,new P(-91+sway,sink+19),bend+new Vector(6,96),bend,1.32);
       Tendril(g,bend,bend+new Vector(-8,-109+42*snap),neck+new Vector(15-25*snap,-80+47*snap),neck,.83);
       Tendril(g,neck,neck+new Vector(-5+9*snap,23),tip+new Vector(-11+6*snap,-8),tip,.49);
     }
     internal void TailSplash(DrawingContext g,Reservoir lake,double bottom){
       double elapsed=Age-TailTime;
       if(elapsed>=0&&elapsed<1.95){
         if(lake!=null)lake.Shock(9,Crossing,TailX,elapsed,1);
         Land(g,TailX,bottom,elapsed,4.25*unit,dir,Crossing,lake,lake!=null&&lake.Green);
       }
     }
     void Hunt(DrawingContext g,Reservoir lake,double bottom){
       double t=Age;
       if(t< -5.9||t>6.85)return;
       bool green=lake!=null&&lake.Green;
       var colors=green?Reservoir.SlimeColors:Reservoir.YolkColors;
       // Duck, hesitate, then dive. The shoulders roll first and the head
       // counterbalances while the free tips trail the retreat.
       double turn=Ease((t-2.43)/1.07),dive=Ease((t-3.78)/2.59);
       double retreat=.27*Ease((t-2.97)/1.16)+.73*dive;
       double rise=Ease((t+5.9)/2.24)*(1-retreat);
       double sway=turn*(32*Math.Sin((t-2.76)*2.44)-21*dive);
       double roll=turn*(8*Math.Sin((t-2.64)*2.66)-7*dive);
       double lag=Ease((t-3.14)/1.18)*(1-Ease((t-5.19)/1.38));
       double side=-dir,cx=w*.5-side*unit*147;
       double sink=314*(1-rise)+3*Math.Sin(t*3)+turn*(6*Math.Sin(4.3*t)+12*dive);
       double look=-.85*Ease((t+4.6)/1.15)+1.72*Ease((t+3)/1.34)-.38*Ease(t/.96)-.86*Ease((t-2)/1.14);
       look+=turn*(.63*Math.Sin((t-3.19)*2.86)-.17*dive);
       double jerk=13*Math.Exp(-Math.Pow((t-Crush-.12)/.18,2));
       double reach=Ease((t+1.32)/1.41)*(1-Ease((t-Crush-.11)/.96));
       double close=Ease((t+.06)/.52)*(1-Ease((t-Crush)/.38));
       double lift=Ease(t/1.14);
       double radius=scale/unit,rx=radius*54,ry=radius*68;
       double squeeze=Ease((t-1.10)/.42);
       double held=112+Math.Max(0,rx-44)*.67;
       double xt=147+Math.Min(1,Math.Max(0,-t))*67+(held-147)*lift;
       double yt=(alt-bottom)/unit;
       yt+=(-153-yt)*lift;
       var center=new P(xt,yt);
       g.PushClip(new RectangleGeometry(new Rect(0,0,w,h)));
       g.PushTransform(new TranslateTransform(cx,bottom));
       g.PushTransform(new ScaleTransform(side*unit,unit));
       Tail(g,t,sink,sway,lake==null?0:(lake.Surface(TailX)-bottom)/unit);
       g.PushTransform(new TranslateTransform(sway,sink));
       g.PushTransform(new RotateTransform(roll,0,-36));
       for(int i=-1;i<=1;i+=2){
         double drift=14*Math.Sin(t*2+i)-lag*(39+24*Math.Cos(t*4+i));
         Tendril(g,new P(i*36,-92),new P(i*212,-192+drift),new P(i*119,74),new P(i*118,-42+drift),.66);
       }
       g.DrawDrawing(Chitin.Chest);
       for(int i=-1;i<=1;i+=2){
         g.PushTransform(new TranslateTransform(i*60,-107));
         g.PushTransform(new ScaleTransform(i,1));
         g.PushTransform(new RotateTransform(-9+6*Math.Sin(2*t+i)-5*reach+turn*(8*Math.Cos(3*t+i)-10)));
         g.DrawDrawing(Chitin.Arm);
         g.Pop();g.Pop();g.Pop();
         Weep(g,i*61,-95,t+4.4+i*.33,-sink,.93,green);
       }
       // A slower roll of the fan follows the skull's turn.
       g.PushTransform(new TranslateTransform(look*12-roll*.76,jerk+Math.Sin(t*2.7)*4+turn*9*Math.Sin(4.6*t-.9)));
       g.PushTransform(new RotateTransform(look*6-roll*.57,0,-138));
       g.DrawDrawing(Chitin.Fan);
       for(int i=-1;i<=1;i+=2){
         Weep(g,i*78,-167,t+5+i*.21,-sink,1.32,green);
         Weep(g,i*51,-137,t+4.7-i*.41,-sink,.74,green);
         Weep(g,i*88,-193,t+5.24-i*.06,-sink,.59,green);
       }
       g.PushTransform(new TranslateTransform(look*27,reach*6+turn*8*Math.Cos(4*t)));
       g.PushTransform(new RotateTransform(look*8,0,-220));
       g.DrawDrawing(Chitin.Face);
       for(int i=-1;i<=1;i+=2)
         Tendril(g,new P(i*12,-151),new P(i*16,-124),new P(i*35,-125+jerk),new P(i*23+5*Math.Sin(t*4),-105),.38);
       Weep(g,-4,-138,t+4.93,-sink,.92,green);
       g.Pop();g.Pop();g.Pop();g.Pop();g.Pop();g.Pop();
       // Rear loops pass behind the shell. The tips close across its front.
       for(int i=-1;i<=1;i+=2){
         var root=new P(45+sway+roll,-97+sink+roll*.72);
         var elbow=Mix(new P(126+16*i+sway*.61,-35+sink+12*Math.Sin(t*2+i)-lag*42),center+new Vector(rx*.97,i*ry*.23),reach);
         var anchor=Mix(new P(116+9*i+sway*.4+lag*24*Math.Sin(t*3+i),-112+sink+26*i-lag*66),center+new Vector(-rx*.96,i*ry*.12),reach);
         Tendril(g,root,new P(105+27*i,9+sink),elbow+new Vector(-31,56),elbow);
         Tendril(g,elbow,Mix(elbow+new Vector(21,-35),center+new Vector(rx*1.03,ry*1.55*i),reach),
           Mix(anchor+new Vector(21,31),center+new Vector(-rx,ry*1.44*i),reach),anchor,.76);
       }
       if(t>=0&&t<Crush){
         int lookEgg=Costume(season,3,Crossing,isCracked);
         int pattern=(int)((21+Crossing*5+((uint)Seed%12))%12);
         g.PushTransform(new ScaleTransform(1-.23*squeeze,1+.09*squeeze,xt,yt));
         Bird(g,Shell(lookEgg,isCracked||squeeze>.42,pattern,ShellKind(3,Crossing)),xt,yt,radius,-1,Beat(time,3,family),0,0,family,lookEgg,time);
         if(isCracked||squeeze>.42)Weep(g,xt+(Art.Lip[pattern]-56)*radius,yt+(Art.LipY(pattern)-72)*radius,t+.78,0,1.46*radius,green);
         g.Pop();
       }
       for(int i=-1;i<=1;i+=2){
         var anchor=Mix(new P(116+9*i+sway*.4+lag*24*Math.Sin(t*3+i),-112+sink+26*i-lag*66),center+new Vector(-rx*.96,i*ry*.12),reach);
         double curl=1-.18*squeeze;
         double tipCurl=Ease((t-.1)/.58)*(1-Ease((t-Crush)/.29));
         var hook=Mix(new P(172+18*i+lag*32*Math.Sin(3.16*t+i),-107+sink+49*i+22*Math.Cos(2*t+i)-lag*(95+29*i)),center+new Vector(rx*(1.18-.31*close)*curl,ry*i*(1.48-1.24*close)),reach);
         var arc=Mix(anchor+new Vector(-8,-36),center+new Vector(-rx*1.24,ry*i*(1.8-1.4*close)),reach);
         Tendril(g,anchor,arc,hook+new Vector(-27,15*i),hook,.91);
         Tendril(g,hook,hook+new Vector(21,-16*i),hook+new Vector(13+6*Math.Cos(t*4)-25*tipCurl,-32*i),hook+new Vector(6-36*tipCurl,(-27+19*tipCurl)*i),.48);
         Weep(g,hook.X,hook.Y,t+4.11+i*.45,0,.66,green);
       }
       for(int i=0;i<4;i++){
         double p=(t+6+i*.41)%1.24;
         double wave=(1-p/1.24)*rise;
         g.DrawEllipse(null,new Pen(colors[2],2*wave),new P(sway,1),48+84*p,3+6*wave);
       }
       g.Pop();g.Pop();g.Pop();
       TailSplash(g,lake,bottom);
       if(t>=5.75&&lake!=null)lake.Shock(10,Crossing,w*.5-side*unit*147,t-5.75,.68);
       if(t>=Crush)
         Break(g,cx+side*held*unit,bottom-153*unit,0,scale*4,h,t-Crush,Crossing,0,10,bottom,lake,dir,Beat(time-(t-Crush)*1000,3,family),true,true);
     }
   }
 }
}
