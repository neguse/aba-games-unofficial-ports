using Lub;
static class NrPreference {
    public static void loadPreference(string text){
        List<string> words=text.SplitBy(",");if(words.Count!=115)return;
        List<int> values=Lists.Repeat(0, 115);for(int i=0;i<115;i++){values[i]=GameMath.parseNonnegative(words[i]);if(values[i]<0)return;}
        if(values[114]>=14)return;
        for(int i=0;i<14;i++)NrAttract.hiScore.stageScore[i]=values[i];
        for(int i=0;i<10;i++)for(int j=0;j<10;j++)NrAttract.hiScore.sceneScore[i][j]=values[14+i*10+j];
        NrAttract.hiScore.stage=values[114];
    }
    public static void savePreference(){
        string text="";for(int i=0;i<14;i++)text = $"{text}{NrAttract.hiScore.stageScore[i]},";
        for(int i=0;i<10;i++)for(int j=0;j<10;j++)text = $"{text}{NrAttract.hiScore.sceneScore[i][j]},";
        text = $"{text}{NrAttract.hiScore.stage}";GameSave.Save("scores", text);
    }
}
