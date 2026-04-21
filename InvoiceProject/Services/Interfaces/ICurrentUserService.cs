namespace InvoiceProject.Services.Interfaces
{
    public interface ICurrentUserService
    {
        int GetCompId();
        bool IsAuthenticated();
    }
}
