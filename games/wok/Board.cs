// Copyright 2001 Kenta Cho. All rights reserved.

static class WkBoard
{
    public static List<Board> board = Make(WkConstants.BOARD_MAX, () => new Board { });
    public static void initBoards()
    {
        int i = 0;
        {
            i = 0;
            while (i < WkConstants.BOARD_MAX)
            {
                board[(i)].cnt = 0;
                i++;
            }
        }
    }

    public static int boardIdx = WkConstants.BOARD_MAX;
    public static void addBoard(float x, float y, float mx, float my, int sc, int mp, int cnt)
    {
        boardIdx--;
        if (boardIdx < 0)
            boardIdx = WkConstants.BOARD_MAX - 1;
        board[(boardIdx)].x = x;
        board[(boardIdx)].y = y;
        board[(boardIdx)].mx = mx;
        board[(boardIdx)].my = my;
        board[(boardIdx)].sc = sc;
        board[(boardIdx)].mp = mp;
        board[(boardIdx)].cnt = cnt;
        board[(boardIdx)].apCnt = 0;
    }

    public static void moveBoards()
    {
        int i = 0;
        Board bd = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < WkConstants.BOARD_MAX; i++)
            {
                if (board[(i)].cnt <= 0)
                    continue;
                bd = (board[(i)]);
                bd.x = bd.x + (bd.mx);
                bd.y = bd.y + (bd.my);
                if (bd.cnt == 1)
                {
                    bd.apCnt = bd.apCnt - (2);
                    if (bd.apCnt <= 0)
                        bd.cnt = 0;
                }
                else
                {
                    if (bd.apCnt >= 16)
                    {
                        bd.cnt--;
                    }
                    else
                    {
                        bd.apCnt++;
                    }
                }
            }
        }
    }

    public static void drawBoards()
    {
        int i = 0;
        int x = 0;
        int pc = 0;
        Board bd = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < WkConstants.BOARD_MAX; i++)
            {
                if (board[(i)].cnt <= 0)
                    continue;
                bd = (board[(i)]);
                if (bd.apCnt >= 16)
                {
                    x = WkScreen.drawNum(bd.sc, GameMath.integer(bd.x), GameMath.integer(bd.y));
                    WkScreen.drawSprite(WkConstants.NUM_SPRITE_IDX + 10, x, GameMath.integer(bd.y));
                    x = x + (50);
                    _ = WkScreen.drawNum(bd.mp, x, GameMath.integer(bd.y));
                }
                else
                {
                    pc = bd.apCnt / 2;
                    x = WkScreen.drawNumPaper(1, GameMath.integer(bd.x), GameMath.integer(bd.y), pc);
                    pc--;
                    if (pc < 0)
                        pc = 0;
                    x = WkScreen.drawNumPaper(1, x, GameMath.integer(bd.y), pc);
                    pc--;
                    if (pc < 0)
                        pc = 0;
                    _ = WkScreen.drawNumPaper(bd.mp, x, GameMath.integer(bd.y), pc);
                }
            }
        }
    }
}
