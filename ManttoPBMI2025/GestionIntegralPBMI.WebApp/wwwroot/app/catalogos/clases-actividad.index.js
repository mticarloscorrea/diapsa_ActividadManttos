const CatClaseActividadIndex = (function () {
    const $tabla = $('#tabla-clase-actividad');
    const urls = {
        consultar: '/CatClaseActividad/Consultar',
        consultarPorId: '/CatClaseActividad/ConsultarPorClave',
        agregar: '/CatClaseActividad/Agregar',
        actualizar: (id) => `/CatClaseActividad/Actualizar/${id}`,
        eliminar: (id) => `/CatClaseActividad/Eliminar/${id}`
    };
    let datatable;

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: r => r },
            columns: [
                { data: 'claseActividadID' },
                { data: 'nombre' },
                {
                    data: 'claseActividadID', render: id =>
                        `<button class="btn btn-outline-primary btn-sm" onclick="CatClaseActividadIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
           <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatClaseActividadIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>`
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip'
        });
    };

    const abrirModalAgregar = () => { $('#form-agregar-claseact')[0].reset(); $('#modal-agregar-claseact').modal('show'); };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, res => {
            if (!res) return Swal.fire('Error', 'No se pudo cargar el registro', 'error');
            const $f = $('#form-editar-claseact');
            $f.find('[name=Id]').val(res.claseActividadID);
            $f.find('[name=Nombre]').val(res.nombre);
            $('#modal-editar-claseact').modal('show');
        });
    };

    const eliminar = (id) => {
        Swal.fire({ title: '¿Eliminar?', icon: 'warning', showCancelButton: true, confirmButtonText: 'Sí, eliminar' }).then(r => {
            if (!r.isConfirmed) return;
            $.ajax({ url: urls.eliminar(id), method: 'DELETE' })
                .done(res => { Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error'); if (res.success) datatable.ajax.reload(); })
                .fail(() => Swal.fire('Error', 'Error en el servidor al eliminar.', 'error'));
        });
    };

    const validarForms = () => {
        $('#form-agregar-claseact').validate({
            submitHandler: (form, e) => {
                e.preventDefault();
                const data = { Nombre: $(form).find('[name=Nombre]').val() };
                $.ajax({ url: urls.agregar, method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-agregar-claseact').modal('hide'); datatable.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
        $('#form-editar-claseact').validate({
            submitHandler: (form, e) => {
                e.preventDefault();
                const id = $(form).find('[name=Id]').val();
                const data = { Nombre: $(form).find('[name=Nombre]').val() };
                $.ajax({ url: urls.actualizar(id), method: 'POST', contentType: 'application/json', data: JSON.stringify(data) })
                    .done(res => { Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning'); if (res.success) { $('#modal-editar-claseact').modal('hide'); datatable.ajax.reload(); } })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };

    return { init: () => { initDatatable(); validarForms(); }, abrirModalAgregar, abrirModalEditar, eliminar };
})();
$(document).ready(() => CatClaseActividadIndex.init());
