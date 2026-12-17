using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(string filesRoot)
        {
            if (string.IsNullOrWhiteSpace(filesRoot))
            {
                throw new ArgumentException("A files root directory is required.", nameof(filesRoot));
            }

            _filesRoot = Path.GetFullPath(filesRoot);
        }

        public async Task Save(string fileName, string fileStore, Stream inputStream)
        {
            var folderPath = GetPath(fileStore);
            var filePath = GetPath(fileStore, fileName);
            Directory.CreateDirectory(folderPath);

            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            await inputStream.CopyToAsync(fileStream);
        }

        public Task<bool> Delete(string fileName, string fileStore)
        {
            var filePath = GetPath(fileStore, fileName);
            if (!File.Exists(filePath))
            {
                return Task.FromResult(false);
            }

            File.Delete(filePath);
            return Task.FromResult(true);
        }

        public Task<Stream> Get(string fileName, string fileStore)
        {
            var filePath = GetPath(fileStore, fileName);
            Stream fileStream = File.Exists(filePath) ? File.OpenRead(filePath) : null;
            return Task.FromResult(fileStream);
        }

        public Task<IList<string>> List(string fileStore)
        {
            var folderPath = GetPath(fileStore);
            IList<string> fileNames = Directory.Exists(folderPath)
                ? Directory.GetFiles(folderPath).Select(Path.GetFileName).ToList()
                : new List<string>();

            return Task.FromResult(fileNames);
        }

        private string GetPath(string fileStore, string fileName = null)
        {
            if (string.IsNullOrWhiteSpace(fileStore) ||
                (fileName != null && (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)))
            {
                throw new ArgumentException("A valid file store and file name are required.");
            }

            var path = Path.GetFullPath(Path.Combine(_filesRoot, fileStore, fileName ?? string.Empty));
            var rootPrefix = _filesRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            if (!path.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("The requested path must be inside the files root.");
            }

            return path;
        }
    }
}
