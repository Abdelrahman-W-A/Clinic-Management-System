using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.DTOs.DoctorDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Presentation_Layer.HelperMethods;
using Presentation_Layer.ViewModels;
using System.Numerics;

namespace Presentation_Layer.Controllers
{
    public class ClinicController(IClinicService _clinicService, IMapper _mapper, ImageService _imageService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicAsync(ct) ?? new ClinicDetailsDTO();
            var viewModel = _mapper.Map<ClinicDetailsDTO, ClinicInformationViewModel>(clinic);
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Update(CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicAsync(ct) ?? new ClinicDetailsDTO();
            var viewModel = _mapper.Map<ClinicDetailsDTO, ClinicInformationViewModel>(clinic);
            viewModel.RowVersion = Convert.ToBase64String(clinic.RowVersion);
            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> Update(
            ClinicInformationViewModel viewModel,
            CancellationToken ct)
        {
            try
            {
                // 1. Validate uploaded logo
                if (viewModel.Logo != null)
                {
                    var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".svg" };

                    var extension = Path.GetExtension(viewModel.Logo.FileName)
                        .ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError(
                            nameof(viewModel.Logo),
                            "Only PNG and SVG images are allowed."
                        );
                    }

                    if (viewModel.Logo.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError(
                            nameof(viewModel.Logo),
                            "The maximum file size is 5 MB."
                        );
                    }
                }

                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Something Went Wrong.";
                    return View(viewModel);
                }

                // 3. Keep the existing logo if no new logo is uploaded
                var logoUrl = viewModel.LogoUrl;

                // 4. Upload the new logo only once
                if (viewModel.Logo != null)
                {
                    logoUrl = await _imageService.UploadAsync(
                        viewModel.Logo,
                        "Clinics"
                    );
                }

                // 5. Map ViewModel to DTO
                var updatedDTO = new ClinicCreateOrUpdateDTO
                {
                    Name = viewModel.Name,
                    LogoUrl = logoUrl,
                    About = viewModel.About,
                    IsClosed = viewModel.IsClosed,
                    Address = viewModel.Address,
                    PhoneNumber = viewModel.PhoneNumber,
                    Email = viewModel.Email ?? "",
                    RowVersion = Convert.FromBase64String(viewModel.RowVersion),
                    ClinicWorkingHours = viewModel.WorkingHours?
                        .Select(w => new ClinicWorkingHours
                        {
                            DayOfWeek = w.DayOfWeek,
                            OpenTime = w.OpenTime,
                            CloseTime = w.CloseTime,
                            CreatedAt = DateTime.Now,
                            CreatedBy = 1,
                            IsDeleted = false
                        })
                        .ToList() ?? new List<ClinicWorkingHours>()
                };

                foreach (var clinicWorkinghours in updatedDTO.ClinicWorkingHours)
                {
                    clinicWorkinghours.ClinicId = await _clinicService.GetClinicIdAsync();
                }

                // 6. Update clinic
                var result = await _clinicService.UpdateClinicAsync(
                    updatedDTO,
                    ct
                );

                if (result)
                {
                    TempData["SuccessMessage"] =
                        "Clinic Is Updated Successfully.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Something Went Wrong.";

                return View(viewModel);
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] =
        "This Clinic was modified by another user. Please reload the page and try again.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}

