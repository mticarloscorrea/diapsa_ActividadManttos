
const CargaMasivaAutorizacionesIndex = (function () {
    const urls = {
        obtenerAnios: '/AutorizaActividad/ObtenerAnios',
        obtenerSubdirecciones: '/Filtros/ConsultarSubdirecciones',
        obtenerActivos: '/Filtros/ObtenerActivos',
        obtenerInstalaciones: '/Filtros/ObtenerInstalaciones',
        obtenerPots: '/CargaMasivaAutorizaciones/getPots',
        cargarExcel: '/CargaMasivaAutorizaciones/CargarArchivoActividadInstalacion',
        descargarExcel: '/CargaMasivaAutorizaciones/DescargarFormato',
    };
    let datatable;

    const initDatatable = () => {
        $('#loader-overlay').hide();
    };

    const cargarComboSubdirecciones = function () {
        $.get(urls.obtenerSubdirecciones, function (data) {
            const $combo = $('#filtroSubdireccion');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboAnios = function () {
        $.get(urls.obtenerAnios, function (data) {
            const $combo = $('#filtroAnio');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item}">${item}</option>`);
            });
        });
    };

    const cargarPots = function () {
        $.get(urls.obtenerPots, function (data) {
            const $combo = $('#filtroPot');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.value}">${item.text}</option>`);
            });
        });
    };

    const cargarComboActivos = function (subdireccionId) {
        $.get(urls.obtenerActivos, { subdireccionId }, function (data) {
            const $combo = $('#filtroActivo');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboInstalaciones = function (activoId) {
        $.get(urls.obtenerInstalaciones, { activoId }, function (data) {
            const $combo = $('#filtroInstalacion');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarSubdirecciones = async ($select, valorSeleccionado = null) => {
        const res = await $.get(urls.subdirecciones);
        $select.empty().append(`<option value="">Seleccione</option>`);
        res.forEach(x => {
            const selected = valorSeleccionado === x.clave ? 'selected' : '';
            $select.append(`<option value="${x.clave}" ${selected}>${x.descripcion}</option>`);
        });
    };



    const abrirModalAgregar = () => {
        const $form = $('#form-carga-pronostico-pot');
        $form[0].reset();
        cargarSubdirecciones($form.find('[name=ClaveSubdireccion]'));
        $('#modal-agregar').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (res) {
                const $form = $('#form-editar');
                $form.find('[name=Id]').val(res.id);
                $form.find('[name=Clave]').val(res.clave).prop('readonly', true);
                $form.find('[name=Descripcion]').val(res.descripcion);
                cargarSubdirecciones($form.find('[name=ClaveSubdireccion]'), res.claveSubdireccion);
                $('#modal-editar').modal('show');
            } else {
                Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
            }
        });
    };

    const eliminar = (id) => {
        Swal.fire({
            title: '¿Eliminar?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar'
        }).then(result => {
            if (result.isConfirmed) {
                $.ajax({ url: urls.eliminar(id), method: 'DELETE' })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error');
                        if (res.success) datatable.ajax.reload();
                    })
                    .fail(() => Swal.fire('Error', 'Error en el servidor al eliminar.', 'error'));
            }
        });
    };

    const bindEventos = function () {
        $('#filtroSubdireccion').on('change', function () {
            const subdireccionId = $(this).val();
            cargarComboActivos(subdireccionId);
            $('#filtroActivo', '#filtroInstalacion').empty().append('<option value="">Seleccione...</option>');
        });

        $('#filtroActivo').on('change', function () {
            const activoId = $(this).val();
            cargarComboInstalaciones(activoId);
            $('#filtroInstalacion').empty().append('<option value="">Seleccione...</option>');
        });
    };

    const validarForms = () => {
        // --- Lógica para cargar archivo y enviar todos los parámetros al backend ---
        $('#btnCargarArchivo').on('click', function () {

            if ($('#filtroSubdireccion').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Selecciona una región.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroActivo').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un activo.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroInstalacion').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione una instalación.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroAnio').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un año.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroPot').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un pot.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            var fileInput = $('#archivo')[0];
            if (!fileInput.files.length) {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Selecciona un archivo.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            // Mostrar loader
            $('#loader-overlay').fadeIn(150);

            var file = fileInput.files[0];

            var formData = new FormData();
            formData.append('file', file);
            formData.append('filtroActivo', $('#filtroActivo').val() || null);
            formData.append('filtroSubdireccion', $('#filtroSubdireccion').val() || null);
            formData.append('filtroInstalacion', $('#filtroInstalacion').val() || null);
            formData.append('filtroAnio', $('#filtroAnio').val() || null);
            formData.append('filtroPot', $('#filtroPot').val() || null);

            $.ajax({
                url: urls.cargarExcel,
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {

                    $('#loader-overlay').fadeOut(150);

                    var disposition = xhr.getResponseHeader('Content-Disposition');
                    var contentType = xhr.getResponseHeader('Content-Type');
                    if (contentType && contentType.indexOf('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') !== -1) {
                        // Es un archivo Excel, forzar descarga
                        var blob = new Blob([data], { type: contentType });
                        var link = document.createElement('a');
                        link.href = window.URL.createObjectURL(blob);
                        link.download = 'Errores Autorizaciones.xlsx';
                        document.body.appendChild(link);
                        link.click();
                        document.body.removeChild(link);
                        Swal.fire({
                            toast: true,
                            position: 'top-end',
                            icon: 'warning',
                            title: 'Errores encontrados. Descarga el archivo para revisar.',
                            showConfirmButton: false,
                            timer: 3500
                        });
                    } else {
                        Swal.fire({
                            toast: true,
                            position: 'top-end',
                            icon: 'success',
                            title: 'Archivo procesado correctamente.',
                            showConfirmButton: false,
                            timer: 2500
                        });
                    }
                },
                error: function () {
                    $('#loader-overlay').fadeOut(150);
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'error',
                        title: 'Error al subir el archivo.',
                        showConfirmButton: false,
                        timer: 350000
                    });
                }
            });
        });

        // --- Calcular Pronóstico ---
        $('#btnDescargarFormato').on('click', function () {
            $(this).prop('disabled', true).text('Descargando Plantilla...');

            if ($('#filtroSubdireccion').val() == '') {
                $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Selecciona una región.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroActivo').val() == '') {
                $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un activo.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroInstalacion').val() == '') {
                $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione una instalación.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroAnio').val() == '') {
                $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un año.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            if ($('#filtroPot').val() == '') {
                $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un pot.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            $('#loader-overlay').fadeIn(150);

            var formData = new FormData();
            formData.append('filtroActivo', $('#filtroActivo').val() || null);
            formData.append('filtroSubdireccion', $('#filtroSubdireccion').val() || null);
            formData.append('filtroInstalacion', $('#filtroInstalacion').val() || null);
            formData.append('filtroAnio', $('#filtroAnio').val() || null);
            formData.append('filtroPot', $('#filtroPot').val() || null);

            $.ajax({
                url: urls.descargarExcel,
                type: 'POST',
                processData: false,
                data: formData,
                contentType: false,
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {
                    $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                    $('#loader-overlay').fadeOut(150);

                    var contentType = xhr.getResponseHeader('Content-Type');
                    // Es un archivo Excel, forzar descarga
                    var blob = new Blob([data], { type: contentType });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = 'PlantillaAutorizaciones.xlsx';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'success',
                        title: 'Plantilla descargada correctamente',
                        showConfirmButton: false,
                        timer: 3500
                    });
                },
                error: function () {
                    $('#loader-overlay').fadeOut(150);
                    $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                    Swal.fire({ icon: 'error', text: 'Error al descargar plantilla.' });
                }
            });


        });
    };

    return {
        init: function () {
            initDatatable();
            validarForms();
            cargarComboSubdirecciones();
            cargarComboAnios();
            cargarPots();
            bindEventos();

        },
    };
})();

$(document).ready(() => {
    CargaMasivaAutorizacionesIndex.init();
});
