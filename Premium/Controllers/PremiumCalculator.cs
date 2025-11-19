using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Premium.Models;

namespace Premium.Controllers
{
    public class PremiumCalculator : Controller
    {
        private IEnumerable<string> GetOccupations() => new[]
        {
            "Cleaner",
            "Doctor",
            "Author",
            "Farmer",
            "Mechanic",
            "Florist",
            "Other"
        };

        [HttpGet]
        public IActionResult Index()
        {
            var model = new PremiumModel
            {
                dob = DateTime.Today
            };
            ViewBag.Occupations = new SelectList(GetOccupations());
            return View(model);
        }

        [HttpPost]       
        public IActionResult Calculate(PremiumModel premiummodel)
        {
            try { 
            ViewBag.Occupations = new SelectList(GetOccupations());

            if (!ModelState.IsValid)
            {
               return View("Index");
            }

                var today = DateTime.Today;
                var years = today.Year - premiummodel.dob.Year;
                if (premiummodel.dob > today.AddYears(-years))
                {
                   years--;
                }
                var ageOnNextBirthday = years + 1;
                premiummodel.age = ageOnNextBirthday;

                var occupationRatingFactor = premiummodel.usual_occupation switch
            {
                "Cleaner" => 11.50,
                "Doctor" => 1.5,
                "Author" => 2.25,
                "Farmer" => 31.75,
                "Mechanic" => 31.75,
                "Florist" => 11.50,
                "Other" => 31.75
            };


            double deathSum = (premiummodel.death_sum_insured* occupationRatingFactor*premiummodel.age)/1000*12;

            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { premium = deathSum });
            }
            
            ViewBag.Result = $"Calculated premium: {deathSum}";
           
            return View("Index");
            }
            catch(Exception ex)
            {
                Console.Error.WriteLine($"Error in Calculate: {ex}");

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    Response.StatusCode = 500;
                    return Json(new { error = "An error occurred while calculating the premium." });
                }

                ModelState.AddModelError(string.Empty, "An unexpected error occurred while calculating the premium.");
                return View("Index", premiummodel);

            }
        }
    }
}
