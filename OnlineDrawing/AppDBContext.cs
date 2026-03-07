using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineDrawing
{
    public class AppDBContext:DbContext
    {
        public AppDBContext() : base("name = UserDBContext")
        {

        }
        public DbSet<UserAccount> userTable { get; set; }
    }
}
