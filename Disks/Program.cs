using System;

namespace Disks
{
    class Program
    {
        static void Main(string[] args)
        {
            Level1.Task1();
            Level1.Task2();

            string source = @"c:\test\reports";
            string dest = @"c:\test\reports_backup";
            Level2.CopyDirectory(source, dest);

            string cleanPath = @"C:\Temp";
            Level2.CleanupFiles(cleanPath);

            Console.Write("Введіть шлях для сканування: ");
            string scanPath = Console.ReadLine();
            Level3.DiskScanner(scanPath);
        }
    }
}