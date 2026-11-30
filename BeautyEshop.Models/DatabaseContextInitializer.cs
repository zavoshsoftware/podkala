using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using Core.Enums;
namespace BeautyEshop.Models
{
    internal static class DatabaseContextInitializer
    {
        static DatabaseContextInitializer()
        {

        }

        internal static void Seed(DatabaseContext databaseContext)
        {
            InsertBaseUser(databaseContext);
            databaseContext.SaveChanges();
        }




        internal static void InsertBaseUser(DatabaseContext databaseContext)
        {
            //var admin = databaseContext.Roles.FirstOrDefault(rl => rl.Name.ToLower().Contains("admin"));

            //if (admin == null)
            //{
            //    admin = new Role()
            //    {
            //        Name = SecurityRole.SuperAdmin,
            //        Title = "مدیریت" 
            //    };

            //    databaseContext.Roles.Add(admin);
            //}

            //User user = new User()
            //{
            //    Role = admin,
            //    Username = "09124806404",
            //    Password = "zavosh327056",
            //    CreationDate = DateTime.Now,
            //    IsActive = true,
            //    IsDeleted = false,
            //    FirstName = "admin",
            //    LastName = "admin",
            //    Email = "admin@gmail.com"
            //};

            //databaseContext.Users.Add(user);
        }
    }
}
