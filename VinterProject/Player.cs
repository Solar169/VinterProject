public class Player
{
    private float _score;

    private float _points;

    private float _mult = 1;

    private int _invoke = 3;

    private int _round = 3; 

    public int Round
   {
      get{return _round;}
      set{_round = value;}
   }

    public int Invokes
   {
      get{return _invoke;}
      set{_invoke = value;}
   }
   public float Points
   {
      get
      {
         return _points;
      }

      set
      {
         _points = value;
      }
   }

   public float Mult
   {
      get
      {
         return _mult;
      }

      set
      {
         _mult = value;
      }
   }
      public float Score
   {
      get
      {
         return _score + _points*_mult;
      }
      set
      {
         _score += value;
      }
   }


   public void roundEnd(Player target)
   {
      target.Round -= 1;
   }

   public void showScore()
   {
      
      Console.WriteLine($"your score is: {Score}");
   }
   public void showPoints()
   {
      Console.WriteLine($"your points are: {_points}");
   }
   public void showMult()
   {
      Console.WriteLine($"your mult is: {_mult}");
   }

   public void showStats()
   {
      Console.WriteLine($"your score is: {Score}");
      Console.WriteLine($"your points are: {_points}");
      Console.WriteLine($"your mult is: {_mult}");
   }



}