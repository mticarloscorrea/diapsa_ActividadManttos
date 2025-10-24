<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CapturaProgramaMante.aspx.cs"
    Inherits="Reporte_Integrado_Telerik.ASPX.CapturaProgramaMante" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Captura del Programa de Mantenimiento</title>
    <meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1" />
    <meta http-equiv="X-UA-Compatible" content="IE=8,9,10,11" />
    <link href="../CSS/CssMenu.css" rel="stylesheet" type="text/css" />
    <link href="../CSS/ui-lightness/jquery-ui-1.10.4.custom.css" rel="stylesheet" type="text/css" />
    <link href="../CSS/CssCargaProgramaMante.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="0">
        <Scripts>
            <asp:ScriptReference Path="../JavaScript/jquery-1.10.2.js" />
            <asp:ScriptReference Path="../JavaScript/jquery-ui-1.10.4.custom.js" />
            <asp:ScriptReference Path="../JavaScript/ayudantes.js" />
            <asp:ScriptReference Path="../JavaScript/jquery.blockUI.js" />
        </Scripts>
    </asp:ScriptManager>
    <div id="encabezado2">
        <img id="encabezado" src="../imagenes/sistema/head_Menu_CA.png" alt="encabezado" />
    </div>
    <div id="div_filtros_carga_masiva">
        <div style="position: absolute; left: 90%;">
            <input id="BtnInicio" type="button" class="btn" value="Inicio" onclick="Inicio();"
                alt="Regresar al Menu Principal" />
        </div>
        <div id="dialog" title="Advertencia" style="z-index: 1500;">
            <p>
                El proceso que usted esta por iniciar es un proceso tardado, por lo cual se le recomienda
                ejecutar solo si esta consiente del tiempo en que demorara el mismo. ¿Desea Continuar
                Con El Proceso?</p>
        </div>
        <div id="div_filtros_combos">
            <div id="div_Region">
                <div class="div_Etiquetas">
                    Region:</div>
                <asp:DropDownList ID="cmb_Region" runat="server" AutoPostBack="true" Width="90%"
                    OnSelectedIndexChanged="cmb_Region_SelectedIndexChanged">
                </asp:DropDownList>
                <%--onselectedindexchanged="cmb_Activo_SelectedIndexChanged"--%>
            </div>
            <div id="div_activo">
                <div class="div_Etiquetas">
                    Activo:</div>
                    <asp:DropDownList ID="cmb_Activo" runat="server" AutoPostBack="False" Width="90%">
                    </asp:DropDownList>
                    <%--onselectedindexchanged="cmb_Activo_SelectedIndexChanged"--%>
                </div>
                <div id="div_year">
                    <div class="div_Etiquetas">
                        Año:</div>
                    <asp:DropDownList ID="cmb_year" runat="server" AutoPostBack="False" Width="90%">
                    </asp:DropDownList>
                    <%--onselectedindexchanged="cmb_Activo_SelectedIndexChanged"--%>
                </div>
            </div>
            <div id="div_carga_archivo">
                <div>
                    Archivo:</div>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:FileUpload ID="FileUploadControl" runat="server" Width="90%" Height="25px" CssClass="btn"
                            AutoPostBack="true" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btn_static_Validar" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <div id="div_botones">
                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btn_static_Exportar" />
                    </Triggers>
                    <ContentTemplate>
                        <asp:Button ID="btn_static_Validar" CssClass="btn" Text="Validar" runat="server"
                            Style="width: 20%; text-align: center;" OnClientClick="mostrar_procesar(1);"
                            OnClick="btn_static_Validar_Click" />
                        <asp:Button ID="btn_Guardar" CssClass="btn" Text="Guardar" runat="server" Style="width: 20%;
                            text-align: center;" Enabled="false" OnClientClick="mostrar_procesar(1);" OnClick="btn_static_Guardar_Click"
                            ToolTip="Boton desabilitado, se habilita cuando el archivo este correcto a guardar." />
                        <asp:Button ID="btn_static_Exportar" CssClass="btn" Text="Descargar" runat="server"
                            Style="width: 20%; text-align: center;" OnClick="btn_static_Exportar_Click" />
                        <asp:Button ID="dialog_link" CssClass="btn" Text="Genera Detalle" runat="server"
                            Style="width: 20%; text-align: center;" /><%--OnClientClick="mostrar_procesar();"--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
        <div id="div_grilla_carga_masiva">
            <%--<div style="width: 100%; height: 100%; z-index: 1; position: absolute" >       --%>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div id="divGridView" class="Marco">
                        <asp:GridView ID="GridViewPrograma" runat="server" ShowHeader="true" ShowFooter="true"
                            AutoGenerateColumns="false" GridLines="None" AllowPaging="true" PageSize="50"
                            EnableRowsCache="false" CellPadding="10" KeyFieldName="UT_INSTALACION, NUM_SAP_EQUIPO, ACTIVIDAD"
                            OnPageIndexChanging="GridViewPrograma_PageIndexChanging">
                            <HeaderStyle CssClass="GridHeader" />
                            <RowStyle CssClass="GridRow" Wrap="false" />
                            <AlternatingRowStyle CssClass="GridAlternateRow" />
                            <Columns>
                                <asp:BoundField ItemStyle-Width="200px" DataField="ESTATUS" HeaderText="ESTATUS" />
                                <asp:BoundField ItemStyle-Width="500px" DataField="UT_INSTALACION" HeaderText="UT INSTALACION" />
                                <asp:BoundField ItemStyle-Width="200px" DataField="DENOMINACION_DE_LA_INSTALACION"
                                    HeaderText="DENOMINACION DE LA INSTALACION" />
                                <asp:BoundField ItemStyle-Width="200px" DataField="TIPO_EQUIPO" HeaderText="TIPO EQUIPO" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="CLAVE_EQUIPO" HeaderText="CLAVE"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="DENOMINACION_DE_EQUIPO_PRINCIPAL"
                                    HeaderText="DENOMINACION DE EQUIPO PRINCIPAL" />
                                <asp:BoundField ItemStyle-Width="50px" DataField="TIPO_ACTIVIDAD_MANTENIMIENTO" HeaderText="TIPO ACTIVIDAD MANTENIMIENTO"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="100px" DataField="CLAVE_SAP_TIPO_ACTIVIDAD" HeaderText="CLAVE SAP TIPO ACTIVIDAD"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="100px" DataField="PROGRAMA_PRESUPUESTAL" HeaderText="PROGRAMA PRESUPUESTAL"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="250px" DataField="ACTIVIDAD_MANTENIMIENTO" HeaderText="ACTIVIDAD MANTENIMIENTO" />
                                <asp:BoundField ItemStyle-Width="250px" DataField="ACTIVIDAD" HeaderText="ACTIVIDAD" />
                                <asp:BoundField ItemStyle-Width="250px" DataField="ACTIVIDAD_ESPECIFICA" HeaderText="ACTIVIDAD ESPECIFICA" />
                                <asp:BoundField ItemStyle-Width="80px" DataField="UNIDADES" HeaderText="UNIDAD" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="PRECIO_UNIT_ADM" HeaderText="PRECIO UNIT ADM"
                                    DataFormatString="{0:N2}" ItemStyle-Wrap="false" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="PRECIO_UNIT_TER" HeaderText="PRECIO UNIT TER"
                                    DataFormatString="{0:N2}" ItemStyle-Wrap="false" />
                                <asp:BoundField ItemStyle-Width="50px" DataField="FRECUENCIA" HeaderText="FRECUENCIA"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="50px" DataField="FECHA_INICIO_MANTENIMIENTO" HeaderText="FECHA INICIO MANTENIMIENTO"
                                    DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="50px" DataField="ANIO" HeaderText="ANIO" />
                                <asp:BoundField ItemStyle-Width="50px" DataField="TOTAL_FIS" HeaderText="TOTAL FIS PROG" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="ENE" HeaderText="ENE" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FEB" HeaderText="FEB" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="MAR" HeaderText="MAR" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="ABR" HeaderText="ABR" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="MAY" HeaderText="MAY" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="JUN" HeaderText="JUN" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="JUL" HeaderText="JUL" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="AGO" HeaderText="AGO" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="SEP" HeaderText="SEP" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="OCT" HeaderText="OCT" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="NOV" HeaderText="NOV" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="DIC" HeaderText="DIC" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_ENE" HeaderText="ENE FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_FEB" HeaderText="FEB FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_MAR" HeaderText="MAR FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_ABR" HeaderText="ABR FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_MAY" HeaderText="MAY FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_JUN" HeaderText="JUN FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_JUL" HeaderText="JUL FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_AGO" HeaderText="AGO FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_SEP" HeaderText="SEP FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_OCT" HeaderText="OCT FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_NOV" HeaderText="NOV FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="FIN_DIC" HeaderText="DIC FIN" DataFormatString="{0:N2}" />
                                <asp:BoundField ItemStyle-Width="20px" DataField="TOTAL_FIN" HeaderText="TOTAL FIN PROG"
                                    DataFormatString="{0:N2}" />
                            </Columns>
                            <PagerStyle HorizontalAlign="left" Font-Bold="true" Font-Size="14px" />
                        </asp:GridView>
                    </div>
                    <!-- divGridViewEquipos -->
                </ContentTemplate>
            </asp:UpdatePanel>
            <%--  </div>  --%>
        </div>
        <!-- div_Contenido -->
        <div id="div_Pie" style="min-width: 900px;">
            <div style="padding-left: 10px; padding-top: 4px; min-width: 500px;">
                <div style="float: left; width: 355px;">
                    <span>Captura del Programa de Mantenimiento (Planeación)</span></div>
                <div style="float: left; width: 10px;">
                    <img src="../Img/login/navspacer.jpg" alt="" width="1" height="20" />
                </div>
            </div>
        </div>
        <!------------------------- Ventana de Mensajes---------------display:none;---->
        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btn_CerrarMensaje" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel_FondoModal" runat="server" CssClass="Panel_FondoModal">
                    <div id="Div_Mensajes">
                        <div id="Div_Titulo_Mensaje">
                            <h1>
                                Aviso
                            </h1>
                        </div>
                        <div id="Div_Mensaje_Texto">
                            <div id="Img_Mensaje">
                                <asp:Image ID="img_info" runat="server" ImageUrl="../imagenes/sistema/information.jpg"
                                    alt="" Height="99.5%" Width="99%" />
                            </div>
                            <div id="Contenido_Mensaje">
                                <asp:Label ID="lbl_Mensaje" runat="server" Text="" ForeColor="#000"></asp:Label>
                            </div>
                            <div id="div_datosGrid">
                                <asp:Label ID="lbl_datosGrid" runat="server" Text="" Font-Size="13px" ForeColor="#000"></asp:Label>
                            </div>
                        </div>
                        <div id="Div_Mensaje_Botones">
                            <asp:Button ID="btn_CerrarMensaje" runat="server" Text="Aceptar" CssClass="btn" OnClick="btn_CerrarMensaje_Click" />
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <!-------------Loading---------------------------------------------------------->
        <div id="Bloqueo_div" style="display: none; top: 19%; width: 99%; height: 80%; background: rgba(241, 245, 233, 0.5);
            position: absolute; z-index: 501;">
        </div>
        <div id="procesando_div" class="sombreado" style="display: none; left: 45%; top: 37%;
            width: 100px; height: 85px; background: #ffffff; border: solid 1px #c1c1c1; text-align: center;
            position: absolute; z-index: 1000;">
            <div style="text-align: center;">
                <img src="../imagenes/sistema/ajax_loader.gif" id="procesando_gif" width="60px" height="60px"
                    align="center" />
            </div>
            <div style="clear: both; width: 100px; text-align: center;">
                Procesando..
            </div>
        </div>
    </form>
</body>
</html>
