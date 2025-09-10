using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Make sure this namespace matches your project's folder structure
namespace MyMvcApp.Filters 
{
    public class AdminOnlyAttribute : AuthorizeAttribute
    {
        public AdminOnlyAttribute()
        {
            // This tells the system to only allow users with the "Admin" role.
            Roles = "Admin";
        }
    }
}