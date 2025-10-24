const SpecialtiesIndex = (function () {
    const $tabla = $('#tabla-specialties');
    let datatable;

    const urls = {
        consultar: '/Catalogs/ConsultarEspecialidades',
        consultarPorId: '/Catalogs/ConsultarEspecialidadPorId',
        agregar: '/Catalogs/AgregarEspecialidad',
        actualizar: (id) => `/Catalogs/ActualizarEspecialidad/${id}`,
        eliminar: (id) => `/Catalogs/EliminarEspecialidad/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idEspecialidad' },
                { data: 'especialidad' },
                {
                    data: 'idEspecialidad',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="SpecialtiesIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="SpecialtiesIndex.eliminar(${id})">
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
        $('#form-specialty')[0].reset();
        $('#form-specialty input[name=IdEspecialidad]').val('');
        $('#modalSpecialtyLabel').text('Agregar Especialidad');
        $('#modal-specialty').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res) {
                const form = $('#form-specialty');
                form.find('[name=IdEspecialidad]').val(res.idEspecialidad);
                form.find('[name=Especialidad]').val(res.especialidad);
                $('#modalSpecialtyLabel').text('Editar Especialidad');
                $('#modal-specialty').modal('show');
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
        $('#form-specialty').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdEspecialidad]').val();
            const data = {
                Especialidad: $(this).find('[name=Especialidad]').val()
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
                        $('#modal-specialty').modal('hide');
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
    SpecialtiesIndex.init();
});