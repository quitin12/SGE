using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;
using System.Security.Cryptography;
using System.Text;
public class HashService : IHashService
{
    public string Cifrar(string valor)
    {
        byte[] inputBytes = Encoding.UTF8.GetBytes(valor);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        string hashHex = Convert.ToHexString(hashBytes);
        return hashHex;
    }
}