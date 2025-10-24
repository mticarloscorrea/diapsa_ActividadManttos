const CatSubclasificacionIndex = (function () {
    const $tabla = $('#tabla-subclasificaciones');
    const urls = {
        consultar: '/CatSubclasificacion/Consultar',
        consultarPorId: '/CatSubclasificacion/ConsultarPorId',
        agregar: '/CatSubclasificacion/Agregar',
        actualizar: id => `/CatSubclasificacion/Actualizar/${id}`,
        eliminar: id => `/CatSubclasificacion/Eliminar/${id}`,
        catalogos: '/CatSubclasificacion/ObtenerCatalogosDucto',
        cargarExcel: '/CatSubclasificacion/CargarArchivo',
        descargarExcel: '/CatSubclasificacion/DescargarFormato'
    };
    let datatable;
    let catalogos = {};

    const cargarCatalogos = async () => {
        const res = await $.get(urls.catalogos);
        catalogos = res;
        rellenarSelect('IdActivo', catalogos.activos, true);
        rellenarSelect('Proceso', catalogos.procesos);
        rellenarSelect('TipoInstalacion', catalogos.tiposInstalacion);
        rellenarSelect('CondicionOperativa', catalogos.condiciones);
        rellenarSelect('EntidadFederativa', catalogos.entidades);
    };

    const rellenarSelect = (name, items, esObjeto = false) => {
        $(`select[name=${name}]`).each(function () {
            const $sel = $(this);
            $sel.empty().append('<option value="">Seleccione</option>');
            items.forEach(x => {
                const val = esObjeto ? x.id : x;
                const text = esObjeto ? x.texto : x;
                $sel.append(`<option value="${val}">${text}</option>`);
            });
        });
    };

    const initDatatable = () => {
        $('#loader-overlay').hide();
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'idSubClasificacion' },
                { data: 'descripcionSubclasificacion' },
                {
                    data: 'idSubClasificacion',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="CatSubclasificacionIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatSubclasificacionIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };

    const abrirModalAgregar = async () => {
        const $form = $('#form-agregar');
        $form[0].reset();
        await cargarCatalogos();
        $('#modal-agregar').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, async res => {
            if (res) {
                const $form = $('#form-editar');
                await cargarCatalogos();

                $form.find('[name=Id]').val(res.idSubClasificacion);
                $form.find('[name=DescripcionSubclasificacion]').val(res.descripcionSubclasificacion);

                $('#modal-editar').modal('show');
            } else {
                Swal.fire('Error', 'No se pudo cargar la subclasificación.', 'error');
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
        ['agregar', 'editar'].forEach(formId => {
            $(`#form-${formId}`).validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    const id = $(form).find('[name=Id]').val();
                    const data = {};
                    $(form).serializeArray().forEach(x => data[x.name] = x.value);

                    const url = formId === 'agregar' ? urls.agregar : urls.actualizar(id);

                    $.ajax({
                        url,
                        method: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify(data)
                    }).done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $(`#modal-${formId}`).modal('hide');
                            datatable.ajax.reload();
                        }
                    }).fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
                }
            });
        });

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
                        link.download = 'Errores ductos.xlsx';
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
                        datatable.ajax.reload()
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
                        timer: 25000
                    });
                }
            });
        });

        // --- Descargar formato de carga masiva ---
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
                    link.download = 'Carga Masiva Ductos.xlsx';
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
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    CatSubclasificacionIndex.init();
});
