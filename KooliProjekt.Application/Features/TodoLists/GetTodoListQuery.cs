using KooliProjekt.Application.Data;
using MediatR;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class GetTodoListQuery : IRequest<TodoList>
    {
        public int Id { get; set; }
    }
}