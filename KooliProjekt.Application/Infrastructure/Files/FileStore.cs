using System.IO;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public static class FileStore
    {
        public const string Photos = "photos";
        public const string Invoices = "invoices";

        public static string ProductPhotos(int productId)
        {
            return Path.Combine(Photos, productId.ToString());
        }
    }
}