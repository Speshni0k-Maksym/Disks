using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Disks
{
    static class Level3
    {
        public static void DiskScanner(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Шлях не існує");
                return;
            }

            var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            var dirs = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);

            long totalSize = 0;
            var fileSizes = new List<FileInfo>();

            foreach (string file in files)
            {
                var info = new FileInfo(file);
                totalSize += info.Length;
                fileSizes.Add(info);
            }

            Console.WriteLine($"Файлів: {files.Length}");
            Console.WriteLine($"Папок: {dirs.Length}");
            Console.WriteLine($"Загальний розмір: {totalSize / 1024 / 1024} MB");

            var topFiles = fileSizes.OrderByDescending(f => f.Length).Take(5);
            Console.WriteLine("\nТоп-5 найбільших файлів:");

            int rank = 1;
            foreach (var file in topFiles)
            {
                Console.WriteLine($"{rank}. {file.Name} - {file.Length / 1024 / 1024} MB");
                rank++;
            }
        }
    }
}