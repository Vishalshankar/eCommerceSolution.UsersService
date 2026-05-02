using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
namespace eCommerce.Infrastructure.Repositories
{
    internal class UserRepository : IUsersRepository
    {
        private readonly DapperDbContext _dbContext;

        public UserRepository(DapperDbContext context)
        {
            _dbContext = context;
        }
        public async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            //Generate a new unique id to user
            user.UserID=Guid.NewGuid();

            string query = "INSERT INTO public.\"Users\"(\"UserID\",\"Email\",\"PersonName\",\"Gender\",\"Password\") VALUES (@UserID,@Email,@PersonName,@Gender,@Password)";
            int rowCountedEffected = await _dbContext.DbConnection.ExecuteAsync(query, user);

            if (rowCountedEffected > 0) {
                return user;
            }
            else
            {
                return null;
            }            
        }

        public async Task<ApplicationUser> GetUsrByEmailAndPassword(string? email, string? password)
        {
            var parameters = new {Email=email,Password=password };
            string sql = "Select * from public.\"Users\" where \"Email\"=@Email AND \"Password\"=@Password";
            ApplicationUser? user= await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(sql,parameters);
            return user;
        }
    }
}
