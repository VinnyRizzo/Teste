namespace MyFirstprogram {

    public class Program {

        public static void Main(string[] args)
        {

            Console.WriteLine("Olá, eu me chamo Vinny!");
            
        }
    
    }

    public class Vehicle
    {
        public int speed = 0;

        public void go()
        {
            Console.WriteLine("This vehicle is moving..");
        }
    }

    public class Car : Vehicle
    {
        public int wheels = 4;
        
    }

}