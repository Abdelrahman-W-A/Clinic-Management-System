using Application_Layer.DTOs.ReservationDTOs;
using Application_Layer.Services_Contracts;
using Application_Layer.Services_Implementations;
using Domain_Layer.Common;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation_Layer.Controllers
{
    public class ReservationController(IReservationService _reservationService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var reservations = (await _reservationService.GetAllReservationsAsync(ct)).Where(r => !r.IsCancelled);
            reservations = reservations.OrderByDescending(r => r.AppointmentDate).ThenByDescending(r => r.StartTime);
            if (reservations == null)
                return View();

            return View(reservations);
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

        public async Task<IActionResult> CreateReservation(CancellationToken ct)
        {
            var patients = await _reservationService.GetPatientForReservationAsync(ct);
            var doctors = await _reservationService.GetDoctorForReservationAsync(ct);

            ViewBag.Patients = new SelectList(patients, "Id", "Name");
            ViewBag.Doctors = new SelectList(doctors, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(ReservationDTO reservationDto, CancellationToken ct)
        {
            var patients = await _reservationService.GetPatientForReservationAsync(ct);
            var doctors = await _reservationService.GetDoctorForReservationAsync(ct);

            ViewBag.Patients = new SelectList(patients, "Id", "Name");
            ViewBag.Doctors = new SelectList(doctors, "Id", "Name");

            if (!ModelState.IsValid)
            {
                ViewBag.Patients = new SelectList(patients, "Id", "Name");
                ViewBag.Doctors = new SelectList(doctors, "Id", "Name");
                TempData["ErrorMessage"] = "Please fill in all required fields.";
                return View(reservationDto);
            }

            var result = await _reservationService.CreateReservationAsync(reservationDto, ct);
            if (!result)
            {
                ViewBag.Patients = new SelectList(patients, "Id", "Name");
                ViewBag.Doctors = new SelectList(doctors, "Id", "Name");

                TempData["ErrorMessage"] = "Failed to create reservation.";
                return View(reservationDto);
            }

            TempData["SuccessMessage"] = "Reservation created successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableTimeSlots(
                int doctorId,
                DateOnly appointmentDate,
                CancellationToken ct)
        {
            if (doctorId <= 0)
                return BadRequest("Invalid doctor.");

            if (appointmentDate == default)
                return BadRequest("Invalid appointment date.");

            var slots = await _reservationService.GetAvailableTimeSlotsAsync(
                doctorId,
                appointmentDate,
                ct);

            var result = slots.Select(s => new
            {
                startTime = s.StartTime.ToString("HH:mm"),
                endTime = s.EndTime.ToString("HH:mm")
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> EditReservation(int id, CancellationToken ct)
        {
            if (id <= 0)
                return RedirectToAction("Index");

            var reservation = (await _reservationService
                .GetAllReservationsAsync(ct))
                ?.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found.";
                return RedirectToAction("Index");
            }

            // Prevent editing completed or running reservations.
            if (reservation.Status == ReservationStatus.Running ||
                reservation.Status == ReservationStatus.Completed)
            {
                TempData["ErrorMessage"] =
                    "You cannot edit a running or completed reservation.";

                return RedirectToAction("Index");
            }

            var patient = (await _reservationService
                .GetPatientForReservationAsync(ct))
                ?.FirstOrDefault(p => p.Id == reservation.PatientId);

            var doctor = (await _reservationService
                .GetDoctorForReservationAsync(ct))
                ?.FirstOrDefault(d => d.Id == reservation.DoctorId);

            if (patient == null || doctor == null)
            {
                TempData["ErrorMessage"] = "Patient or Doctor not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Patient = patient;
            ViewBag.Doctor = doctor;

            var reservationDto = new ReservationDTO
            {
                Id = reservation.Id,
                PatientId = reservation.PatientId,
                DoctorId = reservation.DoctorId,
                AppointmentDate = reservation.AppointmentDate,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                Notes = reservation.Notes
            };

            return View(reservationDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditReservation(ReservationDTO reservationDto, CancellationToken ct)
        {
            var patient = (await _reservationService
                .GetPatientForReservationAsync(ct))
                ?.FirstOrDefault(p => p.Id == reservationDto.PatientId);

            var doctor = (await _reservationService
                .GetDoctorForReservationAsync(ct))
                ?.FirstOrDefault(d => d.Id == reservationDto.DoctorId);
            if (!ModelState.IsValid)
            {
                ViewBag.Patient = patient;
                ViewBag.Doctor = doctor;
                TempData["ErrorMessage"] = "Please fill in all required fields.";
                return View(reservationDto);
            }
            var result = await _reservationService.UpdateReservationAsync(reservationDto, ct);
            if (!result)
            {

                ViewBag.Patient = patient;
                ViewBag.Doctor = doctor;
                TempData["ErrorMessage"] = "Failed to update reservation.";
                return View(reservationDto);
            }
            TempData["SuccessMessage"] = "Reservation updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReservation(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid reservation ID.";
                return RedirectToAction("Index");
            }
            var result = await _reservationService.DeleteReservationAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to Cancel reservation.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Reservation cancelled successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CancelledReservations(CancellationToken ct)
        {
            var cancelledReservations = (await _reservationService.GetAllReservationsAsync(ct)).Where(r => r.IsCancelled);

            if (cancelledReservations == null)
                return View();

            return View(cancelledReservations);
        }
    }
}