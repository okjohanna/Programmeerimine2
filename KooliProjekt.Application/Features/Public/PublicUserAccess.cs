using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    internal static class PublicUserAccess
    {
        public static async Task<int?> GetUserIdAsync(
            ApplicationDbContext dbContext,
            IUserProvider userProvider,
            CancellationToken cancellationToken)
        {
            var userId = userProvider.GetUserId();
            if (!userId.HasValue || userId.Value <= 0)
            {
                return null;
            }

            var userExists = await dbContext.Users
                .AnyAsync(user => user.Id == userId.Value, cancellationToken);

            return userExists ? userId : null;
        }
    }
}
