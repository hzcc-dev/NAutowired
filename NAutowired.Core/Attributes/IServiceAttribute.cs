using NAutowired.Core.Models;
using System;

namespace NAutowired.Core.Attributes
{
    internal interface IServiceAttribute
    {
        Lifetime DependencyInjectionMode { get; }

        Type ImplementInterface { get; }
    }
}
