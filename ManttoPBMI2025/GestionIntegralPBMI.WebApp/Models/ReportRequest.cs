namespace GestionIntegralPBMI.WebApp.Models
{
    public class ReportRequest
    {
        public string ReportName { get; set; } // Nombre del archivo RDLC
        public string Format { get; set; } // Formato de salida (PDF, EXCELOPENXML, CSV, etc.)
        public bool IsLandscape { get; set; } // True para orientación horizontal, False para vertical
        public Dictionary<string, string> Parameters { get; set; } // Parámetros del reporte
        public List<ReportDataset> RPTDatasets { get; set; } // Lista de datasets
    }

    public class ReportDataset
    {
        public string Name { get; set; } // Nombre del DataSet en el RDLC
        public object Data { get; set; } // Datos del DataSet como lista de diccionarios
    }
}
