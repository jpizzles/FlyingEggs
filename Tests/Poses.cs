using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace FlyingEggs {
 internal class Poses {
  [STAThread] static void Main(){
    Flight.Seed=4835;
    var cover=new DrawingVisual();
    using(var g=cover.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1400,464));
      Flight.Sky(g,1400,464,3100);
      Flight.Bird(g,Flight.A.Whole,180,168,1.28,-1,2);
      Flight.Bird(g,Flight.A.Cracks[4],588,274,1.36,-1,13);
      Flight.Sprite(g,Flight.A.Drips[4],563,382,1.02);
      Flight.Bird(g,Flight.A.Machine,1104,226,1.34,-1,28,.91);
      Flight.Sprite(g,Flight.A.Charred,346,348,.74);
      Flight.Sprite(g,Flight.A.Slice,799,101,.72);
      Flight.Bird(g,Flight.A.Whole,1308,381,.62,-1,22);
      Flight.Bird(g,Flight.A.Whole,858,364,.42,-1,24);
      Flight.Sprite(g,Flight.A.Slice,75,373,.42);
      Flight.Sprite(g,Flight.A.Slice,1301,69,.41);
      g.PushTransform(new RotateTransform(-15,465,78));Flight.Sprite(g,Flight.A.Guests[0],465,78,.62);g.Pop();
    }
    var hero=new RenderTargetBitmap(1400,464,96,96,PixelFormats.Pbgra32);hero.Render(cover);Flight.Write(hero,"hero.png");
    var wings=new DrawingVisual();
    using(var g=wings.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1400,448));
      for(int j=0;j<10;j++)Flight.Bird(g,Flight.A.Whole,126+j%5*280,118+j/5*217,.89,-1,5,0,0,j);
    }
    var plate=new RenderTargetBitmap(1400,448,96,96,PixelFormats.Pbgra32);plate.Render(wings);Flight.Write(plate,"wings.png");
    var space=new DrawingVisual();
    using(var g=space.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,2240,255));Flight.Sky(g,2240,255,3350);
      for(int i=0;i<Flight.Visitors.Length;i++){
        g.PushTransform(new TranslateTransform(280*i-65,12));
        if(i==6)Flight.Sprite(g,Flight.A.Guests[6],205,115,1);
        else Flight.Orbit(g,410,230,2600,i);
        g.Pop();
      }
    }
    var atlas=new RenderTargetBitmap(2240,255,96,96,PixelFormats.Pbgra32);atlas.Render(space);Flight.Write(atlas,"visitors.png");
    var pup=new DrawingVisual();
    using(var g=pup.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,860,432));
      Flight.Sky(g,860,432,3200);Flight.Orbit(g,860,432,2600,5);
    }
    var snap=new RenderTargetBitmap(860,432,96,96,PixelFormats.Pbgra32);snap.Render(pup);Flight.Write(snap,"Frankie.png");
    var v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
    using(var g=v.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1200,800));
      for(int j=0;j<12;j++)Flight.Bird(g,j>=8?Flight.A.Machine:j%2==0?Flight.A.Whole:Flight.A.Broken,
          j%4*300+139,130+j/4*266,1.15,-1,j*4%32,j==10?.8:0);
    }
    var b=new RenderTargetBitmap(1200,800,96,96,PixelFormats.Pbgra32);b.Render(v);Flight.Write(b,"poses.png");
    v=new DrawingVisual();RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.NearestNeighbor);
    using(var g=v.RenderOpen()){
      g.DrawRectangle(Brushes.Black,null,new System.Windows.Rect(0,0,1140,810));
      for(int j=0;j<12;j++){
        double x=130+j%4*285,y=134+j/4*270;
        Flight.Bird(g,Flight.A.Cracks[j],x,y,1.1,-1,j*5%32);
        Flight.Sprite(g,Flight.A.Drips[j],x+1.1*(Art.Lip[j]-56),y+1.1*(Art.LipY(j)-72+29),.91);
      }
    }
    b=new RenderTargetBitmap(1140,810,96,96,PixelFormats.Pbgra32);b.Render(v);Flight.Write(b,"cracks.png");
    Flight.Write(Flight.Shot(1280,540,Flight.StarTime(0)+520,new Options()),"star.png");
  }
 }
}
