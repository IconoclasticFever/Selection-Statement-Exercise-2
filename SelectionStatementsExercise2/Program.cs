namespace SelectionStatementsExercise2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your favorite school subject:");
            string userInput = Console.ReadLine()!.Trim();
            switch (userInput.ToLower())
            {
                case "math":
                    Console.WriteLine("Nerd!");
                    break;
                case "history":
                    Console.WriteLine("Remember the Alamo!!");
                    break;
                case "spanish":
                    Console.WriteLine("Que sera sera...");
                    break;
                case "gym":
                    Console.WriteLine("OMG, everybody was nekkid!!");
                    break;
                case "english":
                    Console.WriteLine("\"To be or not to be, and all that stuff...\"");
                    break;
                default:
                    Console.WriteLine($"{userInput}? Never heard of it--what school did you go to??");
                    break;
            } 
        }
    }
}