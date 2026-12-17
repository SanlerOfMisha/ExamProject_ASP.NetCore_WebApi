using AutoMapper;
using BLL.Services;
using BLL.DTO;
using EFDIExample.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EFDIExample.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Serilog;

namespace EFDIExample.Controllers
{
    [Route("api/Movie")]
    [ApiController]
    [Authorize(Policy = "MovieAccess")]
    public class MovieController(SubscriptionService _subscriptionService, MovieCommentService _commentService, MovieService _movieService, IValidator<MovieRequest> movieValidator, IValidator<FilterRequest> filterValidator, IValidator<MovieCommentRequest> movieCommentValidator, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<MovieResponce>>> GetPublishedMovies()
        {
            Log.Debug($"Called GetPublishedMovies()");
            var movies = await _movieService.GetPublishedMoviesAsync();
            Log.Information($"Succeed GetPublishedMovies()");
            return Ok(_mapper.Map<List<MovieResponce>>(movies));
        }

        [HttpGet("getMovies")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<ActionResult<List<MovieResponce>>> GetAllMovies()
        {
            Log.Debug($"Called GetAllMovies()\nUser:{User.FindFirst("sub")?.Value}");
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(_mapper.Map<List<MovieResponce>>(movies));
        }
        [HttpPost("postComment")]
        [Authorize(Policy = "UserPolicy")]
        public async Task<ActionResult<MovieCommentResponce>> PostCommentOnMovie([FromBody] MovieCommentRequest data)
        {
            Log.Debug($"Called PostCommentOnMovie()\nUser:{User.FindFirst("sub")?.Value}");
            var validationResult = movieCommentValidator.Validate(data);
            if (!validationResult.IsValid)
            {
                Log.Warning($"BadRequest PostCommentOnMovie()\nUser:{User.FindFirst("sub")?.Value}\nErrors:{validationResult.Errors.ToString()}");
                return BadRequest(validationResult.Errors);
            }
            var movieCommentDto = _mapper.Map<MovieCommentDto>(data);
            var statusCode = await _commentService.CreateAsync(movieCommentDto);
            if (statusCode == 201)
            {
                Log.Debug($"Succeed PostCommentOnMovie()\nUser:{User.FindFirst("sub")?.Value}");
                return Ok(_mapper.Map<MovieCommentResponce>(movieCommentDto));
            } else
            {
                Log.Warning($"BadRequest PostCommentOnMovie()\nUser:{User.FindFirst("sub")?.Value}");
                return BadRequest(statusCode);
            }
        }

        [HttpPost("addMovie")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<ActionResult<MovieResponce>> AddMovie([FromBody] MovieRequest data)
        {
            Log.Debug($"Called AddMovie()");
            var validationResult = movieValidator.Validate(data);
            if (!validationResult.IsValid)
            {
                Log.Warning($"BadRequest AddMovie()");
                return BadRequest(validationResult.Errors);
            }
            var movieDto = _mapper.Map<MovieDto>(data);
            var statusCode = await _movieService.AddMovieAsync(movieDto);
            if (statusCode == 201)
            {
                Log.Debug($"Succeed AddMovie()");
                return Ok(_mapper.Map<MovieResponce>(movieDto));
            }
            {
                Log.Warning($"BadRequest AddMovie()");
                return BadRequest(statusCode);
            }
        }
        [HttpPut("updateMovie")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<ActionResult<MovieResponce>> UpdateMovie([FromBody] MovieRequest data)
        {
            var validationResult = movieValidator.Validate(data);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var movieDto = _mapper.Map<MovieDto>(data);
            var statusCode = await _movieService.UpdateMovieAsync(movieDto);
            if (statusCode == 200)
            {
                return Ok(_mapper.Map<MovieResponce>(movieDto));
            }
            {
                return BadRequest(statusCode);
            }
        }

        [HttpPatch("publishMovie")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<ActionResult> PublishMovie(int id, bool isPublish = true)
        {
            int statusCode = await _movieService.PublishMovie(id, isPublish);
            if (statusCode == 200)
            {
                return Ok();
            } else
            {
                return BadRequest(statusCode);
            }
        }

        [HttpDelete("deleteMovie")]
        [Authorize(Policy = "DeleteMovie")]
        public async Task<ActionResult> DeleteMovie(int id)
        {
            await _movieService.DeleteMovieAsync(id);
            return NoContent();
        }

        [HttpGet("getMoviesByFilter")]
        //[AllowAnonymous]
        [Authorize(Roles = "Admin", Policy = "ManageCatalog")]
        public async Task<ActionResult<List<MovieResponce>>> GetByFilter([FromBody] FilterRequest data)
        {
            var validationResult = filterValidator.Validate(data);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var movies = await _movieService.SearchMoviesConditionAsync(_mapper.Map<FilterDTO>(data));
            return Ok(_mapper.Map<List<MovieResponce>>(movies));
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<MovieResponce>> GetMovieById(int id)
        {
            return Ok(_mapper.Map<MovieResponce>(await _movieService.GetMovieByIdAsync(id)));
        }

        [HttpGet("watch/{id:int}")]
        public async Task<ActionResult<MovieViewingDto>> GetUrlMovie(int id)
        {
            var userId = User.FindFirst("sub")?.Value;

            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound($"Couldn't find a movie by id:{id}");
            }
            if (!movie.IsPublished)
            {
                return NotFound($"Movie is not published yet");
            }
            var canWatch = await _subscriptionService.CanWatchMovieAsync(userId, movie.RequiredSubscriptionLevel);
            if (!canWatch)
            {
                return StatusCode(StatusCodes.Status403Forbidden, $"Buy better subscription");
            }
            var viewingDto = await _movieService.GetMovieViewingAsync(id);
            if (viewingDto == null)
            {
                return NotFound();
            }
            return Ok(viewingDto);
        }

        [HttpGet("available")]
        public async Task<ActionResult<List<MovieResponce>>> GetAvailableMovies()
        {
            var userId = User.FindFirst("sub")?.Value;
            var movies = _mapper.Map<List<MovieResponce>>(await _movieService.GetAvailableMoviesAsync(userId));
            return Ok(movies);
        }
    }
}
