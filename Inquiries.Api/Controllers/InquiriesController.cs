using Microsoft.AspNetCore.Mvc;
using Inquiries.Api.Services;
using Inquiries.Api.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Inquiries.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class InquiriesController : ControllerBase
{
    private readonly IInquiryService _inquiryService;
    private readonly ILogger<InquiriesController> _logger;

    public InquiriesController(IInquiryService inquiryService, ILogger<InquiriesController> logger)
    {
        _inquiryService = inquiryService;
        _logger = logger;
    }

    /// <summary>
    /// Get inquiries with paging and filtering support
    /// </summary>
    /// <param name="queryParameters">Query parameters for paging and filtering</param>
    /// <returns>Paged list of inquiries</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<InquiryReadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<InquiryReadDto>>> GetInquiries([FromQuery] InquiryQueryParameters queryParameters)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationProblemDetails());
            }

            var result = await _inquiryService.GetPagedAsync(queryParameters);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving inquiries");
            return Problem(
                title: "An error occurred while retrieving inquiries",
                detail: "Please try again later or contact support if the problem persists.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    /// <summary>
    /// Get inquiry by ID
    /// </summary>
    /// <param name="id">The inquiry ID</param>
    /// <returns>The inquiry details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(InquiryReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<InquiryReadDto>> GetInquiry(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest(Problem(
                    title: "Invalid inquiry ID",
                    detail: "The inquiry ID cannot be empty.",
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            var inquiry = await _inquiryService.GetByIdAsync(id);
            
            if (inquiry == null)
            {
                return NotFound(Problem(
                    title: "Inquiry not found",
                    detail: $"No inquiry found with ID: {id}",
                    statusCode: StatusCodes.Status404NotFound
                ));
            }

            return Ok(inquiry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving inquiry {InquiryId}", id);
            return Problem(
                title: "An error occurred while retrieving the inquiry",
                detail: "Please try again later or contact support if the problem persists.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    /// <summary>
    /// Create a new inquiry
    /// </summary>
    /// <param name="createDto">The inquiry data</param>
    /// <returns>The created inquiry</returns>
    [HttpPost]
    [ProducesResponseType(typeof(InquiryReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<InquiryReadDto>> CreateInquiry([FromBody] InquiryCreateDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationProblemDetails());
            }

            var result = await _inquiryService.CreateAsync(createDto);
            
            if (!result.IsSuccess)
            {
                return BadRequest(Problem(
                    title: "Failed to create inquiry",
                    detail: string.Join("; ", result.Errors),
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            return CreatedAtAction(
                nameof(GetInquiry), 
                new { id = result.Data!.Id }, 
                result.Data
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating inquiry");
            return Problem(
                title: "An error occurred while creating the inquiry",
                detail: "Please try again later or contact support if the problem persists.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    /// <summary>
    /// Update an existing inquiry
    /// </summary>
    /// <param name="id">The inquiry ID</param>
    /// <param name="updateDto">The updated inquiry data</param>
    /// <returns>The updated inquiry</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(InquiryReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<InquiryReadDto>> UpdateInquiry(Guid id, [FromBody] InquiryUpdateDto updateDto)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest(Problem(
                    title: "Invalid inquiry ID",
                    detail: "The inquiry ID cannot be empty.",
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationProblemDetails());
            }

            var result = await _inquiryService.UpdateAsync(id, updateDto);
            
            if (!result.IsSuccess)
            {
                if (result.Errors.Any(e => e.Contains("not found")))
                {
                    return NotFound(Problem(
                        title: "Inquiry not found",
                        detail: $"No inquiry found with ID: {id}",
                        statusCode: StatusCodes.Status404NotFound
                    ));
                }
                
                return BadRequest(Problem(
                    title: "Failed to update inquiry",
                    detail: string.Join("; ", result.Errors),
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            return Ok(result.Data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating inquiry {InquiryId}", id);
            return Problem(
                title: "An error occurred while updating the inquiry",
                detail: "Please try again later or contact support if the problem persists.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    /// <summary>
    /// Delete an inquiry
    /// </summary>
    /// <param name="id">The inquiry ID</param>
    /// <returns>No content if successful</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteInquiry(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return BadRequest(Problem(
                    title: "Invalid inquiry ID",
                    detail: "The inquiry ID cannot be empty.",
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            var result = await _inquiryService.DeleteAsync(id);
            
            if (!result.IsSuccess)
            {
                if (result.Errors.Any(e => e.Contains("not found")))
                {
                    return NotFound(Problem(
                        title: "Inquiry not found",
                        detail: $"No inquiry found with ID: {id}",
                        statusCode: StatusCodes.Status404NotFound
                    ));
                }
                
                return BadRequest(Problem(
                    title: "Failed to delete inquiry",
                    detail: string.Join("; ", result.Errors),
                    statusCode: StatusCodes.Status400BadRequest
                ));
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting inquiry {InquiryId}", id);
            return Problem(
                title: "An error occurred while deleting the inquiry",
                detail: "Please try again later or contact support if the problem persists.",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    private ProblemDetails CreateValidationProblemDetails()
    {
        var problemDetails = new ValidationProblemDetails(ModelState)
        {
            Title = "One or more validation errors occurred",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Please check the request data and try again."
        };

        return problemDetails;
    }
}
