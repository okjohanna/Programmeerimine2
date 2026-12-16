using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using MediatR;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class GetTodoListQueryHandler : IRequestHandler<GetTodoListQuery, TodoList>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetTodoListQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TodoList> Handle(GetTodoListQuery request, CancellationToken cancellationToken)
        {
            var list = await _dbContext.TodoLists.FindAsync(request.Id, cancellationToken);

            return list;
        }
    }
}
