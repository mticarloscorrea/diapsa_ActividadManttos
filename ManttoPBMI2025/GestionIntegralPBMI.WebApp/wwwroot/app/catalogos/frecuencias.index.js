const CatFrecuenciaIndex = (function () {
    const $tabla = $('#tabla-frecuencia');
    const urls = {
        consultar: '/CatFrecuencias/Consultar',
        consultarPorId: '/CatFrecuencias/ConsultarPorClave',
        agregar: '/CatFrecuencias/Agregar',
        actualizar: (id) => `/CatFrecuencias/Actualizar/${id}`,
        eliminar: (id) => `/CatFrecuencias/Eliminar/${id}`
    };
    let datatable;

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'idFrecuencia' },
                { data: 'frecuencia' },
                { data: 'frecuenciaDecimal' },
                { data: 'tipoFrecuencia' },
                { data: 'prioridad' },
                {
                    data: 'idFrecuencia',
                    render: id => `
            <button class="btn btn-outline-primary btn-sm" onclick="CatFrecuenciaIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
            <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatFrecuenciaIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
          `
                }
            ],
            order: [[4, 'asc'], [1, 'asc']],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };

    const abrirModalAgregar = () => { $('#form-agregar-fre')[0].reset(); $('#modal-agregar-fre').modal('show'); };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (res) {
                const $f = $('#form-editar-fre');
                $f.find('[name=Id]').val(res.idFrecuencia);
                $f.find('[name=Frecuencia]').val(res.frecuencia || '');
                $f.find('[name=FrecuenciaDecimal]').val(res.frecuenciaDecimal ?? '');
                $f.find('[name=FrecuenciaDescGAM]').val(res.frecuenciaDescGAM || '');
                $f.find('[name=TipoFrecuencia]').val(res.tipoFrecuencia || '');
                $f.find('[name=Prioridad]').val(res.prioridad ?? '');
                $('#modal-editar-fre').modal('show');
            } else Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
        });
    };

    const eliminar = (id) => {
        Swal.fire({ title: '¿Eliminar?', icon: 'warning', showCancelButton: true, confirmButtonText: 'Sí, eliminar' })
            .then(result => {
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
        $('#form-agregar-fre').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const data = {
                    Frecuencia: $(form).find('[name=Frecuencia]').val() || null,
                    FrecuenciaDecimal: $(form).find('[name=FrecuenciaDecimal]').val() ? parseFloat($(form).find('[name=FrecuenciaDecimal]').val()) : null,
                    FrecuenciaDescGAM: $(form).find('[name=FrecuenciaDescGAM]').val() || null,
                    TipoFrecuencia: $(form).find('[name=TipoFrecuencia]').val() || null,
                    Prioridad: $(form).find('[name=Prioridad]').val() ? parseInt($(form).find('[name=Prioridad]').val(), 10) : null
                };
                $.ajax({ url: urls.agregar, method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) { $('#modal-agregar-fre').modal('hide'); datatable.ajax.reload(); }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });

        $('#form-editar-fre').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $(form).find('[name=Id]').val();
                const data = {
                    Frecuencia: $(form).find('[name=Frecuencia]').val() || null,
                    FrecuenciaDecimal: $(form).find('[name=FrecuenciaDecimal]').val() ? parseFloat($(form).find('[name=FrecuenciaDecimal]').val()) : null,
                    FrecuenciaDescGAM: $(form).find('[name=FrecuenciaDescGAM]').val() || null,
                    TipoFrecuencia: $(form).find('[name=TipoFrecuencia]').val() || null,
                    Prioridad: $(form).find('[name=Prioridad]').val() ? parseInt($(form).find('[name=Prioridad]').val(), 10) : null
                };
                $.ajax({ url: urls.actualizar(id), method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) { $('#modal-editar-fre').modal('hide'); datatable.ajax.reload(); }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };

    return { init: () => { initDatatable(); validarForms(); }, abrirModalAgregar, abrirModalEditar, eliminar };
})();

$(document).ready(() => { CatFrecuenciaIndex.init(); });
