using System;
namespace MareDosSinos {
    // Times are on the Input System's unscaled event clock, in seconds.
    public sealed class GuardTiming {
        public double Pressed { get; private set; } = -100;
        public double Released { get; private set; } = -101;
        public const double BaseWindow=.150;
        public double Window { get; private set; } = BaseWindow;
        public double Opens => Pressed;
        int misses;
        bool used,started;
        public void Down(double time) {
            misses = !used && time-Pressed < .5 ? Math.Min(4,misses+1) : 0;
            Window = misses==0 ? BaseWindow : misses==1 ? 2d/15 : misses==2 ? .1 : misses==3 ? 1d/12 : 1d/15;
            Pressed=time; used=false;started=true;
        }
        public void Up(double time) => Released=time;
        public bool Held(double time) => started && Pressed<=time && (Released<Pressed || time<Released);
        public bool Deflect(double contact) {
            if(!started || used || contact<Opens || contact-Opens>Window+1e-8) return false;
            used=true; misses=0; return true;
        }
    }
}
