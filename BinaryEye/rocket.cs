using System;
partial class Eye {
 // All geometry lives in screen-relative units, so it also works in the mini window.
 sealed class RocketScene {
  public const int Background=unchecked((int)0xff02030a);
  readonly double width,height,unit,px,py,radius,rx,ry,fx,fy,fade,t;
  const double TiltCos=.9510565,TiltSin=-.309017;
  public RocketScene(int w,int h,double time){
   width=w;height=h;unit=Math.Min(w,h);t=time;
   px=.76*w;py=.34*h;radius=.215*unit;
   double phase=((time+2)%26)/26, p=phase*phase*(3-2*phase);
   fade=Sat(phase*12)*Sat((1-phase)*12);
   double startX=.12*w,startY=.80*h,endX=px-.33*unit,endY=py+.25*unit;
   rx=startX+(endX-startX)*p;ry=startY+(endY-startY)*p;
   double vx=px-rx,vy=py-ry,len=Math.Sqrt(vx*vx+vy*vy);
   fx=vx/len;fy=vy/len;
  }
  public int ColorAt(double x,double y,double noise){
   double a=(x-px)/radius,b=(y-py)/radius,dist=a*a+b*b;
   double ringX=a*TiltCos+b*TiltSin,ringY=-a*TiltSin+b*TiltCos;
   double ring=Math.Sqrt(Sqr(ringX/1.74)+Sqr(ringY/.48));
   double r=.008,g=.013,bl=.032;
   // Sparse stationary stars with slow twinkle. Empty cells stay deep midnight.
   if(noise>.984){
    double star=(.34+.56*Glow((Math.Sin(t*.64+noise*330))*2))*(noise-.984)/.016;
    r+=star;g+=star*.91;bl+=star;
   }else if(noise>.93){r+=.023;g+=.025;bl+=.05;}
   bool ringBand=ring>.67&&ring<1;
   double pattern=.62+.38*Math.Cos(ring*146);
   if(ringBand){double v=(.22+.24*pattern)*(ringY<0?.70:1);r=v*.79;g=v*.71;bl=v;}
   if(dist<1){
    double z=Math.Sqrt(1-dist);
    double sun=Sat(-a*.80-b*.48+z*.18);
    double rim=Sat((dist-.79)*4.6)*(.23+.77*sun);
    double band=.007*(1+Math.Cos((b+a*.06)*36));
    r=.012+sun*.063+rim*.53+band;
    g=.013+sun*.049+rim*.42+band;
    bl=.023+sun*.075+rim*.65+band;
    // Near side of the rings passes in front of the black planet.
    if(ringBand&&ringY>0){double v=.22+.25*pattern;r=v*.84;g=v*.72;bl=v;}
   }
   double ox=(x-rx)/unit,oy=(y-ry)/unit;
   double along=ox*fx+oy*fy,cross=ox*(-fy)+oy*fx,ac=Math.Abs(cross);
   if(fade>0&&along>-.40&&along<.20&&ac<.14){
    // Sleek reusable ship silhouette: ogive nose, cylindrical hull and swept fins.
    double bodyWidth=along>.070?.047*Math.Sqrt(Sat(1-Sqr((along-.070)/.116))):.047;
    bool hull=along>-.154&&along<.186&&ac<bodyWidth;
    bool aftFin=along>-.166&&along<-.070&&ac<.047+.071*Sat((-.070-along)/.096);
    bool forwardFin=along>.016&&along<.073&&ac<.047+.036*Sat((.073-along)/.057);
    if(hull||aftFin||forwardFin){
     double side=Sat(1-ac/.060),shine=.60+.37*side+.06*noise;
     double rr=shine,gg=shine*.89,bb=shine*.96;
     if(!hull){rr*=.78;gg*=.74;bb*=.79;}
     if(hull&&along>.048&&along<.080&&ac<.027){rr=.20;gg=.17;bb=.30;}
     if(hull&&along<-.125){rr*=.70;gg*=.61;bb*=.70;}
     if(hull&&Math.Abs(along+.018)<.006){rr*=.78;gg*=.78;bb*=.78;}
     r=r*(1-fade)+rr*fade;g=g*(1-fade)+gg*fade;bl=bl*(1-fade)+bb*fade;
    }else if(along<-.154){
     double tail=(-along-.154)/.246;
     double jetWidth=.035*(1-tail)*(.74+.25*Math.Sin(t*14+tail*30));
     if(tail<1&&ac<jetWidth){
      double jet=fade*(1-tail)*(.55+.45*noise);
      r+=jet;g+=jet*(.30+.43*(1-tail));bl+=jet*.69;
     }
    }
   }
   return Ice(r,g,bl);
  }
 }
}


