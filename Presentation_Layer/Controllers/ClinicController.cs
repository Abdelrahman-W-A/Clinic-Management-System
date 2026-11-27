using Application_Layer.DTOs.ClinicDTOs;
using Application_Layer.Services_Contracts;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Presentation_Layer.ViewModels;

namespace Presentation_Layer.Controllers
{
    public class ClinicController(IClinicService _clinicService, IMapper _mapper) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index([FromRoute] int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id, ct) ?? new ClinicDetailsDTO();
            var viewModel = _mapper.Map<ClinicDetailsDTO, ClinicInformationViewModel>(clinic);
            return View(viewModel);
        }

        

    }
}
