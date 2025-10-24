const TeamIndex = (function () {
    const $tabla = $('#tabla-team');
    const urls = {
        consultar: '/Catalogs/ConsultarEquipos',
        consultarPorId: '/Catalogs/ConsultarEquipoPorId',
        agregar: '/Catalogs/AgregarEquipo',
        actualizar: (id) => `/Catalogs/ActualizarEquipo/${id}`,
        eliminar: (id) => `/Catalogs/EliminarEquipo/${id}`,
        cargarExcel: '/Catalogs/CargarArchivo',
        descargarExcel: '/Catalogs/DescargarFormato',
        catalogos: '/Filtros/ObtenerCatalogosEquipos',
        obtenerUbicacionesTecnicas: '/Filtros/ObtenerUbicacionesTecnicas',
    };
    let datatable;
    let catalogos = {};
    let grupoId = 1;

    const cargarCatalogos = async () => {
        const res = await $.get(urls.catalogos);
        catalogos = res;
        rellenarSelect('IdActivoProduccion', catalogos.activos, true);
        rellenarSelect('IdTipoEquipo', catalogos.tiposEquipos, true);
        rellenarSelect('CondicionOperativa', catalogos.condiciones);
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
        $('#loader-overlay').fadeOut(150);
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idEquipo' },
                { data: 'numeroSAPEquipo' },
                { data: 'descripcionEquipo' },
                { data: 'tagEquipo' },
                { data: 'condicionOperativa' },
                { data: 'instalacionNombre' },
                { data: 'tipoEquipoNombre' },
                { data: 'activoProduccionNombre' },
                {
                    data: 'idEquipo',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="TeamIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="TeamIndex.eliminar(${id})">
                                <i class='ri-delete-bin-2-line'></i>
                            </button>`;
                    }
                }
            ],
            lengthChange: false,
            scrollX: true,
            responsive: true,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip',
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json'
            }
        });
    };

    const bindEventos = function () {
        console.log('Inicio');

        $('#form-team').find('[name=IdActivoProduccion]').on('change', function () {
            console.log('Inicio change');
            const activoId = $(this).val();
            const $form = $('#form-team');
            cargarComboUbicacionesTecnicas($form, activoId);
            $form.find('[name=IdInstalacion]').empty().append('<option value="">Seleccione</option>'); 
        });
    };

    // por ser instalaciones siempre debe de ser 1
    const cargarComboUbicacionesTecnicas = function async(form, activoId) {
        $.get(urls.obtenerUbicacionesTecnicas, { activoId, grupoId }, function (data) {
            const $combo = form.find('[name=IdInstalacion]');
            $combo.empty().append('<option value="">Seleccione</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarCatalogosEditar = async (form, res) => {
        cargarComboUbicacionesTecnicas(form, res.idActivoProduccion);
    };

    const abrirModalAgregar = async () => {
        $('#form-team')[0].reset();
        await cargarCatalogos();
        $('#form-team input[name=IdEquipo]').val('');
        $('#modalTeamLabel').text('Agregar Equipo');
        $('#modal-team').modal('show');
    };

    const abrirModalEditar = async (id) => {
        $.get(urls.consultarPorId + '/' + id, async function (res) {
            if (res) {
                const form = $('#form-team');
                await cargarCatalogos();

                form.find('[name=IdActivoProduccion]').val(res.idActivoProduccion);

                // No me cargan las segunda selecciones
                await cargarCatalogosEditar(form, res);
                console.log(res.idInstalacion)

                form.find('[name=IdEquipo]').val(res.idEquipo);
                form.find('[name=NumeroSAPEquipo]').val(res.numeroSAPEquipo);
                form.find('[name=DescripcionEquipo]').val(res.descripcionEquipo);
                form.find('[name=TagEquipo]').val(res.tagEquipo);
                form.find('[name=CondicionOperativa]').val(res.condicionOperativa);

                form.find('[name=IdTipoEquipo]').val(res.idTipoEquipo);
                $('#modalTeamLabel').text('Editar Equipo');
                $('#modal-team').modal('show');

                setTimeout(() => {
                    form.find('[name=IdInstalacion]').val(res.idInstalacion);
                }, 100);
            } else {
                Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
            }
        });
    };

    const eliminar = (id) => {
        Swal.fire({
            title: '¿Deseas eliminar este registro?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: urls.eliminar(id),
                    method: 'DELETE'
                })
                    .done(res => {
                        if (res.success) {
                            Swal.fire('Eliminado', res.message, 'success');
                            datatable.ajax.reload();
                        } else {
                            Swal.fire('Advertencia', res.message, 'warning');
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error al eliminar.', 'error'));
            }
        });
    };

    const validarForm = () => {
        $('#form-team').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdEquipo]').val();
            const data = {
                NumeroSAPEquipo: $(this).find('[name=NumeroSAPEquipo]').val(),
                DescripcionEquipo: $(this).find('[name=DescripcionEquipo]').val(),
                TagEquipo: $(this).find('[name=TagEquipo]').val(),
                CondicionOperativa: $(this).find('[name=CondicionOperativa]').val(),
                IdTipoEquipo: $(this).find('[name=IdTipoEquipo]').val(),
                IdActivoProduccion: $(this).find('[name=IdActivoProduccion]').val(),
                IdInstalacion: $(this).find('[name=IdInstalacion]').val(),

            };
            let url, method;
            if (!id) {
                url = urls.agregar;
                method = 'POST';
            } else {
                url = urls.actualizar(id);
                method = 'POST';
            }
            $.ajax({
                url: url,
                method: method,
                contentType: 'application/json',
                data: JSON.stringify(data)
            })
                .done(res => {
                    if (res.success) {
                        Swal.fire('Éxito', res.message, 'success');
                        $('#modal-team').modal('hide');
                        datatable.ajax.reload();
                    } else {
                        Swal.fire('Advertencia', res.message, 'warning');
                    }
                })
                .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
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
                        link.download = 'Errores equipos.xlsx';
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
                    link.download = 'Carga Masiva Equipos.xlsx';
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
            validarForm();
            bindEventos();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    TeamIndex.init();
});