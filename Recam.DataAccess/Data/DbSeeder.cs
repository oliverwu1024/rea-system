using Microsoft.AspNetCore.Identity;
using Recam.Models.Constants;
using Recam.Models.Entities;

namespace Recam.DataAccess.Data;

public static class DbSeeder
{
    public static async Task SeedPhotographyCompanyAsync(UserManager<User> userManager, string email, string password, string companyName)
    {
        // already seeded then do nothing
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return;
        }

        // build the user + its profile
        var user = new User
        {
            UserName = email,
            Email = email
        };
        user.PhotographyCompany = new PhotographyCompany
        {
            Id=user.Id,
            PhotographyCompanyName = companyName
        };

        // save it (hashes the password)
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e=> e.Description));
            throw new InvalidOperationException($"Failed to seed PhotographyCompany user: {errors}");
        }

        // give it the role
        await userManager.AddToRoleAsync(user, RoleNames.PhotographyCompany);
    }


}
