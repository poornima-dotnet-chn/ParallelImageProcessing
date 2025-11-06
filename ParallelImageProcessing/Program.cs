using System;
using System.Drawing;             // namespace for Image
using System.IO;
using System.Threading.Tasks;

namespace ParallelImageProcessing
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Define input and output folders
            string inputFolder = @"C:\Users\Poornima.A\Pictures\Images";       // input folder path
            string outputFolder = @"C:\Users\Poornima.A\Pictures\ResizedImages"; // output folder path

            // Step 2: Create output folder if it doesn’t exist
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Step 3: Get all .jpg files from input folder
            string[] imageFiles = Directory.GetFiles(inputFolder, "*.jpg");

            if (imageFiles.Length == 0)
            {
                Console.WriteLine("No images found in the input folder!");
                return;
            }

            Console.WriteLine($"Found {imageFiles.Length} image(s). Starting parallel processing...\n");

            // Step 4: Process images in parallel
            Parallel.ForEach(imageFiles, (filePath) =>
            {
                try
                {
                    //  Using System.Drawing.Image, not MediaTypeNames.Image
                    using (Image original = Image.FromFile(filePath))
                    {
                        // Step 5: Resize image to thumbnail (100x100)
                        Image thumbnail = original.GetThumbnailImage(100, 100, null, IntPtr.Zero);

                        // Step 6: Save thumbnail in output folder
                        string fileName = Path.GetFileName(filePath);
                        string outputPath = Path.Combine(outputFolder, fileName);

                        thumbnail.Save(outputPath);

                        Console.WriteLine($" {fileName} processed successfully by Thread ID: {System.Threading.Thread.CurrentThread.ManagedThreadId}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error processing {Path.GetFileName(filePath)}: {ex.Message}");
                }
            });

            Console.WriteLine("\nAll thumbnails created successfully!");
        }
    }
}
