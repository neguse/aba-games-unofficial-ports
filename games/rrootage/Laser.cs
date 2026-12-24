// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrLaser
{
    public static List<Laser> laser = [];
    public static int laserWidth = 0;
    public static int laserCnt = 0;
    public static void initLasers()
    {
        for (int i = 0; i < RrConstants.LASER_MAX; i++)
        {
            laser[(i)].cnt = RrConstants.NOT_EXIST;
        }

        laserCnt = 0;
        laserWidth = laserCnt;
    }

    public static int laserIdx = RrConstants.LASER_MAX;
    public static int laserColor = 0;
    public static int laserAdded = 0;
    public static void addLaser()
    {
        int i = 0;
        while (i < RrConstants.LASER_MAX)
        {
            laserIdx--;
            if (laserIdx < 0)
                laserIdx = RrConstants.LASER_MAX - 1;
            if (laser[(laserIdx)].cnt == RrConstants.NOT_EXIST)
                break;
            i++;
        }

        if (i >= RrConstants.LASER_MAX)
            return;
        laser[(laserIdx)].y = RrConstants.LASER_SPEED;
        laser[(laserIdx)].color = laserColor;
        laserColor = laserColor - (RrConstants.LASER_COLOR_SPEED);
        laserColor = laserColor & (255);
        laser[(laserIdx)].cnt = 0;
        laserWidth = laserWidth + (RrConstants.LASER_WIDTH_ADD);
        if (laserWidth > RrConstants.LASER_WIDTH)
            laserWidth = RrConstants.LASER_WIDTH;
        laserAdded = 1;
    }

    public static void moveLasers()
    {
        int ry = 0;
        int huy = 0;
        int hdy = 0;
        if (!(((laserAdded) != 0)))
        {
            laserWidth = laserWidth - (RrConstants.LASER_WIDTH_ADD);
            if (laserWidth < 0)
            {
                laserWidth = 0;
                for (int i = 0; i < RrConstants.LASER_MAX; i++)
                {
                    laser[(i)].cnt = RrConstants.NOT_EXIST;
                }

                return;
            }
        }
        else
        {
            laserAdded = 0;
        }

        hdy = RrBoss.checkHitDownside(RrShip.ship.pos.x);
        huy = RrBoss.checkHitUpside();
        for (int i = 0; i < RrConstants.LASER_MAX; i++)
        {
            if (laser[(i)].cnt == RrConstants.NOT_EXIST)
                continue;
            else if (laser[(i)].cnt == -1)
            {
                laser[(i)].cnt = RrConstants.NOT_EXIST;
                continue;
            }

            var ls = laser[(i)];
            ls.y = ls.y - (RrConstants.LASER_SPEED);
            ry = RrShip.ship.pos.y + ls.y;
            if ((huy < ry) && (ry < hdy))
            {
                RrBoss.damageBossLaser(ls.cnt);
                if ((laserCnt & 3) == 0)
                {
                    RrFrag.addLaserFrag(RrShip.ship.pos.x, -RrShip.ship.pos.y - ls.y, RrConstants.LASER_WIDTH);
                }

                ls.cnt = -1;
                continue;
            }

            if (ry < GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2))
            {
                ls.cnt = RrConstants.NOT_EXIST;
                continue;
            }

            ls.cnt++;
        }

        laserCnt++;
    }

    public static void drawLasers(List<float> model, Blend? blend, string key)
    {
        float x = 0;
        float y = 0;
        int t = 0;
        for (int i = 0; i < RrConstants.LASER_MAX; i++)
        {
            if (laser[(i)].cnt == RrConstants.NOT_EXIST)
                continue;
            var ls = laser[(i)];
            x = (float)RrShip.ship.pos.x / RrConstants.FIELD_SCREEN_RATIO;
            y = -(float)(RrShip.ship.pos.y + ls.y) / RrConstants.FIELD_SCREEN_RATIO;
            if (ls.cnt > 1)
                t = 1;
            else if (ls.cnt == 1)
                t = 0;
            else
                t = 2;
            RrScreen.drawLaser(model, blend, $"{key}-606-{i}", x, y, (float)laserWidth / RrConstants.FIELD_SCREEN_RATIO, RrConstants.LASER_SCREEN_HEIGHT, ls.color, (ls.color + RrConstants.LASER_COLOR_SPEED) & 255, (ls.color + RrConstants.LASER_COLOR_SPEED * 2) & 255, (ls.color + RrConstants.LASER_COLOR_SPEED * 3) & 255, laserCnt, t);
        }
    }
}
