using System;

public static class Kata
{
  public static string ReverseWords(string str)
  {
    string[] words = str.Split(' ');
    
    for (int i = 0; i < words.Length; i++)
    {
      char[] chars = words[i].ToCharArray();
      Array.Reverse(chars);
      words[i] = new string(chars);
    }
    
    return string.Join(' ', words);
  }
}
