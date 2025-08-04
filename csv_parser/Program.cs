using System.Reflection.PortableExecutable;
using System.Text;
using System;
using System.Collections.Generic;
using System.IO;
namespace csv_parser
{
    internal class Program
    {
    

        static void Main(string[] args)
        {
            string path = "C:\\Users\\Maksim\\Downloads\\example_500kb.csv";
            int blockSize = 10;

            Console.WriteLine("Считать с конца (y/n)?");
            var reverse = Console.ReadLine()?.Trim().ToLower() == "y";

            if (reverse)
            {
                foreach (var block in ReadCsvFromEnd(path, blockSize))
                {
                    DisplayBlock(block);
                    Console.WriteLine("Нажмите Enter для следующего блока...");
                    Console.ReadLine();
                }
            }
            else
            {
                foreach (var block in ReadCsvFromStart(path, blockSize))
                {
                    DisplayBlock(block);
                    Console.WriteLine("Нажмите Enter для следующего блока...");
                    Console.ReadLine();
                }
            }
        }

        static IEnumerable<List<Dictionary<string, string>>> ReadCsvFromStart(string filePath, int blockSize)
        {
            using var reader = new StreamReader(filePath);
            string? headerLine = reader.ReadLine();
            if (headerLine == null) yield break;

            var headers = headerLine.Split(',');
            var block = new List<Dictionary<string, string>>();
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                var values = line.Split(',');
                var row = new Dictionary<string, string>();
                for (int i = 0; i < headers.Length && i < values.Length; i++)
                    row[headers[i]] = values[i];
                block.Add(row);

                if (block.Count == blockSize)
                {
                    yield return block;
                    block = new List<Dictionary<string, string>>();
                }
            }

            if (block.Count > 0)
                yield return block;
        }

        static IEnumerable<List<Dictionary<string, string>>> ReadCsvFromEnd(string filePath, int blockSize)
        {
            const int bufferSize = 4096;
            byte[] buffer = new byte[bufferSize];
            var lines = new List<string>();
            string? headerLine;

            using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(filePath);
            headerLine = reader.ReadLine();
            if (headerLine == null) yield break;
            var headers = headerLine.Split(',');

            long position = fs.Length;
            string leftover = "";
            while (position > 0)
            {
                int toRead = (int)Math.Min(bufferSize, position);
                position -= toRead;
                fs.Seek(position, SeekOrigin.Begin);
                fs.Read(buffer, 0, toRead);

                string chunk = Encoding.UTF8.GetString(buffer, 0, toRead);
                chunk += leftover;
                var chunkLines = chunk.Split('\n');
                leftover = chunkLines[0];

                for (int i = chunkLines.Length - 1; i > 0; i--)
                {
                    string line = chunkLines[i].Trim('\r', '\n');
                    if (!string.IsNullOrWhiteSpace(line))
                        lines.Insert(0, line);

                    if (lines.Count == blockSize)
                    {
                        yield return ParseLines(lines, headers);
                        lines.Clear();
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(leftover))
                lines.Insert(0, leftover.Trim());

            if (lines.Count > 0)
                yield return ParseLines(lines, headers);
        }

        static List<Dictionary<string, string>> ParseLines(List<string> lines, string[] headers)
        {
            var result = new List<Dictionary<string, string>>();
            foreach (var line in lines)
            {
                var values = line.Split(',');
                var row = new Dictionary<string, string>();
                for (int i = 0; i < headers.Length && i < values.Length; i++)
                    row[headers[i]] = values[i];
                result.Add(row);
            }
            return result;
        }

        static void DisplayBlock(List<Dictionary<string, string>> block)
        {
            int rowNumber = 1;
            foreach (var row in block)
            {
                Console.Write($"[Row {rowNumber}] ");
                foreach (var pair in row)
                {
                    Console.Write($"{pair.Key}: {pair.Value} | ");
                }
                Console.WriteLine();
                rowNumber++;
            }
        }
    }

}

