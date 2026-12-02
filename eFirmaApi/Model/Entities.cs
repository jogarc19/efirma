using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eFirmaApi.Model
{
    public class FIRMA_PFX
    {
        [Key]
        public int idUsuario { set; get; }
        public string Nombre { get; set; }
        public string pfxFileName { get; set; }
        public byte[] pfxFileContent { get; set; }
        public DateTime? pfxVigencia { get; set; }
        public DateTime? FechaAlta { get; set; }
        [NotMapped]
        public string passwordFirma { get; set; }
    }
    public class UserJWT
    {
        public string UserName { get; set; }
        public string UserRole { get; set; }
        public int idGeneral { get; set; }
        public int usr { get; set; }
    }
    public class userDataToken
    {
        public int idGeneral { get; set; }
        public string nombre { get; set; }
        public int Usr { get; set; }
    }
    public class LogDataBase
    {
        [Key]
        public int idLog { get; set; }
        public int? idGeneral { get; set; }
        public DateTime? fecha { get; set; }
        public string? NombreClase { get; set; }
        public string? NombreFuncion { get; set; }
        public string? Mensaje { get; set; }
        public string? Parametros { get; set; }
        public int? Tipo { get; set; }
    }
}
