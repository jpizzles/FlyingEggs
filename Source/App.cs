using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Forms=System.Windows.Forms;
[assembly: AssemblyTitle("Flying Eggs")]
[assembly: AssemblyProduct("Flying Eggs")]
[assembly: AssemblyDescription("Flying Eggs")]
[assembly: AssemblyVersion("1.1.6.0")]
namespace FlyingEggs {
 internal sealed class Preferences {
   internal Window Box;
   internal Flight Preview;
   internal Options Values;
   internal T Item<T>(string id) where T:class{return Box.FindName(id) as T;}
   // Each side of normal gets half the travel. Keep the original increments
   // and endpoints so an older preference can be loaded without rounding.
   static double Position(int percent,int maximum){
     return percent<=100?2*(percent-50):100+100.0*(percent-100)/(maximum-100);
   }
   int Percent(string name,int maximum){
     var bar=Item<Slider>(name);
     int value=(int)Math.Round(bar.Value<=100?50+bar.Value/2:100+(bar.Value-100)*(maximum-100)/100);
     System.Windows.Automation.AutomationProperties.SetItemStatus(bar,value+"%");
     return value;
   }
   void Calibrate(string name,int maximum,int step){
     var bar=Item<Slider>(name);
     var ticks=new DoubleCollection();
     for(int n=50;n<=maximum;n+=step)ticks.Add(Position(n,maximum));
     bar.Ticks=ticks;
   }
   internal Preferences(Options opt) {
     using(Stream source=typeof(Preferences).Assembly.GetManifestResourceStream("Preferences.xaml")){
       Box=(Window)XamlReader.Load(source);
     }
     Box.MaxHeight=SystemParameters.WorkArea.Height-12;
     Box.Icon=Flight.A.Icon;
     Item<Image>("Mark").Source=Flight.A.Broken;
     Preview=new Flight(opt,true,4500);
     Item<Grid>("Stage").Children.Add(Preview);
     foreach(string name in new[]{"Dir0","Dir1","Dir2","Style0","Style1","Style2","Style3","Toast0","Toast1","Toast2","Angles","Calm","Cracked","Stars","Toasters","Collisions","Collect","Night","Holidays","Sizzle"})
       Item<ToggleButton>(name).Click+=delegate{Read();if(name=="Calm")return;if(name.StartsWith("Style")||name=="Toasters"&&Values.Toasters)Preview.Inspect(1);else Preview.FocusUntil=0;};
     RoutedEventHandler updateFun=delegate{if(!setting){Read();Preview.FocusUntil=0;}};
     Item<CheckBox>("Fun").Checked+=updateFun;
     Item<CheckBox>("Fun").Unchecked+=updateFun;
     Calibrate("Speed",200,5);Calibrate("EggSize",160,1);Calibrate("ToasterSize",160,1);
     foreach(string name in new[]{"Chance","BackgroundFrequency","Speed","Count","EggSize","ToasterSize"})
       Item<Slider>(name).ValueChanged+=delegate{
         if(setting)return;Read();
         if(name=="EggSize"||name=="ToasterSize")Preview.Inspect(name=="EggSize"?0:1);
         else if(name!="Speed")Preview.FocusUntil=0;
       };
     Item<Button>("Save").Click+=delegate{
       try{Read();Values.Save();Box.Close();}
       catch(Exception e){MessageBox.Show(Box,"Could not save your settings. "+e.Message,"Flying Eggs");}
     };
     Item<Button>("Full").Click+=delegate{
       Read();Box.Hide();Saver.Start(Values,delegate{Box.Show();Box.Activate();});
     };
     Item<Button>("Reset").Click+=delegate{Set(new Options());};
     Item<Button>("Cancel").Click+=delegate{Box.Close();};
     Box.PreviewKeyDown+=delegate(object sender,KeyEventArgs e){
       if(e.Key==Key.Escape){e.Handled=true;Box.Close();}
     };
     Item<Button>("Pool").Click+=delegate{Preview.ShowSlime();Item<TextBlock>("Hint").Text="October slime preview.";};
     Set(opt);
   }
   bool On(string name){return Item<ToggleButton>(name).IsChecked==true;}
   bool setting;
   internal void Set(Options o){
     setting=true;Preview.FocusUntil=0;
     Values=o;
     Item<RadioButton>("Dir"+o.Direction).IsChecked=true;
     Item<RadioButton>("Toast"+o.ToastMode).IsChecked=true;
     Item<RadioButton>("Style"+o.Style).IsChecked=true;
     Item<Slider>("EggSize").Value=Position(o.EggSize,160);
     Item<Slider>("ToasterSize").Value=Position(o.ToasterSize,160);
     Item<Slider>("Count").Value=o.Count;
     Item<Slider>("Speed").Value=Position(o.Speed,200);
     Item<CheckBox>("Angles").IsChecked=o.Angles;
     Item<CheckBox>("Collisions").IsChecked=o.Collisions;
     Item<CheckBox>("Calm").IsChecked=o.Calm;
     Item<CheckBox>("Cracked").IsChecked=o.Cracked;
     Item<CheckBox>("Collect").IsChecked=o.Collect;
     Item<CheckBox>("Fun").IsChecked=o.Fun;
     Item<CheckBox>("Sizzle").IsChecked=o.Sizzle;
     Item<CheckBox>("Holidays").IsChecked=o.Holidays;
     Item<CheckBox>("Night").IsChecked=o.Night;
     Item<CheckBox>("Stars").IsChecked=o.Stars;
     Item<CheckBox>("Toasters").IsChecked=o.Toasters;
     Item<Slider>("BackgroundFrequency").Value=o.BackgroundFrequency;
     Item<Slider>("Chance").Value=o.Chance;setting=false;
     Read();
   }
   string AverageWait(double period){
     int seconds=(int)Math.Round(period*.001/(Values.Rate*Values.BackgroundRate),MidpointRounding.AwayFromZero);
     if(seconds>=3600)return (seconds/3600)+"h "+(seconds%3600/60)+"m";
     return (seconds/60)+"m "+(seconds%60)+"s";
   }
   internal void Read(){
     Values.Direction=On("Dir2")?2:On("Dir1")?1:0;
     Values.Style=On("Style3")?3:On("Style2")?2:On("Style1")?1:0;
     Values.ToastMode=On("Toast2")?2:On("Toast1")?1:0;
     Values.EggSize=Percent("EggSize",160);
     Values.ToasterSize=Percent("ToasterSize",160);
     Values.Speed=Percent("Speed",200);
     Item<TextBlock>("SpeedValue").Text=Values.Speed+"%";
     Values.Count=(int)Item<Slider>("Count").Value;
     Item<TextBlock>("EggValue").Text=Values.EggSize+"%";
     Item<TextBlock>("MachineValue").Text=Values.ToasterSize+"%";
     Item<TextBlock>("CountValue").Text=Values.Count.ToString();
     Values.Angles=On("Angles"); Values.Collisions=On("Collisions");
     Values.Calm=On("Calm"); Values.Cracked=On("Cracked");
     Values.Sizzle=On("Sizzle");
     Values.Holidays=On("Holidays");Values.Fun=On("Fun");Values.Night=On("Night");Values.Collect=On("Collect"); Values.Stars=On("Stars"); Values.Toasters=On("Toasters");
     Values.BackgroundFrequency=(int)Item<Slider>("BackgroundFrequency").Value;
     Item<TextBlock>("BackgroundPercent").Text=Values.BackgroundFrequency+"%";
     Item<TextBlock>("BackgroundHint").Text=Values.BackgroundRate<=0?"Background events are off.":
       "Visitors and black holes, about every "+AverageWait(Flight.VisitorPeriod)+".";
     Item<FrameworkElement>("BackgroundPanel").Visibility=Values.Fun?Visibility.Visible:Visibility.Collapsed;
     Values.Chance=(int)Item<Slider>("Chance").Value;
     foreach(var id in new[]{"Styles","MachineSize"}){
       var control=Item<FrameworkElement>(id);control.IsEnabled=Values.Toasters;control.Opacity=Values.Toasters?1:.40;
     }
     var sound=Item<CheckBox>("Sizzle");
     sound.IsEnabled=Values.Collect&&Values.Holidays;sound.Opacity=sound.IsEnabled?1:.4;
     Item<Slider>("Chance").IsEnabled=Values.Collisions;
     Item<Slider>("Chance").Opacity=Values.Collisions?1:.4;
     Item<TextBlock>("Percent").Text=Values.Collisions?Values.Chance+"%":"Off";
     Item<TextBlock>("Hint").Text=!Values.Collisions||Values.Chance==0?"Collisions are off.":
      Values.Chance==100?"Every pair crashes.":"Chance per egg encounter.";
     Preview.Opt=Values;Preview.InvalidateVisual();
   }
 }
 internal static class Saver {
   [StructLayout(LayoutKind.Sequential)] struct RectI{public int L,T,R,B;}
   [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out RectI r);
   [DllImport("user32.dll")]internal static extern bool IsWindow(IntPtr h);
   [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int w,int h,uint flags);
   [DllImport("user32.dll")]static extern bool GetCursorPos(out System.Drawing.Point pt);
   internal static void Child(IntPtr host,Options options){
     RectI size;
     if(!IsWindow(host)||!GetClientRect(host,out size))return;
     HwndSourceParameters p=new HwndSourceParameters("Flying Eggs preview");
     p.ParentWindow=host;p.WindowStyle=0x50000000;p.Width=Math.Max(size.R,1);p.Height=Math.Max(size.B,1);
     using(HwndSource source=new HwndSource(p)){
       var panel=new Grid(){Background=Brushes.Black};
       panel.Children.Add(new Flight(options,true,5300));source.RootVisual=panel;
       var timer=new DispatcherTimer(){Interval=TimeSpan.FromMilliseconds(200)};
       timer.Tick+=delegate{
         RectI current;
         if(source.IsDisposed||!IsWindow(host)||!GetClientRect(host,out current)){
           timer.Stop();Application.Current.Shutdown();return;
         }
         if(current.R!=size.R||current.B!=size.B){
           SetWindowPos(source.Handle,IntPtr.Zero,0,0,current.R,current.B,0x14);size=current;
         }
       };
       timer.Start();Application.Current.Run();timer.Stop();
     }
   }
   internal static void Start(Options opt,Action done){
     var windows=new List<Window>();
     var timer=new DispatcherTimer(){Interval=TimeSpan.FromMilliseconds(75)};
     var watch=Stopwatch.StartNew();
     System.Drawing.Point initial;bool tracking=GetCursorPos(out initial);
     bool ending=false;
     Action finish=delegate{
       if(ending)return;ending=true;
       timer.Stop();
       foreach(var window in windows) if(window.IsVisible)window.Close();
       done();
     };
     int monitor=0;Window main=null;
     foreach(var screen in Forms.Screen.AllScreens){
       var b=screen.Bounds;
       var win=new Window{Title="Flying Eggs",WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
         ShowInTaskbar=false,ShowActivated=false,Topmost=true,Cursor=Cursors.None,Background=Brushes.Black,
         WindowStartupLocation=WindowStartupLocation.Manual,Width=1,Height=1,Left=b.Left,Top=b.Top,
         Content=new Flight(opt,false,4800+monitor++*2821)};
       windows.Add(win);if(screen.Primary)main=win;
       win.PreviewKeyDown+=delegate(object sender,KeyEventArgs e){e.Handled=true;finish();};
       win.PreviewMouseDown+=delegate{finish();};win.PreviewTouchDown+=delegate{finish();};
       win.PreviewMouseWheel+=delegate{finish();};
       win.Closed+=delegate{if(!ending)win.Dispatcher.BeginInvoke(finish);};
       win.Show();
       SetWindowPos(new WindowInteropHelper(win).Handle,new IntPtr(-1),b.Left,b.Top,b.Width,b.Height,0x50);
     }
     if(main==null){finish();return;}
     main.Activate();main.Focus();
     timer.Tick+=delegate{
       System.Drawing.Point now;
       if(tracking){
         if(!GetCursorPos(out now)||Math.Abs(now.X-initial.X)>5||Math.Abs(now.Y-initial.Y)>5){finish();return;}
       }else tracking=GetCursorPos(out initial);
       if(watch.ElapsedMilliseconds>850&&!windows.Exists(w=>w.IsActive))finish();
     };
     timer.Start();
   }
   internal static string Parse(string[] args,out IntPtr handle){
     handle=IntPtr.Zero;
     string[] args2=string.Join(" ",args).Trim().ToLowerInvariant().Split(new[]{':',' ','\t'},StringSplitOptions.RemoveEmptyEntries);
     long n;if(args2.Length>1&&long.TryParse(args2[1],out n))handle=(IntPtr)n;
     return args2.Length>0?args2[0].TrimStart('-','/'):"c";
   }
   [STAThread] public static int Main(string[] args){
     try{
       IntPtr hwnd;string mode=Parse(args,out hwnd);
       if(mode=="install"||mode=="remove")return Setup.Run(mode=="remove");
       var app=new Application(){ShutdownMode=ShutdownMode.OnExplicitShutdown};
       var prefs=Options.Read();
       if(mode=="p"){Child(hwnd,prefs);return 0;}
       if(mode=="s"){
          app.Startup+=delegate{Start(prefs,delegate{app.Shutdown();});};
          return app.Run();
       }
       if(mode!="c")return 1;
       var settings=new Preferences(prefs);
       if(hwnd!=IntPtr.Zero&&IsWindow(hwnd))new WindowInteropHelper(settings.Box).Owner=hwnd;
       settings.Box.Closed+=delegate{app.Shutdown();};
       return app.Run(settings.Box);
     }catch(Exception e){
       if(args.Length==0||args[0].ToLowerInvariant().StartsWith("/c"))MessageBox.Show(e.Message,"Flying Eggs");
       return 2;
     }
   }
 }
}
