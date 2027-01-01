using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

[assembly:AssemblyVersion("1.8.0.0")]
[assembly:AssemblyProduct("Binary Eye")]
partial class Eye {
 const string Feed="https://api.github.com/repos/TuanaPeeks/github.io/releases";
 const int MaxBytes=33554432;
 static readonly Version LocalVersion=typeof(Eye).Assembly.GetName().Version;
 Button update;
 bool updating;
 Task<Release> onLaunch;
 public sealed class Release {
  public string tag_name{get;set;}
  public bool draft{get;set;}
  public bool prerelease{get;set;}
  public Asset[] assets{get;set;}
 }
 public sealed class Asset{
  public string name{get;set;}
  public long id{get;set;}
  public int size{get;set;}
  public string digest{get;set;}
  public string state{get;set;}
 }
 static Version PublishedVersion(Release r){
  if(r==null||r.draft||r.prerelease)throw new InvalidDataException();
  var m=Regex.Match(r.tag_name??"",@"\Av([0-9]{1,5})\.([0-9]{1,5})\.([0-9]{1,5})\z");
  if(!m.Success)throw new InvalidDataException();
  // V10 was followed by the renamed V1 series. Tags remain monotonic.
  int major=int.Parse(m.Groups[1].Value);
  return new Version(Math.Max(0,major-10),int.Parse(m.Groups[2].Value),int.Parse(m.Groups[3].Value),0);
 }
 static Asset SelectAsset(Release r){
  var version=PublishedVersion(r);
  if(version<=LocalVersion)return null;
  string expected="BinaryEye-V"+version.Major+".exe";
  foreach(var a in r.assets??new Asset[0]){
   if(a!=null&&a.name==expected&&a.id>0&&a.state=="uploaded"&&a.size>0&&a.size<=MaxBytes&&
    Regex.IsMatch(a.digest??"",@"\Asha256:[a-fA-F0-9]{64}\z"))return a;
  }
  throw new InvalidDataException();
 }
 static bool Allowed(Uri u){
  if(!u.IsAbsoluteUri||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!="")return false;
  return u.Host=="api.github.com"||u.Host=="release-assets.githubusercontent.com"||
    u.Host=="objects.githubusercontent.com"||u.Host=="github.com";
 }
 static HttpWebResponse OpenFeed(string endpoint,bool binary){
  Uri u=new Uri(Feed+endpoint);
  for(int n=0;n<4;n++){
   if(!Allowed(u))throw new InvalidDataException();
   var q=(HttpWebRequest)WebRequest.Create(u);
   q.UserAgent="BinaryEye/1.7.0";q.Accept=binary?"application/octet-stream":"application/vnd.github+json";
   q.Timeout=12000;q.ReadWriteTimeout=15000;q.AllowAutoRedirect=false;
   var resp=(HttpWebResponse)q.GetResponse();
   if(resp.StatusCode==HttpStatusCode.OK)return resp;
   using(resp){
    int code=(int)resp.StatusCode;
    if(!binary||(code!=301&&code!=302&&code!=303&&code!=307&&code!=308))throw new InvalidDataException();
    u=new Uri(u,resp.Headers["Location"]);
   }
  }
  throw new InvalidDataException();
 }
 static Release Fetch(){
  using(var resp=OpenFeed("/latest",false))
  using(var input=resp.GetResponseStream())
  using(var reader=new StreamReader(input,Encoding.UTF8)){
   var json=new StringBuilder();int n;var block=new char[4096];
   while((n=reader.Read(block,0,block.Length))>0){
    if(json.Length+n>1000000)throw new InvalidDataException();
    json.Append(block,0,n);
   }
   return new JavaScriptSerializer().Deserialize<Release>(json.ToString());
  }
 }
 static void Validate(Stream input,Asset a){
  if(input.Length!=a.size)throw new InvalidDataException();
  input.Position=0;
  using(var h=SHA256.Create()){
   string actual="sha256:"+BitConverter.ToString(h.ComputeHash(input)).Replace("-","");
   if(!actual.Equals(a.digest,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
  }
 }
 static string Stage(Stream input,Asset a,Version wanted,string folder,IProgress<int> progress){
  string path=Path.Combine(folder,"BinaryEye-"+Guid.NewGuid().ToString("N")+".tmp");
  bool created=false;
  try{
   using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
    created=true;var buf=new byte[65536];int n;int total=0;
    while((n=input.Read(buf,0,buf.Length))>0){
     total+=n;if(total>a.size||total>MaxBytes)throw new InvalidDataException();
     f.Write(buf,0,n);if(progress!=null)progress.Report(total*100/a.size);
    }
    f.Flush(true);Validate(f,a);
   }
   if(AssemblyName.GetAssemblyName(path).Version!=wanted||wanted<=LocalVersion||
     FileVersionInfo.GetVersionInfo(path).ProductName!="Binary Eye")throw new InvalidDataException();
   return path;
  }catch{if(created)Discard(path);throw;}
 }
 static void Discard(string path){try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}}
 static string Download(Asset a,Version wanted,string folder,IProgress<int> progress){
  using(var resp=OpenFeed("/assets/"+a.id,true))
  using(var input=resp.GetResponseStream())return Stage(input,a,wanted,folder,progress);
 }
 static void Install(string stage,Asset asset){
  string exe=Application.ExecutablePath;
  NormalizeBackups(exe); string backup=exe+".bak";
  if(File.Exists(backup)&&!IsEyeBackup(backup))throw new IOException("Backup filename is occupied.");
  File.Replace(stage,exe,backup);
  try{
   using(var file=File.Open(exe,FileMode.Open,FileAccess.Read,FileShare.Read)){
    Validate(file,asset);
    using(var child=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=Path.GetDirectoryName(exe),UseShellExecute=false})){
     if(child==null)throw new IOException();
    }
   }
  }catch{File.Replace(backup,exe,null);throw;}
 }
 void SetupUpdates(){
  NormalizeBackups(Application.ExecutablePath);
  ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
  update=Btn(T("Güncelle","Update"),351,153,delegate{RunUpdate();});update.Top=556;
 }
 async void CheckAtLaunch(){
  try{
   string old=Path.Combine(Path.GetDirectoryName(statePath),"updates.txt");
   if(File.Exists(old)&&File.ReadAllText(old).TrimEnd().EndsWith("\n0"))return;
   onLaunch=Task.Run(()=>Fetch());
   Release r=await onLaunch;
   if(!quit&&!updating&&SelectAsset(r)!=null){update.BackColor=System.Drawing.Color.Firebrick;Say(T("Güncelleme hazır!","Update ready!"),3);}
  }catch(Exception){/* Manual check remains available offline. */}
 }
 async void RunUpdate(){
  if(updating||quit)return;
  updating=true;update.Enabled=false;update.Text=T("Kontrol ediliyor…","Checking…");
  string staged=null;
  try{
   var r=await (onLaunch!=null&&!onLaunch.IsCompleted?onLaunch:Task.Run(()=>Fetch()));
   if(quit)return;
   var a=SelectAsset(r);
   if(a==null){update.Text=T("Güncel","Up to date");await Task.Delay(1900);return;}
   string folder=Path.GetDirectoryName(Application.ExecutablePath);
   update.Text=T("İndiriliyor…","Downloading…");
   var progress=new Progress<int>(p=>{if(!quit&&updating)update.Text=T("İndiriliyor %","Downloading %")+p;});
   staged=await Task.Run(()=>Download(a,PublishedVersion(r),folder,progress));
   if(quit)return;
   update.Text=T("Kuruluyor…","Installing…");SaveBrain();Install(staged,a);staged=null;Close();
  }catch(InvalidDataException){Failure(T("Dosya veya sürüm doğrulanamadı. Güncelleme durduruldu.","File or version could not be verified. Update stopped."));}
   catch(WebException e){if(e.Response!=null)e.Response.Close();Failure(T("Güncelleme sunucusuna ulaşılamadı. Daha sonra tekrar dene.","Could not reach the update server. Try again later."));}
   catch(UnauthorizedAccessException){Failure(T("Uygulamanın klasörüne yazılamıyor. Yazılabilir bir klasörde tekrar dene.","Cannot write to the app folder. Try a writable folder."));}
   catch(Exception){Failure(T("Güncelleme tamamlanamadı. Dosyanın kullanımda olup olmadığını kontrol et.","Update could not finish. Check if the file is in use."));}
  finally{if(staged!=null)Discard(staged);updating=false;if(!quit){update.Enabled=true;update.Text=T("Güncelle","Update");}}
 }
 void Failure(string message){if(!quit)MessageBox.Show(this,message,"Binary Eye",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
}













