using System;
using System.Collections.Generic;

namespace Lavrova_LR2.Contracts
{
    public record TheatreResponse(
        Guid Id,
        string Name,
        string Address,
        List<string> Performances,
        int Popularity
    );
}
