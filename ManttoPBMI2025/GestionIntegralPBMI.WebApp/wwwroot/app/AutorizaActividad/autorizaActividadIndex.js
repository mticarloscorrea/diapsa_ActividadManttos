const AutorizaActividadIndex = (function () {
    const urls = {
        obtenerAnios: '/AutorizaActividad/ObtenerAnios',
        obtenerActividades: '/AutorizaActividad/ObtenerActividades',
        obtenerSubdirecciones: '/Filtros/ConsultarSubdirecciones',
        obtenerActivos: '/Filtros/ObtenerActivos',
        obtenerInstalaciones: '/Filtros/ObtenerInstalaciones',
        obtenerTiposEquipo: '/Filtros/ObtenerTiposEquipo',
        obtenerEquipos: '/Filtros/ObtenerEquipos',
        obtenerTiposMantenimiento: '/Filtros/ObtenerTiposMantenimiento',
        obtenerPresupuesto: '/AutorizaActividad/ObtenerPresupuesto',
        obtenerTotalesPorPot: '/AutorizaActividad/ObtenerTotalesPorPot',
    };

    let presupuestoGlobal = 0;
    let totalSeleccionado = 0;
    let actividadesSeleccionadas = [];

    const init = function () {
        inicializarDatePickers();
        cargarComboSubdirecciones();
        cargarComboTiposEquipo();
        cargarComboAnios();
        cargarComboTiposMantenimiento();
        bindEventos();
        validarFiltros();
    };

    const inicializarDatePickers = function () {
        flatpickr("#filtroFechaInicio", { dateFormat: "d/m/Y", locale: "es" });
        flatpickr("#filtroFechaFin", { dateFormat: "d/m/Y", locale: "es" });
    };

    const cargarComboAnios = function () {
        $.get(urls.obtenerAnios, function (data) {
            const $combo = $('#filtroAnio');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item}">${item}</option>`);
            });
        });
    };

    const cargarComboSubdirecciones = function () {
        $.get(urls.obtenerSubdirecciones, function (data) {
            const $combo = $('#filtroSubdireccion');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboActivos = function (subdireccionId) {
        $.get(urls.obtenerActivos, { subdireccionId }, function (data) {
            const $combo = $('#filtroActivo');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboInstalaciones = function (activoId) {
        $.get(urls.obtenerInstalaciones, { activoId }, function (data) {
            const $combo = $('#filtroInstalacion');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboTiposEquipo = function () {
        $.get(urls.obtenerTiposEquipo, function (data) {
            const $combo = $('#filtroTipoEquipo');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboEquipos = function () {
        const idInstalacion = $('#filtroInstalacion').val();
        const idTipoEquipo = $('#filtroTipoEquipo').val();
        const idActivoProduccion = $('#filtroActivo').val();
        if (idInstalacion && idTipoEquipo && idActivoProduccion) {
            $.get(urls.obtenerEquipos, { idInstalacion, idTipoEquipo, idActivoProduccion }, function (data) {
                const $combo = $('#filtroEquipo');
                $combo.empty().append('<option value="">Seleccione...</option>');
                $.each(data, function (i, item) {
                    $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
                });
                $combo.trigger('change');
            });
        }
    };

    const cargarComboTiposMantenimiento = function () {
        $.get(urls.obtenerTiposMantenimiento, function (data) {
            const $combo = $('#filtroTipoActividad');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const actualizarPresupuesto = function () {
        const idActivo = $('#filtroActivo').val();
        const anio = $('#filtroAnio').val();

        if (idActivo && anio) {
            $.get(urls.obtenerPresupuesto, { idActivo, anio })
                .done(function (data) {
                    $('#presupuestoDisponible').text(
                        data.montoPresupuestal.toLocaleString('es-MX', {
                            style: 'currency',
                            currency: 'MXN'
                        })
                    );
                    $('#presupuestoTotal').text(
                        data.totalPresupuesto.toLocaleString('es-MX', {
                            style: 'currency',
                            currency: 'MXN'
                        })
                    );
                    $('#presupuestoAutorizado').text(
                        data.totalAutorizado.toLocaleString('es-MX', {
                            style: 'currency',
                            currency: 'MXN'
                        })
                    );
                    presupuestoGlobal = data.montoPresupuestal;
                })
                .fail(function () {
                    $('#presupuesto').text('Error');
                });
        } else {
            $('#presupuesto').text('');
        }
    };

    const actualizarTarjetasPot = function () {
        const anio = parseInt($('#filtroAnio').val());
        const idActivo = parseInt($('#filtroActivo').val());

        if (!anio || !idActivo) return;

        $.get(urls.obtenerTotalesPorPot, { anio, idActivo }, function (data) {
            for (let pot = 1; pot <= 4; pot++) {
                let total = data[pot] || 0;
                $(`#totalPot${pot}`).text(total.toLocaleString('es-MX', {
                    style: 'currency',
                    currency: 'MXN'
                }));
            }
        });
    };
    
    const validarFiltros = function () {
        const subdireccion = $('#filtroSubdireccion').val();
        const activo = $('#filtroActivo').val();
        const anio = $('#filtroAnio').val();
        const instalacion = $('#filtroInstalacion').val();
        const habilitar = subdireccion && activo && anio && instalacion;
        $('#btnActividades').prop('disabled', !habilitar);
        $('#btnExportarExcel').prop('disabled', !habilitar);
        $('#btnFueraPrograma').prop('disabled', !habilitar);
    };

    const bindEventos = function () {
        $('#filtroSubdireccion').on('change', function () {
            const subdireccionId = $(this).val();
            cargarComboActivos(subdireccionId);
            $('#filtroActivo, #filtroInstalacion, #filtroEquipo').empty().append('<option value="">Seleccione...</option>');
        });

        $('#filtroActivo').on('change', function () {
            const activoId = $(this).val();
            cargarComboInstalaciones(activoId);
            $('#filtroInstalacion, #filtroEquipo').empty().append('<option value="">Seleccione...</option>');
            cargarComboEquipos();
            actualizarPresupuesto();
            actualizarTarjetasPot();
        });

        $('#filtroAnio').on('change', function () {
            actualizarPresupuesto();
            actualizarTarjetasPot();
        });

        $('#filtroInstalacion').on('change', cargarComboEquipos);

        $('#filtroTipoEquipo').on('change', function () {
            cargarComboEquipos();
            $('#filtroEquipo').empty().append('<option value="">Seleccione...</option>');
        });

        $('#filtroSubdireccion, #filtroActivo, #filtroAnio').on('change', validarFiltros);

        $('#btnBuscar').on('click', buscarActividades);
        $('#btnActividades').on('click', cargarModalActividades);
       // $('#btnGuardarActividades').on('click', guardarActividades);
        $('#btnGuardarAutorizacion').on('click', guardarActividades);

        $('#modalActividades').on('hidden.bs.modal', function () {
            $('#tablaActividades tbody').empty();
        });
    };

    const buscarActividades = function () {
        const filtro = {
            SubdireccionId: $('#filtroSubdireccion').val() || null,
            ActivoId: $('#filtroActivo').val() || null,
            InstalacionId: $('#filtroInstalacion').val() || null,
            TipoEquipoId: $('#filtroTipoEquipo').val() || null,
            EquipoId: $('#filtroEquipo').val() || null,
            Anio: $('#filtroAnio').val() || null,
            FechaInicio: $('#filtroFechaInicio').val() || null,
            FechaFin: $('#filtroFechaFin').val() || null
        };

        $.ajax({
            url: urls.obtenerActividades,
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(filtro),
            success: function (html) {
                $('#resultadosActividades').html(html);
            },
            error: function () {
                $('#resultadosActividades').html('<div class="alert alert-danger">Error al cargar actividades.</div>');
            }
        });
    };

    const cargarModalActividades = function () {
        const filtro = {
            SubdireccionId: $('#filtroSubdireccion').val(),
            ActivoId: $('#filtroActivo').val(),
            Anio: $('#filtroAnio').val()
        };

        if (!filtro.ActivoId || !filtro.Anio) {
            alert("Seleccione un activo y un año.");
            return;
        }

        $.get(urls.obtenerPresupuesto, { idActivo: filtro.ActivoId, anio: filtro.Anio }, function (res) {
            presupuestoGlobal = res.montoPresupuestal;
            $('#presupuesto').text(presupuestoGlobal.toLocaleString('es-MX', { style: 'currency', currency: 'MXN' }));

            $.ajax({
                url: urls.obtenerActividades,
                method: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(filtro),
                success: function (actividades) {
                    let rows = '';
                    actividades.forEach(a => {
                        const total = (a.precioAdmin + a.precioPriv);
                        rows += `
                        <tr>
                            <td><input type="checkbox" class="chk-actividad" data-id="${a.idActividad}" data-total="${total}" /></td>
                            <td>${a.descripcionActividad}</td>
                            <td>${a.instalacion}</td>
                            <td>${a.tipoEquipo}</td>
                            <td>${a.equipo}</td>
                            <td>${a.anio}</td>
                            <td>${a.precioAdmin.toFixed(2)}</td>
                            <td>${a.precioPriv.toFixed(2)}</td>
                            <td>${total.toFixed(2)}</td>
                        </tr>`;
                    });

                    $('#tablaActividades tbody').html(rows);
                    $('#modalActividades').modal('show');
                    actividadesSeleccionadas = [];
                    totalSeleccionado = 0;
                    $('#totalSeleccionado').text('$0.00');
                },
                error: function () {
                    alert("Error al obtener actividades.");
                }
            });
        });
    };

    const guardarActividades = function () {
        const anio = $('#filtroAnio').val();
        const idActivo = $('#filtroActivo').val();

        if (!anio || actividadesSeleccionadas.length === 0) {
            alert("Seleccione al menos una actividad.");
            return;
        }

        $.ajax({
            url: '/AutorizaActividad/GuardarAutorizaciones',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ idActividades: actividadesSeleccionadas, anio: anio }),
            success: function () {
                alert('Actividades autorizadas correctamente.');
                $('#modalActividades').modal('hide');
                actividadesSeleccionadas = [];
                totalSeleccionado = 0;
                $('#totalSeleccionado').text('$0.00');
                actualizarTarjetasPot();
                
            },
            error: function () {
                alert("Ocurrió un error al guardar.");
            }
        });
    };

    const manejarSeleccion = function () {
        $(document).on('change', '.chk-actividad', function () {
            const total = parseFloat($(this).data('total'));
            const id = parseInt($(this).data('id'));

            if (this.checked) {
                if ((totalSeleccionado + total) > presupuestoGlobal) {
                    alert('La selección excede el presupuesto.');
                    $(this).prop('checked', false);
                    return;
                }
                totalSeleccionado += total;
                actividadesSeleccionadas.push(id);
            } else {
                totalSeleccionado -= total;
                actividadesSeleccionadas = actividadesSeleccionadas.filter(x => x !== id);
            }

            $('#totalSeleccionado').text(totalSeleccionado.toLocaleString('es-MX', { style: 'currency', currency: 'MXN' }));
        });
    };

    manejarSeleccion();

    return {
        init: init
    };
})();

$(document).ready(function () {
    AutorizaActividadIndex.init();
});
