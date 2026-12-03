﻿using WebGoatCore.Data;
using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebGoatCore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using WebGoatCore.Models;
using WebGoatCore.Models.Domain_Primitive;

namespace WebGoatCore.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly CustomerRepository _customerRepository;


        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, CustomerRepository customerRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _customerRepository = customerRepository;

        }



        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl)
        {
            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (model.ReturnUrl != null)
                {
                    return Redirect(model.ReturnUrl);
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            if (result.IsLockedOut)
            {
                return RedirectToPage("./Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Set("Cart", new Cart());
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            await _signInManager.SignOutAsync();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Check whether model binding and Data Annotation validation succeeded.
            if (ModelState.IsValid)
            {
                // Declare a variable for the CompanyName Domain Primitive.
                CompanyName companyName;

                try
                {
                    // Convert the raw string from the ViewModel into a Domain Primitive.
                    // The constructor enforces the domain validation rules.
                    // Invalid input throws an exception immediately (Fail Fast).
                    companyName = new CompanyName(model.CompanyName);
                }
                catch (ArgumentException ex)
                {
                    // Handle validation exceptions thrown by the Domain Primitive.
                    // Associate the error message with the CompanyName field.
                    ModelState.AddModelError(nameof(model.CompanyName), ex.Message);

                    // Stop execution before creating the user account.
                    return View(model);
                }

                var user = new IdentityUser(model.Username)
                {
                    Email = model.Email
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)

                {
                    // The repository generates the ID and constructs the immutable Customer.
                    _customerRepository.CreateCustomer(
                        companyName,
                        model.Username,
                        null,
                        model.Address,
                        model.City,
                        model.Region,
                        model.PostalCode,
                        model.Country);

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        public IActionResult MyAccount() => View();

        public IActionResult ViewAccountInfo()
        {
            var customer = _customerRepository.GetCustomerByUsername(_userManager.GetUserName(User));

            if (customer == null)
            {
                ModelState.AddModelError(string.Empty, "We don't recognize your customer Id. Please log in and try again.");
            }

            return View(customer);
        }
        [HttpGet]
        public IActionResult ChangeAccountInfo()
        {
            var customer = _customerRepository.GetCustomerByUsername(_userManager.GetUserName(User));
            if (customer == null)
            {
                ModelState.AddModelError(string.Empty, "We don't recognize your customer Id. Please log in and try again.");
                return View(new ChangeAccountInfoViewModel());
            }

            return View(new ChangeAccountInfoViewModel()
            {
                CompanyName = customer.CompanyName.ToString(),
                ContactTitle = customer.ContactTitle,
                Address = customer.Address,
                City = customer.City,
                Region = customer.Region,
                PostalCode = customer.PostalCode,
                Country = customer.Country,
            });
        }

        [HttpPost]
        public IActionResult ChangeAccountInfo(ChangeAccountInfoViewModel model)
        {
            // Retrieve the customer associated with the currently authenticated user
            var customer = _customerRepository.GetCustomerByUsername(
              _userManager.GetUserName(User));

            // Check whether the customer exists before attempting to update their information
            if (customer == null)
            {
                // Add a general error message to ModelState
                ModelState.AddModelError(string.Empty,
                "We don't recognize your customer Id. Please log in and try again.");

                // Stop execution and return the ViewModel to the view
                return View(model);
            }

            // Check whether model binding and ViewModel validation were successful.
            // This includes validation rules defined through Data Annotations.
            if (ModelState.IsValid)
            {
                // Declare the variable outside the try block because the newly
                // created Customer must also be available when it is saved below.
                // No object is created by this declaration yet.
                Customer updatedCustomer;

                try
                {
                    // Convert the submitted company name from a string into a
                    // validated CompanyName Domain Primitive. Its constructor
                    // enforces the company-name rules and throws if the value is invalid.

                    // Create a new immutable Customer instead of changing the existing
                    // Customer object. The original object remains unchanged.
                    updatedCustomer = new Customer(
                        // Preserve the existing ID so the repository updates the
                        // same database row rather than creating a second customer.
                        customer.CustomerId,
                        // Use the newly validated company name.
                        new CompanyName(model.CompanyName!),
                        // Keep values that cannot be changed through this form.
                        customer.ContactName,
                        // Use the submitted value when present; otherwise preserve
                        // the value from the existing customer.
                        model.ContactTitle ?? customer.ContactTitle,
                        model.Address ?? customer.Address,
                        model.City ?? customer.City,
                        model.Region ?? customer.Region,
                        model.PostalCode ?? customer.PostalCode,
                        model.Country ?? customer.Country,
                        // Preserve the existing phone and fax values because this
                        // action does not edit them.
                        customer.Phone,
                        customer.Fax);
                }
                catch (ArgumentException ex)
                {
                    // Handle validation exceptions thrown by the Domain Primitive.
                    // This also handles ArgumentNullException, which inherits
                    // from ArgumentException.

                    // Associate the validation error with the CompanyName field
                    // so the error message can be displayed to the user in the view.
                    ModelState.AddModelError(nameof(model.CompanyName), ex.Message);

                    // Stop execution and return the ViewModel to the view.
                    // This prevents invalid data from being saved to the database.
                    return View(model);
                }

                // Save the new Customer instance through the repository.
                // The original instance was not modified. This line is reached
                // only after both ViewModel and CompanyName validation succeeded.
                _customerRepository.SaveCustomer(updatedCustomer);

                // Indicate that the customer information was successfully updated.
                // The view can use this property to display a confirmation message.
                model.UpdatedSucessfully = true;
            }

            // Return the ViewModel to the view.
            // If validation failed, the view can display the validation errors.
            // Otherwise, the view can display a successful update confirmation.
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _userManager.ChangePasswordAsync(await _userManager.GetUserAsync(User), model.OldPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    return View("ChangePasswordSuccess");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult AddUserTemp()
        {
            var model = new AddUserTempViewModel
            {
                IsIssuerAdmin = User.IsInRole("Admin"),
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddUserTemp(AddUserTempViewModel model)
        {
            if (!model.IsIssuerAdmin)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                var user = new IdentityUser(model.NewUsername)
                {
                    Email = model.NewEmail
                };

                var result = await _userManager.CreateAsync(user, model.NewPassword);
                if (result.Succeeded)
                {
                    if (model.MakeNewUserAdmin)
                    {
                        // TODO: role should be Admin?
                        result = await _userManager.AddToRoleAsync(user, "admin");
                        if (!result.Succeeded)
                        {
                            foreach (var error in result.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                        }
                    }
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            model.CreatedUser = true;
            return View(model);
        }
    }
}
