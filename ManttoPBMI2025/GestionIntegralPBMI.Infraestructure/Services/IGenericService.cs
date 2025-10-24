using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public interface IGenericService<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(string? filter = null);
        Task<T?> GetItemByIdAsync(object id);
        Task<T> PutItemAsync(T entity);
        Task<T> UpdateItemAsync(T entity);
        Task DeleteItemAsync(object id);
        byte[] GenerarExcelErrores(List<CatEquipoValidationFile> validationFiles);
        Task<CatEquipoValidation> ProcesarData(Stream stream, string fileName);
        Task<bool> Guardar(List<EQUIPO> CAT_EQUIPOS);
        Task<EquiposDTO> ObtenerCatalogosEquiposAsync();
    }
}
