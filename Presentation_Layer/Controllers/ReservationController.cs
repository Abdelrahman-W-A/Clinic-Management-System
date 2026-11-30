using Application_Layer.Services_Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation_Layer.Controllers
{
    public class ReservationController(IReservationService _reservationService) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var doctors = await _reservationService.GetAllDoctorsInformationAsync(ct);
            if (doctors == null)
                return View();

            var doctorsIdsAndNames = doctors.Select(d => new { d.Id, d.Name });
            return View(doctorsIdsAndNames);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Doctors(CancellationToken ct)
        {
            var doctors = await _reservationService.GetAllDoctorsInformationAsync(ct);
            if (doctors == null)
                return View();

            return View(doctors);
        }


    }
}
