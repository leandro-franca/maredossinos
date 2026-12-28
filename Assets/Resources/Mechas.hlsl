// Both the colour pass and the ink edge must see precisely the same silhouette.
float3 PoenteLocks(float3 p,float weight,float time){
    float phase=time*3.63+p.x*7-p.z*11-weight*1.18;
    float wave=sin(phase)+.38*sin(time*5.1+p.z*13-weight*2);
    float tip=weight*weight;
    float gust=sin(time*1.83+p.x*8.9);
    return p+weight*float3(wave*.016-.012,wave*.006,wave*.008)
        +tip*float3(.009*gust-.012,.006*gust+.005,.004*sin(phase*1.7));
}
