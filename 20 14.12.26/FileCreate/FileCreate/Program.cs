namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili läbi konsooli");

            string filePath = "C:/Users/opilane/Desktop/WriteToFile.txt";
            //siin on tekst, mis kirjutatakse faili
            string input = Console.ReadLine();

            File.WriteAllText(filePath, input);
        }
    }
}
