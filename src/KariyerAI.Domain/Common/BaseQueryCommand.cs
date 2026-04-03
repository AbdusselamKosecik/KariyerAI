using Gridify;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace KariyerAI.Domain.Common
{
    public class BaseQueryCommand<T>: GridifyQuery,IRequest<T>
    {
    }
}
