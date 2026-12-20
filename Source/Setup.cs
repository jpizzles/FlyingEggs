using System;
using System.IO;
using System.Reflection;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using Microsoft.Win32;
namespace FlyingEggs {
 internal sealed class Setup {
   [DllImport("user32.dll",SetLastError=true)]
   static extern bool SystemParametersInfo(uint action,uint value,IntPtr data,uint flags);
   internal readonly string Root,Target,Previous,Source;
   internal Func<string> Current;
   internal Func<bool> Enabled;
   internal Action<string,bool> Select;
   const string Desktop=@"HKEY_CURRENT_USER\Control Panel\Desktop";
   const string Value="SCRNSAVE.EXE";
   static void Apply(string name,bool active){
     using(var k=Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop",true)){
       if(name=="")k.DeleteValue(Value,false);else k.SetValue(Value,name);
     }
     if(!SystemParametersInfo(17,active?1u:0u,IntPtr.Zero,3))throw new Win32Exception(Marshal.GetLastWin32Error());
   }
   static bool SameFile(string a,string b){
     if(!File.Exists(a)||!File.Exists(b))return false;
     var aa=File.ReadAllBytes(a);var bb=File.ReadAllBytes(b);
     if(aa.Length!=bb.Length)return false;
     for(int i=0;i<aa.Length;i++)if(aa[i]!=bb[i])return false;
     return true;
   }
   internal Setup(string root,string source){
     Root=root;Source=source;
     Target=Path.Combine(Root,"Flying Eggs.scr");Previous=Path.Combine(Root,"previous.txt");
     Current=()=>Convert.ToString(Registry.GetValue(Desktop,Value,""));
     Enabled=()=>Convert.ToString(Registry.GetValue(Desktop,"ScreenSaveActive","0"))=="1";
     Select=Apply;
   }
   bool IsTarget(string name){return string.Equals(name.Trim('"'),Target,StringComparison.OrdinalIgnoreCase);}
   internal void Change(bool remove){
     if(IsTarget(Source))throw new IOException("Use the installer in the original package.");
     string old=Current();bool enabled=Enabled();
     if(File.Exists(Target)&&!SameFile(Target,Source))throw new IOException("Another version is installed. Remove it using its original package first.");
     if(remove){
       if(IsTarget(old)){
         var saved=File.ReadAllLines(Previous);
         if(saved.Length!=2||(saved[0]!="0"&&saved[0]!="1")||IsTarget(saved[1]))throw new IOException("Your previous selection could not be verified.");
         if(saved[1].Length>0&&!File.Exists(saved[1].Trim('"')))throw new IOException("Your previous screen saver is missing. Select another one in Windows first.");
         try{
           Select(saved[1],saved[0]=="1");
           if(IsTarget(Current()))throw new IOException("Windows did not release Flying Eggs.");
         }catch{Select(old,enabled);throw;}
       }
       if(File.Exists(Target))File.Delete(Target);
       if(File.Exists(Previous))File.Delete(Previous);
       return;
     }
     Directory.CreateDirectory(Root);
     bool newFile=!File.Exists(Target);
     if(IsTarget(old)&&!File.Exists(Previous))throw new IOException("Choose your previous screen saver in Windows before installing.");
     if(!IsTarget(old)){
       string tmp=Path.Combine(Root,Guid.NewGuid().ToString("N")+".tmp");
       File.WriteAllLines(tmp,new[]{enabled?"1":"0",old});
       if(File.Exists(Previous))File.Replace(tmp,Previous,null);else File.Move(tmp,Previous);
     }
     try{
       if(newFile)File.Copy(Source,Target,false);
       if(!SameFile(Source,Target))throw new IOException("The saved copy could not be verified.");
       Select(Target,true);
       if(!IsTarget(Current())||!Enabled())throw new IOException("Windows did not select Flying Eggs.");
     }catch{
       Select(old,enabled);
       if(newFile&&!IsTarget(Current())&&SameFile(Source,Target))File.Delete(Target);
       throw;
     }
   }
   internal static int Run(bool remove){
     var setup=new Setup(Path.GetDirectoryName(Options.FileName),Assembly.GetExecutingAssembly().Location);
     try{
       if(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\Control Panel\Desktop",Value,null)!=null)
         throw new IOException("Your screen saver is managed by Windows policy.");
       string what=remove?"Remove Flying Eggs and restore the prior screen saver if Flying Eggs is still selected?":
         "Use Flying Eggs as your Windows screen saver?\n\nYour wait time and sign-in settings will stay the same. The previous selection will be saved.";
       if(MessageBox.Show(what,"Flying Eggs",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return 0;
       setup.Change(remove);
       MessageBox.Show(remove?"Flying Eggs was removed. Your animation preferences were kept.":"Flying Eggs is now selected. Use Settings to change its flight or test it full screen.","Flying Eggs");
       return 0;
     }catch(Exception ex){MessageBox.Show(ex.Message,"Flying Eggs setup",MessageBoxButton.OK,MessageBoxImage.Warning);return 1;}
   }
 }
}
