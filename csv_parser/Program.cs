using System.Reflection.PortableExecutable;

namespace csv_parser
{
    internal class Program
    {
        static public Dictionary<string, string> _dictionary = new Dictionary<string, string>(); 
     
        static void Main(string[] args)
        {
            bool isHeader = true;
            char delimiter = ',';
            using StreamReader reader = new StreamReader("C:\\Users\\Maksim\\Downloads\\DATA.csv");
            var rows = new List<Dictionary<string, string>>();

            string? headerLine = reader.ReadLine();
            if (headerLine == null)
            {
                Console.WriteLine("Файл пустой.");
                return;
            }
            string? line;

            var headers = headerLine.Split(delimiter);

            while ((line = reader.ReadLine()) != null) 
            {


                var values = line.Split(delimiter);
                var rowDict = new Dictionary<string, string>();

                for (int i = 0; i < headers.Length && i < values.Length; i++)
                {
                    rowDict[headers[i]] = values[i];
                }

                rows.Add(rowDict);

            }




            int rowNumber = 1;
            foreach (var row in rows)
            {
                Console.Write($"[Row {rowNumber}] ");
                foreach (var pair in row)
                {
                    Console.Write($"{pair.Key}: {pair.Value} | ");
                }
                Console.WriteLine();
                rowNumber++;
            }



            Console.ReadLine();
        }
    }
}
