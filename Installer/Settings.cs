using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Flying Eggs Settings")]
[assembly: AssemblyCompany("Hatch IQ")]
internal static class Settings {
  [STAThread] static int Main(){
    try{
      // Opening a .scr through the shell can discard /c and start full screen.
      string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Flying Eggs.scr");
      using(var child=Process.Start(new ProcessStartInfo(path,"/c"){UseShellExecute=false})){
        child.WaitForExit();return child.ExitCode;
      }
    }catch(Exception){
      MessageBox.Show("Run the Flying Eggs installer again and choose Repair.","Flying Eggs Settings");
      return 1;
    }
  }
}
