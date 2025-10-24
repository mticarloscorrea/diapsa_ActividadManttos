
var URLGetReporteObtenerReporteActividadMantto = '/Pronostico/ObtenerReporteActividadMantto';

var reportesMantto = function () {
    return {
        init: function () {
  
            reportesMantto.updateButtonState();

            $('#filtro-anio-Report').on('change keyup', function () {
                reportesMantto.updateButtonState();
            });

            reportesMantto.observeInputChanges();

     
        },

        updateButtonState: function () {
            let anio = $('#filtro-anio-Report').val();
            let isValid = true;

            if (!anio || anio === "0") {
                isValid = false;
            }

            $('#btnContrato, #btnExportPDF, #btnExportExcel').prop('disabled', !isValid);
        },

        observeInputChanges: function () {
            const observerConfig = { attributes: true, childList: false, subtree: false, characterData: true };

            let inputs = ['#filtro-anio-Report'];

            inputs.forEach(selector => {
                let targetNode = document.querySelector(selector);
                if (targetNode) {
                    let observer = new MutationObserver(function () {
                        reportesMantto.updateButtonState();
                    });

                    observer.observe(targetNode, observerConfig);
                }
            });

            setInterval(() => reportesMantto.updateButtonState(), 500);
        },

    

        getReporte: function (tipo, esVisualizado) {
            let anio = $('#filtro-anio-Report').val();
    
     

            $.ajax({
                url: URLGetReporteObtenerReporteActividadMantto,
                method: "GET",
                beforeSend: function () {
                  /*  loading.show();*/
                },
                data: {
                   
                    Anio: anio,
                    tipo_reporte: tipo
                },
                xhrFields: { responseType: 'blob' },
                success: function (data, status, xhr) {
                    let blob = new Blob([data], { type: xhr.getResponseHeader('Content-Type') });
                    let pdfURL = window.URL.createObjectURL(blob);
                    if (esVisualizado) {
                        RenderPDF.renderizarPDF(pdfURL, 'page-fit');
                    } else {
                        let link = document.createElement('a');
                        link.href = pdfURL;
                        link.download = `Mannto_${anio}.${tipo == 'ExcelOpenXml' ? 'xlsx' : 'pdf'}`;
                        document.body.appendChild(link);
                        link.click();
                        document.body.removeChild(link);
                    }
                   /* loading.hide();*/
                },
                error: function () {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error al generar el reporte',
                        text: 'No se pudo generar el reporte. Intente nuevamente.'
                    });
                  /*  loading.hide();*/
                },
                complete: function () {
                 /*   loading.hide();*/
                }
            });
        }
    }
}();

$(document).ready(function () {
    reportesMantto.init();

 



    $('#btnContrato').on('click', function (event) {




        event.preventDefault();
        reportesMantto.getReporte("PDF", true);
    });

    $('#btnExportPDF').on('click', function (event) {
        event.preventDefault();
        reportesMantto.getReporte("PDF", false);
    });

    $('#btnExportExcel').on('click', function (event) {
        event.preventDefault();
        reportesMantto.getReporte("ExcelOpenXml", false);
    });



 
});
