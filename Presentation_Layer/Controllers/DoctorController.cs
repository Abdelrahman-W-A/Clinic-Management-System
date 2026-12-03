using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation_Layer.HelperMethods;

namespace Presentation_Layer.Controllers
{
    [Authorize]
    public class DoctorController(IDoctorService _doctorService, ImageService _imageService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var doctors = (await _doctorService.GetAllDoctorsAsync(ct));

            if (doctors == null)
            {
                return View();
            }

            var sortedDoctors = doctors.OrderByDescending(d => d.Status).ToList();
            return View(sortedDoctors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateDoctorDTO createDoctorDTO, [FromQuery] int clinicId, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong Try Again.";
                return View(createDoctorDTO);
            }

            createDoctorDTO.PictureUrl = await _imageService.UploadAsync(
                                                    createDoctorDTO.Image,
                                                    "Doctors"
                                                );

            createDoctorDTO.ClinicId = clinicId;
            var result = await _doctorService.CreateDoctorAsync(createDoctorDTO, ct);
            if (result == true)
            {
                TempData["SuccessMessage"] = "Doctor Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Something Went Wrong Try Again.";
                return View(createDoctorDTO);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _doctorService.DeleteDoctorAsync(
                id, ct
            );

            if (result)
                TempData["SuccessMessage"] = "Doctor Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Failed to Delete Doctor.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);

            if (doctor == null)
            {
                TempData["ErrorMessage"] = "Failed to Find that Doctor.";
                return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetDoctorForUpdateAsync(id, ct);

            if (doctor == null)
            {
                TempData["ErrorMessage"] = "Failed to Find that Doctor.";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateDoctorDTO updateDoctorDTO,
            CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(updateDoctorDTO);

                // Upload a new image only if the user selected one.
                if (updateDoctorDTO.Image != null)
                {
                    updateDoctorDTO.PictureUrl = await _imageService.UploadAsync(
                        updateDoctorDTO.Image,
                        "Doctors");
                }

                var result = await _doctorService.UpdateDoctorAsync(
                    id,
                    updateDoctorDTO,
                    ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Doctor Updated Successfully.";
                    return RedirectToAction(nameof(Index), new { id = 2 });
                }

                TempData["ErrorMessage"] = "Failed to Update Doctor.";
                return View(updateDoctorDTO);
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] =
        "This doctor was modified by another user. Please reload the page and try again.";

                return RedirectToAction(nameof(Index));
            }

        }
    }
}