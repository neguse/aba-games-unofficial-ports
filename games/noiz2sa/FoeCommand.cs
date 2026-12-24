class FoeCommand : PatternBody {
    public required Foe foe;
    public List<PatternState> Scripts=[];
    public static FoeCommand Make(int parser,Foe foe)
    {
        var foeCommand = new FoeCommand { foe = foe };
        PatternRunner.Start(foeCommand.Scripts,parser);
        return foeCommand;
    }
    public float GetDirection(){return foe.d*360f/NrConstants.DIV;}
    public void SetDirection(float value){foe.d=GameMath.integer(value*NrConstants.DIV/360)&1023;}
    public float GetSpeed(){return foe.spd/800f;}
    public void SetSpeed(float value){foe.spd=GameMath.integer(value*800);}
    public float GetAim(){return NrShip.getPlayerDeg(foe.pos.x,foe.pos.y)*360f/NrConstants.DIV;}
    public float GetRank(){return foe.rank;}
    public float GetAccelX(){return foe.vel.x/800f;}
    public void SetAccelX(float value){foe.vel.x=GameMath.integer(value*800);}
    public float GetAccelY(){return foe.vel.y/800f;}
    public void SetAccelY(float value){foe.vel.y=GameMath.integer(value*800);}
    public bool isEnd(){return PatternRunner.Ended(Scripts);}
    public float GetTurn(){return NrCore.tick;}
    public float RandomValue(){return NrRandom.rand()/32767f;}
    public void Fire(float direction,float speed,int program,List<float> args){
        int d=GameMath.integer(direction*NrConstants.DIV/360)&1023;
        int spd=GameMath.integer(speed*800);
        if(program<0)NrFoe.addFoeNormalBullet(foe.pos,foe.rank,d,spd,foe.color+1);
        else NrFoe.addFoeActiveBullet(foe.pos,foe.rank,d,spd,foe.color+1,BarrageCode.Create(program,args));
    }
    public void Vanish(){NrFoe.removeFoe(foe);}
    public void run(){PatternRunner.Run(Scripts,this);}
}
