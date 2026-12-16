using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public interface ICertificateService
{
    byte[] Generate(Internship internship, AppUser student);   
}