const CatActividadGAEIndex = (function () {
    const $tabla = $('#tabla-actividad-gae');
    let datatable;

    const urls = {
        consultar: '/CatActividadGAE/Consultar',
        consultarPorId: '/CatActividadGAE/ConsultarPorId',
        agregar: '/CatActividadGAE/Agregar',
        actualizar: (id) => `/CatActividadGAE/Actualizar/${id}`,
        eliminar: (id) => `/CatActividadGAE/Eliminar/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: res => res
            },
            columns: [
                { data: 'idActividadGAE' },
                { data: 'descripcionActividadGAE' },
                { data: 'usuarioCreacion' },
                {
                    data: 'fechaCreacion',
                    render: data => new Date(data).toLocaleDateString()
                },

                {
                    data: 'idActividadGAE',
                    render: id => `
                                <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="CatActividadGAEIndex.abrirModalEditar(${id})">
                                    <i class="mdi mdi-pencil"></i>
                                </button>
                                <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="CatActividadGAEIndex.eliminar(${id})">
                                    <i class="mdi mdi-delete"></i>
                                </button>`

                        
                }

            ],
            

            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip' // search alineado a la derecha
            
        });
    };

    const abrirModalAgregar = () => {
        $('#form-agregar')[0].reset();
        $('#modal-agregar').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res ) {
                const form = $('#form-editar');
                form.find('[name=IdActividadGAE]').val(res.idActividadGAE);
                form.find('[name=DescripcionActividadGAE]').val(res.descripcionActividadGAE);
                $('#modal-editar').modal('show');
            } else {
                Swal.fire('Error', res.message || 'No se pudo cargar el registro.', 'error');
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

    const validarForms = () => {
        $('#form-agregar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const data = {
                    DescripcionActividadGAE: $(form).find('[name=DescripcionActividadGAE]').val()
                };

             
                $.ajax({
                    url: urls.agregar,
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        if (res.success) {
                            Swal.fire('Éxito', res.message, 'success');
                            $('#modal-editar').modal('hide');
                            datatable.ajax.reload();
                        } else {
                            Swal.fire('Advertencia', res.message, 'warning');
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });

        $('#form-editar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $(form).find('[name=IdActividadGAE]').val();
                const data = {
                    DescripcionActividadGAE: $(form).find('[name=DescripcionActividadGAE]').val()
                };

                $.ajax({
                    url: urls.actualizar(id),
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        if (res.success) {
                            Swal.fire('Éxito', res.message, 'success');
                            $('#modal-editar').modal('hide');
                            datatable.ajax.reload();
                        } else {
                            Swal.fire('Advertencia', res.message, 'warning');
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
    CatActividadGAEIndex.init();
});
