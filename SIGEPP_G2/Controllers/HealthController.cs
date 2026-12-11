using Google.Cloud.Firestore.V1;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SIGEPP_G2.Constants;
using Microsoft.AspNetCore.Authorization;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("Api/[controller]")]
public class HealthController(FirebaseService firebase) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]

    public async Task<IActionResult> Get()
    {
        await firebase.GetCollection(AppConstants.Collections.Careers).Limit(1).GetSnapshotAsync();
        
        return Ok(new
            {
                status = "Ok",
                Firestore = "Connected",
                Timestamp = DateTime.UtcNow 
            }
            );
    }
    
}