using Microsoft.AspNetCore.Mvc;
using AccountsReceivable.Infrastructure.Data;

namespace AccountsReceivable.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    [HttpGet]
    public ActionResult GetAll()
    {
        var clients = SeedData.GetClients();
        return Ok(clients);
    }
}