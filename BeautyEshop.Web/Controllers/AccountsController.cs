using Core.Enums;

using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Services.Dto;

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.EnterpriseServices;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.User;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels.Account;
using Helpers;
using BeautyEshop.Web.ViewModels.Home;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels.Order;
using BeautyEshop.Models.Entities.Order;

namespace BeautyEshop.Web.Controllers
{
    public class AccountsController : BaseController
    {
        public AccountsController(ServiceCollections service) : base(service)
        {
        }
        [HttpGet]
        [Route("login")]
        public async Task<ActionResult> Login(string returnUrl)
        {
            OtpLoginViewModel model = new OtpLoginViewModel() { ReturnUrl = returnUrl };
            ViewBag.ReturnUrl = returnUrl;

            return View(model);
        }
        [HttpPost]
        [Route("login")]
        public async Task<ActionResult> Login(OtpLoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                if (model.UserCellNumber != null)
                {
                    model.UserCellNumber = PersianToEnglish(Regex.Replace(model.UserCellNumber, @"\s+", ""));

                    bool isValidMobile = Regex.IsMatch(model.UserCellNumber,
                        @"(^(09|9)[0123456789][0123456789]\d{7}$)|(^(09|9)[0123456789][0123456789]\d{7}$)",
                        RegexOptions.IgnoreCase);

                    if (isValidMobile)
                    {

                        var user = _service._user.GetActiveEntites().FirstOrDefault(x => x.PhoneNumber == model.UserCellNumber && x.SecurityRole == SecurityRole.Customer);

                        if (user != null)
                        {
                            user.Password = RandomCode();
                            user.LastModifiedDate = DateTime.Now;

                            _service._user.Update(user);
                            CreateUserRegisterRequest(user);
                          _service._smslog.Add(SendSms.SendOtp(user.PhoneNumber, user.Password));

                            //UserRegisterRequest userRegisterRequest = new UserRegisterRequest()
                            //{
                            //    ActivationCode = user.Password,
                            //    PhoneNumber = user.PhoneNumber,
                            //    CreationDate = DateTime.Now,
                            //    IsActive = true,
                            //    IsUsed = false,
                            //    IsDeleted = false,

                            //};


                            return RedirectToAction("Activate", new { returnUrl = returnUrl, code = user.Code });
                        }
                        else
                        {
                            if (model.UserCellNumber.Length < 11)
                            {

                                TempData["WrongMobile"] = "شماره موبایل وارد شده صحیح نمی باشد";
                                return View(model);
                            }

                            user = _service._user.FirstOrDefault(x =>
                                x.PhoneNumber == model.UserCellNumber && x.SecurityRole == SecurityRole.Customer &&
                                x.IsActive == false && x.IsDeleted == false);

                            if (user == null)
                            {
                                user = new User()
                                {
                                    Password = RandomCode(),
                                    LastModifiedDate = DateTime.Now,
                                    PhoneNumber = model.UserCellNumber,
                                    SecurityRole = SecurityRole.Customer,
                                    CreationDate = DateTime.Now,
                                    IsDeleted = false,
                                    IsActive = false,
                                    WalletAmount = 0,
                                    Code = UserCodeGenerator.GenerateUniqueCode(GetUsersCode())

                                };
                                _service._user.Add(user);
                                CreateUserRegisterRequest(user);
                                _service._smslog.Add(SendSms.SendOtp(user.PhoneNumber, user.Password));
                            }
                            else
                            {
                                user.Password = RandomCode();
                                user.LastModifiedDate = DateTime.Now;

                                _service._user.Update(user);
                                CreateUserRegisterRequest(user);
                                _service._smslog.Add(SendSms.SendOtp(user.PhoneNumber, user.Password));
                            }
                            return RedirectToAction("Register", new { code = user.Code, returnUrl = returnUrl });
                        }
                    }
                    else
                    {
                        TempData["WrongMobile"] = "شماره موبایل وارد شده صحیح نمی باشد";
                        return View(model);
                    }
                }

            }
            else
            {
                TempData["WrongMobile"] = "شماره موبایل خود را وارد نمایید";
                return View(model);
            }
            return View();
        }
        [Route("register")]
        public ActionResult Register(string code, string returnUrl)
        {
            var user = _service._user.GetAll(c => c.Code == code).FirstOrDefault();
            if (user != null)
            {
                RegisterViewModel model = new RegisterViewModel()
                { ReturnUrl = returnUrl, Code = code, UserCellNumber = user.PhoneNumber };
                ViewBag.ReturnUrl = returnUrl;

                return View(model);
            }
            else
            {
                RegisterViewModel model = new RegisterViewModel();
                return View(model);
            }
        }
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.UserCellNumber.Length < 11)
                {

                    TempData["WrongMobile"] = "شماره موبایل وارد شده صحیح نمی باشد";
                    return RedirectToAction("Register", new { cellNumber = model.UserCellNumber });
                }
                //  var birthDate = DateConvertor.ToGregorianDate(model.BirthDate);
                var user = _service._user.GetAll(c => c.Code == model.Code).FirstOrDefault();

                if (model.ActivationCode == user.Password)
                {
                    if (user != null)
                    {
                        user.IsActive = true;
                        user.FirstName = model.FirstName;
                        user.LastName = model.LastName;
                        user.LastModifiedDate = DateTime.Now;

                    }

                    _service._user.Update(user);
                    var userRegisterRequest = _service._userRegisterRequest.FirstOrDefault(u => u.IsUsed == false && u.PhoneNumber == user.PhoneNumber && u.ActivationCode == user.Password);
                    if (userRegisterRequest != null)
                    {
                        userRegisterRequest.IsUsed = true;
                        userRegisterRequest.UsingDate = DateTime.Now;
                        _service._userRegisterRequest.Update(userRegisterRequest);
                    }
                    LoginTask(user);

                    if (!string.IsNullOrEmpty(model.ReturnUrl))
                        return Redirect(model.ReturnUrl);
                    else
                        return Redirect("/");

                }
                else
                {

                    TempData["WrongSubmit"] = "کد وارد شده صحیح نیست.";
                    return RedirectToAction("Register", new { code = model.Code, returnUrl = model.ReturnUrl });
                }
            }
            else
            {
                TempData["WrongSubmit"] = "لطفا تمامی مقادیر را با دقت وارد نمایید";
                return RedirectToAction("Register", new { code = model.Code, returnUrl = model.ReturnUrl });

            }
        }
        public string PersianToEnglish(string persianStr)
        {

            Dictionary<string, string> LettersDictionary = new Dictionary<string, string>
            {
                ["۰"] = "0",
                ["۱"] = "1",
                ["۲"] = "2",
                ["۳"] = "3",
                ["۴"] = "4",
                ["۵"] = "5",
                ["۶"] = "6",
                ["۷"] = "7",
                ["۸"] = "8",
                ["۹"] = "9"
            };
            return LettersDictionary.Aggregate(persianStr, (current, item) =>
                current.Replace(item.Key, item.Value));
        }
        public string RandomCode()
        {
            Random generator = new Random();
            String r = generator.Next(0, 100000).ToString("D5");
            return (r);
        }


        public void SetCookie(string userId)
        {
            // پاک کردن کوکی قبلی
            if (Request.Cookies["userPhone"] != null)
            {
                var old = new HttpCookie("userPhone");
                old.Expires = DateTime.Now.AddDays(-10);
                old.Secure = true;
                old.HttpOnly = false;
                old.SameSite = (SameSiteMode)(-1); // برای سازگاری با IIS
                Response.Cookies.Add(old);
            }

            // ساخت کوکی جدید
            var cookie = new HttpCookie("userPhone", userId)
            {
                Expires = DateTime.Now.AddDays(1),

                // برای WebView لازم است:
                Secure = true,                    // ❗ الزامی
                HttpOnly = false,                 // وب ویو نیاز دارد بخواند
                SameSite = (SameSiteMode)(-1)     // ❗ از SameSite=None استفاده نکن
            };

            Response.Cookies.Add(cookie);
        }



        //public void SetCookie(string userId)
        //{

        //    System.Web.HttpCookie currentUserCookie = Request.Cookies["userPhone"];
        //    Response.Cookies.Remove("userPhone");
        //    if (currentUserCookie != null)
        //    {
        //        currentUserCookie.Expires = DateTime.Now.AddDays(-10);
        //        currentUserCookie.Value = null;
        //        currentUserCookie.Secure = false;
        //        currentUserCookie.HttpOnly = false;
        //        currentUserCookie.SameSite = SameSiteMode.None;
        //        Response.SetCookie(currentUserCookie);
        //    }


        //    HttpContext.Response.Cookies.Set(new System.Web.HttpCookie("userPhone")
        //    {
        //        Name = "userPhone",
        //        Value = userId,
        //        Expires = DateTime.Now.AddDays(1),
        //        Secure = false,
        //        HttpOnly = false,
        //        SameSite = SameSiteMode.None
        //    });
        //}

        [Route("activate")]
        public ActionResult Activate(string code, string returnUrl)
        {
            var user = _service._user.GetAll(c => c.Code == code).FirstOrDefault();
            if (user != null)
            {
                ActivateAccountViewModel model = new ActivateAccountViewModel()
                { ReturnUrl = returnUrl, Code = code, UserCellNumber = user.PhoneNumber };
                ViewBag.ReturnUrl = returnUrl;

                return View(model);
            }
            else
            {
                ActivateAccountViewModel model = new ActivateAccountViewModel();
                return View(model);
            }
        }
        [HttpPost]
        [Route("activate")]
        public async Task<ActionResult> Activate(ActivateAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.UserCellNumber.Length < 11)
                {

                    TempData["WrongMobile"] = "شماره موبایل وارد شده صحیح نمی باشد";
                    return RedirectToAction("Register", new { cellNumber = model.UserCellNumber });
                }
                //  var birthDate = DateConvertor.ToGregorianDate(model.BirthDate);
                var user = _service._user.GetAll(c => c.Code == model.Code).FirstOrDefault();

                if (user != null)
                {
                    if (PersianToEnglish((model.ActivationCode ?? "").Trim()) == user.Password)
                    {
                        LoginTask(user);
                        UseRegisterRequest(user);

                        if (!string.IsNullOrEmpty(model.ReturnUrl))
                            return Redirect(model.ReturnUrl);
                        else
                            return RedirectToAction("Profile");
                    }

                    TempData["WrongSubmit"] = "کد وارد شده صحیح نیست.";
                    return RedirectToAction("Activate", new { code = model.Code, returnUrl = model.ReturnUrl });



                }
                else
                {

                    TempData["WrongSubmit"] = "کد وارد شده صحیح نیست.";
                    return RedirectToAction("Activate", new { code = model.Code, returnUrl = model.ReturnUrl });
                }
            }
            else
            {
                TempData["WrongSubmit"] = "لطفا تمامی مقادیر را با دقت وارد نمایید";
                return RedirectToAction("Activate", new { code = model.Code, returnUrl = model.ReturnUrl });

            }
        }
        public void LoginTask(User oUser)
        {
            string sirName = oUser.PhoneNumber;
            if (oUser.FullName != null)
                sirName = oUser.FullName;

            var ident = new ClaimsIdentity(
            new[] { 
                    // adding following 2 claim just for supporting default antiforgery provider
                    new Claim(ClaimTypes.NameIdentifier, oUser.PhoneNumber),
                    new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", "ASP.NET Identity", "http://www.w3.org/2001/XMLSchema#string"),

                    new Claim(ClaimTypes.Name,oUser.Id.ToString()),

                    // optionally you could add roles if any
                    new Claim(ClaimTypes.Role, oUser.SecurityRole),

                    new Claim(ClaimTypes.Surname, sirName),

            },
            DefaultAuthenticationTypes.ApplicationCookie);

            HttpContext.GetOwinContext().Authentication.SignIn(
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(600),

            },
            ident);

            SetCookie(oUser.Id.ToString());

            MergeGuestCartIntoUser(oUser.Id);
        }

        // اگه کاربر قبل از لاگین/ثبت‌نام به‌عنوان مهمان (کوکی guest-token) چیزی به سبدش
        // اضافه کرده بود، همون سبد گزارشی رو به سبد این کاربر merge می‌کنیم تا در ادمین
        // زیر نام همین کاربر دیده بشه. این متد صرفاً روی جدول گزارشی Cart/CartItem کار
        // می‌کنه، به کوکی basket-podkala دست نمی‌زنه، و کاملاً isolate شده: هر خطایی داخلش
        // بلعیده می‌شه تا مانع تکمیل لاگین کاربر نشه.
        private void MergeGuestCartIntoUser(long userId)
        {
            try
            {
                var guestTokenCookie = Request.Cookies["guest-token"];
                if (guestTokenCookie == null || string.IsNullOrEmpty(guestTokenCookie.Value))
                    return;

                string guestToken = guestTokenCookie.Value;

                var guestCart = _service._cart.FirstOrDefault(c => c.GuestToken == guestToken && c.Status != CartStatus.Converted);
                if (guestCart == null)
                    return;

                var guestItems = _service._cartItem.GetAll(ci => ci.CartId == guestCart.Id).ToList();

                var userCart = _service._cart.FirstOrDefault(c => c.UserId == userId && c.Status != CartStatus.Converted);

                if (userCart == null)
                {
                    // سبد فعالی برای این کاربر نبود؛ همین سبد مهمان رو مالِ کاربر کن
                    guestCart.UserId = userId;
                    guestCart.GuestToken = null;
                    guestCart.LastModifiedDate = DateTime.Now;
                    _service._cart.Update(guestCart);
                    return;
                }

                var userItems = _service._cartItem.GetAll(ci => ci.CartId == userCart.Id).ToList();

                foreach (var guestItem in guestItems)
                {
                    var matching = userItems.FirstOrDefault(ui => ui.ProductId == guestItem.ProductId);
                    if (matching == null)
                    {
                        _service._cartItem.Add(new CartItem
                        {
                            CartId = userCart.Id,
                            ProductId = guestItem.ProductId,
                            Quantity = guestItem.Quantity,
                            Source = guestItem.Source
                        });
                    }
                    else if (matching.Quantity < guestItem.Quantity)
                    {
                        matching.Quantity = guestItem.Quantity;
                        _service._cartItem.Update(matching);
                    }
                }

                userCart.LastModifiedDate = DateTime.Now;
                userCart.Status = CartStatus.Active;
                _service._cart.Update(userCart);

                _service._cart.Delete(guestCart.Id);
            }
            catch
            {
                // عمداً بلعیده می‌شه؛ نباید مانع تکمیل لاگین بشه
            }
        }

        private ActionResult RedirectToLocal(string returnUrl, string role)
        {

            if (role.ToLower().Contains("admin"))
                return RedirectToAction("index", "Products");


            if (!string.IsNullOrEmpty(returnUrl))
            {
                if (returnUrl == "checkout")
                    return Redirect("/checkout");
                return Redirect(returnUrl);
            }
            if (role.ToLower().Contains("customer"))
                return RedirectToAction("Index", "Home");


            return Redirect("/");
        }
        public ActionResult LogOff()
        {
            if (User.Identity.IsAuthenticated)
            {
                HttpContext.GetOwinContext().Authentication.SignOut();
            }
            return Redirect("/");
        }




        [Route("PanelLogin")]
        public ActionResult PanelLogin(string ReturnUrl = "")
        {

            ViewBag.Message = "";
            ViewBag.ReturnUrl = ReturnUrl;

            LoginPageViewModel login = new LoginPageViewModel()
            {
            };
            return View(login);

        }

        [Route("PanelLogin")]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult PanelLogin(LoginPageViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                User oUser = _service._user.FirstOrDefault(a => a.PhoneNumber == model.Username && a.Password == model.Password && a.SecurityRole != SecurityRole.Customer
                    && (a.IsActive || a.SecurityRole == SecurityRole.SuperAdmin)); // کاربر غیرفعال‌شده وارد پنل نمی‌شه

                if (oUser != null)
                {
                    var ident = new ClaimsIdentity(
                      new[] { 
              // adding following 2 claim just for supporting default antiforgery provider
              new Claim(ClaimTypes.NameIdentifier, oUser.Id.ToString()),
              new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", "ASP.NET Identity", "http://www.w3.org/2001/XMLSchema#string"),
              new Claim(ClaimTypes.Name,oUser.Id.ToString()),

              // optionally you could add roles if any
               new Claim(ClaimTypes.Role, oUser.SecurityRole),

                      },
                      DefaultAuthenticationTypes.ApplicationCookie);

                    HttpContext.GetOwinContext().Authentication.SignIn(
                       new AuthenticationProperties
                       {
                           IsPersistent = true,
                           ExpiresUtc = DateTimeOffset.UtcNow.AddDays(5),
                       }, ident);
                    //return RedirectToLocal(returnUrl, oUser.Role.Name); // auth succeed 
                    return Redirect("/Admin/Home/Index"); // auth succeed 
                }
                else
                {
                    // invalid username or password
                    TempData["WrongPass"] = "نام کاربری و یا کلمه عبور وارد شده صحیح نمی باشد.";
                }
            }


            return View(model);
        }

        [Authorize(Roles = "Customer")]
        [Route("profile")]
        public ActionResult Profile(string tab = "userInfo")
        {
            HomeViewModel result = new HomeViewModel();
            ViewBag.ActiveTab = new[] { "userInfo", "orders", "favorites", "addresses" }.Contains(tab) ? tab : "userInfo";
            return View(result);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(string firstName, string lastName, string email, string birthDate, string gender)
        {
            long id;
            if (!long.TryParse(User.Identity.Name, out id))
                return new HttpUnauthorizedResult();

            var user = _service._user.GetById(id);
            if (user == null || user.SecurityRole != SecurityRole.Customer)
                return new HttpUnauthorizedResult();

            DateTime? birthday = null;
            if (!string.IsNullOrWhiteSpace(birthDate))
            {
                var match = Regex.Match(PersianToEnglish(birthDate.Trim()), @"^([0-9]{4})/([0-9]{1,2})/([0-9]{1,2})$");
                if (match.Success)
                {
                    try
                    {
                        birthday = new System.Globalization.PersianCalendar().ToDateTime(
                            int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value),
                            int.Parse(match.Groups[3].Value), 0, 0, 0, 0);
                    }
                    catch (ArgumentOutOfRangeException) { }
                }
                if (!birthday.HasValue || birthday.Value > DateTime.Today)
                {
                    TempData["ProfileStatus"] = "تاریخ تولد واردشده معتبر نیست.";
                    return RedirectToAction("Profile");
                }
            }

            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = email;
            user.BirthDate = birthday;
            user.IsMale = gender == "male" ? (bool?)true : gender == "female" ? (bool?)false : null;
            var result = _service._user.Update(user);
            TempData["ProfileStatus"] = result.Success ? "اطلاعات کاربری ذخیره شد." : "ذخیره اطلاعات کاربری انجام نشد.";
            return RedirectToAction("Profile");
        }


        public HashSet<string> GetUsersCode()
        {
            var users = _service._user.GetAll().Select(c => c.Code);

            HashSet<string> result = new HashSet<string>();
            foreach (var user in users)
            {
                result.Add(user);
            }

            return result;
        }


        public void CreateUserRegisterRequest(User user)
        {
            UserRegisterRequest userRegisterRequest = new UserRegisterRequest();
            userRegisterRequest.ActivationCode = user.Password;
            userRegisterRequest.IsActive = true;
            userRegisterRequest.IsUsed = false;
            userRegisterRequest.PhoneNumber = user.PhoneNumber;
            userRegisterRequest.Ip = Request.UserHostAddress;
            _service._userRegisterRequest.Add(userRegisterRequest);
        }
        public JsonResult UpdateActivateCode(string UserCellNumber)
        {
            var user = _service._user.FirstOrDefault(u => u.PhoneNumber == UserCellNumber && u.SecurityRole == SecurityRole.Customer);
            user.Password = RandomCode();
            user.LastModifiedDate = DateTime.Now;

            _service._user.Update(user);
            CreateUserRegisterRequest(user);
            _service._smslog.Add(SendSms.SendOtp(user.PhoneNumber, user.Password));
            return Json("success", JsonRequestBehavior.AllowGet);
        }

        public void UseRegisterRequest(User user)
        {
            var userRegisterRequest = _service._userRegisterRequest.FirstOrDefault(u => u.IsUsed == false && u.PhoneNumber == user.PhoneNumber && u.ActivationCode == user.Password);
            if (userRegisterRequest != null)
            {
                userRegisterRequest.IsUsed = true;
                userRegisterRequest.UsingDate = DateTime.Now;
                _service._userRegisterRequest.Update(userRegisterRequest);
            }
        }

        [Authorize(Roles = "Customer")]
        public PartialViewResult UserInfo()
        {
            UserInfoViewModel userInfoViewModel = new UserInfoViewModel();
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            var user = _service._user.GetById(Convert.ToInt64(idString));
            userInfoViewModel.User = user;
            return PartialView("_UserInfoPartial", userInfoViewModel);
        }
        [HttpGet]
        [Authorize(Roles = "Customer")]
        public ActionResult Orders(long? order)
        {
            if (!long.TryParse(User.Identity.Name, out long userId))
                return new HttpUnauthorizedResult();

            var userOrders = _service._order.GetActiveEntites(item => item.UserId == userId, new List<string>());
            var model = new AccountOrdersViewModel();
            if (order.HasValue)
            {
                model.SelectedOrder = userOrders.FirstOrDefault(item => item.Id == order.Value);
                if (model.SelectedOrder != null)
                    model.OrderDetails = GetActiveOrderDetails(order.Value);
            }
            if (model.SelectedOrder == null)
                model.Orders = userOrders.OrderByDescending(item => item.CreationDate).ThenByDescending(item => item.Id).ToList();

            return PartialView("_OrdersPartial", model);
        }

        private List<OrderDetail> GetActiveOrderDetails(long orderId)
        {
            return _service._orderDetail.GetActiveEntites(detail => detail.OrderId == orderId,
                    new List<string> { "Product.ProductGroup", "Product.Parent.ProductGroup" })
                .OrderBy(detail => detail.Id).ToList();
        }
        [Authorize(Roles = "Customer")]
        public PartialViewResult Favorites()
        {
            FavouritesViewModel favouritesViewModel = new FavouritesViewModel();
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            long userId = Convert.ToInt64(idString);
            var userProductLikes = _service._userProductLike.GetActiveEntites(up => up.UserId == userId).ToList();
            var productIds = userProductLikes.Select(like => like.ProductId).Distinct().ToList();
            favouritesViewModel.Products = _service._product.GetActiveEntites(product => productIds.Contains(product.Id),
                    new List<string> { "Brand" })
                .OrderByDescending(product => product.Id).ToList();
            return PartialView("_FavoritesPartial", favouritesViewModel);
        }
        [Authorize(Roles = "Customer")]
        public PartialViewResult Addresses()
        {
            AddressesViewModel addressesViewModel = new AddressesViewModel();
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            long userId = Convert.ToInt64(idString);
            var addresses = _service._userAddress.GetActiveEntites(a => a.UserId == userId).ToList();
            addressesViewModel.UserAddresses = addresses;
            ViewBag.ProvinceId = new SelectList(_service._province.GetActiveEntites(), "Id", "Title");
            return PartialView("_AddressesPartial", addressesViewModel);
        }
        [Authorize(Roles = "Customer")]
        [Route("Accounts/invite-friends")]
        public PartialViewResult InviteFriends()
        {
            return PartialView("_InviteFriendsPartial");
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult SaveUserInfo(UserInfoFormViewModel viewModel)
        {
            var user = GetAuthorizedUser();
            if (user != null)
            {
                var bithDateString = $"{viewModel.BirthYear}/{viewModel.BirthMonth}/{viewModel.BirthDay}";
                user.FirstName = viewModel.FirstName;
                user.LastName = viewModel.LastName;
                user.Email = viewModel.Email;
                if (viewModel.BirthYear != null && viewModel.BirthMonth != null && viewModel.BirthDay != null)
                {
                    user.BirthDate = Helpers.DateConvertor.ToGregorianDate(bithDateString);
                }
                user.IsMale = viewModel.IsMale;
                user.NationalCode = viewModel.NationalCode;
                _service._user.Update(user);
                return Json("true");
            }
            else
                return Json("userNotFound");
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public ActionResult GetOrdersByStatus(string status)
        {
            AccountOrdersViewModel accountOrdersViewModel = new AccountOrdersViewModel();
            var orders = new List<Models.Entities.Order.Order>();
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            long userId = Convert.ToInt64(idString);
            switch (status)
            {
                case "waitForPayment":
                    orders = orders = _service._order.GetActiveEntites(o => o.UserId == userId && o.OrderStatus == OrderStatus.WaitForPayment).OrderByDescending(c=>c.CreationDate).ToList();
                    break;
                case "inProgress":
                    orders = orders = _service._order.GetActiveEntites(o => o.UserId == userId && o.OrderStatus == OrderStatus.InProgress).OrderByDescending(c => c.CreationDate).ToList();
                    break;
                case "readyToSend":
                    orders = orders = _service._order.GetActiveEntites(o => o.UserId == userId && o.OrderStatus == OrderStatus.ReadyToSend).OrderByDescending(c => c.CreationDate).ToList();
                    break;
                case "sent":
                    orders = orders = _service._order.GetActiveEntites(o => o.UserId == userId && o.OrderStatus == OrderStatus.Sent).OrderByDescending(c => c.CreationDate).ToList();
                    break;
            }
            accountOrdersViewModel.Orders = orders;

            return PartialView("_OrderListPartial", accountOrdersViewModel);
        }
        [HttpGet]
        [Authorize(Roles = "Customer")]
        public ActionResult GetOrderDetails(long orderId)
        {
            AccountOrderDetailsViewModel accountOrderDetailsViewModel = new AccountOrderDetailsViewModel();
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            long userId = Convert.ToInt64(idString);
            var order = _service._order.GetById(orderId);
            if (order == null || !order.IsActive || order.IsDeleted || order.UserId != userId)
                return HttpNotFound();
            var orderDetails = GetActiveOrderDetails(orderId);
            accountOrderDetailsViewModel.Order = order;
            accountOrderDetailsViewModel.OrderDetails = orderDetails;

            return PartialView("_OrderDetailsPartial", accountOrderDetailsViewModel);
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteFavouriteProduct(long productId)
        {
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
            long userId = Convert.ToInt64(idString);
            var userProductLike = _service._userProductLike.FirstOrDefault(p => p.IsActive && p.UserId == userId && p.ProductId == productId);
            return Json(userProductLike == null || _service._userProductLike.Delete(userProductLike).Success ? "true" : "false");
        }
        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAddress(long addressId)
        {
            var address = _service._userAddress.GetById(addressId);
            if (address == null || address.IsDeleted || address.UserId.ToString() != User.Identity.Name)
                return HttpNotFound();
            return Json(_service._userAddress.Delete(address).Success ? "true" : "false");
        }


        [HttpGet]
        [Authorize(Roles = "Customer")]
        public ActionResult GetAddress(long id)
        {
            var address = _service._userAddress.GetById(id);
            if (address == null || !address.IsActive || address.IsDeleted || address.UserId.ToString() != User.Identity.Name)
                return HttpNotFound();
            AddressesViewModel addressesViewModel = new AddressesViewModel();
            addressesViewModel.Title = address.Title;
            addressesViewModel.Address = address.Address;
            addressesViewModel.PhoneNumber = address.PhoneNumber;
            addressesViewModel.PostalCode = address.PostalCode;
            addressesViewModel.ProvinceId = address.City.ProvinceId;
            addressesViewModel.UserFullName = address.User.FullName;
            addressesViewModel.CityId = address.CityId;
            addressesViewModel.Id = address.Id;
            return Json(addressesViewModel, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetCities(int provinceId)
        {
            var cities = _service._city
                .GetActiveEntites(c => c.ProvinceId == provinceId)
                .Select(c => new { Id = c.Id, Title = c.Title })
                .ToList();

            return Json(cities, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAddress(AddressesViewModel model)
        {
            if (ModelState.IsValid && !string.IsNullOrWhiteSpace(model.Title) && !string.IsNullOrWhiteSpace(model.Address)
                && _service._city.GetActiveEntites(city => city.Id == model.CityId && city.ProvinceId == model.ProvinceId).Any())
            {
                var address = model.Id == 0 ? new UserAddress() : _service._userAddress.GetById(model.Id);
                if (address == null || (model.Id != 0 && (address.IsDeleted || address.UserId.ToString() != User.Identity.Name)))
                    return HttpNotFound();
                address.Title = model.Title;
                address.PostalCode = model.PostalCode;
                address.PhoneNumber = model.PhoneNumber;
                address.CityId = model.CityId;
                address.Address = model.Address;
                address.IsActive = true;
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                long userId = Convert.ToInt64(idString);
                address.UserId = userId;
                var result = model.Id == 0 ? _service._userAddress.Add(address) : _service._userAddress.Update(address);
                if (!result.Success)
                    return Json(new { success = false });
                var user = _service._user.GetById(userId);
                AddressesViewModel addressesViewModel = new AddressesViewModel();
                addressesViewModel.Title = address.Title;
                addressesViewModel.Address = address.Address;
                addressesViewModel.PhoneNumber = address.PhoneNumber;
                addressesViewModel.PostalCode = address.PostalCode;
                addressesViewModel.UserFullName = user.FullName;
                addressesViewModel.CityId = address.CityId;

                addressesViewModel.Id = address.Id;
                return Json(new { success = true, addressesViewModel });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult AddToCart(long productId, int quantity)
        {
            var product = _service._product.GetById(productId);
            if (product != null)
            {
                if (product.Quantity >= Convert.ToInt32(quantity))
                {
                    string updatedCookie = UpdateCookieQuantity(product.Id.ToString(), quantity);
                    if (updatedCookie == "invalid")
                        return Json("noStock");
                    return Json("true");
                }
                else
                {
                    return Json("noStock");
                }
            }
            else
            {
                return Json("invalid");
            }
        }
        private string UpdateCookieQuantity(string productId, int quantityToAdd)
        {
            HttpCookie existingCookie = HttpContext.Request.Cookies["basket-podkala"];
            string updatedValue = "";
            bool productExists = false;

            if (existingCookie != null)
            {
                var cookieItems = existingCookie.Value.Split('/');
                for (int i = 0; i < cookieItems.Length - 1; i++)
                {
                    string[] item = cookieItems[i].Split('^');
                    if (item[0] == productId)
                    {
                        int existingQuantity = int.Parse(item[1]);
                        var product = _service._product.GetById(Convert.ToInt64(productId));
                        if (product.Quantity < existingQuantity + quantityToAdd)
                            return "invalid";
                        item[1] = (existingQuantity + quantityToAdd).ToString();
                        productExists = true;
                    }
                    updatedValue += item[0] + "^" + item[1] + "/";
                }
            }

            if (!productExists)
            {
                updatedValue += productId + "^" + quantityToAdd + "/";
            }

            var cookie = new HttpCookie("basket-podkala")
            {
                Name = "basket-podkala",
                Value = updatedValue,
                Expires = DateTime.Now.AddDays(1),

                Secure = false,                        // ❗ سبد خرید نباید Secure باشد
                HttpOnly = false,

                // بهتر از None → هم در WebView بهتر کار می‌کند هم روی IIS قدیمی
                SameSite = (SameSiteMode)(-1)
            };

            HttpContext.Response.Cookies.Add(cookie);

            return cookie.Value;
        }
    }
}
