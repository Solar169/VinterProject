public class Player
{
    private float _score = 0;

    private float _points = 0;

    private float _mult = 1;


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



}