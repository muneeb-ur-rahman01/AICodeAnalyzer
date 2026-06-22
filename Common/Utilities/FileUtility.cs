using Microsoft.AspNetCore.Http;

namespace AICodeAnalyzer.Common.Utilities
{
    public class FileUtility
    {
        public static async Task<string> SaveFileAsync(
            IFormFile file,
            string rootpath)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Invalid File. ");
            if (!Directory.Exists(rootpath))
                Directory.CreateDirectory(rootpath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var fullpath = Path.Combine(rootpath, fileName);

            using var stream = new FileStream(fullpath, FileMode.Create);

            await file.CopyToAsync(stream);

            return fileName;
        }

        public static bool DeleteFile(string fullPath)
        {
            if(!File.Exists(fullPath))
                return false;

            File.Delete(fullPath);
            return true;
        }

        public static long GetFileSize (string fullPath)
        {
            if (!File.Exists(fullPath))
                return 0;

            return new FileInfo(fullPath).Length;
        }

    }
}
