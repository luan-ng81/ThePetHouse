using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAppTemplate.Models;

namespace ThePetHouse.Controllers
{
    public class BookingsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Bookings page.";

            return View();
        }

        public ActionResult Create(Guid petOwnerID, Guid petID, decimal price, DateTime bookingStartTime, DateTime bookingEndTime, BookingStatus status)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            PetModel pet = dbContext.PetModels.FirstOrDefault(x => x.PetID == petID);
            if (pet == null)
            {
                return Content("Error: Pet does not exist. A booking cannot be added without a pet.");
            }

            PetOwnerModel petOwner = dbContext.PetOwnerModels.FirstOrDefault(x => x.PetOwnerID == petOwnerID);
            if (petOwner == null)
            {
                return Content("Error: Pet owner does not exist");
            }

            if (bookingStartTime >= bookingEndTime)
            {
                return Content("Error: Booking start date must come before end date");
            }

            if (bookingStartTime < DateTime.UtcNow)
            {
                return Content("Error: Booking start date cannot be in the past");
            }

            if (price <= 0)
            {
                return Content("Error: Price must be greater than zero");
            }

            TimeSpan duration = bookingEndTime - bookingStartTime;
            if (duration.TotalHours < 24)
            {
                return Content("Error: Booking must be at least 1 day (24 hours)");
            }

            bool hasOverlap = dbContext.BookingModels.Any(x =>
                x.PetID == petID &&
                x.Status != BookingStatus.CANCELLED &&
                ((bookingStartTime >= x.BookingStartTime && bookingStartTime < x.BookingEndTime) ||
                 (bookingEndTime > x.BookingStartTime && bookingEndTime <= x.BookingEndTime) ||
                 (bookingStartTime <= x.BookingStartTime && bookingEndTime >= x.BookingEndTime))
            );

            if (hasOverlap)
            {
                return Content("Error: This pet already has a booking during this time period");
            }

            BookingModel bookingModel = new BookingModel();
            bookingModel.PetOwnerID = petOwnerID;
            bookingModel.PetID = petID;
            bookingModel.Price = price;
            bookingModel.BookingStartTime = bookingStartTime;
            bookingModel.BookingEndTime = bookingEndTime;
            bookingModel.Status = status;
            bookingModel.Payments = new List<PaymentModel>();

            dbContext.BookingModels.Add(bookingModel);

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return Content("Created - Booking ID: " + bookingModel.BookingID);
        }

        public ActionResult Update(Guid bookingID, Guid petOwnerID, Guid petID, decimal price, DateTime bookingStartTime, DateTime bookingEndTime, DateTime? checkedIn, DateTime? checkedOut, BookingStatus status)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            BookingModel bookingModel = dbContext.BookingModels.FirstOrDefault(x => x.BookingID == bookingID);

            if (bookingModel == null)
            {
                return Content("Booking not found");
            }

            PetModel pet = dbContext.PetModels.FirstOrDefault(x => x.PetID == petID);
            if (pet == null)
            {
                return Content("Error: Pet does not exist. A booking cannot exist without a pet.");
            }

            PetOwnerModel petOwner = dbContext.PetOwnerModels.FirstOrDefault(x => x.PetOwnerID == petOwnerID);
            if (petOwner == null)
            {
                return Content("Error: Pet owner does not exist");
            }

            if (bookingStartTime >= bookingEndTime)
            {
                return Content("Error: Booking start date must come before end date");
            }

            if (price <= 0)
            {
                return Content("Error: Price must be greater than zero");
            }

            if (checkedIn.HasValue && checkedIn.Value < bookingStartTime)
            {
                return Content("Error: Check-in time cannot be before booking start time");
            }

            if (checkedOut.HasValue && checkedOut.Value > bookingEndTime)
            {
                return Content("Error: Check-out time cannot be after booking end time");
            }

            if (checkedIn.HasValue && checkedOut.HasValue && checkedIn.Value >= checkedOut.Value)
            {
                return Content("Error: Check-in time must be before check-out time");
            }

            if (status == BookingStatus.CHECKED_IN && !checkedIn.HasValue)
            {
                return Content("Error: Cannot set status to CHECKED_IN without a check-in time");
            }

            if (status == BookingStatus.COMPLETED && !checkedOut.HasValue)
            {
                return Content("Error: Cannot set status to COMPLETED without a check-out time");
            }

            bool hasOverlap = dbContext.BookingModels.Any(x =>
                x.PetID == petID &&
                x.BookingID != bookingID &&
                x.Status != BookingStatus.CANCELLED &&
                ((bookingStartTime >= x.BookingStartTime && bookingStartTime < x.BookingEndTime) ||
                 (bookingEndTime > x.BookingStartTime && bookingEndTime <= x.BookingEndTime) ||
                 (bookingStartTime <= x.BookingStartTime && bookingEndTime >= x.BookingEndTime))
            );

            if (hasOverlap)
            {
                return Content("Error: This pet already has a booking during this time period");
            }

            bookingModel.PetOwnerID = petOwnerID;
            bookingModel.PetID = petID;
            bookingModel.Price = price;
            bookingModel.BookingStartTime = bookingStartTime;
            bookingModel.BookingEndTime = bookingEndTime;
            bookingModel.CheckedIn = checkedIn;
            bookingModel.CheckedOut = checkedOut;
            bookingModel.Status = status;

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return Content("Updated");
        }

        public ActionResult Delete(Guid bookingID)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            BookingModel bookingModel = dbContext.BookingModels.FirstOrDefault(x => x.BookingID == bookingID);

            if (bookingModel == null)
            {
                return Content("Booking not found");
            }

            dbContext.BookingModels.Remove(bookingModel);

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return Content("Deleted");
        }
    }
}