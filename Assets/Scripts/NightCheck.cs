
#if UNITY_EDITOR
using UnityEngine;
using System.IO;
namespace MareDosSinos {
public sealed partial class Duel {
    public void VerifyNight(){
        void Check(bool ok,string msg){if(!ok)throw new System.Exception("Eclipse: "+msg);}
        void Photo(string tag){
            Animate();Flashes();
            var buffer=RenderTexture.GetTemporary(900,506,24);
            var before=RenderTexture.active;
            cam.targetTexture=buffer;cam.Render();RenderTexture.active=buffer;
            var tex=new Texture2D(900,506,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,900,506),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..",tag+".png"),tex.EncodeToPNG());
            cam.targetTexture=null;RenderTexture.active=before;RenderTexture.ReleaseTemporary(buffer);Destroy(tex);
        }
        training=variations=false;practice=0;savio=false;
        ResetFight();p.hp=43;potions=1;balance=62;recoverAt=now+1;
        b.hp=0;StartRitual();
        foreach(int sec in new[]{5,8,10,12,13,14,16,17,18,19,20,21,22,23,25,27}){
            now=ritualStart+sec;RitualTick(false);Photo("scene"+sec);
            if(sec==5||sec==25)Check(b.art.NightTone==Meadow.Tint(sec==5?InitialRobe:"660611").linear,"eclipse tint");
        }
        RitualTick(true);
        Check(p.hp==43&&potions==1&&balance==62&&b.hp==250&&final,"resources");
        now+=2;Photo("duel");family=4;Schedule(9);now=b.hit-.33;MoveNight(now);Photo("last");
        int count=0;
        foreach(bool variant in new[]{false,true}){
            savio=variant;
            foreach(int attack in new[]{Sweep,Quake})foreach(bool escape in new[]{false,true}){
                ResetFight();b.T.position=p.T.position+F*1.76f;b.T.forward=-F;StartGround(attack);
                p.posture=39;dodge=b.hit-.12;
                if(escape)p.T.position+=Vector3.right*6;
                now=b.hit;Resolve(b,p);Check((p.hp==100)==escape&&p.posture==39,"area "+attack);
            }
            for(int k=0;k<5;k++){
                PracticeNight(false);Check(b.hp==(variant?350:250)&&MasterGuard==(variant?300:100),"eclipse unchanged");
                family=k;
                for(int i=0;i<scores[k].Length;i++){
                    Schedule(i);now=b.hit-.13;MoveNight(now);Animate();
                    if(beat.low)air=b.hit-.29;else guard.Down(b.hit-.1);
                    int before=parries;
                    now=b.hit;Resolve(b,p);Animate();
                    Check(!b.pending&&p.hp==100&&(beat.low?counterAir>now:parries==before+1),"timing "+k+"/"+i);
                    guard.Up(now);now+=.09;count++;
                }
            }
        }
        foreach(int k in new[]{0,1,2,3,4}){
            PracticeNight(false);now+=1.5;family=k;
            for(int n=0;n<scores[k].Length;n++){
                Schedule(n);
                for(int frame=0;frame<18;frame++){
                    now=b.start+(b.hit-b.start)*frame/18;
                    MoveNight(now);Animate();
                    Check(!float.IsNaN(b.T.position.x)&&b.T.position.magnitude<=11.31f,"step motion");
                    if(frame==12&&n==scores[k].Length-1)Photo("air"+k);
                    if(n==0&&frame>=13)Flashes();
                    if(n==0&&frame==17)Photo("windup"+k);
                }
                now=b.hit;MoveNight(now);
                if(n==0){
                    Photo("cut"+k);
                    Check(flarePos.Count==flareUV.Count&&flareUV.Count==flareColor.Count&&flarePos.Count<65535,"trail mesh");
                    Check(crimsonTrails[beat.side<0?0:1].count>=2,"blade samples");
                }
                Check(beat.low||NightContact(p.T.position),"center contact");
                Check(!NightContact(b.T.position-b.T.forward*5),"behind");
                b.pending=false;now=b.end;
            }
        }
        foreach(bool mode in new[]{false,true}){
            savio=mode;ResetFight();
            for(int phase=FirstStage;phase<3;phase++){
                SetStage(phase);
                Check(b.art.NightTone==Meadow.Tint(InitialRobe).linear,"robe "+phase);
            }
            savio=mode;ResetFight();SetStage(2);b.hp=1;b.stun=now+1;
            b.T.position=p.T.position+F*1.6f;PlayerCut();now=p.hit;Resolve(p,b);
            Check(ritual&&!Done,"true transition");
            now+=28.1;RitualTick(false);Check(final&&b.hp==b.maxHp&&p.hp==100,"restored");
            for(int n=0;n<2400&&!Done;n++){
                now+=1d/120;
                if(b.pending&&now>=b.hit)Resolve(b,p);
                if(!Done)NightAI(1f/120);
            }
            Check(p.hp==0&&Done&&p.posture==0,"real defeat "+mode);
            ResetFight();SetStage(2);StartRitual();RitualTick(true);
            b.hp=1;b.stun=now+1;b.T.position=p.T.position+p.T.forward*1.5f;
            PlayerCut();now=p.hit;Resolve(p,b);Check(!ritual&&Done&&b.hp==0,"true victory");
            ResetFight();b.T.position=p.T.position+F*1.7f;b.T.forward=-F;
            StartGround(Sweep);now=b.hit-.29;TryDodge(now,-F);now=b.hit;Resolve(b,p);
            Check(p.hp==100,"exit via dash");
        }
        ResetFight();Check(!final&&!ritual&&!lab&&blueHour==0&&b.hp==300,"reset");
        Debug.Log("Eclipse checks OK "+count);
    }
}
}
#endif