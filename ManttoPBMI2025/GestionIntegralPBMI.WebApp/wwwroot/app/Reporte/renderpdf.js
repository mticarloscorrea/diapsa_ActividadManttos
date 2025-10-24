//var RenderPDF = (function () {
//    return {
//        renderizarPDF: async function (pdfURL, zoom = 100) {
//            try {
//                console.log("zoom", zoom);
//                let viewerURL = "/lib/pdfjs-4.10.38-dist/web/viewer.html?file=" + encodeURIComponent(pdfURL) + "#zoom="+zoom;
//                document.getElementById("pdfViewerFrame").src = viewerURL;



//            } catch (error) {
//                console.error("Error al renderizar el PDF:", error);
//            }
//        }
//    }
//}
//) ();
var RenderPDF = (function () {
    return {
        renderizarPDF: async function (pdfURL, zoom = "auto") {
            try {
                console.log("zoom recibido:", zoom);

                // Verifica si el zoom es un número y está en el rango de porcentajes
                let zoomParam = (typeof zoom === "number" && zoom > 0) ? `${zoom}` : "page-fit";

                let viewerURL = "/lib/pdfjs-4.10.38-dist/web/viewer.html?file=" + encodeURIComponent(pdfURL) + "#zoom=" + zoomParam;
                document.getElementById("pdfViewerFrame").src = viewerURL;

            } catch (error) {
                console.error("Error al renderizar el PDF:", error);
            }
        }
    }
})();
