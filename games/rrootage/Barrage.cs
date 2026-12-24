static class RrBarrage {
    public static List<List<Barrage>> barragePattern=Make(RrConstants.BARRAGE_TYPE_NUM,()=>Make(RrConstants.BARRAGE_PATTERN_MAX,()=>new Barrage { }));
    public static List<int> barragePatternNum=Make(RrConstants.BARRAGE_TYPE_NUM,()=>0);
    public static void initBarragemanager() {
        for(int i=0;i<RrConstants.BARRAGE_TYPE_NUM;i++) {
            var patterns=RrData.barrages[i];barragePatternNum[i]=patterns.Count;
            for(int j=0;j<patterns.Count;j++)barragePattern[i][j].bulletml=patterns[j];
        }
    }
}
