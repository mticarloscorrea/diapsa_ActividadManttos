const CatTipoEquipoIndex = (function () {
    const $t = $('#tabla-tipo-equipo');
    const urls = {
        consultar: '/CatTipoEquipo/Consultar',
        consultarPorId: '/CatTipoEquipo/ConsultarPorClave',
        agregar: '/CatTipoEquipo/Agregar',
        actualizar: (id) => `/CatTipoEquipo/Actualizar/${id}`,
        eliminar: (id) => `/CatTipoEquipo/Eliminar/${id}`
    };
    let dt;
    const init = () => {
        dt = $t.DataTable({
            ajax: { url: urls.consultar, dataSrc: r => r },
            columns: [
                { data: 'idTipoEquipo' },
                { data: 'descripcionTipoEquipo' },
                { data: 'codigoTipoEquipo' },
                {
                    data: 'idTipoEquipo', render: id =>
                        `<button class="btn btn-outline-primary btn-sm" onclick="CatTipoEquipoIndex.editar(${id})"><i class="mdi mdi-pencil"></i></button>
           <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatTipoEquipoIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>`
                }
            ],
            lengthChange: false, dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };
    const agregar = () => { $('#form-agregar-tipoequipo')[0].reset(); $('#modal-agregar-tipoequipo').modal('show'); };
    const editar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (!res) return Swal.fire('Error', 'No se pudo cargar', 'error');
            const $f = $('#form-editar-tipoequipo');
            $f.find('[name=Id]').val(res.idTipoEquipo);
            $f.find('[name=DescripcionTipoEquipo]').val(res.descripcionTipoEquipo);
            $f.find('[name=CodigoTipoEquipo]').val(res.codigoTipoEquipo || '');
            $('#modal-editar-tipoequipo').modal('show');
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
        $('#form-agregar-tipoequipo').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const data = {
                    DescripcionTipoEquipo: $(f).find('[name=DescripcionTipoEquipo]').val(),
                    CodigoTipoEquipo: $(f).find('[name=CodigoTipoEquipo]').val() || null
                };
                $.ajax({ url: urls.agregar, method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-agregar-tipoequipo').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
        $('#form-editar-tipoequipo').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const id = $(f).find('[name=Id]').val();
                const data = {
                    DescripcionTipoEquipo: $(f).find('[name=DescripcionTipoEquipo]').val(),
                    CodigoTipoEquipo: $(f).find('[name=CodigoTipoEquipo]').val() || null
                };
                $.ajax({ url: urls.actualizar(id), method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-editar-tipoequipo').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };
    return { init: () => { init(); validar(); }, agregar, editar, eliminar };
})();
$(document).ready(() => CatTipoEquipoIndex.init());
