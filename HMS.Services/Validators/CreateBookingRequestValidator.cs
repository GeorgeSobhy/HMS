using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using HMS.Models.Requests.CreateRequests;


namespace HMS.Services.Validators
{

    public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
    {


        public CreateBookingRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(request => request.RoomId)
            .NotEmpty()
            .WithMessage("RoomId is required.");

            RuleFor(request => request.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title must be 200 characters or fewer.");

            RuleFor(request => request.BookedBy)
                .NotEmpty()
                .WithMessage("BookedBy is required.")
                .MaximumLength(200)
                .WithMessage("BookedBy must be 200 characters or fewer.");

            RuleFor(request => request.EndTime)
                .GreaterThan(request => request.StartTime)
                .WithMessage("EndTime must be after StartTime.");

            RuleFor(request => request.StartTime)
                .Must(startTime => startTime >= DateTime.Now)
                .WithMessage("A booking cannot be made in the past.");

            RuleFor(request => request.EndTime)
                .Must((request, endTime) => request.StartTime.Date == endTime.Date)
                .WithMessage("A booking must start and end on the same day.");

            RuleFor(request => request.StartTime)
                .Must(startTime => startTime.TimeOfDay >= TimeSpan.FromHours(8))
                .WithMessage("Bookings must be within working hours, 08:00 to 20:00.");

            RuleFor(request => request.EndTime)
                .Must(endTime => endTime.TimeOfDay <= TimeSpan.FromHours(20))
                .WithMessage("Bookings must be within working hours, 08:00 to 20:00.");

            RuleFor(request => request.EndTime)
                .Must((request, endTime) => endTime - request.StartTime <= TimeSpan.FromHours(4))
                .WithMessage("A booking cannot be longer than 4 hours.");

            //RuleFor(x => x.Image)
            //    .Cascade(CascadeMode.Stop)
            //    .NotNull()
            //    .Must(BeValidImage)
            //    .WithMessage("Image must be a JPG, JPEG, PNG, or WEBP file.")
            //    .Must(x => x.Length > 0)
            //    .WithMessage("Image cannot be empty.")
            //    .Must(x => x.Length <= 5 * 1024 * 1024)
            //    .WithMessage("Image size must not exceed 5 MB.");

        }

        //private static bool BeValidImage(IFormFile file)
        //{
        //    if (file == null)
        //        return false;

        //    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        //    return HMS.Settings.FileExtensions.ImageAllowedExtensions.Contains(extension);
        //}
    }
}
