namespace QueueGo.BLL.Exceptions
{
    public enum CatalogErrorType
    {
        NotFound,
        Validation,
        Conflict
    }

    /// <summary>
    /// Thrown by the Branch and Service business logic when a request is invalid
    /// or breaks a business rule. Controllers translate it into ModelState errors.
    /// </summary>
    public class CatalogException : Exception
    {
        public CatalogErrorType ErrorType { get; }

        public CatalogException(CatalogErrorType errorType, string message)
            : base(message)
        {
            ErrorType = errorType;
        }

        public static CatalogException NotFound(string message)
            => new(CatalogErrorType.NotFound, message);

        public static CatalogException Validation(string message)
            => new(CatalogErrorType.Validation, message);

        public static CatalogException Conflict(string message)
            => new(CatalogErrorType.Conflict, message);
    }
}
