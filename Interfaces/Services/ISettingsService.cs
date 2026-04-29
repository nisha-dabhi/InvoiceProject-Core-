using static Common.DTO.SettingsDTO;

namespace Interfaces.Services
{
    public interface ISettingsService
    {
        Task<UserSettingsDto> GetUserSettingsAsync(int userId);
        Task UpdateUserSettingsAsync(int userId, UserSettingsDto dto);
        Task<CompanySettingsDto> GetCompanySettingsAsync(int userId);
        Task UpdateCompanySettingsAsync(int userId, CompanySettingsDto dto);
    }
}
