using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Eye {
 bool gojo, spaceRocket;
 string ThemePath(){return Path.Combine(Path.GetDirectoryName(statePath),"eye-style.txt");}
 void LoadTheme(){
  try{string style=File.ReadAllText(ThemePath()).Trim();gojo=style=="blue";spaceRocket=style=="rocket";}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void EyeStyles(){
  var button=Btn(T("Skinler","Skins"),301,93,delegate{
   using(var f=new Form{Text=T("Skinler","Skins"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(330,209),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,Font=Font}){
    var red=new RadioButton{Text=T("Kırmızı göz (varsayılan)","Red eye (default)"),Checked=!gojo&&!spaceRocket,Bounds=new Rectangle(20,12,284,38),ForeColor=ink};
    var blue=new RadioButton{Text="Gojo Satoru",Checked=gojo,Bounds=new Rectangle(20,52,284,38),ForeColor=Color.FromArgb(100,222,255)};
    var rocket=new RadioButton{Text=T("Uzay roketi - Siyah Satürn","Space rocket - Black Saturn"),Checked=spaceRocket,Bounds=new Rectangle(20,92,300,38),ForeColor=Color.FromArgb(255,211,232)};
    var note=new Label{Text=T("Ana ve mini görünüm için geçerlidir.","Applies to the main and mini view."),Bounds=new Rectangle(20,149,300,46),ForeColor=Color.LightGray};
    EventHandler change=delegate(object s,EventArgs e){
     if(!((RadioButton)s).Checked)return;
     bool changed=gojo!=blue.Checked||spaceRocket!=rocket.Checked;gojo=blue.Checked;spaceRocket=rocket.Checked;
     try{Directory.CreateDirectory(Path.GetDirectoryName(ThemePath()));File.WriteAllText(ThemePath(),spaceRocket?"rocket":gojo?"blue":"red");note.Text=T("Seçimin kaydedildi.","Selection saved.");}
     catch(Exception){note.Text=T("Seçim kaydedilemedi.","Could not save selection.");}
     if(changed&&UnlockAchievement("skin"))note.Text=T("Başarım açıldı: New Skin!","Achievement unlocked: New Skin!"); if(!rendering&&!quit){Render(clock.Elapsed.TotalSeconds);image.Invalidate();watcher.Invalidate();if(wall!=null)wall.Draw();}
    };
    red.CheckedChanged+=change;blue.CheckedChanged+=change;rocket.CheckedChanged+=change;
    f.Controls.AddRange(new Control[]{red,blue,rocket,note});f.ShowDialog(this);
   }
  });button.Top=402;
 }
 static int Ice(double r,double g,double b){
  return unchecked((int)0xff000000)|((int)(Sat(r)*255)<<16)|((int)(Sat(g)*255)<<8)|(int)(Sat(b)*255);
 }
 static int SixEye(double u,double v,double x,double y,double blink,int mood,double pulse,double noise,double light,double t){
  double z=v+.066*u,shape=1-u*u,top=-.412*shape*blink,low=.316*shape*blink;
  if(mood==2)top+=.15*shape*(1-Math.Abs(u))*blink;
  if(mood==1)low-=.065*shape*blink;
  if(mood==3)top+=.1*shape*Math.Abs(u)*blink;
  double d=Math.Min(z-top,low-z),grain=.78+.30*noise;
  if(Math.Abs(u)<1&&d>0){
   double a=u-x*.48,b=z+.04-y*.17,r=Math.Sqrt(a*a+b*b);
   if(r<.329){
    double pupil=.068+.005*Math.Sin(t*1.7)+pulse*.024;
    double theta=Math.Atan2(b,a);
    double rays=.12*Math.Sin(65*theta+19*r)+.12*Math.Cos(109*theta-13*r)+.11*Math.Cos(24*theta+34*r);
    double k=(.66+1.25*b+rays+.27*noise+.21*Math.Cos(83*r))*Sat((r-pupil)*85)*Sat((.309-r)*42);
    double star=1.65*Glow((Sqr(a+.112)+Sqr(b+.14))*450)+1.4*Glow((Sqr(a-.083)+Sqr(b-.152))*810);
    double ring=.48*Glow((r-pupil)*121)+.33*Glow((r-.268)*98);
    double ice=star+.65*Sat(k-0.85)+ring;
    return Ice(.014+ice,.1+k*.91+ice,.29+.92*k+ice);
   }
   double white=grain*(.42+.65*Sat(d*8))*(1-.56*Math.Pow(Math.Abs(u),3));
   return Ice(white*.94,white,white*1.14);
  }
  double rim=Glow((d+.032)*68)*Sat((1.06-Math.Abs(u))*20);
  double up=z+.51-.35*u*u+.17*u;
  double down=z-.53+.42*u*u+.015*u;
  double hair=0;
  if(Math.Abs(u)<1.29){
   double h=z<top?up:down;
   double width=.135*(1-.55*Math.Abs(u));
   double curve=h+.024*Math.Sin(5*u);
   hair=Sat((width-Math.Abs(curve))*40)*(.71+.18*Math.Sin(120*h+6*u)+.10*noise);
   hair+=.46*Glow((h-.134)*101)+.33*Glow((h+.16)*130);
   hair*=Sat((1.29-Math.Abs(u))*5)*Sat(-d*15);
  }
  double glow=light+.22*Glow(d*13)*Sat((1.1-Math.Abs(u))*8);
  return Ice(.19*glow+.56*hair+.32*rim,.84*glow+.83*hair+.58*rim,1.85*glow+1.12*hair+rim);
 }
}
