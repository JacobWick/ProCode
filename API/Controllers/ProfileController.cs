using Application.Courses.Commands;
using Application.Interfaces;
using Application.UserProfiles.Commands;
using Application.UserProfiles.Queries;
using Application.Users.Commands;
using Asp.Versioning;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiVersion(1)]
    [Route("api/v{version:apiVersion}/profiles")]
    [ApiController]
    public class ProfileController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IUserContextService _userContext;

        public ProfileController(IMediator mediator, IUserContextService userContext)
        {
            _mediator = mediator;
            _userContext = userContext;
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPublicProfileByIdQuery { Id = id }, cancellationToken);
            return result is not null ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpGet("edit-privacy")]
        public async Task<IActionResult> GetEditPrivacy(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new EditPrivacyQuery(), cancellationToken);
            return result is not null ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpPatch("edit-privacy")]
        public async Task<IActionResult> PatchEditPrivacy([FromBody] EditPrivacyCommand editPrivacyCommmand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new EditPrivacyCommand(), cancellationToken);
            return result ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetEditProfile(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMyProfileQuery(), cancellationToken);
            return result is not null ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpPatch("me")]
        public async Task<IActionResult> EditProfile([FromBody] EditProfileCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpPut("me/interests")]
        public async Task<IActionResult> UpdateInterests([FromBody] UpdateInterestsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result ? Ok(result) : NotFound();
        }

        [MapToApiVersion(1)]
        [Authorize]
        [HttpGet("me/interests")]
        public async Task<IActionResult> GetInterests(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetInterestsQuery(), cancellationToken);
            return result is not null ? Ok(result) : NotFound();
        }

        [Authorize]
        [HttpPost("me/profile-picture")]
        public async Task<IActionResult> UploadProfilePicture([FromForm] ProfilePictureRequest request, CancellationToken cancellationToken)
        {
            var userId = _userContext.UserId;

            if (userId == Guid.Empty)
            {
                return Unauthorized("Nie można rozpoznać zalogowanego użytkownika.");
            }

            var command = new UploadProfilePictureCommand
            {
                File = request.File,
                UserId = userId
            };

            var result = await _mediator.Send(command, cancellationToken);

            return result
                ? Ok(new { success = true, message = "Zdjęcie profilowe zaktualizowane." })
                : BadRequest("Wystąpił błąd podczas zapisu pliku.");
        }

        public class ProfilePictureRequest
        {
            public IFormFile File { get; set; } = null!;
        }
    }
}
