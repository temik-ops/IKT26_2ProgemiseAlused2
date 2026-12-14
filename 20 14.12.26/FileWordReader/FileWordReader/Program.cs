namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            string filePath = "C:/Users/opilane/Desktop/luuletus.txt";

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    while (!sr.EndOfStream)
                    {
                        line = sr.ReadLine();

                        if (line != null)
                        {
                            Console.WriteLine($"{line}, {line.Length}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Viga: {ex.Message}");
            }
        }
    }
}