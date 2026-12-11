public class Death: Card
{

    public Death()
    {
        x += 0;
        y -= 1;
    }
    public void Invoke()
    {
        
        y+= 1.2f;
        z+=1;
        
        
    }
}