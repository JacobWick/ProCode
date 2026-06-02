using Application.Courses.Commands;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Application.Courses.CommandHandlers
{
    public class UploadProfilePictureCommandHandler : IRequestHandler<UploadProfilePictureCommand, bool>
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IApplicationDbContext _context;

        public UploadProfilePictureCommandHandler(IWebHostEnvironment environment, IApplicationDbContext context)
        {
            _environment = environment;
            _context = context;
        }

        public async Task<bool> Handle(UploadProfilePictureCommand request, CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0)
                return false;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return false;

            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(up => up.UserId == request.UserId, cancellationToken);

            if (userProfile == null)
            {
                userProfile = new UserProfile { UserId = request.UserId };
                _context.UserProfiles.Add(userProfile);
            }

            var webRoot = _environment.WebRootPath;

            if (string.IsNullOrEmpty(webRoot))
            {
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var uploadsFolder = Path.Combine(webRoot, "images", "avatars");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"{request.UserId}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(fileStream, cancellationToken);
            }

            var relativePath = $"/images/avatars/{fileName}";
            userProfile.AvatarUrl = new Uri(relativePath, UriKind.Relative);

            var result = await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
