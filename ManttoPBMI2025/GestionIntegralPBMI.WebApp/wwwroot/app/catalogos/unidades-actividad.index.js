const CatUnidadActividadIndex = (function () {
    const $t = $('#tabla-unidad-actividad');
    const urls = {
        consultar: '/CatUnidadActividad/Consultar',
        consultarPorId: '/CatUnidadActividad/ConsultarPorClave',
        agregar: '/CatUnidadActividad/Agregar',
        actualizar: (id) => `/CatUnidadActividad/Actualizar/${id}`,
        eliminar: (id) => `/CatUnidadActividad/Eliminar/${id}`
    };
    let dt;
    const init = () => {
        dt = $t.DataTable({
            ajax: { url: urls.consultar, dataSrc: r => r },
            columns: [
                { data: 'unidadMedidaActividadID' },
                { data: 'nombre' },
                {
                    data: 'unidadMedidaActividadID', render: id =>
                        `<button class="btn btn-outline-primary btn-sm" onclick="CatUnidadActividadIndex.editar(${id})"><i class="mdi mdi-pencil"></i></button>
           <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatUnidadActividadIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>`
                }
            ],
            lengthChange: false, dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };
    const agregar = () => { $('#form-agregar-unidades')[0].reset(); $('#modal-agregar-unidades').modal('show'); };
    const editar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (!res) return Swal.fire('Error', 'No se pudo cargar', 'error');
            const $f = $('#form-editar-unidades');
            $f.find('[name=Id]').val(res.unidadMedidaActividadID);
            $f.find('[name=Nombre]').val(res.nombre);
            $('#modal-editar-unidades').modal('show');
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
        $('#form-agregar-unidades').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const data = { Nombre: $(f).find('[name=Nombre]').val() };
                $.ajax({ url: urls.agregar, method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-agregar-unidades').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
        $('#form-editar-unidades').validate({
            submitHandler: (f, e) => {
                e.preventDefault();
                const id = $(f).find('[name=Id]').val();
                const data = { Nombre: $(f).find('[name=Nombre]').val() };
                $.ajax({ url: urls.actualizar(id), method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-editar-unidades').modal('hide'); dt.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };
    return { init: () => { init(); validar(); }, agregar, editar, eliminar };
})();
$(document).ready(() => CatUnidadActividadIndex.init());
