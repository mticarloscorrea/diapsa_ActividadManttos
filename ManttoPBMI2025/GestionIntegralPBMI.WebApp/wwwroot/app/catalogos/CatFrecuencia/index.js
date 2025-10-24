const CatFrecuenciaIndex = (function () {
    const $tabla = $('#tabla-frecuencia');
    const urls = {
        consultar: '/CatFrecuencia/Consultar',
        consultarPorId: '/CatFrecuencia/ConsultarPorId',
        agregar: '/CatFrecuencia/Agregar',
        actualizar: (id) => `/CatFrecuencia/Actualizar/${id}`,
        eliminar: (id) => `/CatFrecuencia/Eliminar/${id}`
    };
    let datatable;

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'frecuencia' },
                { data: 'frecuenciaDecimal' },
                { data: 'frecuenciaDescGAM' },
                { data: 'usuarioCreacion' },
                {
                    data: 'fechaCreacion',
                    render: data => new Date(data).toLocaleDateString()
                },
                {
                    data: 'idFrecuencia',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="CatFrecuenciaIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatFrecuenciaIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };

    const abrirModalAgregar = () => {
        const $form = $('#form-agregar');
        $form[0].reset();
        $('#modal-agregar').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (res) {
                const $form = $('#form-editar');
                $form.find('[name=Id]').val(res.idFrecuencia);
                $form.find('[name=Frecuencia]').val(res.frecuencia);
                $form.find('[name=FrecuenciaDecimal]').val(res.frecuenciaDecimal);
                $form.find('[name=FrecuenciaDescGAM]').val(res.frecuenciaDescGAM);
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
        $('#form-agregar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const data = {
                    Frecuencia: $(form).find('[name=Frecuencia]').val(),
                    FrecuenciaDecimal: $(form).find('[name=FrecuenciaDecimal]').val(),
                    FrecuenciaDescGAM: $(form).find('[name=FrecuenciaDescGAM]').val()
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

        $('#form-editar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $(form).find('[name=Id]').val();
                const data = {
                    Frecuencia: $(form).find('[name=Frecuencia]').val(),
                    FrecuenciaDecimal: $(form).find('[name=FrecuenciaDecimal]').val(),
                    FrecuenciaDescGAM: $(form).find('[name=FrecuenciaDescGAM]').val()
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
    CatFrecuenciaIndex.init();
});
