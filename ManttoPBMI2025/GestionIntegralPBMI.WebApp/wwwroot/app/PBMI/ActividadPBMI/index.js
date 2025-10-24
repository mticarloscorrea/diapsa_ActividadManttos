
const CargaActividadPBMIIndex = (function () {
    const $tabla = $('#tabla-pbmi');
    const urls = {
        consultar: '/CargaActividadPBMI/Consultar',
        consultarPorId: '/CargaActividadPBMI/ConsultarPorClave',
        agregar: '/CargaActividadPBMI/Agregar',
        actualizar: (id) => `/CargaActividadPBMI/Actualizar/${id}`,
        eliminar: (id) => `/CargaActividadPBMI/Eliminar/${id}`,
        subdirecciones: '/CargaActividadPBMI/ObtenerSubdirecciones',
        cargarExcel: '/CargaActividadPBMI/CargarArchivoActividadInstalacion',
        calcularPBMI: '/CargaActividadPBMI/CarcularActividadesPBMI',
        obtenerAnios: '/AutorizaActividad/ObtenerAnios',
        obtenerSubdirecciones: '/Filtros/ConsultarSubdirecciones',
        obtenerActivos: '/Filtros/ObtenerActivos',
        obtenerGruposInstalacionesDuctos: '/Filtros/ObtenerGrupoInstalacionesDuctos',
        obtenerInstalaciones: '/Filtros/ObtenerInstalaciones',
        obtenerUbicacionesTecnicas: '/Filtros/ObtenerUbicacionesTecnicas',
        obtenerTiposEquipos: '/Filtros/ObtenerTiposEquipos',
        obtenerPots: '/CargaActividadPBMI/getPots',
        descargarExcel: '/CargaActividadPBMI/DescargarFormato',
    };
    let datatable;

    /*const initDatatable = () => {
        $('#loader-overlay').hide();
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'clave' },
                { data: 'descripcion' },
                { data: 'nombreSubdireccion' },
                { data: 'usuarioCreacion' },
                {
                    data: 'fechaCreacion',
                    render: data => new Date(data).toLocaleDateString()
                },
                {
                    data: 'id',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="CargaActividadPBMIIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CargaActividadPBMIIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };   */

    const initDatatable = () => {
        $('#loader-overlay').hide();
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'idActividadPBMI' },
                { data: 'descripcionActivo' },
                { data: 'idInstalacionUT' },
                { data: 'descripcionInstalacion' },
                { data: 'grupoInstalacion' },
                { data: 'anioEjecucion' },
                { data: 'descripcionPot' },
                { data: 'numeroSAPEquipo' },
                { data: 'descripcionEquipo' },
                { data: 'tagEquipo' },
                { data: 'condicionOperativa' },
                { data: 'numeroSAPInferior' },
                { data: 'descripcionEquipoInferior' },
                { data: 'descripcionTipoEquipo' },
                { data: 'descripcionTipoMantenimiento' },
                { data: 'descripcionEspecialidad' },
                { data: 'planSAP' },
                { data: 'descripcionClasificacionActividad' },
                { data: 'descripcionTipoAnomalia' },
                { data: 'descripcionSubclasificacionActividad' },
                { data: 'descripcionActividadPrincipal' },
                { data: 'descripcionSubActividad' },
                { data: 'descripcionAmpliada' },
                { data: 'clavePrograma' },
                { data: 'descripcionInstalacionK' },
                { data: 'horasHombreActividad' },
                { data: 'descripcionActividadGAE' },
                { data: 'fechaUltimoMantenimiento' },
                { data: 'frecuenciaDescGam' },
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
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

    const cargarComboInstalacionesDuctos = function (activoId) {
        $.get(urls.obtenerGruposInstalacionesDuctos, { activoId }, function (data) {
            const $combo = $('#filtroInstalacionDucto');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboTiposEquipos = function () {
        $.get(urls.obtenerTiposEquipos, function (data) {
            const $combo = $('#filtroTiposEquipos');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboUbicacionesTecnicas = function (activoId, grupoId) {
        $.get(urls.obtenerUbicacionesTecnicas, { activoId, grupoId }, function (data) {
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
            $('#filtroActivo', '#filtroInstalacion', '#filtroInstalacionDucto').empty().append('<option value="">Seleccione...</option>');
        });

        $('#filtroActivo').on('change', function () {
            cargarComboInstalacionesDuctos();
            $('#filtroInstalacionDucto', '#filtroInstalacion').empty().append('<option value="">Seleccione...</option>');
        });

        $('#filtroInstalacionDucto').on('change', function () {
            const activoId = $('#filtroActivo').val()
            const grupoId = $('#filtroInstalacionDucto').val()
            cargarComboUbicacionesTecnicas(activoId, grupoId);
            $('#filtroInstalacion').empty().append('<option value="">Seleccione...</option>');

            if (grupoId == '2') {
                $('#filtroInstalacion').hide(true);
                $('#filtroInstalacionLabel').hide(true);
            } else {
                $('#filtroInstalacion').show(true);
                $('#filtroInstalacionLabel').show(true);
            }

        });
    };

    const validarForms = () => {
        $('#form-carga-pronostico-pot').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const data = {
                    Clave: $(form).find('[name=Clave]').val(),
                    Descripcion: $(form).find('[name=Descripcion]').val(),
                    ClaveSubdireccion: $(form).find('[name=ClaveSubdireccion]').val()
                };

                $.ajax({
                    url: urls.agregar,
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-agregar').modal('hide');
                            datatable.ajax.reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }                     
        });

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

            if ($('#filtroInstalacionDucto').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione una instalación / ducto.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            } else if ($('#filtroInstalacionDucto').val() == '1') {
                if ($('#filtroInstalacion').val() == '') {
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'warning',
                        title: 'Seleccione una ubicación técnica.',
                        showConfirmButton: false,
                        timer: 2500
                    });
                    return;
                }
            }

            if ($('#filtroTiposEquipos').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un tipo de equipo.',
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
            formData.append('chkSipom', $('#chkSipom').is(':checked'));
            formData.append('tipoPrograma', $('input[name="tipoPrograma"]:checked').val());
            var permisos = [];
            $('input[name="permisos"]:checked').each(function () { permisos.push($(this).val()); });
            for (var i = 0; i < permisos.length; i++) {
                formData.append('permisos', permisos[i]);
            }
            formData.append('programar', $('input[name="programar"]:checked').val());
            var numAniosMulti = $('#anioBaseMulti').is(':checked') ? $('#numAniosMulti').val() : 0;
            formData.append('numAniosMulti', numAniosMulti);
            formData.append('programaFinanciero', $('input[name="programaFinanciero"]:checked').val());
            formData.append('filtroActivo', $('#filtroActivo').val() || null);
            formData.append('filtroSubdireccion', $('#filtroSubdireccion').val() || null);
            formData.append('filtroInstalacion', $('#filtroInstalacion').val() || null);
            formData.append('filtroAnio', $('#filtroAnio').val() || null);
            formData.append('filtroPot', $('#filtroPot').val() || null);
            formData.append('filtroTipoEquipo', $('#filtroTiposEquipos').val() || null);
            formData.append('filtroGrupo', $('#filtroInstalacionDucto').val() || null);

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
                        link.download = 'ErroresPronostico.xlsx';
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

        // --- Lógica para cargar archivo y enviar todos los parámetros al backend ---
        $('#btnCalcularPBMI').on('click', function () {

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

            if ($('#filtroInstalacionDucto').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione una instalación / ducto.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            } else if ($('#filtroInstalacionDucto').val() == '1') {
                if ($('#filtroInstalacion').val() == '') {
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'warning',
                        title: 'Seleccione una ubicación técnica.',
                        showConfirmButton: false,
                        timer: 2500
                    });
                    return;
                }
            }

            if ($('#filtroTiposEquipos').val() == '') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Seleccione un tipo de equipo.',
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

            // Mostrar loader
            $('#loader-overlay').fadeIn(150);
            var formData = new FormData();
            formData.append('chkSipom', $('#chkSipom').is(':checked'));
            formData.append('tipoPrograma', $('input[name="tipoPrograma"]:checked').val());
            var permisos = [];
            $('input[name="permisos"]:checked').each(function () { permisos.push($(this).val()); });
            for (var i = 0; i < permisos.length; i++) {
                formData.append('permisos', permisos[i]);
            }
            formData.append('programar', $('input[name="programar"]:checked').val());
            var numAniosMulti = $('#anioBaseMulti').is(':checked') ? $('#numAniosMulti').val() : 0;
            formData.append('numAniosMulti', numAniosMulti);
            formData.append('programaFinanciero', $('input[name="programaFinanciero"]:checked').val());
            formData.append('filtroActivo', $('#filtroActivo').val() || null);
            formData.append('filtroSubdireccion', $('#filtroSubdireccion').val() || null);
            formData.append('filtroInstalacion', $('#filtroInstalacion').val() || null);
            formData.append('filtroAnio', $('#filtroAnio').val() || null);
            formData.append('filtroPot', $('#filtroPot').val() || null);
            formData.append('filtroTipoEquipo', $('#filtroTiposEquipos').val() || null);
            formData.append('filtroGrupo', $('#filtroInstalacionDucto').val() || null);

            $.ajax({
                url: urls.calcularPBMI,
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
                        link.download = 'ErroresCalculo.xlsx';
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
                            title: 'Operación procesada correctamente..',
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
                        title: 'Error al realizar el calculo.',
                        showConfirmButton: false,
                        timer: 350000
                    });
                }
            });
        });


        $('#form-editar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $(form).find('[name=Id]').val();
                const data = {
                    Clave: $(form).find('[name=Clave]').val(),
                    Descripcion: $(form).find('[name=Descripcion]').val(),
                    ClaveSubdireccion: $(form).find('[name=ClaveSubdireccion]').val()
                };

                $.ajax({
                    url: urls.actualizar(id),
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-editar').modal('hide');
                            datatable.ajax.reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });


        // --- Calcular Pronóstico ---
        $('#btnDescargarFormato').on('click', function () {
            $(this).prop('disabled', true).text('Descargando Plantilla...');

            $.ajax({
                url: urls.descargarExcel,
                type: 'POST',
                processData: false,
                contentType: false,
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {
                    $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                    var contentType = xhr.getResponseHeader('Content-Type');
                    // Es un archivo Excel, forzar descarga
                    var blob = new Blob([data], { type: contentType });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = 'Formato PBMI 2026.xlsx';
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
            cargarComboTiposEquipos();
            cargarPots();
            bindEventos();

        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    CargaActividadPBMIIndex.init();
});
