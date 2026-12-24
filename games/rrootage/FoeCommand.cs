class FoeCommand : PatternBody {
    public required Foe foe;
    public List<PatternState> Scripts = [];
    public static FoeCommand Make(int parser,Foe foe,PatternState? state=null)
    {
        var foeCommand = new FoeCommand { foe = foe };
        if(state is { } first) foeCommand.Scripts.Add(first);
        else foreach(var root in BarrageCode.Roots(parser)) foeCommand.Scripts.Add(BarrageCode.Create(root,Lists.Repeat(0f, 3)));
        return foeCommand;
    }
    public float GetDirection() { return foe.d*360f/RrConstants.DIV; }
    public void SetDirection(float value) { foe.d=GameMath.integer(value*RrConstants.DIV/360)&1023; }
    public float GetSpeed() { return foe.spd/(float)RrConstants.COMMAND_SCREEN_SPD_RATE; }
    public void SetSpeed(float value) { foe.spd=GameMath.integer(value*RrConstants.COMMAND_SCREEN_SPD_RATE); }
    public float GetAim() { int d=RrShip.getPlayerDeg(foe.pos.x,foe.pos.y);if(foe.xReverse==-1)d=(-d)&1023;return d*360f/RrConstants.DIV; }
    public float GetRank() { return foe.rank; }
    public float GetAccelX() {return foe.vel.x/(float)RrConstants.COMMAND_SCREEN_VEL_RATE;}
    public void SetAccelX(float value) {foe.vel.x=GameMath.integer(value*RrConstants.COMMAND_SCREEN_VEL_RATE);}
    public float GetAccelY() {return foe.vel.y/(float)RrConstants.COMMAND_SCREEN_VEL_RATE;}
    public void SetAccelY(float value) {foe.vel.y=GameMath.integer(value*RrConstants.COMMAND_SCREEN_VEL_RATE);}
    public bool isEnd() { return PatternRunner.Ended(Scripts); }
    public void run() { PatternRunner.Run(Scripts,this); }
    public float GetTurn() { return RrCore.tick; }
    public float RandomValue() {return RrRandom.rand()/32767f;}
    public void Fire(float direction,float speed,int program,List<float> args) {
        int d=GameMath.integer(direction*RrConstants.DIV/360)&1023;
        int sp=GameMath.integer(speed*RrConstants.COMMAND_SCREEN_SPD_RATE);
        if(program<0)RrFoe.addFoeNormalBullet(foe,d,sp,foe.color+1);
        else RrFoe.addFoeActiveBullet(foe,d,sp,foe.color+1,BarrageCode.Create(program,args));
        foe.fireCnt++;
    }
    public void Vanish() {RrFoe.removeFoeCommand(foe);}
}
