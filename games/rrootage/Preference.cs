using Lub;
static class RrPreference {
    public static void loadPreference(string text) {
        List<string> words=text.SplitBy(",");
        if(words.Count!=322)return;
        List<int> values=Lists.Repeat(0, 322);
        for(int i=0;i<322;i++){values[i]=GameMath.parseNonnegative(words[i]);if(values[i]<0)return;}
        if(values[320]>=40||values[321]>=4)return;
        for(int i=1;i<320;i+=2)if(values[i]>1)return;
        for(int mode=0;mode<4;mode++)for(int stage=0;stage<40;stage++){
            RrAttract.hiScore.score[mode][stage]=values[(mode*40+stage)*2];
            RrAttract.hiScore.cleard[mode][stage]=values[(mode*40+stage)*2+1];
        }
        RrAttract.hiScore.stage=values[320];RrAttract.hiScore.mode=values[321];
    }
    public static void savePreference() {
        string text="";
        for(int mode=0;mode<4;mode++)for(int stage=0;stage<40;stage++)text = $"{text}{RrAttract.hiScore.score[mode][stage]},{RrAttract.hiScore.cleard[mode][stage]},";
        text = $"{text}{RrAttract.hiScore.stage},{RrAttract.hiScore.mode}";
        GameSave.Save("scores", text);
    }
}
