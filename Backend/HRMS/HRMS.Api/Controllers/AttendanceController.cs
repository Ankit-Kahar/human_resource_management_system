using HRMS.Domain.Entities;
using HRMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HRMS.Api.Controllers;

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly AppDbContext _context;

    public AttendanceController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("clock-in")]
    public async Task<IActionResult> ClockIn()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var today = DateTime.UtcNow.Date;

        var existing = await _context.Attendances
            .FirstOrDefaultAsync(a => a.UserId == userId && a.Date == today);

        if (existing != null)
            return BadRequest("Already clocked in today");

        var attendance = new Attendance
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = today,
            ClockInTime = DateTime.UtcNow
        };

        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();

        return Ok(attendance);
    }

    [HttpPost("clock-out")]
    public async Task<IActionResult> ClockOut()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var today = DateTime.UtcNow.Date;

        var attendance = await _context.Attendances
            .FirstOrDefaultAsync(a => a.UserId == userId && a.Date == today);

        if (attendance == null || attendance.ClockOutTime != null)
            return BadRequest("Invalid clock-out");

        attendance.ClockOutTime = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(attendance);
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetTodayStatus()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var today = DateTime.UtcNow.Date;

        var attendance = await _context.Attendances
            .FirstOrDefaultAsync(a => a.UserId == userId && a.Date == today);

        return Ok(attendance);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyAttendance(
    [FromQuery] int? month,
    [FromQuery] int? year)
    {
        var userId = Guid.Parse(User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        var query = _context.Attendances
            .Where(a => a.UserId == userId);

        if (month.HasValue && year.HasValue)
        {
            query = query.Where(a =>
                a.Date.Month == month.Value &&
                a.Date.Year == year.Value);
        }

        var records = await query
            .OrderByDescending(a => a.Date)
            .Select(a => new
            {
                a.Date,
                a.ClockInTime,
                a.ClockOutTime
            })
            .ToListAsync();

        return Ok(records);
    }


    [HttpGet("my/monthly-summary")]
    public async Task<IActionResult> GetMyMonthlySummary(
    [FromQuery] int month,
    [FromQuery] int year)
    {
        var userId = Guid.Parse(User.FindFirstValue(
            System.Security.Claims.ClaimTypes.NameIdentifier)!);

        var records = await _context.Attendances
            .Where(a =>
                a.UserId == userId &&
                a.Date.Month == month &&
                a.Date.Year == year &&
                a.ClockOutTime != null)
            .ToListAsync();

        var totalMinutes = records.Sum(r =>
        {
            TimeSpan duration = (TimeSpan)(r.ClockOutTime!.Value - r.ClockInTime);
            return (int)duration.TotalMinutes;
        });

        var totalHours = totalMinutes / 60;
        var remainingMinutes = totalMinutes % 60;

        return Ok(new
        {
            Month = month,
            Year = year,
            WorkingDays = records.Count,
            TotalHours = $"{totalHours}h {remainingMinutes}m"
        });
    }



}
