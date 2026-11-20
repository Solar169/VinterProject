public class Player
{
    private float _score;

    private float _points;

    private float _mult;

   public float Score
   {
      get
      {
         return _points*_mult;
      }
      set
      {
         _score = value;
      }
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



}