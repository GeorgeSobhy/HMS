using FluentValidation;
using HMS.Models.Requests.CreateRequests;

namespace HMS.Services.Validators;

public sealed class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(request => request.RoomId)
            .NotEmpty()
            .WithMessage("RoomId is required.");

        RuleFor(request => request.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must be 200 characters or fewer.");

        RuleFor(request => request.EndDateTime)
            .GreaterThan(request => request.StartDateTime)
            .WithMessage("EndDateTime must be after StartDateTime.");

        RuleFor(request => request.StartDateTime)
            .Must(startDateTime => startDateTime >= DateTime.Now)
            .WithMessage("A booking cannot be made in the past.");

        RuleFor(request => request.StartDateTime)
            .Must(startDateTime => startDateTime.Date == DateTime.Today)
            .WithMessage("This feature is not supported right now, please contact it admin to activate");

        RuleFor(request => request.EndDateTime)
            .Must((request, endDateTime) => request.StartDateTime.Date == endDateTime.Date)
            .WithMessage("This feature is not supported right now, please contact it admin to activate");

        RuleFor(request => request.StartDateTime)
            .Must(startDateTime => startDateTime.TimeOfDay >= TimeSpan.FromHours(8))
            .WithMessage("Bookings must be within working hours, 08:00 to 20:00.");

        RuleFor(request => request.EndDateTime)
            .Must(endDateTime => endDateTime.TimeOfDay <= TimeSpan.FromHours(20))
            .WithMessage("Bookings must be within working hours, 08:00 to 20:00.");

        RuleFor(request => request.EndDateTime)
            .Must((request, endDateTime) =>
                endDateTime - request.StartDateTime <= TimeSpan.FromHours(4))
            .WithMessage("A booking cannot be longer than 4 hours.");
    }
}
