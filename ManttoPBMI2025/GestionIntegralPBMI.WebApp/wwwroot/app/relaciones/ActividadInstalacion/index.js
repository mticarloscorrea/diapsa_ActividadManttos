
const RelActividadInstalacionIndex = (function () {
    const $tabla = $('#tabla-activo-produccion');
    const urls = {
        consultar: '/RelActividadInstalacion/Consultar',
        consultarPorId: '/RelActividadInstalacion/ConsultarPorClave',
        agregar: '/RelActividadInstalacion/Agregar',
        actualizar: (id) => `/RelActividadInstalacion/Actualizar/${id}`,
        eliminar: (id) => `/RelActividadInstalacion/Eliminar/${id}`,
        subdirecciones: '/RelActividadInstalacion/ObtenerSubdirecciones',
        cargarExcel: '/RelActividadInstalacion/CargarArchivoActividadInstalacion'
    };
    let datatable;

    const initDatatable = () => {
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
                        <button class="btn btn-outline-primary btn-sm" onclick="RelActividadInstalacionIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="RelActividadInstalacionIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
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
            var numAniosMulti = $('#anioBaseMulti').is(':checked') ? $('#numAniosMulti').val() : '';
            formData.append('numAniosMulti', numAniosMulti);
            formData.append('programaFinanciero', $('input[name="programaFinanciero"]:checked').val());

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
                        // Intentar leer como JSON
                        var reader = new FileReader();
                        reader.onload = function () {
                            try {
                                var resp = JSON.parse(reader.result);
                                if (resp.success) {
                                    Swal.fire({
                                        toast: true,
                                        position: 'top-end',
                                        icon: 'success',
                                        title: 'Archivo procesado correctamente.',
                                        showConfirmButton: false,
                                        timer: 2500
                                    });
                                } else {
                                    Swal.fire({
                                        toast: true,
                                        position: 'top-end',
                                        icon: 'error',
                                        title: 'Error al procesar el archivo.',
                                        showConfirmButton: false,
                                        timer: 3500
                                    });
                                }
                            } catch (e) {
                                Swal.fire({
                                    toast: true,
                                    position: 'top-end',
                                    icon: 'error',
                                    title: 'Error inesperado en la respuesta.',
                                    showConfirmButton: false,
                                    timer: 3500
                                });
                            }
                        };
                        reader.readAsText(data);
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
                        timer: 3500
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
    };

    return {
        init: function () {
            initDatatable();
            validarForms();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    RelActividadInstalacionIndex.init();
});
