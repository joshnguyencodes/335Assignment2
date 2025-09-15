using Microsoft.AspNetCore.Mvc;
using Data;
using Models;
using Microsoft.AspNetCore.Authorization;
using Dtos;
using Helper;
using System.Text.RegularExpressions;

[Route("webapi")]
[ApiController]

public class A2Controller : Controller
{
    private readonly IA2Repo _repository;

    public A2Controller(IA2Repo repository)
    {
        _repository = repository;
    }

    [HttpPost("Register")]
    public ActionResult<String> Register(User user)
    {
        string result = _repository.AddUser(user);
        return Ok(result);
    }

    [HttpPost("StaffRegister")]
    public ActionResult<String> StaffRegister(Staff staff)
    {
        string result = _repository.AddStaff(staff);
        return Ok(result);
    }


    [Authorize(AuthenticationSchemes = "UserAuth")]
    [Authorize(Policy = "UserOnly")]
    [HttpGet("Donation")]
    public ActionResult<DonationCert> Donation(int amount)
    {
        if (amount > 0)
        {
            var userName = User.Identity.Name;
            DonationCert cert = new DonationCert
            {
                UserName = userName,
                Amount = amount
            };
            return Ok(cert);
        }
        else
        {
            return BadRequest("Amount must be a positive number");
        }
    }

    [Authorize(AuthenticationSchemes = "UserAuth")]
    [Authorize(Policy = "StaffOnly")]
    [HttpPost("AddEvent")]
    public ActionResult<String> AddEvent(EventInput eventInput)
    {
        string pattern = @"^\d{8}T\d{6}Z$";
        bool startValid = Regex.IsMatch(eventInput.Start, pattern);
        bool endValid = Regex.IsMatch(eventInput.End, pattern);
        if (!startValid && !endValid)
        {
            return BadRequest("The format of Start and End should be yyyyMMddTHHmmssZ.");
        }
        else if (!startValid)
        {
            return BadRequest("The format of Start should be yyyyMMddTHHmmssZ.");
        }
        else if (!endValid)
        {
            return BadRequest("The format of End should be yyyyMMddTHHmmssZ.");
        }
        else
        {
            Event newEvent = new Event
            {
                Start = eventInput.Start,
                End = eventInput.End,
                Summary = eventInput.Summary,
                Description = eventInput.Description,
                Location = eventInput.Location
            };
            string result = _repository.AddEvent(newEvent);
            return Ok(result);
        }

    }

    [Authorize(AuthenticationSchemes = "UserAuth")]
    [Authorize(Policy = "StaffOnly")]
    [HttpGet("EventCount")]
    public ActionResult<int> EventCount()
    {
        int count = _repository.EventCount();
        return Ok(count);
    }

    [Authorize(AuthenticationSchemes = "UserAuth")]
    [Authorize(Policy = "StaffOnly")]
    [HttpGet("Event")]
    public ActionResult Event(int id)
    {
        Event retrievedEvent = _repository.GetEventById(id);
        if (retrievedEvent != null)
        {
            var prodId = "mugn737";
            string iCalendarEvent = CalendarOutputFormatter.FormatAsICalendar(retrievedEvent, prodId);
            return Content(iCalendarEvent, "text/calendar; charset=utf-8");
        }
        else
        {
            return BadRequest($"Event {id} does not exist");
        }
    }

}