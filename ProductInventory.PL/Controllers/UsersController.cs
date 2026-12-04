using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Entities;
using ProductInventory.PL.Data;
using ProductInventory.PL.ViewModels;

namespace ProductInventory.PL.Controllers;

[Authorize(Roles = IdentitySeed.AdminRole)]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: /Users
    public async Task<IActionResult> Index()
    {
        var currentUserId = _userManager.GetUserId(User);
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        var items = new List<UserListItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            items.Add(new UserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? user.UserName ?? string.Empty,
                Roles = string.Join(", ", roles),
                IsAdmin = roles.Contains(IdentitySeed.AdminRole),
                IsLockedOut = await _userManager.IsLockedOutAsync(user),
                IsCurrentUser = user.Id == currentUserId
            });
        }

        return View(items);
    }

    // POST: /Users/ToggleAdmin/{id}  (promote to Admin or demote back to User)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string id)
    {
        if (id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot change your own role.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        IdentityResult result;

        if (await _userManager.IsInRoleAsync(user, IdentitySeed.AdminRole))
        {
            result = await _userManager.RemoveFromRoleAsync(user, IdentitySeed.AdminRole);
            if (result.Succeeded && !await _userManager.IsInRoleAsync(user, IdentitySeed.UserRole))
            {
                result = await _userManager.AddToRoleAsync(user, IdentitySeed.UserRole);
            }
        }
        else
        {
            result = await _userManager.AddToRoleAsync(user, IdentitySeed.AdminRole);
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }

        // Make the change apply the next time the user's cookie is validated.
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["Success"] = $"Role updated for {user.Email}.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/ToggleLock/{id}  (disable or enable an account)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        if (id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot lock your own account.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var wasLocked = await _userManager.IsLockedOutAsync(user);

        if (wasLocked)
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }
        else
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        }

        // An already signed-in user is kicked out the next time their cookie is validated.
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["Success"] = wasLocked
            ? $"{user.Email} can sign in again."
            : $"{user.Email} has been disabled.";
        return RedirectToAction(nameof(Index));
    }
}
