using static InvoiceProject.DTO.SettingsDTO;

namespace InvoiceProject.Services.Interfaces
{
    public interface ISettingsService
    {
        Task<UserSettingsDto> GetUserSettingsAsync(int userId);
        Task UpdateUserSettingsAsync(int userId, UserSettingsDto dto);
        Task<CompanySettingsDto> GetCompanySettingsAsync(int userId);
        Task UpdateCompanySettingsAsync(int userId, CompanySettingsDto dto);
    }
}
