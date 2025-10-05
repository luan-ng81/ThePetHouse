using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAppTemplate.Models;

namespace ThePetHouse.Controllers
{
    public class PetsController : Controller
    {
        // GET: Pets
        public ActionResult Index()
        {
            ViewBag.Message = "Pets page.";

            return View();
        }

        public ActionResult Create(string name, string breed, int age, string medicalHistory, string
        feedingInstructions)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            if (string.IsNullOrWhiteSpace(name))
            {
                return Content("Error: Pet name is required");
            }

            if (string.IsNullOrWhiteSpace(breed))
            {
                return Content("Error: Pet breed is required");
            }

            if (age < 0)
            {
                return Content("Error: Pet age must be a positive number");
            }

            if (age > 20)
            {
                return Content("Error: Pet age seems unrealistic (must be 20 or less)");
            }

            PetModel petModel = new PetModel();
            petModel.Name = name;
            petModel.Breed = breed;
            petModel.Age = age;
            petModel.MedicalHistory = medicalHistory ?? "None";
            petModel.FeedingInstructions = feedingInstructions ?? "Standard feeding";

            dbContext.PetModels.Add(petModel);

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return Content("Created - Pet ID: " + petModel.PetID);
        }


        public ActionResult Update(Guid petID, string name, string breed, int age, string medicalHistory, string feedingInstructions)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            PetModel petModel = dbContext.PetModels.FirstOrDefault(x => x.PetID == petID);

            if (petModel == null)
            {
                return Content("Pet not found");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return Content("Error: Pet name is required");
            }

            if (string.IsNullOrWhiteSpace(breed))
            {
                return Content("Error: Pet breed is required");
            }

            if (age < 0)
            {
                return Content("Error: Pet age must be a positive number");
            }

            if (age > 20)
            {
                return Content("Error: Pet age seems unrealistic (must be 20 or less)");
            }

            petModel.Name = name;
            petModel.Breed = breed;
            petModel.Age = age;
            petModel.MedicalHistory = medicalHistory ?? "None";
            petModel.FeedingInstructions = feedingInstructions ?? "Standard feeding";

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

        public ActionResult Delete(Guid petID)
        {
            ApplicationDbContext dbContext = new ApplicationDbContext();

            PetModel petModel = dbContext.PetModels.FirstOrDefault(x => x.PetID == petID);

            if (petModel == null)
            {
                return Content("Pet not found");
            }

            List<BookingModel> petBookings = dbContext.BookingModels.Where(x => x.PetID == petID).ToList();
            foreach (BookingModel booking in petBookings)
            {
                dbContext.BookingModels.Remove(booking);
            }

            dbContext.PetModels.Remove(petModel);

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return Content("Deleted pet and " + petBookings.Count + " associated booking(s)");
        }


    }
}