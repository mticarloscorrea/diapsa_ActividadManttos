using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.DTOs;
using System.IO;
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface ICargaPronosticoPotService
    {
        Task<PronosticoValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero);
        Task<bool> Guardar(List<PRONOSTICO> datos, int tipoCargaId, int subdireccionId, int activoId, string anio);
        Task<List<ValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio);
        byte[] GenerarExcelErrores(List<ValidationFile> errores);
    }
}
