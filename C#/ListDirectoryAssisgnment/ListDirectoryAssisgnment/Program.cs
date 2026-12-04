
using System;
using System.IO;

namespace DriveImageExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Get all available drives
            DriveInfo[] drives = DriveInfo.GetDrives();

            // STEP 1: Display all drives first
            Console.WriteLine("AVAILABLE DRIVES\n");

            foreach (DriveInfo drive in drives)
            {
                Console.WriteLine(drive.Name);
            }


            // STEP 2: Scan each drive
            foreach (DriveInfo drive in drives)
            {
                if (!drive.IsReady)
                    continue;

                Console.WriteLine("\n\nDRIVE: " + drive.Name);

                try
                {
                    // Start recursive directory scanning
                    GetDirectories(drive.Name, "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            Console.WriteLine("\n\n SCANNING COMPLETED ");

            Console.ReadLine();
        }

        static void GetDirectories(string path, string indent)
        {
            try
            {
                // Get all subdirectories
                string[] directories = Directory.GetDirectories(path);

                // Get only PNG and JPG files
                string[] files = Directory.GetFiles(path);

                // Filter image files
                foreach (string file in files)
                {
                    string extension = Path.GetExtension(file);

                    if (extension.Equals(".png",
                        StringComparison.OrdinalIgnoreCase) ||
                        extension.Equals(".jpg",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(indent + "|-- " +
                            Path.GetFileName(file));
                    }
                }

                // Visit every subdirectory
                foreach (string directory in directories)
                {
                    string folderName = Path.GetFileName(directory);

                    Console.WriteLine(indent + "|-- " + folderName);

                    // Recursive call for nested directories
                    GetDirectories(directory, indent + "    ");
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Skip folders without permission
            }
            catch (IOException)
            {
                // Skip folders with IO errors
            }
        }
    }
}
