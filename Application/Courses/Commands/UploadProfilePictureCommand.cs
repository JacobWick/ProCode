using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Application.Courses.Commands
{
    public class UploadProfilePictureCommand : IRequest<bool>
    {
        public IFormFile File { get; init; } = null!;

        public Guid UserId { get; set; }
    }
}
