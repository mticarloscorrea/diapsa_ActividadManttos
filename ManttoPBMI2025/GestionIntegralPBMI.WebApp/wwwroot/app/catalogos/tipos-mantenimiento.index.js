const CatTipoMantenimientoIndex = (function () {
    const $t = $('#tabla-tipo-mantenimiento');
    const urls = {
        consultar: '/CatTipoMantenimiento/Consultar',
        consultarPorId: '/CatTipoMantenimiento/ConsultarPorClave',
        agregar: '/CatTipoMantenimiento/Agregar',
        actualizar: (id) => `/CatTipoMantenimiento/Actualizar/${id}`,
        eliminar: (id) => `/CatTipoMantenimiento/Eliminar/${id}`
    };
    let dt;
    const init = () => {
        dt = $t.DataTable({
            ajax: { url: urls.consultar, dataSrc: r => r },
            columns: [
                { data: 'idTipoMantenimiento' },
                { data: 'descripcionTipoMantenimiento' },
                {
                    data: 'idTipoMantenimiento', render: id =>
                        `<button class="btn btn-outline-primary btn-sm" onclick="CatTipoMantenimientoIndex.editar(${id})"><i class="mdi mdi-pencil"></i></button>
           <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatTipoMantenimientoIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>`
                }
            ],
            lengthChange: false, dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };
    const agregar = () => { $('#form-agregar-tipomantto')[0].reset(); $('#modal-agregar-tipomantto').modal('show'); };
    const editar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (!res) return Swal.fire('Error', 'No se pudo cargar', 'error');
            const $f = $('#form-editar-tipomantto');
            $f.find('[name=Id]').val(res.idTipoMantenimiento);
            $f.find('[name=Descripcion]').val(res.descripcionTipoMantenimiento);
            $('#modal-editar-tipomantto').modal('show');
        });
    };
    const eliminar = (id) => {
        Swal.fire({ title: '¿Eliminar?', icon: 'warning', showCancelButton: true, confirmButtonText: 'Sí, eliminar' }).then(r => {
            if (!r.isConfirmed) return;
            $.ajax({ url: urls.eliminar(id), method: 'DELETE' })
                .done(res => { Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error'); if (res.success) dt.ajax.reload(); })
                .fail(() => Swal.fire('Error', 'Error en el servidor', 'error'));
        });
    };
    const validar = () => {
        $('#form-agregar-tipomantto').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const data = { DescripcionTipoMantenimiento: $(f).find('[name=Descripcion]').val() };
                $.ajax({ url: urls.agregar, method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-agregar-tipomantto').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
        $('#form-editar-tipomantto').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const id = $(f).find('[name=Id]').val();
                const data = { DescripcionTipoMantenimiento: $(f).find('[name=Descripcion]').val() };
                $.ajax({ url: urls.actualizar(id), method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-editar-tipomantto').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };
    return { init: () => { init(); validar(); }, agregar, editar, eliminar };
})();
$(document).ready(() => CatTipoMantenimientoIndex.init());
