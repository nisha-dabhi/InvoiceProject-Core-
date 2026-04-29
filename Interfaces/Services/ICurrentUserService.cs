namespace Interfaces.Services
{
    public interface ICurrentUserService
    {
        int GetCompId();
        bool IsAuthenticated();
    }
}
