using HRSystem.DTO.GeneralSettingsDTOs;

namespace HRSystem.Services.GeneralSettings
{
    public interface IGeneralSettingsServices
    {
        Task<AddGeneralSettingDTO> GetGeneralSettings();
        Task<AddGeneralSettingDTO> UpdateGeneralSettings(AddGeneralSettingDTO model);
        Task<AddGeneralSettingDTO> AddGeneralSettings(AddGeneralSettingDTO model);
    }
}
