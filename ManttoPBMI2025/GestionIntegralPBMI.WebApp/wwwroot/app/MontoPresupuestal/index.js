const MontoPresupuestalActivoIndex = (function () {
    const $tabla = $('#tabla-monto-presupuestal');
    const $formAgregar = $('#form-agregar');
    const $formEditar = $('#form-editar');


    let datatable;
   

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: '/MontoPresupuestalActivo/Consultar',
                type: 'GET',
                dataSrc: function (res) {
                    console.log(res); 
                    if (res) { console.log(res); return res; }
                    else {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: res.message || 'Error al consultar'
                        });

                        return [];
                    }
                }
            },
            columns: [
                {
                    data: 'activoDescripcion',
                    title: 'Activo'
                },
                {
                    data: 'anio',
                    title: 'Año'
                },
                {
                    data: 'montopresupuestal',
                    title: 'Monto',
                    render: x => `$${parseFloat(x).toFixed(2)}`
                },
                {
                    data: 'idMontoPresupuestal',
                    title: 'Opciones',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="MontoPresupuestalActivoIndex.editar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="MontoPresupuestalActivoIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            language: {
                paginate: {
                    previous: "<i class='mdi mdi-chevron-left'>",
                    next: "<i class='mdi mdi-chevron-right'>"
                }
            },
            drawCallback: function () {
                $('.dataTables_paginate > .pagination').addClass('pagination-rounded');
            }
        });
    };

    const cargarActivos = function ($select, subdireccionId = 0, seleccionado = null) {
        $.get(urls.activos, { subdireccionId }, function (data) {
            $select.empty();
            $select.append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                const selected = seleccionado == item.id ? 'selected' : '';
                $select.append(`<option value="${item.id}" ${selected}>${item.descripcion}</option>`);
            });
        });
    };


    const cargarAnios = ($select, seleccionado = null) => {
        const actual = new Date().getFullYear();
        $select.empty().append(`<option value="">Seleccione...</option>`);
        for (let i = actual - 5; i <= actual + 5; i++) {
            const selected = i == seleccionado ? 'selected' : '';
            $select.append(`<option value="${i}" ${selected}>${i}</option>`);
        }
    };

    const editar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, async res => {
            if (res) {
                const $form = $('#form-editar');
                $form.find('[name=IdMontoPresupuestal]').val(res.idMontoPresupuestal);
                await cargarActivos($form.find('[name=IdActivoProduccion]'), 0, res.idActivoProduccion);
                cargarAnios($form.find('[name=Anio]'), res.anio);
                $form.find('[name=MontoPresupuestal]').val(res.montopresupuestal);
                $('#modal-editar').modal('show');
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
                    });
            }
        });
    };

    const eventosAgregar = () => {
        $formAgregar.validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const data = {
                    IdActivoProduccion: $('#activoAgregar').val(),
                    Anio: $('#anioAgregar').val(),
                    MontoPresupuestal: $('#montoAgregar').val()
                };

                $.ajax({
                    url: urls.agregar,
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error');
                        if (res.success) {
                            datatable.ajax.reload();
                            $formAgregar[0].reset();
                        }
                    });
            }
        });
    };

    const eventosEditar = () => {
        $formEditar.validate({
            submitHandler: function (form, e) {
                e.preventDefault();
                const id = $formEditar.find('[name=IdMontoPresupuestal]').val();
                const data = {
                    IdMontoPresupuestal: id,
                    IdActivoProduccion: $formEditar.find('[name=IdActivoProduccion]').val(),
                    Anio: $formEditar.find('[name=Anio]').val(),
                    MontoPresupuestal: $formEditar.find('[name=MontoPresupuestal]').val()
                };

                $.ajax({
                    url: urls.actualizar(id),
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error');
                        if (res.success) {
                            $('#modal-editar').modal('hide');
                            datatable.ajax.reload();
                        }
                    });
            }
        });
    };

    return {
        init: function () {
            initDatatable();
            cargarActivos($('#activoAgregar'));
            cargarAnios($('#anioAgregar'));
            eventosAgregar();
            eventosEditar();
        },
        editar,
        eliminar
    };
})();

$(document).ready(() => {
    MontoPresupuestalActivoIndex.init();
});
