using System;
using System.Collections.Generic;
using System.Text;

namespace TheCityGuidebook.Models
{
    public enum InternalLinkKind
    {
        Term,
        District
    }

    public sealed record InternalLinkTarget(InternalLinkKind Kind, string Value);
}
