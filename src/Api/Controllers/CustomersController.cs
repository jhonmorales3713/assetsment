using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    #region Fields

    private readonly ICustomerService _service;

    #endregion Fields

    #region Public Constructors

    public CustomersController(ICustomerService service)
    {
        _service = service;
    }

    #endregion Public Constructors

    #region Public Methods

    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerRequest request)
    {
        var result = await _service.CreateAsync(request);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var customer = await _service.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    #endregion Public Methods
}