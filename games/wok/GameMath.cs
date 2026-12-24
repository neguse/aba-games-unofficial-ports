static class GameMath {
 public static int integer(float value){return (int)(value<0?Math.Ceiling(value):Math.Floor(value));}
 public static float sin(float value){return Math.Sin(value);}
 public static float cos(float value){return Math.Cos(value);}
 public static float sqrt(float value){return Math.Sqrt(value);}
 public static int parseNonnegative(string text){
  if(text.ByteCount()==0||text.ByteCount()>10)return -1;
  int value=0;
  for(int i=0;i<text.ByteCount();i++){int digit=text.ByteAt(i) >= 48 && text.ByteAt(i) <= 57 ? text.ByteAt(i) - 48 : -1;if(digit<0||value>214748364||(value==214748364&&digit>7))return -1;value=value*10+digit;}
  return value;
 }
}
