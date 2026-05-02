using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core;
public static class DependencyInjection
{
    private static IServiceCollection _service;
    public static IServiceCollection AddCore(this IServiceCollection service)
    {
        _service = service;
        _service.AddTransient<IUserService, UsersService>();
        _service.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return _service;
    }
}
