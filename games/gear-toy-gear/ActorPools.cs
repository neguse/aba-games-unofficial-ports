// Copyright 2009 Kenta Cho. Some rights reserved.

class ActorPools
{
    public required GtgFrame Frame;
    public required GameState gameState;
    public required Field Field;
    public required Player player;
    public required LaserPool PlayerLasers;
    public required PlayerHomingLaserPool playerHomingLasers;
    public required ShotPool shots;
    public required EnemyPool Enemies;
    public required MiddleEnemyPool middleEnemies;
    public required LaserPool Lasers;
    public required TurretPool Turrets;
    public required HomingLaserPool HomingLasers;
    public required BulletPool Bullets;
    public required PillarPool Pillars;
    public required ParticlePool Particles;
    public required PlatePool Plates;
    public required Stage stage;
    float shadowDepthOffset = 0;
    public static ActorPools Make(GtgFrame frame, Pad pad, Replay replay, Record entry, Sound sound)
    {
        var field = Field.Make(frame);
        var particles = ParticlePool.Make(5120, frame);
        var plates = PlatePool.Make(32, frame, field);
        var itsGameState = new GameState { Frame = frame, Pad = pad, Entry = entry, Sound = sound, Plates = plates };
        var itsPlayer = Player.Make(frame, itsGameState, field, pad, replay, particles, sound);
        var pillars = PillarPool.Make(128, frame, field, itsPlayer);
        var bullets = BulletPool.Make(128, frame, field, itsPlayer, pillars, particles);
        var enemies = EnemyPool.Make(32, frame, itsGameState, field, bullets, itsPlayer, pillars, particles, sound);
        var lasers = LaserPool.Make(256, frame, field);
        var turrets = TurretPool.Make(16, frame, field, lasers, pillars, itsPlayer, particles, sound);
        var homingLasers = HomingLaserPool.Make(16, frame, field, lasers, itsPlayer, pillars, particles, sound);
        var itsMiddleEnemies = MiddleEnemyPool.Make(8, frame, itsGameState, field, turrets, homingLasers, bullets, itsPlayer, particles, sound);
        var itsShots = ShotPool.Make(128, frame, field, enemies, itsMiddleEnemies, pillars, itsPlayer, particles);
        var playerLasers = LaserPool.Make(256, frame, field);
        var itsPlayerHomingLasers = PlayerHomingLaserPool.Make(32, frame, field, playerLasers, itsPlayer, enemies, itsMiddleEnemies, particles);
        var itsStage = Stage.Make(enemies, itsMiddleEnemies, pillars, itsPlayer, itsGameState);
        turrets.SetParams(itsMiddleEnemies);
        itsPlayer.SetParams(itsShots, itsPlayerHomingLasers, enemies, itsMiddleEnemies);
        enemies.SetParams(itsPlayerHomingLasers);
        itsMiddleEnemies.SetParams(itsPlayerHomingLasers);
        pillars.SetParams(itsStage);
        return new ActorPools
        {
            Frame = frame,
            Field = field,
            Particles = particles,
            Plates = plates,
            gameState = itsGameState,
            player = itsPlayer,
            Pillars = pillars,
            Bullets = bullets,
            Enemies = enemies,
            Lasers = lasers,
            Turrets = turrets,
            HomingLasers = homingLasers,
            middleEnemies = itsMiddleEnemies,
            shots = itsShots,
            PlayerLasers = playerLasers,
            playerHomingLasers = itsPlayerHomingLasers,
            stage = itsStage,
        };
    }

    public void Start(int randomSeed)
    {
        Particles.Clear();
        Plates.Clear();
        Pillars.Clear();
        Bullets.Clear();
        Enemies.Clear();
        Lasers.Clear();
        Turrets.Clear();
        HomingLasers.Clear();
        middleEnemies.Clear();
        shots.Clear();
        PlayerLasers.Clear();
        playerHomingLasers.Clear();
        Enemies.SetRandomSeed(randomSeed);
        middleEnemies.SetRandomSeed(randomSeed);
        Particles.SetRandomSeed(randomSeed);
        gameState.SetRandomSeed(randomSeed);
        stage.Start(randomSeed);
        shadowDepthOffset = 0;
        gameState.Initialize();
        Field.Initialize();
        player.Initialize();
    }

    public void Update()
    {
        shadowDepthOffset -= Stage.PlayerDepthSpeed * SimulationTime.Step;
        gameState.Update();
        stage.Update();
        Field.Update();
        player.Update();
        shots.Update();
        PlayerLasers.Update();
        playerHomingLasers.Update();
        Enemies.Update();
        middleEnemies.Update();
        Lasers.Update();
        Turrets.Update();
        HomingLasers.Update();
        Bullets.Update();
        Pillars.Update();
        Particles.Update();
        Plates.Update();
    }

    public void UpdateField()
    {
        Field.Update();
    }

    public void Draw()
    {
        Frame.ShadowDepthOffset = shadowDepthOffset;
        player.SetLookAt();
        shots.Draw();
        Lasers.Draw();
        Bullets.Draw();
        Enemies.Draw();
        middleEnemies.Draw();
        Pillars.Draw();
        Field.Draw();
    }

    public void DrawBloom()
    {
        player.SetLookAt();
        Lasers.DrawEdge();
        Bullets.DrawEdge();
        Pillars.DrawEdge();
    }

    public void DrawEdge()
    {
        player.SetLookAt();
        player.Draw();
        Lasers.DrawEdge();
        Bullets.DrawEdge();
        Enemies.DrawEdge();
        middleEnemies.DrawEdge();
        Pillars.DrawEdge();
        Plates.Draw();
        Letter.Draw();
    }

    public void DrawParticle()
    {
        Particles.Draw();
        PlayerLasers.Draw();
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
        Field.Draw();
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
