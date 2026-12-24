using Lub;
class Game : IGame {
    float elapsed = 0;
    bool pausePressed = false;
    bool escapePressed = false;
    bool scoresLoaded = false;
    public void Init(){
        NrAngles.tantbl=NrData.tangent;NrAngles.sctbl=NrData.sine;
        NrAttract.initHiScore();NrBarrage.initBarragemanager();NrAttract.initAttractManager();NrCore.initTitle();NrRender.Init();
        NrRandom.visualSeed=Random.Shared.Next();
    }
    public void Frame(float dt){
        if (App.Quitting()) OnQuit();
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
    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit(){NrPreference.savePreference();}
}
