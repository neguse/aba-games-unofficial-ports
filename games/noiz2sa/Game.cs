using Lub;
static class Game {
    static float elapsed = 0;
    static bool pausePressed = false;
    static bool escapePressed = false;
    static bool scoresLoaded = false;
    public static void Init(){
        NrCore.Init();NrRender.Init();
        // 弾幕の順番と飛び散る破片は起動のたびに違う。
        NrRandom.visualSeed=Bits.OfFloat(Sys.Seconds());
    }
    public static void Frame(float dt){
        NrScreen.input=GameInput.Mask();
        if(!scoresLoaded&&GameSave.Ready("scores")){scoresLoaded=true;if(GameSave.Load("scores") is { } scores){NrPreference.loadPreference(scores);if(NrCore.status==NrConstants.TITLE)NrCore.initTitle();}}
        NrScreen.l1buf.Clear();NrScreen.l2buf.Clear();NrScreen.buf.Clear();NrScreen.video.Clear();
        elapsed+=Math.Min(dt,0.1f);
        while(elapsed>=NrCore.interval/1000f){
            elapsed-=NrCore.interval/1000f;
            bool pause=(NrScreen.input&64)!=0;
            bool escape=(NrScreen.input&128)!=0;
            if(pause&&!pausePressed){if(NrCore.status==NrConstants.IN_GAME)NrCore.status=NrConstants.PAUSE;else if(NrCore.status==NrConstants.PAUSE)NrCore.status=NrConstants.IN_GAME;}
            if(escape&&!escapePressed){NrPreference.savePreference();NrCore.initTitle();}
            pausePressed=pause;escapePressed=escape;NrCore.move();NrCore.tick++;
        }
        if(NrScreen.quitRequested){NrScreen.quitRequested=false;Scene.End();}
        GameAudio.Update(dt);
        NrCore.draw();if(NrCore.status==NrConstants.TITLE)NrAttract.drawTitle();NrRender.Frame();
    }
    public static void Quit(){NrPreference.savePreference();}
}
