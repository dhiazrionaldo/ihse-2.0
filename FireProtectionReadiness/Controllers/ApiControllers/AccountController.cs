using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.ServiceModel.Security;
using System.Threading.Tasks;
using System.Web.Http;
using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Fire_Protection_Readiness.Models;
using Fire_Protection_Readiness.Models.AccountViewModels;
using Fire_Protection_Readiness.Services;
using PertaminaUsman;

namespace FireProtectionReadiness.Controllers.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class AccountController : ApiController
    {
        //Get config
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger _logger;
        private readonly IHostingEnvironment _env;
        private readonly IConfiguration _configuration;

        HttpResponseMessage response = new HttpResponseMessage();

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            IHostingEnvironment env,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _env = env;
            _configuration = configuration;
        }

        [HttpPost]
        [ActionName("Login")]
        public async Task<HttpResponseMessage> Login([FromBody] LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    return Request.CreateResponse(HttpStatusCode.OK, "User logged in.");
                }
                if (result.RequiresTwoFactor)
                {
                    _logger.LogWarning("User requires two factor.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "User requires two factor.");
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "User account locked out.");
                }
                else
                {
                    // CHECK IF USER IS USMAN USER
                    string CompanyCode = _configuration.GetSection("Usman")["CompanyCode"];
                    string DomainName = _configuration.GetSection("Usman")["DomainName"];
                    string ApplicationName = _configuration.GetSection("Usman")["ApplicationName"];
                    string AdminRoleName = _configuration.GetSection("Usman")["AdminRoleName"];

                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        (object se, System.Security.Cryptography.X509Certificates.X509Certificate cert,
                        System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslerrors) => true;

                    AuthenticateUserClient AuthenticateUser = new AuthenticateUserClient();
                    AuthenticateUser.ClientCredentials.ServiceCertificate.SslCertificateAuthentication = new X509ServiceCertificateAuthentication()
                    {
                        CertificateValidationMode = X509CertificateValidationMode.None,
                        RevocationMode = System.Security.Cryptography.X509Certificates.X509RevocationMode.NoCheck
                    };

                    ResponseUsersData ResponseUser = new ResponseUsersData();
                    GeneralUserProfile wcfuserprofile = new GeneralUserProfile();

                    try
                    {
                        ResponseUser = AuthenticateUser.AuthenticateUserADAsync(CompanyCode, DomainName, ApplicationName, model.Email, model.Password).Result;

                        wcfuserprofile = ResponseUser.UserPropertiesList;

                        if (ResponseUser.ResponseMessage.Type == "S")
                        {
                            string userLevelUsman = wcfuserprofile.mRoleGroupNameList[0];

                            string userLevelBalongan = userLevelUsman.ToLower();

                            // CREATE USER IN LOCAL DB

                            string UsmanUserName = wcfuserprofile.mUserName;
                            string UsmanEmail = wcfuserprofile.mEmail;

                            var user = new ApplicationUser { UserName = UsmanUserName, Email = UsmanEmail };
                            var responseCreateUser = await _userManager.CreateAsync(user, model.Password);
                            if (responseCreateUser.Succeeded)
                            {
                                _logger.LogInformation("Usman User created a new account with password.");

                                var responseAddRole = await _userManager.AddToRoleAsync(user, userLevelBalongan);
                                if (!responseAddRole.Succeeded)
                                {
                                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
                                }
                                else
                                {
                                    var resultUsmanLogin = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
                                    if (resultUsmanLogin.Succeeded)
                                    {
                                        _logger.LogInformation("User logged in.");
                                        return Request.CreateResponse(HttpStatusCode.BadRequest, "User logged in.");
                                    }
                                    else
                                    {
                                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                                        return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
                                    }
                                }


                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                            return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
                    }

                }
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid login attempt.");
        }

        [HttpPost]
        [ActionName("Logout")]
        public async Task<HttpResponseMessage> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return Request.CreateResponse(HttpStatusCode.OK, "User logged out.");
        }
    }
}