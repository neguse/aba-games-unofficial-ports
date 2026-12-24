static class RrBarrage {
    public static List<List<Barrage>> barragePattern=[];
    public static List<int> barragePatternNum=Lists.Repeat(0, RrConstants.BARRAGE_TYPE_NUM);
    public static void initBarragemanager() {
        barragePattern=RrArrays.Make(RrConstants.BARRAGE_TYPE_NUM,()=>RrArrays.Make(RrConstants.BARRAGE_PATTERN_MAX,()=>new Barrage { }));
        for(int i=0;i<RrConstants.BARRAGE_TYPE_NUM;i++) {
            var patterns=RrData.barrages[i];barragePatternNum[i]=patterns.Count;
            for(int j=0;j<patterns.Count;j++)barragePattern[i][j].bulletml=patterns[j];
        }
    }
}
