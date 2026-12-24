using Lub;
static class WkSound {
 public static int playingMusicIdx=-1;
 public static int nextMusicIdx=-1;
 static float elapsed = 0;
 static int flags = 0;
 public static void playMusic(int index){playingMusicIdx=index;nextMusicIdx=index;elapsed=0;GameAudio.PlayMusic(index, false);}
 public static void stopMusic(){playingMusicIdx=-1;nextMusicIdx=-1;elapsed=0;GameAudio.StopMusic();}
 public static void nextMusic(){nextMusicIdx=(playingMusicIdx+1)%2;}
 public static void playChunk(int index){flags|=1<<index;}
 public static void Frame(float dt){
  if(playingMusicIdx>=0){elapsed+=dt;if(elapsed>=WkData.musicDuration[playingMusicIdx]){float remainder=elapsed-WkData.musicDuration[playingMusicIdx];playMusic(nextMusicIdx);elapsed=remainder;}}
  for(int i=0;i<3;i++)if((flags&(1<<i))!=0)GameAudio.Play(i);flags=0;
 }
}
