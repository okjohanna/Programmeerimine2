using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class ListTodoListsQueryHandler : IRequestHandler<ListTodoListsQuery, IEnumerable<TodoList>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTodoListsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TodoList>> Handle(ListTodoListsQuery request, CancellationToken cancellationToken)
        {
            var results = await _dbContext.TodoLists.ToListAsync(cancellationToken);
            
            return results;
        }
    }
}
