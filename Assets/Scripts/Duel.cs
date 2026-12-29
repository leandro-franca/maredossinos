using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace MareDosSinos {
public sealed partial class Duel : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){
        if(SceneManager.GetActiveScene().name=="MestraDoPoente" && !FindAnyObjectByType<Duel>())
            new GameObject("Maré dos Sinos • Duelo").AddComponent<Duel>();
    }
    sealed class Fighter {
        public Swordswoman model;
        public Duelist art;
        public double soundAt=-1;
        public double parried=-100, deflected=-100, hurt=-100;
        public Transform T=>model.root;
        public int hp=100, maxHp=100, style;
        public float posture,speed;
        public double start=-50,hit=-50,end=-50,stun=-50,block=-50,regen,flash;
        public bool pending;
        public void Cancel(){pending=false;end=-50;hit=-50;}
        public void Strike(double t,int type,double delay,double recovery) {
            start=t;style=type;hit=t+delay;end=hit+recovery;pending=true;
        }
    }
    Fighter p,b;
    Camera cam;
    Meadow meadow;
    GuardTiming guard;
    InputAction defense,evasion;
    readonly Queue<(double time,bool down,bool evade)> events=new Queue<(double,bool,bool)>();
    double now,next,dodge,air,queued,heal,feedback,finish;
    Vector3 dash;
    float yaw,pitch,range=4.75f;
    bool classic,originalView,portraitLens;
    float lensBlend;
    bool locked,debug,training,paused,engaged,consumed;
    int combo,chain,potions,attacks;
    string notice,detail;
    static readonly Vector3 U=Vector3.up,F=Vector3.forward;
    Vector3 Delta=>b.T.position-p.T.position;
    float Distance=>Delta.magnitude;
    bool Done=>p.hp<=0||b.hp<=0&&!ritual;
    bool Evading(double t)=>t>=dodge && t<dodge+.36;
    const double DodgeWindow=1d/6;
    bool Immune(double t)=>t>=dodge && t-dodge<=DodgeWindow+1e-8;
    const double HealTime=1.1;
    bool guardHeld;
    int practice;
    const float WalkSpeed=4.25f;
    bool drawPractice=>practice==DrawCut;
    bool Blocking(double t)=>t>=p.stun && (guardHeld||guard.Held(t));
    void ClearGuard(){guard=new GuardTiming();}
    void StopBlock(double t){guard.Up(t);}
    void GuardEvent(double t,bool down){
        guardHeld=down;
        bool allowed=t>=p.stun&&!Evading(t)&&t>=heal+HealTime&&(t>=p.end||t-p.start<.1);
        if(down&&allowed){
            p.Cancel();p.block=t+.115;queued=-50;
            guard.Down(t);
        }else if(!down)StopBlock(t);
    }
    bool Healing=>now<heal+HealTime;
    void Start(){
        cam=Camera.main;
        meadow=new Meadow(cam);
        p=new Fighter{model=new Swordswoman(meadow,false)};
        b=new Fighter{maxHp=250,model=new Swordswoman(meadow,true)};
        p.art=new Duelist(p.T,false);b.art=new Duelist(b.T,true);
        pair=new[]{p,b};PrepareFX();PrepareWave();SetupValley();drift=new Drift(transform);silt=new Silt(transform);Debug.Log("Poente "+Edition.Number);
        defense=new InputAction("Aparar",InputActionType.Button,"<Mouse>/rightButton");
        defense.started+=c=>events.Enqueue((Clock(c.time),true,false));
        defense.canceled+=c=>events.Enqueue((Clock(c.time),false,false));
        defense.Enable();
        evasion=new InputAction("Esquivar",InputActionType.Button,"<Keyboard>/leftShift");
        evasion.performed+=c=>events.Enqueue((Clock(c.time),true,true));
        evasion.Enable();
        InitNight();if(Edition.Level>=19)Home();else ResetFight();
    }
    void OnDestroy(){
        CloseNight();defense?.Dispose();evasion?.Dispose();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        ReleaseFX();ReleaseWave();CloseValley();drift?.Dispose();silt?.Dispose();if(shadeRamp)Destroy(shadeRamp);
    }
    void ResetFight(){
        ResetNight();b.maxHp=MasterHealth;
        dashTravel=1;ClearScene();ResetStamina();drift.Reset(this);silt.Reset();
        now=Clock(InputState.currentTime);
        foreach(var f in pair){
            f.art.Reset();f.parried=f.deflected=f.hurt=-100;
            f.hp=f.maxHp;f.Cancel();f.posture=f.speed=0;f.stun=f.block=f.flash=f.regen=-50;
        }
        p.T.SetPositionAndRotation(new Vector3(-.45f,0,-4),Quaternion.identity);
        b.T.SetPositionAndRotation(new Vector3(.45f,0,3),Quaternion.Euler(0,180,0));
        ClearGuard();guardHeld=Mouse.current?.rightButton.isPressed??false;events.Clear();yaw=7;pitch=10;locked=true;
        foreach(var r in sparks)r.gameObject.SetActive(false);
        finisher=false;counterAir=-50;playerArc.count=masterArc.count=0;
        snapContact=blood=false;stillUntil=burst=-100;
        revealQueued=revealing=false;ResetTactics();combo=attacks=chain=0;potions=5;
        consumed=true;engaged=false;next=now+1;dodge=air=queued=heal=feedback=finish=-50;
        detail="Aguardando contato";notice="";Pause(false);
    }
    double pauseBegin;
    void Pause(bool value){
        if(value) pauseBegin=Clock(InputState.currentTime);
        else if(paused){
            double dt=Clock(InputState.currentTime)-pauseBegin;
            foreach(var f in pair){
                f.parried+=dt;f.deflected+=dt;f.hurt+=dt;f.start+=dt;f.hit+=dt;f.end+=dt;f.stun+=dt;f.regen+=dt;f.flash+=dt;f.block+=dt;
            }
            ritualStart+=dt;nightStart+=dt;unveilStart+=dt;recoverAt+=dt;shortageUntil+=dt;perfectUntil+=dt;
            opened+=dt;counterAir+=dt;burst+=dt;stillUntil+=dt;waveTime+=dt;restUntil+=dt;duelStart+=dt;observedHeal+=dt;counterUntil+=dt;dodge+=dt;air+=dt;next+=dt;if(heal>=0)heal+=dt;finish+=dt;feedback+=dt;queued=-50;
            ClearGuard();guardHeld=Mouse.current?.rightButton.isPressed??false;events.Clear();
        }
        if(track){if(value)track.Pause();else track.UnPause();}
        if(foley){
            if(value){field.Pause();foley.Pause();audioOut.Pause();}
            else{field.UnPause();foley.UnPause();audioOut.UnPause();}
        }
        if(!value)help=false;
        paused=value;Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=value;
    }
    void OnApplicationFocus(bool focus){if(!focus&&p!=null&&!paused)Pause(true);}
    void Update(){
#if UNITY_EDITOR
        if(recording)return;
#endif
        var k=Keyboard.current;var m=Mouse.current;
        if(k==null||m==null) return;
        now=Clock(InputState.currentTime);
        if(!paused&&NightKeys(k))return;
        if(Director(k,m))return;
        if(k.escapeKey.wasPressedThisFrame){Pause(!paused);return;}
        if(paused){if(m.leftButton.wasPressedThisFrame)Pause(false);return;}
        if(ritual){RitualTick(k.spaceKey.wasPressedThisFrame);return;}
        if(k.f2Key.wasPressedThisFrame&&!final)ToggleLook();
        if(k.f11Key.wasPressedThisFrame&&!Done){variations=!variations;Message(variations?"TÉCNICAS ATIVAS":"TÉCNICAS DESATIVADAS",1);}
        if(k.f10Key.wasPressedThisFrame){
            string path=System.IO.Path.Combine(Application.persistentDataPath,"Mare-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".png");
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Foto "+path);
        }
        if(!lab)SelectView(k);
        if(k.f9Key.wasPressedThisFrame){originalView=!originalView;portraitLens=false;}
        if(k.cKey.wasPressedThisFrame){
            portraitLens=!portraitLens;
            if(portraitLens)originalView=false;
            Message(portraitLens?(locked?"CÂMERA DO POENTE   /   "+cameraSlot:"FIXE O ALVO PARA A CÂMERA DO POENTE"):"CÂMERA PADRÃO",1);
        }
        if(k.f3Key.wasPressedThisFrame)debug=!debug;
        int selected=k.f6Key.wasPressedThisFrame?DrawCut:k.f7Key.wasPressedThisFrame?Sweep:k.f8Key.wasPressedThisFrame?Quake:0;
        if(selected!=0){
            practice=practice==selected?0:selected;training=practice!=0;ResetFight();return;
        }
        if(k.f5Key.wasPressedThisFrame||k.tKey.wasPressedThisFrame){
            if(k.tKey.wasPressedThisFrame){training=practice!=0||!training;practice=0;}
            ResetFight();return;
        }
        float dt=Min(Time.unscaledDeltaTime,.05f)*rate;
        if(Done){
            if(p.hp<=0 && now>finish+3.3) ResetFight();
            else Animate();
            return;
        }
        Vector3 movement=new Vector3((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)).normalized;
        bool wantsHeal=k.rKey.wasPressedThisFrame&&potions>0&&p.hp<p.maxHp;
        // Resolve contacts in order. A click after a hit must never save an earlier frame.
        while(events.Count>0 && events.Peek().time<=now){
            var e=events.Dequeue();
            if(b.pending && b.hit<e.time) Resolve(b,p);
            if(e.evade){
                if(!wantsHeal)TryDodge(e.time,Quaternion.Euler(0,yaw,0)*movement);
            }else GuardEvent(e.time,e.down);
        }
        if(p.pending&&b.pending&&p.hit<b.hit&&now>=p.hit)Resolve(p,b);
        if(b.pending&&now>=b.hit)Resolve(b,p);
        if(p.pending&&now>=p.hit)Resolve(p,b);
        if(now-dodge>DodgeWindow+1e-8)SettleDodge();
        if(Done||ritual){Animate();return;}
        ApplyHeal(now);
        if(m.middleButton.wasPressedThisFrame){
            if(locked)yaw=cam.transform.eulerAngles.y;
            locked=!locked;
        }
        Vector2 mouse=m.delta.ReadValue();
        if(!locked)yaw+=mouse.x*.12f;
        else if(final&&family==4)yaw=MoveTowardsAngle(yaw,Bearing,Min(295*dt,Abs(DeltaAngle(yaw,Bearing))*(1-Exp(-9*dt))));
        else yaw=LerpAngle(yaw,Bearing,1-Exp(-12*dt));
        pitch=Clamp(pitch-mouse.y*.087f,-5,42);
        range=Clamp(range-m.scroll.ReadValue().y*.0025f,3.1f,6.3f);
        Vector3 dir=Quaternion.Euler(0,yaw,0)*movement;
        var before=p.T.position;var other=b.T.position;
        bool ready=now>=p.stun&&now>=p.end&&!Evading(now)&&!Healing;
        if(m.leftButton.wasPressedThisFrame)queued=now+.12;
        if(ready&&wantsHeal)BeginHeal();
        if(Healing)WalkHealing(dir,dt);
        else if(ready){
            bool cutting=false;
            if(queued>=now&&!Blocking(now)){
                queued=-50;cutting=PlayerCut();
                if(cutting){
                    aggression=Min(5,aggression+1);p.block=-50;
                    if(locked)p.T.forward=Delta.normalized;
                }
            }
            if(!cutting){
                if(k.spaceKey.wasPressedThisFrame)TryJump();
                bool sprint=k.leftShiftKey.isPressed&&now>dodge+.36;
                p.T.position+=dir*(Blocking(now)?2.15f:sprint?6.7f:WalkSpeed)*dt;
                Face(p,locked?Delta:dir,dt);
            }
        }
        TravelDodge(now);
        if(p.pending)p.T.position+=p.T.forward*dt*1.65f;
        if(!engaged&&Distance<5){engaged=true;duelStart=now;next=now+.42;}
        if(final)NightAI(dt);else if(engaged)Think(dt,Vector3.Dot(p.T.position-before,-Delta.normalized)/Max(.001f,dt));
        if(Distance<1.12f){
            var offset=(Distance<.001f?F:Delta.normalized)*((1.12f-Distance)*.5f);
            p.T.position-=offset;b.T.position+=offset;
        }
        foreach(var f in pair){
            f.T.position=Vector3.ClampMagnitude(f.T.position,11.3f);
            if(now>f.regen&&now>f.stun) f.posture=Max(0,f.posture-dt*(7.5f*f.hp/f.maxHp+1));
        }
        p.speed=(p.T.position-before).magnitude/Max(.001f,dt);
        b.speed=(b.T.position-other).magnitude/Max(.001f,dt);
        Animate();
    }
    void BeginHeal(){
        potions--;heal=now;observedHeal=-1;consumed=false;queued=-50;StopBlock(now);
    }
    void WalkHealing(Vector3 dir,float dt){
        p.T.position+=Vector3.ClampMagnitude(dir,1)*(.6f*WalkSpeed*dt);
        Face(p,locked?Delta:dir,dt);
    }
    void ApplyHeal(double t){
        if(heal>=0&&!consumed&&t>=heal+HealTime){p.hp=Min(p.maxHp,p.hp+45);consumed=true;}
    }
    void Face(Fighter f,Vector3 dir,float dt){
        if(dir.sqrMagnitude>.001f)f.T.rotation=Quaternion.RotateTowards(f.T.rotation,Quaternion.LookRotation(dir),dt*630);
    }
    void Resolve(Fighter a,Fighter target){
        if(!a.pending||ritual||Done)return;
        double t=a.hit;
        if(a==b&&GroundAttack(a.style)&&Evading(t))TravelDodge(t);
        if(a==b&&final){
            MoveNight(t);
            if(beat.lift>1||beat.fall)foley.PlayOneShot(thud,beat.lift>2?.65f:.31f);
        }
        if(a==b&&RushCut&&!Done)MoveRush(t);
        if(CrossBlades(t))return;
        a.pending=false;
        bool player=a==p;
        if(!player){
            ApplyHeal(t);
            if(a.style==Bell&&!training)restUntil=a.end;
        }
        bool draw=!player&&a.style==DrawCut;
        if(draw&&!Done)MoveDraw(t);
        bool ground=!player&&GroundAttack(a.style);
        if(ground&&!Done){
            if(!final)MoveGround(t);
            Vector3 center=b.T.position+(a.style==Quake?b.T.right*.66f+b.T.forward*1.43f:Vector3.zero);
            if(a.style==Quake)EmitWave(center,t);
            float radius=a.style==Quake?QuakeRadius:final?NightReach:2.35f;
            if((p.T.position-center).sqrMagnitude>radius*radius){detail="Fora de alcance";return;}
            if(JumpHeight(t)>(a.style==Sweep?.36f:.23f)){
                detail="Salto no tempo certo";counterAir=System.Math.Min(air+.65,t+.4);Message(variations?"SALTO   ·   CLIQUE ESQUERDO":"SALTO",.38);return;
            }
            detail="Salto necessário";chain=0;
            if(training){Impact(false,true);Message("ACERTO   •   PULE",.5);return;}
        }
        if(Done)return;
        if(!ground&&!draw&&!(final&&!player?NightContact(target.T.position):InBladeArc(a,target.T.position))){
            // A sidestep that moved clear of an otherwise connecting blade still counts.
            if(!player&&dodgeReserved&&Immune(t)&&(final?NightContact(dodgeOrigin):InBladeArc(a,dodgeOrigin)))AvoidCut(t);
            return;
        }
        if(player&&final&&NightHeight(t)>1.25f+JumpHeight(t))return;
        if(!player&&!ground){
            if(Immune(t)){AvoidCut(t);return;}
            if(draw){
                detail="Saque   •   Esquiva necessária";chain=0;
                if(training){Impact(false,true);Message("SAQUE   •   ACERTO",.5);return;}
                Message("SAQUE   •   −45",.48);
            }else{
            bool perfect=!Evading(t)&&guard.Deflect(t);
            detail=(perfect?"Desvio":Blocking(t)?"Bloqueio":"Acerto")+"   •   "+(t-guard.Pressed>2?"sem defesa":((t-guard.Pressed)*1000).ToString("0")+" ms");
            if(perfect){
                if(final)b.art.Repel();
                p.parried=b.deflected=t;chain++;parries++;longest=Max(longest,chain);p.block=t+.18;b.flash=t+.115;
                Impact(true,false);Message("APAROU   × "+chain,.38);
                Pressure(b,training||lab?0:21);
                if(!final && a.style!=Bell && b.end-t>.4 && now>b.stun){b.end=t+.54;next=t+1.08;}
                return;
            }
            chain=0;
            if(Blocking(t)){Impact(false,false);Message("BLOQUEIO",.32);if(!training&&!(lab&&god))Pressure(p,26);return;}
            }
        }else if(player&&!training&&now>=restUntil&&now>b.stun&&!b.pending&&now>=b.end && PosturePercent<95){
            if(!final&&TryCounter(t))return;
            b.block=t+.24;Impact(false,false);Pressure(b,12);next=Min((float)next,(float)(now+.22));return;
        }
        if(training||lab&&(player||god)){Message(player?"TOQUE":"ATRASOU",.4);return;}
        if(player && !final && b.pending && !Danger(b.style) && t-b.start<.18 && PosturePercent>=60){
            b.Cancel();combo=0;next=t+.48;
        }
        finisher=player&&a.style==LastCut&&t<b.stun&&b.hp<=26;
        target.hp=Max(0,target.hp-(player?(finisher?26:13):final?beat.damage:draw?45:a.style==Sweep?28:a.style==Quake?38:a.style>=2?34:21));
        if(player){landed++;Progress();}
        Impact(false,true);
        if(!player){if(heal>=0&&!consumed){heal=-50;consumed=true;}StopBlock(now);p.Cancel();p.stun=t+.17;}
        target.hurt=t;target.flash=t+.15;
        // A clean hit never pressures the Master's guard or resets her regen timer.
        if(player&&b.hp==0&&!final){StartRitual();return;}
        if(Done){finish=now;if(!finisher)p.Cancel();b.Cancel();}
    }
    void Pressure(Fighter f,float value){
        f.regen=now+2.4;f.posture+=value;
        if(f.posture<(f==b?MasterGuard:100))return;
        f.posture=0;f.Cancel();f.stun=now+(f==p?.88:1.42);combo=0;
        if(f==p)ClearGuard();else {counterUntil=-1;if(final){family=-1;next=f.stun+.15;}}
        Message(f==p?"GUARDA ROMPIDA":"GUARDA ABERTA",.82);
    }
    void Message(string s,double duration){notice=s;feedback=now+duration;}
    void ToggleLook(){
        classic=!classic;
        foreach(var f in pair){
            f.T.rotation=Quaternion.Euler(0,f.T.eulerAngles.y,0);
            f.art.Present(!classic);f.art.Reset();
        }
    }
    void Animate(){
        NightFrame();b.art.VeilProgress=Unveil;b.model.ShowEyes(Unveil>.49f);
        PresentFight();UpdateWave();drift.Tick(this);silt.Tick(this);
        bool wide=locked&&!originalView;
        int view=wide?cameraSlot:5;
        float factor=view<=5?.20f*view:view==6?.32f:1;
        float orbit=Lerp(38,15,SmoothStep(0,1,InverseLerp(3,8,Distance)));
        float lens=wide?yaw-orbit*factor:yaw;
        // Follow the arc without moving the camera through the floor or affecting aim.
        float lift=wide?BossHeight(now)*.17f:0;
        // Ease back to the standard view for jumps, close exchanges and long pursuits.
        float framed=wide&&portraitLens?SmoothStep(0,1,InverseLerp(1.48f,2.85f,Distance))*
            (1-SmoothStep(0,1,InverseLerp(4.8f,7.2f,Distance))):0;
        lensBlend=Lerp(lensBlend,framed,1-Exp(-2.8f*Min(.05f,Time.unscaledDeltaTime)));
        if(!wide||lensBlend<.0001f)lensBlend=0;
        float shot=lensBlend*.44f;
        var rot=Quaternion.Euler(pitch-5.65f*shot-lift*8+(view==6?-3:view==7?4:0),lens,0);
        float dist=range+(locked?Clamp((Distance-3)*.18f,0,1.7f):0);
        if(wide&&portraitLens)dist-=Clamp((Distance-3)*.09f,0,.85f);
        dist=Lerp(dist,Max(3.42f,dist-.86f),shot);
        var pivot=p.T.position+U*(wide?1.59f+lift-.308f*shot:1.26f)+Quaternion.Euler(0,lens,0)*Vector3.right*(wide?Min(1.27f,dist*.27f)-shot*.196f:locked?.99f:.44f);
        if(wide&&view!=5){
            var lateral=Quaternion.Euler(0,lens,0)*Vector3.right;
            if(view<5)pivot+=lateral*(factor-1)*Min(1.27f,dist*.27f);
            if(view==6){
                dist=Max(3.22f,dist-.93f)+lift*1.7f;
                pivot=p.T.position+U*(1.39f+lift)+lateral*.82f;
            }
            if(view==7){
                pivot=p.T.position+Quaternion.Euler(0,yaw,0)*F*(Min(Distance,9)*.42f)+U*(1.31f+lift);
                dist+=1.46f+Min(2.6f,Distance*.31f);
            }
        }
        var pos=pivot-rot*F*dist;pos.y=Max(.42f,pos.y);
        cam.transform.SetPositionAndRotation(pos,rot);
        cam.fieldOfView=(view==6?47:view==7?54:51)+lift*19-5f*shot;Cinema();NightCamera();
    }
    void Pose(Fighter f){
        float swing=0,wind=0;
        if(now<f.end){
            float rel=(float)(now-f.hit);
            if(rel<-.115f)wind=SmoothStep(0,1,InverseLerp((float)f.start,(float)f.hit-.115f,(float)now));
            else if(rel<.115f)swing=Clamp01(.5f+rel/.23f);
            else swing=1;
        }
        float block=now>=f.stun&&(f.block>now||f==p&&(Blocking(now)||Healing))?1:0;
        float jump=f==p?JumpHeight(now):BossHeight(now);
        float duck=f==p&&Evading(now)?Sin((float)(now-dodge)*PI/.36f):0;
        if(!classic){
            bool defending=block>0 || (f==p && now>=guard.Opens && now-guard.Opens<=guard.Window && !Evading(now));
            f.art.Pose(jump,duck,f.hp<=0&&!ritual?Clamp01((float)(now-finish)*2):0,f.style,Time.time,
                (float)(now-f.start),(float)(f.hit-now),(float)(f.end-f.hit),now<f.end&&!(f==b&&(final||ritual)),defending,
                (float)(now-f.parried),(float)(now-f.deflected),(float)(now-f.hurt),now<f.stun,
                f==p&&Healing?SmoothStep(0,1,Clamp01((float)Min((float)(now-heal)*4,(float)(heal+HealTime-now)*3))):0);
            return;
        }
        f.model.Draw(f.speed,jump,wind,swing,f.style,block,f.stun>now?1:Clamp01((float)(f.flash-now)*7),duck,f.hp<=0&&!ritual?Clamp01((float)(now-finish)*2):0);
    }
}
}





