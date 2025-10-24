using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;
using Reporte_Integrado_Telerik.Clases.Negocios;
using Reporte_Integrado_Telerik.Clases.Presentacion;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data.OleDb;
//using System.Web.Mvc;
using System.Drawing;
using System.Web.Services;
using System.Web.Script.Serialization;

namespace Reporte_Integrado_Telerik.ASPX
{
    public partial class CapturaProgramaMante : System.Web.UI.Page
    {
        private readonly ClsCombos_Grids _ClsCombos_Grids = new ClsCombos_Grids();
        private readonly Presentacion _presentacion = new Presentacion();
        private static readonly JavaScriptSerializer Serializers = new JavaScriptSerializer { MaxJsonLength = 900000000 };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            
                var parametros = new string[2];
                parametros[0] = Session["ficha"].ToString();
                _presentacion.LlenaCombo(cmb_Region, "PA_obtener_region", parametros);
                cmb_Region_SelectedIndexChanged(null, null);

                _presentacion.LlenaCombo(cmb_year, "llena_combo_year", null);
                cmb_year.SelectedValue = DateTime.Now.Year.ToString();
            
        }
        
        protected void cmb_Region_SelectedIndexChanged(object sender, EventArgs e)
        {
            var parametros = new string[2];
            parametros[0] = Session["ficha"].ToString();
            parametros[1] = cmb_Region.SelectedValue;

            _presentacion.LlenaCombo(cmb_Activo, "ListadoActivos", parametros);

        }

        protected void btn_static_Validar_Click(object sender, EventArgs e)
        {
            _ClsCombos_Grids.IniciaGridView(GridViewPrograma, "Programa");
            if (FileUploadControl.HasFile == true)
            {
                string Extension = Path.GetExtension(FileUploadControl.PostedFile.FileName);
                if (Extension != ".xls" && Extension != ".xlsx")
                {
                    DatosGrid('0');
                    MensajeError('1', "El archivo a cargar debe ser Excel");
                }
                else
                {
                    if (Extension == ".xlsx")
                    {
                        Random rmd = new Random();
                        int numero = rmd.Next(0, 100);
                        string FilePath = Server.MapPath(_ClsCombos_Grids.Path_Archivo()) + "P" + numero.ToString() + FileUploadControl.FileName;
                        //string FilePath = Server.MapPath(_ClsCombos_Grids.Path_Archivo(cmb_Activo)) + "P" + numero.ToString() + FileUploadControl.FileName;
                        FileUploadControl.PostedFile.SaveAs(FilePath);
                        Importar_a_BDMantto(FilePath, Extension, "1", cmb_year.SelectedValue);
                        //System.IO.File.Delete(@FilePath);
                    }
                    else { DatosGrid('0'); MensajeError('1', "Solo se permiten archivos de excel 2007 y posteriores (.xlsx)"); }
                }
            }
            else
            {
                DatosGrid('0'); MensajeError('1', "No se cargó ningún archivo");
            }
        }

        protected void btn_static_Guardar_Click(object sender, EventArgs e)
        {
            if (cmb_Activo.SelectedValue == "") return;
            var param = new string[1];
            
            DataSet dataS = (DataSet)Cache["GridData"];
            DataSet data = new DataSet();
            param[0] = cmb_year.SelectedValue;
            data = _ClsCombos_Grids.Almacena_en_Tabla("PA_AlmacenaProgramaMantto", param, dataS.Tables[0]);
            GridViewPrograma.DataSource = data;
            GridViewPrograma.DataBind();
            Cache["GridData"] = data;
            
            
            string NumEncontrados = data.Tables[0].Compute("Count( ESTATUS )", " ESTATUS <> 'Guardado' ").ToString();
            DatosGrid('0');
            
            if (int.Parse(NumEncontrados) == 0)
            {
                MensajeError('2', "Las actividades se almacenaron satisfactoriamente");
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "ocultar_procesar()", true);
            }
            else
            {
                MensajeError('2', "Una o más actividades no se almacenaron, verifique la columna - Estatus -");
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "ocultar_procesar()", true);
            }

            
        }
        
        protected void btn_static_Exportar_Click(object sender, EventArgs e)
        {
            if (GridViewPrograma.Rows.Count > 0)
            {
                DataSet dataS = (DataSet)Cache["GridData"];
                string FilePath = Server.MapPath(_ClsCombos_Grids.Path_Archivo()) + "PIM_REQUERIDO.xlsx";
                GenerateExcel(dataS.Tables[0], "Requerido", FilePath);
                DatosGrid('0');
            }
        }

        protected void GridViewPrograma_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridViewPrograma.PageIndex = e.NewPageIndex;
            GridViewPrograma.DataSource = (DataSet)Cache["GridData"];
            GridViewPrograma.DataBind();
        }
        
        private void DatosGrid(char opc)
        {
            if (opc == '1')
            {
                DataSet dataS = (DataSet)Cache["GridData"];
                object Numreg = "0", Correctos = "0", Errores = "0";
                int NReg = 0, Err = 0, Corr = 0;
                Numreg = dataS.Tables[0].Compute("count(UT_INSTALACION) ", " ").ToString();
                Correctos = dataS.Tables[0].Compute("count(Estatus) ", "Estatus='Correcto'").ToString();
                Errores = dataS.Tables[0].Compute("count(Estatus) ", "Estatus <> 'Correcto'").ToString();
                if (String.IsNullOrEmpty(Numreg.ToString())) { NReg = 0; } else { NReg = Convert.ToInt16(Numreg); }
                if (String.IsNullOrEmpty(Correctos.ToString())) { Corr = 0; } else { Corr = Convert.ToInt16(Correctos); }
                if (String.IsNullOrEmpty(Errores.ToString())) { Err = 0; } else { Err = Convert.ToInt16(Errores); }
                lbl_datosGrid.Text = "Número de registros: " + NReg.ToString("#,#.##") + " &nbsp; / &nbsp; Correctos: " + Corr.ToString("#,#.##") + " &nbsp; / &nbsp; Errores: " + Err.ToString("#,#.##");
            }
            else { lbl_datosGrid.Text = ""; }
        }
      
        private void MensajeError(char opc, string Texto)
        {
            //HabilitaBotones(opc);
            lbl_Mensaje.Text = Texto;
            Panel_FondoModal.Attributes.CssStyle.Add("background", "rgba(0,0,0, 0.4)");
            Panel_FondoModal.Attributes.CssStyle.Add("display", "block");
            
            
        }
       
        private void Importar_a_BDMantto(string FilePath, string Extension, string isHDR, string year)
        {
            string conStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 8.0;HDR=YES;IMEX=1;'";
            conStr = String.Format(conStr, FilePath, isHDR);
            OleDbConnection connExcel = new OleDbConnection(conStr);
            OleDbCommand cmdExcel = new OleDbCommand();
            OleDbDataAdapter oda = new OleDbDataAdapter();
            DataTable dts = new DataTable();
            DataSet data = new DataSet();
            dts.Columns.Add("UT_INSTALACION", typeof(string));
            dts.Columns.Add("DENOMINACION_DE_LA_INSTALACION", typeof(string));
            dts.Columns.Add("TIPO_EQUIPO", typeof(string));
            dts.Columns.Add("CLAVE_EQUIPO", typeof(string));
            dts.Columns.Add("DENOMINACION_DE_EQUIPO_PRINCIPAL", typeof(string));
            dts.Columns.Add("TIPO_ACTIVIDAD_MANTENIMIENTO", typeof(string));
            dts.Columns.Add("CLAVE_SAP_TIPO_ACTIVIDAD", typeof(string));
            dts.Columns.Add("PROGRAMA_PRESUPUESTAL", typeof(string));
            dts.Columns.Add("ACTIVIDAD_MANTENIMIENTO", typeof(string));
            dts.Columns.Add("ACTIVIDAD", typeof(string));
            dts.Columns.Add("ACTIVIDAD_ESPECIFICA", typeof(string));
            dts.Columns.Add("UNIDADES", typeof(string));
            dts.Columns.Add("PRECIO_UNIT_ADM", typeof(decimal));
            dts.Columns.Add("PRECIO_UNIT_TER", typeof(decimal));
            dts.Columns.Add("FRECUENCIA", typeof(string));
            dts.Columns.Add("FECHA_INICIO_MANTENIMIENTO", typeof(string));
            dts.Columns.Add("ANIO", typeof(string));
            dts.Columns.Add("TOTAL_FIS", typeof(Int32));
            dts.Columns.Add("ENE", typeof(Int32));
            dts.Columns.Add("FEB", typeof(Int32));
            dts.Columns.Add("MAR", typeof(Int32));
            dts.Columns.Add("ABR", typeof(Int32));
            dts.Columns.Add("MAY", typeof(Int32));
            dts.Columns.Add("JUN", typeof(Int32));
            dts.Columns.Add("JUL", typeof(Int32));
            dts.Columns.Add("AGO", typeof(Int32));
            dts.Columns.Add("SEP", typeof(Int32));
            dts.Columns.Add("OCT", typeof(Int32));
            dts.Columns.Add("NOV", typeof(Int32));
            dts.Columns.Add("DIC", typeof(Int32));
            dts.Columns.Add("FIN_ENE", typeof(decimal));
            dts.Columns.Add("FIN_FEB", typeof(decimal));
            dts.Columns.Add("FIN_MAR", typeof(decimal));
            dts.Columns.Add("FIN_ABR", typeof(decimal));
            dts.Columns.Add("FIN_MAY", typeof(decimal));
            dts.Columns.Add("FIN_JUN", typeof(decimal));
            dts.Columns.Add("FIN_JUL", typeof(decimal));
            dts.Columns.Add("FIN_AGO", typeof(decimal));
            dts.Columns.Add("FIN_SEP", typeof(decimal));
            dts.Columns.Add("FIN_OCT", typeof(decimal));
            dts.Columns.Add("FIN_NOV", typeof(decimal));
            dts.Columns.Add("FIN_DIC", typeof(decimal));
            dts.Columns.Add("TOTAL_FIN", typeof(decimal));

            dts.Columns.Add("DIRECCIONAMIENTO", typeof(string));
            dts.Columns.Add("AREA_EJECUTORA", typeof(string));
            dts.Columns.Add("DESCRIPCION_DE_ACTIVIDAD", typeof(string));
            dts.Columns.Add("OBSERVACIONES", typeof(string));
            dts.Columns.Add("NUM_DE_CONTRATO", typeof(string));
            dts.Columns.Add("ANOMALIA_HALLAZGO", typeof(string));
            dts.Columns.Add("TIPO", typeof(string));
            dts.Columns.Add("AGRUPADOR", typeof(string));
            dts.Columns.Add("AÑO_HALLAZGO", typeof(string));
            dts.Columns.Add("FOLIO_HALLAZGO", typeof(string));

            dts.Columns.Add("ESTATUS", typeof(string));
            cmdExcel.Connection = connExcel; //Get the name of First Sheet      
            connExcel.Open();
            DataTable dtExcelSchema;
            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            int NumHojas = dtExcelSchema.Rows.Count - 1;
            bool Encontrado = false;
            for (int i = 0; i <= NumHojas; i++)
            {
                if (dtExcelSchema.Rows[i]["TABLE_NAME"].ToString().ToUpper() == "REQUERIDO$")
                {
                    btn_Guardar.Enabled = false;
                    btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
                    Encontrado = true;
                    break;
                }
            }
            if (Encontrado == true)
            {
                string SheetName = "REQUERIDO$"; //dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                connExcel.Close();
                connExcel.Open();  //Read Data from First Sheet
                cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
                oda.SelectCommand = cmdExcel;
                oda.Fill(dts);
                connExcel.Close();
                //---------Elimina filas vacias del dts--------
                for (int i = dts.Rows.Count - 1; i >= 0; i--)
                {
                    if ((dts.Rows[i][0] == DBNull.Value) && (dts.Rows[i][2] == DBNull.Value)) { dts.Rows[i].Delete(); }
                }
                dts.AcceptChanges();
                if (dts.Rows.Count == 0) { DatosGrid('0'); MensajeError('1', "No se encontraron datos para cargar "); return; }

                //---------Elimina Columnas posteriores a ESTATUS, vacias del dts--------
                for (int i = dts.Columns.Count - 1; i >= 0; i--)
                {
                    if (dts.Columns[i].ColumnName.ToUpper() != "ESTATUS")
                    { dts.Columns.Remove(dts.Columns[i]); }
                    else { break; }
                }
                dts.AcceptChanges();
                //-------Recorre datatable para verificar que estén todas las columnas en excel         
                int items = 0;
                var ExcelEncabezado = new string[54];
                ExcelEncabezado[0] = "UT_INSTALACION";
                ExcelEncabezado[1] = "DENOMINACION_DE_LA_INSTALACION";
                ExcelEncabezado[2] = "TIPO_EQUIPO";
                ExcelEncabezado[3] = "CLAVE_EQUIPO";
                ExcelEncabezado[4] = "DENOMINACION_DE_EQUIPO_PRINCIPAL";
                ExcelEncabezado[5] = "TIPO_ACTIVIDAD_MANTENIMIENTO";
                ExcelEncabezado[6] = "CLAVE_SAP_TIPO_ACTIVIDAD";
                ExcelEncabezado[7] = "PROGRAMA_PRESUPUESTAL";
                ExcelEncabezado[8] = "ACTIVIDAD_MANTENIMIENTO";
                ExcelEncabezado[9] = "ACTIVIDAD";
                ExcelEncabezado[10] = "ACTIVIDAD_ESPECIFICA";
                ExcelEncabezado[11] = "UNIDADES";
                ExcelEncabezado[12] = "PRECIO_UNIT_ADM";
                ExcelEncabezado[13] = "PRECIO_UNIT_TER";
                ExcelEncabezado[14] = "FRECUENCIA";
                ExcelEncabezado[15] = "FECHA_INICIO_MANTENIMIENTO";
                ExcelEncabezado[16] = "ANIO";
                ExcelEncabezado[17] = "TOTAL_FIS";
                ExcelEncabezado[18] = "ENE";
                ExcelEncabezado[19] = "FEB";
                ExcelEncabezado[20] = "MAR";
                ExcelEncabezado[21] = "ABR";
                ExcelEncabezado[22] = "MAY";
                ExcelEncabezado[23] = "JUN";
                ExcelEncabezado[24] = "JUL";
                ExcelEncabezado[25] = "AGO";
                ExcelEncabezado[26] = "SEP";
                ExcelEncabezado[27] = "OCT";
                ExcelEncabezado[28] = "NOV";
                ExcelEncabezado[29] = "DIC";
                ExcelEncabezado[30] = "FIN_ENE";
                ExcelEncabezado[31] = "FIN_FEB";
                ExcelEncabezado[32] = "FIN_MAR";
                ExcelEncabezado[33] = "FIN_ABR";
                ExcelEncabezado[34] = "FIN_MAY";
                ExcelEncabezado[35] = "FIN_JUN";
                ExcelEncabezado[36] = "FIN_JUL";
                ExcelEncabezado[37] = "FIN_AGO";
                ExcelEncabezado[38] = "FIN_SEP";
                ExcelEncabezado[39] = "FIN_OCT";
                ExcelEncabezado[40] = "FIN_NOV";
                ExcelEncabezado[41] = "FIN_DIC";
                ExcelEncabezado[42] = "TOTAL_FIN";

                ExcelEncabezado[43] = "DIRECCIONAMIENTO";
                ExcelEncabezado[44] = "AREA_EJECUTORA";
                ExcelEncabezado[45] = "DESCRIPCION_DE_ACTIVIDAD";
                ExcelEncabezado[46] = "OBSERVACIONES";
                ExcelEncabezado[47] = "NUM_DE_CONTRATO";
                ExcelEncabezado[48] = "ANOMALIA_HALLAZGO";
                ExcelEncabezado[49] = "TIPO";
                ExcelEncabezado[50] = "AGRUPADOR";
                ExcelEncabezado[51] = "AÑO_HALLAZGO";
                ExcelEncabezado[52] = "FOLIO_HALLAZGO";

                ExcelEncabezado[53] = "ESTATUS";
                
               

                if (dts.Columns.Count == 54)
                {
                    foreach (DataColumn column_Dt in dts.Columns)
                    {
                        if (!dts.Columns.Contains(ExcelEncabezado[items])) //No encontrado
                        {
                            DatosGrid('0');
                            MensajeError('1', "El orden de las columnas y/o etiquetas de columnas no coinciden con la plantilla");
                            btn_Guardar.Enabled = false;
                            btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
                            return;
                        }
                        items += 1;
                    }
                }
                else
                {
                    DatosGrid('0');
                    MensajeError('1', "El número de columnas en excel no coincide con la plantilla");
                    btn_Guardar.Enabled = false;
                    btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
                    return;
                }
                //----------------Limpia Columna Estatus
                dts.Columns.Remove("ESTATUS");
                dts.Columns.Add("ESTATUS");
                dts = _ClsCombos_Grids.VerificaDuplicados(dts);
                string NumEncontrados = dts.Compute("Count( ESTATUS )", " ESTATUS is not null ").ToString();
                if (int.Parse(NumEncontrados) == 0) //No Hay duplicados en archivo de excel, Inicia la verificación desde Base de Datos
                {
                    var param = new string[1];
                    param[0] = year;
                    data = _ClsCombos_Grids.Almacena_en_Tabla("PA_ValidaProgramaMantto", param, dts);
                    GridViewPrograma.DataSource = data;
                    GridViewPrograma.DataBind();
                    Cache["GridData"] = data;
                    //Consulta tabla verificando si hay error en filas
                    DataRow[] dRow = data.Tables[0].Select("Estatus <> 'Correcto' ");
                    if (dRow.Count() > 0)
                    {
                        btn_Guardar.Enabled = false;
                        btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
                        DatosGrid('1');
                       MensajeError('2', "Se encontraron datos incorrectos, verifique la columna - Estatus -");
                        //Enviar mensaje (Con errores)
                    }
                    else { 
                        DatosGrid('1'); MensajeError('3', "Datos Correctos, proceda a guardar el programa");
                        btn_Guardar.Enabled = true;
                        btn_Guardar.ToolTip = "Guardar";
                    }
                   // _ClsCombos_Grids.ObtieneMontos('P', cmb_Activo.SelectedValue, cmb_Adecuado_C.SelectedValue, cmb_AnioCaptura.SelectedValue, "NO", lbl_Programado_C, lbl_Operacion_C, lbl_Inversion_C); //Presenta el monto del Activo Actualizado [0] Requerido, [1] Autorizado, [2]Real
                }
                else
                { //Hay Duplicados en archivo de excel
                    connExcel.Close();
                    GridViewPrograma.DataSource = dts;
                    GridViewPrograma.DataBind();
                    data.Tables.Add(dts);
                    Cache["GridData"] = data;
                    DatosGrid('1');
                    MensajeError('2', "Se encontraron datos incorrectos, verifique la columna - Estatus -");
                    btn_Guardar.Enabled = false;
                    btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
                }
            }
            else
            {
                connExcel.Close();
                //_ClsCombos_Grids.IniciaGridView(GridViewPrograma, "Programa");
                DatosGrid('0');
                MensajeError('1', "No se encontró la Hoja de excel denominada  - Requerido -");
                btn_Guardar.Enabled = false;
                btn_Guardar.ToolTip = "Boton desabilitado, se habilita cuando el archivo este correcto a guardar.";
            }
        }

        private void GenerateExcel(DataTable tbl, string excelSheetName, string NameArchivo)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add(excelSheetName);
                ws.Cells["A1:AR1"].Style.Font.Bold = true;
                ws.Cells["A1:AR1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["A1:AR1"].Style.Font.Color.SetColor(System.Drawing.ColorTranslator.FromHtml("#FFF")); //Color Letras              
                ws.Cells["A1:AR1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells["A1:AR1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#48769c"));	//Color de Fondo                   
                ws.Column(1).Width = 25; //UT_Instalacion
                ws.Column(2).Width = 30; //DENOMINACION_DE_LA_INSTALACION
                ws.Column(3).Width = 30; //TIPO_EQUIPO
                ws.Column(4).Width = 15; //CLAVE_EQUIPO
                ws.Column(5).Width = 30; //DENOMINACION_DE_EQUIPO_PRINCIPAL
                ws.Column(6).Width = 20; //TIPO_ACTIVIDAD_MANTENIMIENTO
                ws.Column(7).Width = 10; //CLAVE_SAP_TIPO_ACTIVIDAD
                ws.Column(8).Width = 10; //PROGRAMA_PRESUPUESTAL
                ws.Column(9).Width = 25; //ACTIVIDAD_MANTENIMIENTO
                ws.Column(10).Width = 25; //ACTIVIDAD
                ws.Column(11).Width = 50; //ACTIVIDAD_ESPECIFICA
                ws.Column(12).Width = 25; //UNIDADES
                ws.Column(13).Width = 15; //PRECIO_UNIT_ADM
                ws.Column(14).Width = 15; //PRECIO_UNIT_TER
                ws.Column(15).Width = 15; //FRECUENCIA
                ws.Column(16).Width = 20; //FECHA_INICIO_MANTENIMIENTO
                ws.Column(17).Width = 20; //ANIO
                ws.Column(18).Width = 15; //TOTAL_FIS
                ws.Column(19).Width = 15; //ENE
                ws.Column(20).Width = 15; //FEB
                ws.Column(21).Width = 15; //MAR
                ws.Column(22).Width = 15; //ABR
                ws.Column(23).Width = 15; //MAY
                ws.Column(24).Width = 15; //JUN
                ws.Column(25).Width = 15; //JUL
                ws.Column(26).Width = 15; //AGO
                ws.Column(27).Width = 15; //SEP
                ws.Column(28).Width = 15; //OCT
                ws.Column(29).Width = 15; //NOV
                ws.Column(30).Width = 15; //DIC
                ws.Column(31).Width = 20; //FIN_ENE
                ws.Column(32).Width = 20; //FIN_FEB
                ws.Column(33).Width = 20; //FIN_MAR
                ws.Column(34).Width = 20; //FIN_ABR
                ws.Column(35).Width = 20; //FIN_MAY
                ws.Column(36).Width = 20; //FIN_JUN
                ws.Column(37).Width = 20; //FIN_JUL
                ws.Column(38).Width = 20; //FIN_AGO
                ws.Column(39).Width = 20; //FIN_SEP
                ws.Column(40).Width = 20; //FIN_OCT
                ws.Column(41).Width = 20; //FIN_NOV
                ws.Column(42).Width = 20; //FIN_DIC
                ws.Column(43).Width = 30; //TOTAL_FIN
                ws.Column(44).Width = 20; //Estatus   
                
                ws.Cells["M1:N15000"].Style.Numberformat.Format = "$#,##0.00";
                ws.Cells["AE1:AQ15000"].Style.Numberformat.Format = "$#,##0.00";
                //ws.Cells["N2"].Style.Numberformat.Format = "$#,##0.00";  //CONTRATO
                ws.Cells["A1"].LoadFromDataTable(tbl, true);
                ws.Name = excelSheetName; //Setting Sheet's name
                ws.Cells.Style.Font.Size = 11; //Default font size for whole sheet
                ws.Cells.Style.Font.Name = "Calibri"; //Default Font name for whole sheet          
                //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";          
                //Response.AddHeader("content-disposition", "attachment;  filename= Prog_Mantto_Requerido.xlsx");//Prog_Mantto_Requerido.xlsx"); //MyBook.xlsx
                //Response.ContentType = "application/vnd.xls";
                pck.SaveAs(new System.IO.FileInfo(NameArchivo));
                DescargaExcel(NameArchivo);
                //Response.Close();
                //Response.End();
            }
        }
        /*Descarga Archivo*/
        public void DescargaExcel(string NameArchivo)
        {
            Response.Redirect(_ClsCombos_Grids.Path_Archivo() + "PIM_REQUERIDO.xlsx");
            //new  RedirectResult(_ClsCombos_Grids.Path_Archivo(cmb_Activo) + "Prog_Mantto_Requerido.xlsx");
        }

        protected void btn_CerrarMensaje_Click(object sender, EventArgs e)
        {
            Panel_FondoModal.Attributes.CssStyle.Add("display", "none");
        }

        [WebMethod]
        public static int ejecuta_actividades_detalle(string parametros)
        {
            ClsCombos_Grids _ClsCombos_Grids = new ClsCombos_Grids();
            //Presentacion obj1 = new Presentacion();
            //var pot = new NCombos_y_Tablas();
            string[] listaParametros = parametros.Split(',');
            object res = _ClsCombos_Grids.Almacena_en_Tabla("PA_Obtener_Lista_Actividades_Principal", listaParametros);
            //object res = obj1.GrabaDatos("PA_Obtener_Lista_Actividades_Principal", listaParametros);
            return Convert.ToInt32(res);   
        }

        
    }
}
