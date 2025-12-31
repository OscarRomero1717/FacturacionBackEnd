using System.Text.Json.Serialization;

namespace Facturacion.Aplicacion.Querys._03.Dto
{
    public class RespuestaBase
    {
        public bool Processed { get; set; }
        [JsonIgnore]
        public Exception Exception { get; set; }

        public ApiException Error
        {
            get
            {
                if (this.Exception != null)
                    return new ApiException(this.Exception);
                else
                    return null;
            }
        }
    }
}
