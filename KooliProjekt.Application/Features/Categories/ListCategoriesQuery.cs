using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using KooliProjekt.Application.Data;


namespace KooliProjekt.Application.Features.Categories
{
    public class ListCategoriesQuery : IRequest<IEnumerable<Category>>
    {
    }
}
