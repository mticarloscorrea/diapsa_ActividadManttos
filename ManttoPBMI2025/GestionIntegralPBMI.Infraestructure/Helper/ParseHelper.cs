using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Infraestructure;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;

public static class ParseHelper
{
    public static int? ParseDecimal(string val)
    {
        Double temp;
        Boolean isOk = Double.TryParse(string.IsNullOrEmpty(val) ? "0" : val, out temp);
        return isOk ? (Int32)temp : 0;
    }

    public static string GetTypeFolio(ACTIVIDADES_INSTALACIONE activo)
    {
        return activo.NOMENCLATURA = "Brito";
    }

    public static DateTime? ParseDate(string val)
    {
        if (DateTime.TryParse(val, out var dt)) return dt;
        return null;
    }

    public static int? ParseInt(string val)
    {
        Double temp;
        Boolean isOk = Double.TryParse(string.IsNullOrEmpty(val) ? "0" : val, out temp);
        return isOk ? (Int32)temp : 0;
    }

    public static int? ParseIntAutorizacion(string val)
    {
        Double temp;
        Boolean isOk = Double.TryParse(string.IsNullOrEmpty(val) ? "0" : val, out temp);
        return isOk ? (Int32)temp : 2;
    }

    public static string ParsePot(int val)
    {
        string pot = "POT";
        switch (val)
        {
            case 1:
                pot = "POT I";
                break;
            case 2:
                pot = "POT II";
                break;
            case 3:
                pot = "POT III";
                break;
            case 4:
                pot = "POT IV";
                break;
        }
        return pot;
    }

    public static byte[] GenerarExcelErrores(List<ValidationFile> errores)
    {
        using (var package = new ExcelPackage())
        {
            var ws = package.Workbook.Worksheets.Add("Errores");
            // Encabezados
            ws.Cells[1, 1].Value = "Registro";
            ws.Cells[1, 2].Value = "Campo";
            ws.Cells[1, 3].Value = "Mensaje";
            int row = 2;
            foreach (var err in errores)
            {
                ws.Cells[row, 1].Value = err.Registro;
                ws.Cells[row, 2].Value = err.Campo;
                ws.Cells[row, 3].Value = err.Mensaje;
                row++;
            }
            ws.Cells[ws.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }
    }

    public static bool validarRangoFecha(DateOnly fecha, int ejercicioInicio, int ejercioFin) => fecha.Year >= ejercicioInicio && fecha.Year <= ejercioFin;
}
