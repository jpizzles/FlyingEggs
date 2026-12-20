using System;
using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;

// Windows Installer owns the files. These actions only change the current
// user's screen saver preference, with a compensating action on rollback.
internal static class Selection {
#if FIXTURE
  const string Folder="Flying Eggs MSI Test";
  const string Desktop=@"Software\Hatch IQ\Flying Eggs MSI Test\Desktop";
#else
  const string Folder="Flying Eggs";
  const string Desktop=@"Control Panel\Desktop";
#endif
  const string Backup=@"Software\Hatch IQ\"+Folder+@"\Selection";
  const string Saver="SCRNSAVE.EXE";
  const string Active="ScreenSaveActive";
  static readonly string PathName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Hatch IQ "+Folder,"Flying Eggs.scr");
  [DllImport("user32.dll",SetLastError=true)]
  static extern bool SystemParametersInfo(uint action,uint value,IntPtr data,uint flags);

  static bool Ours(string value){
    return String.Equals(value.Trim('"'),PathName,StringComparison.OrdinalIgnoreCase);
  }
  static string Read(RegistryKey key,string name){
    return Convert.ToString(key.GetValue(name,"",RegistryValueOptions.DoNotExpandEnvironmentNames));
  }
  static void Set(RegistryKey d,string path,string active){
    if(path=="")d.DeleteValue(Saver,false);else d.SetValue(Saver,path);
#if !FIXTURE
    if(!SystemParametersInfo(17,active=="1"?1u:0u,IntPtr.Zero,3))
      throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
#endif
    if(active=="")d.DeleteValue(Active,false);else d.SetValue(Active,active);
  }
  static int Main(string[] args){
    try{
      string mode=args[0];
      using(var d=Registry.CurrentUser.OpenSubKey(Desktop,true)){
        if(d==null)return 1;
        if(mode=="undo"){
          using(var state=Registry.CurrentUser.OpenSubKey(Backup,true)){
            if(state==null)return 0;
            var undo=state.GetValue("Undo") as string[];
            if(undo!=null&&undo.Length==2){
              Set(d,undo[0].Substring(1),undo[1].Substring(1));
              state.DeleteValue("Undo",false);
              if(!Ours(undo[0].Substring(1)))state.DeleteValue("Prior",false);
            }
          }
          return 0;
        }
        if(mode=="finish"||mode=="forget"){
          using(var state=Registry.CurrentUser.OpenSubKey(Backup,true)){
            if(state!=null)state.DeleteValue("Undo",false);
          }
          if(mode=="forget")Registry.CurrentUser.DeleteSubKey(Backup,false);
          return 0;
        }
        bool install=mode=="select";
        if(!install&&mode!="restore")return 1;
        string old=Read(d,Saver),enabled=Read(d,Active);
        if(!install&&!Ours(old))return 0;
#if !FIXTURE
        using(var policy=Registry.CurrentUser.OpenSubKey(@"Software\Policies\Microsoft\Windows\Control Panel\Desktop")){
          if(policy!=null&&(policy.GetValue(Saver)!=null||policy.GetValue(Active)!=null))return install?1:0;
        }
#endif
        if(install&&!File.Exists(PathName))return 1;
        using(var state=Registry.CurrentUser.CreateSubKey(Backup)){
          // Prefixes keep empty values representable in REG_MULTI_SZ.
          string[] snapshot={"="+old,"="+enabled};
          if(install&&!Ours(old))state.SetValue("Prior",snapshot);
          var prior=state.GetValue("Prior") as string[];
          state.SetValue("Undo",snapshot);
          if(install)Set(d,PathName,"1");
          else if(prior!=null&&prior.Length==2&&!Ours(prior[0].Substring(1)))
            Set(d,prior[0].Substring(1),prior[1].Substring(1));
          else Set(d,"","0");
#if FIXTURE
          if(Read(d,"FailAfterChange")==mode)return 1;
#endif
        }
      }
      return 0;
    }catch(Exception){return 1;}
  }
}
