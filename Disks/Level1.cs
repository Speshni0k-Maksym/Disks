using System;
using System.IO;

namespace Disks
{
    static class Level1
    {
        public static void Task1()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (var drive in drives)
            {
                if (drive.IsReady)
                {
                    Console.WriteLine($"Диск: {drive.Name}");
                    Console.WriteLine($"Тип: {drive.DriveType}");
                    Console.WriteLine($"Вільне місце: {drive.AvailableFreeSpace / 1024 / 1024 / 1024} GB");
                    Console.WriteLine($"Загальне місце: {drive.TotalSize / 1024 / 1024 / 1024} GB");
                    Console.WriteLine();
                }
            }
        }

        public static void Task2()
        {
            string basePath = @"c:\test\reports";
            string datePath = Path.Combine(basePath, DateTime.Now.ToString("yyyy-MM-dd"));

            if (!Directory.Exists(datePath))
            {
                Directory.CreateDirectory(datePath);
            }

            Console.WriteLine($"Створено шлях: {Path.GetFullPath(datePath)}");
        }
    }
}