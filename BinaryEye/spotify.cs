using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
partial class Eye{
 [ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Sessions{void Skip1();void Skip2();void List(out Channels c);}
 [ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Channels{void Count(out int n);void Get(int i,[MarshalAs(UnmanagedType.IUnknown)]out object item);}
 [ComImport,Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Channel{
  void State(out int n);void S1();void S2();void S3();void S4();void S5();void S6();void S7();void S8();void S9();void S10();void Pid(out uint n);
 }
 static Meter SpotifyMeter(){
  Devices ds=(Devices)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")));
  Device d=null;object obj=null;Channels list=null;
  try{
   ds.GetDefaultAudioEndpoint(0,1,out d);Guid id=typeof(Sessions).GUID;
   d.Activate(ref id,23,IntPtr.Zero,out obj);((Sessions)obj).List(out list);int n;list.Count(out n);
   for(int i=0;i<n;i++){
    object o;list.Get(i,out o);bool keep=false;
    try{
     Channel c=(Channel)o;int state;c.State(out state);if(state!=1)continue;
     uint pid;c.Pid(out pid);if(pid==0)continue;
     using(var p=Process.GetProcessById((int)pid)){
      if(p.ProcessName.Equals("Spotify",StringComparison.OrdinalIgnoreCase)){
       Meter m=(Meter)o;keep=true;return m;
      }
     }
    }catch{}finally{if(!keep&&o!=null)Marshal.ReleaseComObject(o);}
   }
   return null;
  }finally{
   if(list!=null)Marshal.ReleaseComObject(list);if(obj!=null)Marshal.ReleaseComObject(obj);
   if(d!=null)Marshal.ReleaseComObject(d);Marshal.ReleaseComObject(ds);
  }
 }
}
