namespace Facturacion.Aplicacion.Querys._03.Dto
{
    [Serializable]
    public class ApiException
    {
        public DateTime TimeStamp { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }

        public ApiException InnerException { get; set; }

        public ApiException()
        {
            this.TimeStamp = DateTime.Now;
        }

        public ApiException(string Message) : this()
        {
            this.Message = Message;
        }

        public ApiException(System.Exception ex)
        {
            if (ex != null)
            {
                this.Message = ex.Message;
                this.StackTrace = ex.StackTrace;
                if (ex.InnerException != null)
                {
                    this.InnerException = new ApiException(ex.InnerException);
                }
            }
        }

        public override string ToString()
        {
            return this.Message + this.StackTrace;
        }
    }
}
