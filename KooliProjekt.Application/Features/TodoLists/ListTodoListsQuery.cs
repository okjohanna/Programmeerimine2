using System.Collections.Generic;
using KooliProjekt.Application.Data;
using MediatR;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class ListTodoListsQuery : IRequest<IEnumerable<TodoList>>
    {
    }
}