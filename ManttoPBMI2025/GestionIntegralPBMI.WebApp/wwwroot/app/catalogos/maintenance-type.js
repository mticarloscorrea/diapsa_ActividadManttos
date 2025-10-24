const MaintenanceTypeIndex = (function () {
    const $tabla = $('#tabla-maintenance-type');
    let datatable;

    const urls = {
        consultar: '/Catalogs/ConsultarTiposMantenimiento',
        consultarPorId: '/Catalogs/ConsultarTipoMantenimientoPorId',
        agregar: '/Catalogs/AgregarTipoMantenimiento',
        actualizar: (id) => `/Catalogs/ActualizarTipoMantenimiento/${id}`,
        eliminar: (id) => `/Catalogs/EliminarTipoMantenimiento/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idTipoMantenimiento' },
                { data: 'descripcionTipoMantenimiento' },
                {
                    data: 'idTipoMantenimiento',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="MaintenanceTypeIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="MaintenanceTypeIndex.eliminar(${id})">
                                <i class='ri-delete-bin-2-line'></i>
                            </button>`;
                    }
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip',
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json'
            }
        });
    };

    const abrirModalAgregar = () => {
        $('#form-maintenance-type')[0].reset();
        $('#form-maintenance-type input[name=IdTipoMantenimiento]').val('');
        $('#modalMaintenanceTypeLabel').text('Agregar Tipo de Mantenimiento');
        $('#modal-maintenance-type').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res) {
                const form = $('#form-maintenance-type');
                form.find('[name=IdTipoMantenimiento]').val(res.idTipoMantenimiento);
                form.find('[name=DescripcionTipoMantenimiento]').val(res.descripcionTipoMantenimiento);
                $('#modalMaintenanceTypeLabel').text('Editar Tipo de Mantenimiento');
                $('#modal-maintenance-type').modal('show');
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
        $('#form-maintenance-type').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdTipoMantenimiento]').val();
            const data = {
                DescripcionTipoMantenimiento: $(this).find('[name=DescripcionTipoMantenimiento]').val()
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
                        $('#modal-maintenance-type').modal('hide');
                        datatable.ajax.reload();
                    } else {
                        Swal.fire('Advertencia', res.message, 'warning');
                    }
                })
                .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
        });
    };

    return {
        init: function () {
            initDatatable();
            validarForm();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    MaintenanceTypeIndex.init();
});