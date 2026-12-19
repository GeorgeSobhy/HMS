using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using HMS.Models.Requests.CreateRequests;


namespace HMS.Services.Validators
{

    public class CreateCityRequestValidator : AbstractValidator<CreateBookingRequest>
    {


        public CreateCityRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(500);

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

        private static bool BeValidImage(IFormFile file)
        {
            if (file == null)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            return HMS.Settings.FileExtensions.ImageAllowedExtensions.Contains(extension);
        }
    }
}
