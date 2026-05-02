using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Infrastructure;

public static class DependencyInjection
{
    private static IServiceCollection _service;
    public static IServiceCollection AddInfrastructure(this IServiceCollection service)
    {
        _service = service;
        _service.AddSingleton<IUsersRepository,UserRepository>();
        return service;
    }
}

