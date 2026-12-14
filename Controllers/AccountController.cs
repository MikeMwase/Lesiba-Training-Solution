using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Controllers;
public class AccountController(SignInManager<LesibaUser> signInManager):Controller{
 [HttpGet] public IActionResult Login(string? returnUrl=null){ViewData["ReturnUrl"]=returnUrl;return View();}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginInput model,string? returnUrl=null){
  ViewData["ReturnUrl"]=returnUrl;
  if(!ModelState.IsValid)return View(model);
  var user=await signInManager.UserManager.FindByEmailAsync(model.Email);
  if(user is null||!user.IsActive){ModelState.AddModelError(string.Empty,"Invalid sign-in attempt.");return View(model);}
  var result=await signInManager.PasswordSignInAsync(user,model.Password,model.RememberMe,true);
  if(result.Succeeded)return LocalRedirect(returnUrl??Url.Action("Index","Dashboard")!);
  ModelState.AddModelError(string.Empty,result.IsLockedOut?"Account temporarily locked. Try again later.":"Invalid sign-in attempt.");
  return View(model);
 }
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signInManager.SignOutAsync();return RedirectToAction("Index","Home");}
 public IActionResult AccessDenied()=>View();
}
public class LoginInput{[Required,EmailAddress]public string Email{get;set;}=string.Empty;[Required,DataType(DataType.Password)]public string Password{get;set;}=string.Empty;public bool RememberMe{get;set;}}