using ChromaWave.Controllers;
using ChromaWave.Data;
using ChromaWave.Models;
using Microsoft.EntityFrameworkCore;
namespace ChromaWave.Services
{
    public class ValidService : BaseService
    {
        public ValidService(AppDbContext dbContext) : base(dbContext)
        {
        }
        public bool ValidateUserIdMatch(User? user, int Id)
        {
            return user != null && user.Id == Id;
        }
    }
}
