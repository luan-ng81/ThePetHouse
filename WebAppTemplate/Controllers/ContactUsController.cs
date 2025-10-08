using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using WebAppTemplate.Models;
using WebAppTemplate.ViewModels;

namespace ThePetHouse.Controllers
{
    public class ContactUsController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index()
        {
            var model = new ContactUsSubmissionVM();
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(ContactUsSubmissionVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using (var db = new ApplicationDbContext())
                {
                    var contactSubmission = new ContactUsModel
                    {
                        FullName = model.FullName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        Subject = model.Subject,
                        Message = model.Message,
                        SubmittedDate = DateTime.UtcNow,
                        IsResolved = false
                    };

                    if (User.Identity.IsAuthenticated)
                    {
                        var userId = User.Identity.Name;
                        var petOwner = db.PetOwnerModels.FirstOrDefault(p => p.Email == userId);
                        if (petOwner != null)
                        {
                            contactSubmission.PetOwnerID = petOwner.PetOwnerID;
                        }
                    }

                    db.ContactUsModels.Add(contactSubmission);
                    await db.SaveChangesAsync();
                }

                return RedirectToAction("Success");
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("", "An error occurred while submitting your message. Please try again later.");
                return View(model);
            }
        }

        [AllowAnonymous]
        public ActionResult Success()
        {
            return View();
        }
    }
}
