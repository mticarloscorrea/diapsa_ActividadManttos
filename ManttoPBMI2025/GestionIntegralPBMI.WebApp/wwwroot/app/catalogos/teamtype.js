// teamtype.js - Modular JS para catálogo de Tipos de Equipo con DataTables, Bootstrap Modal y SweetAlert
const TeamTypeIndex = (function () {
    const $tabla = $('#tabla-teamtype');
    let datatable;

    const urls = {
        consultar: '/Catalogs/ConsultarTiposEquipo',
        consultarPorId: '/Catalogs/ConsultarTipoEquipoPorId',
        agregar: '/Catalogs/AgregarTipoEquipo',
        actualizar: (id) => `/Catalogs/ActualizarTipoEquipo/${id}`,
        eliminar: (id) => `/Catalogs/EliminarTipoEquipo/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idTipoEquipo' },
                { data: 'descripcionTipoEquipo' },
                { data: 'codigoTipoEquipo' },
                {
                    data: 'idTipoEquipo',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="TeamTypeIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="TeamTypeIndex.eliminar(${id})">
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
        $('#form-teamtype')[0].reset();
        $('#form-teamtype input[name=IdTipoEquipo]').val('');
        $('#modalTeamTypeLabel').text('Agregar Tipo de Equipo');
        $('#modal-teamtype').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res) {
                const form = $('#form-teamtype');
                form.find('[name=IdTipoEquipo]').val(res.idTipoEquipo);
                form.find('[name=DescripcionTipoEquipo]').val(res.descripcionTipoEquipo);
                form.find('[name=CodigoTipoEquipo]').val(res.codigoTipoEquipo);
                $('#modalTeamTypeLabel').text('Editar Tipo de Equipo');
                $('#modal-teamtype').modal('show');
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
        $('#form-teamtype').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdTipoEquipo]').val();
            const data = {
                DescripcionTipoEquipo: $(this).find('[name=DescripcionTipoEquipo]').val(),
                CodigoTipoEquipo: $(this).find('[name=CodigoTipoEquipo]').val()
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
                        $('#modal-teamtype').modal('hide');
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
    TeamTypeIndex.init();
});
