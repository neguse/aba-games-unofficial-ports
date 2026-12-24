class NrWorld : PatternWorld {
    public float Turn = 0;
    public float GetTurn(){return Turn;}
    public float RandomValue(){return NrRandom.rand()/32767f;}
    public void Fire(PatternBody body,float direction,float speed,int program,List<float> args){
        var f=body.foe;int d=GameMath.integer(direction*NrConstants.DIV/360)&1023;
        int spd=GameMath.integer(speed*800);
        if(program<0)NrFoe.addFoeNormalBullet(f.pos,f.rank,d,spd,f.color+1);
        else NrFoe.addFoeActiveBullet(f.pos,f.rank,d,spd,f.color+1,BarrageCode.Create(program,args));
    }
    public void Vanish(PatternBody body){NrFoe.removeFoe(body.foe);}
}
class FoeCommand : PatternBody {
    public required Foe foe;
    public List<PatternState> Scripts=[];
    public static NrWorld world=new NrWorld { };
    public static FoeCommand Make(int parser,Foe foe,PatternState state=null)
    {
        var foeCommand = new FoeCommand { foe = foe };
        if(state!=null)foeCommand.Scripts.Add(state);
        else foreach(var root in BarrageCode.Roots(parser))foeCommand.Scripts.Add(BarrageCode.Create(root,Lists.Repeat(0.0f, 3)));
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
    public void run(){world.Turn=NrCore.tick;PatternRunner.Run(Scripts,this,world);}
}
