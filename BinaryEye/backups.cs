using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
partial class Eye {
 static bool IsEyeBackup(string file){
  try{
   return FileVersionInfo.GetVersionInfo(file).ProductName=="Binary Eye" &&
     AssemblyName.GetAssemblyName(file).Name=="BinaryEye-V1";
  }catch(Exception){return false;}
 }
 // Only these exact filenames were created by the old Binary Eye updater.
 static void NormalizeBackups(string exe){
  try{
   string stable=exe+".bak";
   string folder=Path.GetDirectoryName(exe),name=Path.GetFileName(exe);
   var legacy=new Regex(@"\A"+Regex.Escape(name)+@"\.\d{1,5}\.\d{1,5}\.\d{1,5}-[a-fA-F0-9]{8}\.bak\z");
   string newest=null;DateTime latest=DateTime.MinValue;
   foreach(string path in Directory.EnumerateFiles(folder,name+".*.bak")){
    if(!legacy.IsMatch(Path.GetFileName(path))||!IsEyeBackup(path))continue;
    DateTime stamp=File.GetLastWriteTimeUtc(path);
    if(newest==null||stamp>latest){newest=path;latest=stamp;}
   }
   if(!File.Exists(stable)&&newest!=null)File.Move(newest,stable);
   if(!File.Exists(stable)||!IsEyeBackup(stable))return;
   foreach(string path in Directory.EnumerateFiles(folder,name+".*.bak"))
    if(legacy.IsMatch(Path.GetFileName(path))&&IsEyeBackup(path)){
     try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
    }
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
}
