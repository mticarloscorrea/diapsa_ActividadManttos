const SubdirectionsIndex = (function () {
    const $tabla = $('#tabla-subdireccion');
    let datatable;

    const urls = {
        consultar: '/Catalogs/ConsultarSubdirecciones',
        consultarPorId: '/Catalogs/ConsultarSubdireccionPorId',
        agregar: '/Catalogs/AgregarSubdireccion',
        actualizar: (id) => `/Catalogs/ActualizarSubdireccion/${id}`,
        eliminar: (id) => `/Catalogs/EliminarSubdireccion/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idSubdireccion' },
                { data: 'descripcionSubdireccion' },
                {
                    data: 'idSubdireccion',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="SubdirectionsIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="SubdirectionsIndex.eliminar(${id})">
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
        $('#form-subdirection')[0].reset();
        $('#form-subdirection input[name=IdSubdireccion]').val('');
        $('#modalSubdirectionLabel').text('Agregar Subdirección');
        $('#modal-subdirection').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res) {
                const form = $('#form-subdirection');
                form.find('[name=IdSubdireccion]').val(res.idSubdireccion);
                form.find('[name=DescripcionSubdireccion]').val(res.descripcionSubdireccion);
                $('#modalSubdirectionLabel').text('Editar Subdirección');
                $('#modal-subdirection').modal('show');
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
        $('#form-subdirection').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdSubdireccion]').val();
            const data = {
                DescripcionSubdireccion: $(this).find('[name=DescripcionSubdireccion]').val()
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
                        $('#modal-subdirection').modal('hide');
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
    SubdirectionsIndex.init();
});
