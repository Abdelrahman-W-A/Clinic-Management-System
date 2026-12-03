using Application_Layer.DTOs.PatientDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit.Tnef;
using Presentation_Layer.HelperMethods;
using Presentation_Layer.ViewModels.PatientViewModel;

namespace Presentation_Layer.Controllers
{
    public class PatientController(IPatientService _patientService, ImageService _imageService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var patients = await _patientService.GetAllPatientAsync(ct);

            if (patients == null)
            {
                View();
            }

            return View(patients);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientViewModel viewModel, CancellationToken ct)
        {

            if (viewModel.Photo != null)
            {
                var allowedExtensions = new[] { ".png", ".jpg", ".jpeg" };

                var extension = Path.GetExtension(viewModel.Photo.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    TempData["ErrorMessage"] = "Only PNG and SVG images are allowed.";
                    return View(viewModel);
                }

                if (viewModel.Photo.Length > 5 * 1024 * 1024)
                {
                    TempData["ErrorMessage"] = "The maximum file size is 5 MB.";
                    return View(viewModel);
                }
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong.";
                return View(viewModel);
            }

            var logoUrl = viewModel.PhotoUrl;

            if (viewModel.Photo != null)
            {
                logoUrl = await _imageService.UploadAsync(
                    viewModel.Photo,
                    "Patients"
                );
            }

            var patientDTO = new CreatePatientDTO
            {
                PhotoUrl = logoUrl,
                Name = viewModel.Name,
                BirthDate = viewModel.BirthDate,
                PhoneNumber = viewModel.PhoneNumber,
                Email = viewModel.Email,
                ClinicJoiningDate = viewModel.ClinicJoiningDate,
                Gender = viewModel.Gender
            };


            if (!await _patientService.CreatePatientAsync(patientDTO, ct))
            {
                TempData["ErrorMessage"] = "Something Went Wrong.";
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Patient Created Successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var patientDTO = await _patientService.GetPatientByIdAsync(id, ct);

            if (patientDTO == null)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                return RedirectToAction(nameof(Index));
            }

            var updatePatientViewModel = new UpdatePatientViewModel
            {
                Id = patientDTO?.Id ?? 0,
                PhotoUrl = patientDTO?.PhotoUrl,
                Name = patientDTO?.Name ?? string.Empty,
                BirthDate = patientDTO?.BirthDate ?? default,
                PhoneNumber = patientDTO?.PhoneNumber ?? string.Empty,
                Email = patientDTO?.Email ?? string.Empty,
                ClinicJoiningDate = patientDTO?.ClinicJoiningDate ?? default,
                RowVersion = Convert.ToBase64String(patientDTO?.RowVersion!),
                Gender = patientDTO?.Gender ?? 0
            };

            return View(updatePatientViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdatePatientViewModel viewModel, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Something Went Wrong.";
                    return View(viewModel);
                }
                var logoUrl = viewModel.PhotoUrl;
                if (viewModel.Photo != null)
                {
                    logoUrl = await _imageService.UploadAsync(
                        viewModel.Photo,
                        "Patients"
                    );
                }
                var updatePatientDTO = new UpdatePatientDTO
                {
                    PhotoUrl = logoUrl,
                    Name = viewModel.Name,
                    BirthDate = viewModel.BirthDate,
                    PhoneNumber = viewModel.PhoneNumber,
                    Email = viewModel.Email,
                    ClinicJoiningDate = viewModel.ClinicJoiningDate,
                    RowVersion = Convert.FromBase64String(viewModel.RowVersion),
                    Gender = viewModel.Gender
                };
                if (!await _patientService.UpdatePatientAsync(viewModel.Id, updatePatientDTO, ct))
                {
                    TempData["ErrorMessage"] = "Something Went Wrong.";
                    return View(viewModel);
                }
                TempData["SuccessMessage"] = "Patient Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] =
                                            "This Patient was modified by another user. Please reload the page and try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (!await _patientService.DeletePatientAsync(id, ct))
            {
                TempData["ErrorMessage"] = "Something Went Wrong.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Patient Deleted Successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}
