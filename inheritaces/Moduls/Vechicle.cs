namespace inheritaces.Moduls;

public class Vechicle
{
     
    decimal speed = decimal.Parse(Console.ReadLine());

    
    public void Go()
    {
        if (speed > 0 && speed < 25)
        {
            Console.WriteLine(($"transporti midis {speed}km/h"));
            Console.WriteLine($"es transporti velosipedia");
        }else if (speed > 25 && speed < 50)
        {
            Console.WriteLine(($"transporti midis {speed}km/h"));
            Console.WriteLine($"es transporti elektro skuteria");
        }else if (speed > 50 && speed < 300)
        {
            Console.WriteLine(($"transporti midis {speed}km/h"));
            Console.WriteLine($"es transporti avtomobilia");
        }
        else
        {
            Console.WriteLine("Sheiyvanet swori sichqare!");
        }
    }

   
}
