// Copyright 2009 Kenta Cho. Some rights reserved.

class ActorPools
{
    public GameState gameState = new GameState { };
    public Field field = new Field { };
    public Player player = new Player { };
    public LaserPool playerLasers = new LaserPool { };
    public PlayerHomingLaserPool playerHomingLasers = new PlayerHomingLaserPool { };
    public ShotPool shots = new ShotPool { };
    public EnemyPool enemies = new EnemyPool { };
    public MiddleEnemyPool middleEnemies = new MiddleEnemyPool { };
    public LaserPool lasers = new LaserPool { };
    public TurretPool turrets = new TurretPool { };
    public HomingLaserPool homingLasers = new HomingLaserPool { };
    public BulletPool bullets = new BulletPool { };
    public PillarPool pillars = new PillarPool { };
    public ParticlePool particles = new ParticlePool { };
    public PlatePool plates = new PlatePool { };
    public Stage stage = new Stage { };
    float shadowDepthOffset = 0;

    public void Init()
    {
        field.Init();
        particles.Init();
        player.Init();
        pillars.Init();
        bullets.Init();
        enemies.Init();
        lasers.Init();
        middleEnemies.Init();
        shots.Init();
        playerLasers.Init();
    }

    public void Start(int randomSeed)
    {
        particles.Clear();
        plates.Clear();
        pillars.Clear();
        bullets.Clear();
        enemies.Clear();
        lasers.Clear();
        turrets.Clear();
        homingLasers.Clear();
        middleEnemies.Clear();
        shots.Clear();
        playerLasers.Clear();
        playerHomingLasers.Clear();
        enemies.SetRandomSeed(randomSeed);
        middleEnemies.SetRandomSeed(randomSeed);
        particles.SetRandomSeed(randomSeed);
        gameState.SetRandomSeed(randomSeed);
        stage.Start(randomSeed);
        shadowDepthOffset = 0;
        gameState.Initialize();
        field.Initialize();
        player.Initialize();
    }

    public void Update()
    {
        shadowDepthOffset -= Stage.PlayerDepthSpeed * SimulationTime.Step;
        gameState.Update();
        stage.Update();
        field.Update();
        player.Update();
        shots.Update();
        playerLasers.Update();
        playerHomingLasers.Update();
        enemies.Update();
        middleEnemies.Update();
        lasers.Update();
        turrets.Update();
        homingLasers.Update();
        bullets.Update();
        pillars.Update();
        particles.Update();
        plates.Update();
    }

    public void UpdateField()
    {
        field.Update();
    }

    public void Draw()
    {
        Game.frame.ShadowDepthOffset = shadowDepthOffset;
        player.SetLookAt();
        shots.Draw();
        lasers.Draw();
        bullets.Draw();
        enemies.Draw();
        middleEnemies.Draw();
        pillars.Draw();
        field.Draw();
    }

    public void DrawBloom()
    {
        player.SetLookAt();
        lasers.DrawEdge();
        bullets.DrawEdge();
        pillars.DrawEdge();
    }

    public void DrawEdge()
    {
        player.SetLookAt();
        player.Draw();
        lasers.DrawEdge();
        bullets.DrawEdge();
        enemies.DrawEdge();
        middleEnemies.DrawEdge();
        pillars.DrawEdge();
        plates.Draw();
        Letter.Draw();
    }

    public void DrawParticle()
    {
        particles.Draw();
        playerLasers.Draw();
    }

    public void DrawGameState()
    {
        gameState.Draw();
        stage.Draw();
    }

    public void DrawScore()
    {
        gameState.DrawLastScore();
    }

    public void DrawField()
    {
        field.Draw();
    }

    public void StartRecord()
    {
        player.StartRecord();
    }

    public void StartReplay()
    {
        player.StartReplay();
    }

    public void StartTitle()
    {
        Stage.PlayerDepthSpeed = 1.0f;
    }
}
