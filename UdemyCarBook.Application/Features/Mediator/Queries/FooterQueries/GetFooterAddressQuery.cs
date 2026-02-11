using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Application.Features.Mediator.Results.FooterResults;

namespace UdemyCarBook.Application.Features.Mediator.Queries.FooterQueries
{
    public class GetFooterAddressQuery: IRequest<List<GetFooterAddressQueryResult>>
    {
    }
}
