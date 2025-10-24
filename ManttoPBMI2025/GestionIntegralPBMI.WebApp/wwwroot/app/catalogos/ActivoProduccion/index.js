const CatActivoProduccionIndex = (function () {
    const $tabla = $('#tabla-activo-produccion');
    const urls = {
        consultar: '/CatActivoProduccion/Consultar',
        consultarPorId: '/CatActivoProduccion/ConsultarPorClave', // puede llamarse ConsultarPorId si así está en el controlador
        agregar: '/CatActivoProduccion/Agregar',
        actualizar: (id) => `/CatActivoProduccion/Actualizar/${id}`,
        eliminar: (id) => `/CatActivoProduccion/Eliminar/${id}`,
        subdirecciones: '/CatActivoProduccion/ObtenerSubdirecciones'
    };
    let datatable;

    const initDatatable = () => {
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
                        <button class="btn btn-outline-primary btn-sm" onclick="CatActivoProduccionIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatActivoProduccionIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip' // search alineado a la derecha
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
        const $form = $('#form-agregar');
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
        $('#form-agregar').validate({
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

        $('#form-editar').validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $(form).find('[name=Id]').val();
                const data = {
                    Clave: $(form).find('[name=Clave]').val(), // aunque no se puede cambiar, se envía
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
    CatActivoProduccionIndex.init();
});
