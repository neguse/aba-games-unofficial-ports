// Copyright 2002 Kenta Cho. All rights reserved.

static class NrFrag
{
    public static List<Frag> frag = [];
    public static void initFrags()
    {
        for (int i = 0; i < NrConstants.FRAG_MAX; i++)
        {
            frag[(i)].cnt = 0;
        }
    }

    public static int fragIdx = NrConstants.FRAG_MAX;
    public static void addFrag(Vector pos, Vector vel, int spc, int size)
    {
        int i = 0;
        while (i < NrConstants.FRAG_MAX)
        {
            fragIdx--;
            if (fragIdx < 0)
                fragIdx = NrConstants.FRAG_MAX - 1;
            if (frag[(i)].cnt <= 0)
                break;
            i++;
        }

        if (i >= NrConstants.FRAG_MAX)
            return;
        frag[(i)].pos = new Vector
        {
            x = (pos).x,
            y = (pos).y
        };
        frag[(i)].vel = new Vector
        {
            x = (vel).x,
            y = (vel).y
        };
        switch (spc)
        {
            case 0:
                frag[(i)].width = 5 + NrRandom.randN(10);
                frag[(i)].height = 5 + NrRandom.randN(10);
                frag[(i)].cnt = 4 + NrRandom.randN(8);
                break;
            case 1:
                frag[(i)].width = size * 5 + NrRandom.randN(size * 3);
                frag[(i)].height = size * 5 + NrRandom.randN(size * 3);
                frag[(i)].cnt = 12 + NrRandom.randN(12);
                break;
            case 2:
                frag[(i)].width = 4;
                frag[(i)].height = 4;
                frag[(i)].cnt = 10 + NrRandom.randN(4);
                break;
            default:
                break;
        }

        frag[(i)].spc = spc;
    }

    public static void addShotFrag(Vector p)
    {
        Vector pos = new Vector { };
        Vector vel = new Vector { };
        pos.x = GameMath.signedShift((p.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        pos.y = GameMath.signedShift((p.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        vel.x = NrRandom.randNS(GameMath.signedShift(NrConstants.SHOT_SPEED, 11)) * NrConstants.LAYER_WIDTH / NrConstants.SCAN_WIDTH;
        vel.y = (-(GameMath.signedShift(NrConstants.SHOT_SPEED, 8)) + NrRandom.randNS(GameMath.signedShift(NrConstants.SHOT_SPEED, 11))) * NrConstants.LAYER_HEIGHT / NrConstants.SCAN_HEIGHT;
        addFrag(pos, vel, 0, 0);
    }

    public static void addEnemyFrag(Vector p, int mx, int my, int type)
    {
        Vector pos = new Vector { };
        Vector vel = new Vector { };
        int cmx = 0;
        int cmy = 0;
        pos.x = GameMath.signedShift((p.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        pos.y = GameMath.signedShift((p.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        cmx = GameMath.signedShift((mx / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        cmy = GameMath.signedShift((my / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        type = type * 2 + 1;
        for (int i = 0; i < type + NrRandom.randN(type * 2); i++)
        {
            vel.x = NrRandom.randNS(16);
            vel.y = NrRandom.randNS(16);
            addFrag(pos, vel, 0, 0);
        }

        for (int i = 0; i < type * 2 + NrRandom.randN(type); i++)
        {
            vel.x = cmx + NrRandom.randNS(3);
            vel.y = cmy + NrRandom.randNS(3);
            addFrag(pos, vel, 1, 2 + type);
        }
    }

    public static void addShipFrag(Vector p)
    {
        Vector pos = new Vector { };
        Vector vel = new Vector { };
        int cmx = 0;
        int cmy = 0;
        pos.x = GameMath.signedShift((p.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        pos.y = GameMath.signedShift((p.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        for (int i = 0; i < 48; i++)
        {
            vel.x = NrRandom.randNS(24);
            vel.y = NrRandom.randNS(24);
            addFrag(pos, vel, 0, 0);
        }

        for (int i = 0; i < 32; i++)
        {
            vel.x = NrRandom.randNS(4);
            vel.y = NrRandom.randNS(4);
            addFrag(pos, vel, 1, 1 + NrRandom.randN(6));
        }
    }

    public static void addClearFrag(Vector p, Vector v)
    {
        Vector pos = new Vector { };
        Vector vel = new Vector { };
        pos.x = GameMath.signedShift((p.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        pos.y = GameMath.signedShift((p.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        vel.x = GameMath.signedShift((v.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        vel.y = GameMath.signedShift((v.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        addFrag(pos, vel, 2, 0);
    }

    public static void moveFrags()
    {
        for (int i = 0; i < NrConstants.FRAG_MAX; i++)
        {
            if (frag[(i)].cnt <= 0)
                continue;
            var fr = frag[(i)];
            fr.pos.x = fr.pos.x + (fr.vel.x);
            fr.pos.y = fr.pos.y + (fr.vel.y);
            fr.cnt--;
        }
    }

    public static List<List<List<int>>> fragColor = [
        [
            [
                16 * 8 - 7,
                16 * 2 - 2
            ],
            [
                16 * 2 - 7,
                16 * 8 - 2
            ]
        ],
        [
            [
                16 * 5 - 7,
                16 * 2 - 2
            ],
            [
                16 * 2 - 7,
                16 * 5 - 2
            ]
        ],
        [
            [
                16 * 1 - 10,
                16 * 1 - 5
            ],
            [
                16 * 1 - 5,
                16 * 1 - 10
            ]
        ],
    ];
    public static void drawFrags()
    {
        int x = 0;
        int y = 0;
        int c = 0;
        for (int i = 0; i < NrConstants.FRAG_MAX; i++)
        {
            if (frag[(i)].cnt <= 0)
                continue;
            var fr = frag[(i)];
            c = fr.cnt & 1;
            NrScreen.drawBox(fr.pos.x, fr.pos.y, fr.width, fr.height, fragColor[(fr.spc)][(c)][(0)], fragColor[(fr.spc)][(c)][(1)], NrScreen.l2buf);
        }
    }
}
