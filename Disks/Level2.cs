using System;
using System.IO;

namespace Disks
{
    static class Level2
    {
        public static void CopyDirectory(string sourceDir, string destDir)
        {
            if (!Directory.Exists(sourceDir)) return;

            Directory.CreateDirectory(destDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectory(dir, destSubDir);
            }
        }

        public static void CleanupFiles(string path)
        {
            if (!Directory.Exists(path)) return;

            string[] patterns = { "*.tmp", "*.bak", "*.log" };
            DateTime cutoff = DateTime.Now.AddDays(-7);

            foreach (string pattern in patterns)
            {
                foreach (string file in Directory.GetFiles(path, pattern, SearchOption.AllDirectories))
                {
                    if (File.GetLastWriteTime(file) < cutoff)
                    {
                        File.Delete(file);
                        Console.WriteLine($"Видалено: {file}");
                    }
                }
            }

            DeleteEmptyDirectories(path);
        }

        private static void DeleteEmptyDirectories(string path)
        {
            foreach (string dir in Directory.GetDirectories(path))
            {
                DeleteEmptyDirectories(dir);

                if (Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                {
                    Directory.Delete(dir);
                    Console.WriteLine($"Видалено порожню папку: {dir}");
                }
            }
        }
    }
}