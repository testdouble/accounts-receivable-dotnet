using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Core.Interfaces;

namespace AccountsReceivable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController(IClientRepository clientRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var clients = await clientRepository.GetAllAsync();
        return Ok(clients);
    }
}