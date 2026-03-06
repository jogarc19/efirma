using eFirmaApi.Context;
using eFirmaApi.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace eFirmaApi.Controllers
{
    public enum crudType
    {
        Insert = 1,
        Update = 2,
        select = 3
    }
    public enum errorType
    {
        Critico = 1, NoCritico = 2
    }
    [Authorize]
    public abstract class BaseController : ControllerBase
    {
        private readonly DBContextNotificacionAPI _DBContextNotificacionAPI;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        protected ClaimsPrincipal User => _httpContextAccessor.HttpContext?.User;


        protected UserJWT usrLogIn;// => SET_USR_JWT();

        /*protected ClaimsPrincipal _currentUser => User;
        protected string UserName => User.FindFirst(ClaimTypes.Name)?.Value;
        protected string UserRole => User.FindFirst(ClaimTypes.Role)?.Value;*/
        //protected UserJWT userData => SET_USR_JWT();


        public BaseController(DBContextNotificacionAPI dBContextConatribAPI, IHttpContextAccessor httpContextAccessor)
        {
            _DBContextNotificacionAPI = dBContextConatribAPI;
            _httpContextAccessor = httpContextAccessor;
            usrLogIn = this.SET_USR_JWT();

        }
        /// <summary>
        /// Esta funcion inserta en la bitacora la operacion que se realiza en la BD
        /// </summary>
        /// <param name="type">Indica el tipo de operacion, insertar, actualizar, seleccionar</param>
        /// <param name="TableName">Nombre de la tabla en la BD que se afecta</param>
        /// <param name="PrimaryKeyValue">Valor de la llave primaria que se afectó</param>
        /// <param name="SQL">cadena sql que se ejecutó en la BD</param>
        /// <param name="idGeneral">Usuario que realizó la operacion en la BD</param>

        internal void INS_BITACORA(crudType type, string TableName, string PrimaryKeyValue, string SQL = null)
        {
            string TypeCrud = "";
            if (type == crudType.select)
                TypeCrud = "S";
            else if (type == crudType.Insert)
                TypeCrud = "I";
            else if (type == crudType.Update)
                TypeCrud = "U";

            var Accion = new SqlParameter("@ncAccion", TypeCrud);
            var Objeto = new SqlParameter("@ncObjeto", TableName);
            var key = new SqlParameter("@ncIdAfectado", PrimaryKeyValue);
            var usuario = new SqlParameter("@ncIdUsuario", this.usrLogIn.idGeneral);
            var pantalla = new SqlParameter("@ncIdPantalla", DBNull.Value);
            var query = new SqlParameter("@txConsulta", SQL == null ? DBNull.Value : $"\"{SQL}\"");

            try
            {
                var result = _DBContextNotificacionAPI.Database.ExecuteSqlRaw(
                            "PA_ADM_INS_BITACORA @ncAccion,@ncObjeto,@ncIdAfectado,@ncIdUsuario,@ncIdPantalla,@txConsulta",
                            parameters: new[] { Accion, Objeto, key, usuario, pantalla, query });
            }
            catch (Exception ex)
            {
                this.INS_LOG(ex.Message, "BaseController", "INS_BITACORA", $"@ncAccion: {Accion.Value}|@ncObjeto:{Objeto.Value}|@ncIdAfectado:{key.Value}|@ncIdUsuario:{usuario.Value}|@ncIdPantalla:{pantalla.Value}|@txConsulta:{query.Value}", errorType.Critico);
            }
        }
        /// <summary>
        /// Ests funcion inserta un log de los errores que puedan existir en la API
        /// </summary>
        /// <param name="idGeneral">Usuario que invoca la api</param>
        /// <param name="mensaje">Mensaje del error</param>
        /// <param name="Clase">Clase de la API donde surgió el error</param>
        /// <param name="funcion">Funcion especifica de la clase donde se originó el error</param>
        /// <param name="parametros">En la medida de lo posible mandar los parametros que originaron el error</param>
        /// <param name="tipo">Tipo de error: 1 critico, 2 No critico </param>

        internal void INS_LOG(string mensaje, string Clase, string funcion, string parametros, errorType tipo)
        {
            try
            {
                //limpiamos el contexto actual para poder usarla de nuevo
                //_dbContextPericiales.ChangeTracker.Clear;
                this.ResetContextState();

                var log = new LogDataBase
                {
                    idGeneral = usrLogIn.idGeneral,
                    fecha = DateTime.Now,
                    NombreClase = Clase,
                    NombreFuncion = funcion,
                    Mensaje = mensaje,
                    Parametros = parametros,
                    Tipo = (int)tipo
                };
                _DBContextNotificacionAPI.LogDataBase.Add(log);
                _DBContextNotificacionAPI.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }
        /*private void ResetContextState() => _dBContextConatribAPI.ChangeTracker.Entries()
            .Where(e => e.Entity != null && e.State == EntityState.Added).ToList()
            .ForEach(e => e.State = EntityState.Detached);*/
        private void ResetContextState()
        {

            var estadosADetach = new[]
            {
                EntityState.Added,
                EntityState.Modified,
                EntityState.Deleted
            };

            _DBContextNotificacionAPI.ChangeTracker.Entries()
                .Where(e => e.Entity != null && estadosADetach.Contains(e.State))
                .ToList()
                .ForEach(e => e.State = EntityState.Detached);
        }



        private UserJWT SET_USR_JWT()
        {
            var user = new UserJWT();
            var userName = User.Identity?.Name;

            //var identity2 = HttpContext.User.Identity as ClaimsIdentity;
            var identity = User.Identity as ClaimsIdentity;
            if (identity != null)
            {
                // Extraer las claims del token
                var claims = identity.Claims;
                var Username = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value; // 
                var role = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value; // 
                var userData = claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData)?.Value; // 

                userDataToken data = JsonSerializer.Deserialize<userDataToken>(userData);

                user = new UserJWT
                {
                    UserName = Username,
                    UserRole = role,
                    idGeneral = data.idGeneral,
                    usr = data.Usr
                };
            }
            return user;
        }


    }
}
