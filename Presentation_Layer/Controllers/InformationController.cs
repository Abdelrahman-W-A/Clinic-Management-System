using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation_Layer.HelperMethods;
using Presentation_Layer.ViewModels;

namespace Presentation_Layer.Controllers
{
    [AllowAnonymous]
    public class InformationController(IClinicService _clinicService, IMapper _mapper) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicAsync(ct) ?? new ClinicDetailsDTO();
            var viewModel = _mapper.Map<ClinicDetailsDTO, ClinicInformationViewModel>(clinic);
            viewModel.RowVersion = Convert.ToBase64String(clinic.RowVersion);

            return View(viewModel);
        }
    }
}
