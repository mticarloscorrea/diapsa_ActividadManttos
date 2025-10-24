using GestionIntegralPBMI.WebApp.Models;
using Microsoft.Reporting.NETCore;

namespace GestionIntegralPBMI.WebApp.util
{
    public class ReportUtils
    {
        public static byte[] GenerateReport(ReportRequest request, out string mimeType, out string fileNameExtension)
        {
            // Configurar el reporte RDLC
            LocalReport report = new LocalReport
            {
                ReportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reporte", request.ReportName)
            };
            // Agregar los datasets al reporte
            foreach (var dataset in request.RPTDatasets)
            {
                report.DataSources.Add(new ReportDataSource(dataset.Name, dataset.Data));
            }
            // Configurar los parámetros del reporte
            if (request.Parameters != null)
            {
                foreach (var param in request.Parameters)
                {
                    report.SetParameters(new ReportParameter(param.Key, param.Value));
                }
            }
            // Configurar la orientación de la página
            string deviceInfo = $@"
            <DeviceInfo>
                <OutputFormat>{request.Format}</OutputFormat>                
                <MarginTop>0.5in</MarginTop>
                <MarginLeft>0.5in</MarginLeft>
                <MarginRight>0.5in</MarginRight>
                <MarginBottom>0.5in</MarginBottom>
            </DeviceInfo>";
            // Renderizar el informe
            Warning[] warnings;
            string[] streams;
            return report.Render(
                request.Format,
                deviceInfo,
                out mimeType,
                out _,
                out fileNameExtension,
                out streams,
                out warnings
            );
        }
    }
}
