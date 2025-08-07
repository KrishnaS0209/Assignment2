class Program
{
    static void Main()
    {
        /*one user1 = new one();
        user1.Username = "krishna01";
        user1.Password = "secret123";
        user1.Email = "krishna@example.com";

        one user2 = new one();
        user2.Username = "john_doe";
        user2.Password = "123"; 
        user2.Email = "johndoe.com"; 


        Console.WriteLine("User 1: " + user1.Username + ", " + user1.Email);
        Console.WriteLine("User 2: " + user2.Username + ", " + user2.Email);*/
        Truck truck1 = new Truck();
        truck1.Make = "Tata";
        truck1.Model = "LPT 1618";
        truck1.Year = 2022;

        // Create a Bus
        Bus bus1 = new Bus();
        bus1.Make = "Volvo";
        bus1.Model = "9400";
        bus1.Year = 2023;

        // Display their details
        truck1.DisplayDetails();
        bus1.DisplayDetails();
    }
}