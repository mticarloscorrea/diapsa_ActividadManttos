// wwwroot/js/mantenimiento/actividades.index.js
const ActividadesManttoIndex = (function () {
    var $t = $('#tabla-actividades');
    var $tabsCat = $('#tabs-categorias a[data-categoria-id], #tabs-categorias button[data-categoria-id]');
    var $btnAgregar = $('#btn-agregar');
    var $loadingIndicator = $('#loading-indicator');
    var $tableContainer = $t.closest('.card');

    var urls = {
        consultar: (categoriaId) => '/ActividadesMantto/MatrizPorCategoria?categoriaId=' + categoriaId,
        toggle: '/ActividadesMantto/ToggleAplicacion',
        tiposActivos: (categoriaId) => '/ActividadesMantto/ObtenerTiposActivos?categoriaId=' + categoriaId,
        frecuencias: '/ActividadesMantto/ObtenerFrecuencias',
        clases: '/ActividadesMantto/ObtenerClases',
        agregar: '/ActividadesMantto/Agregar',
        actualizar: (id) => '/ActividadesMantto/Actualizar/' + id,
        eliminar: (id) => '/ActividadesMantto/Eliminar/' + id,
        tiposMantenimiento: '/CatTipoMantenimiento/Consultar',
        unidadesActividad: '/CatUnidadActividad/Consultar'
    };

    var dt = null;
    var tiposActivos = [];
    var frecuencias = [];
    var tiposMantenimiento = [];
    var unidadesActividad = [];
    var clases = [];
    var ctx = { categoriaId: 0, categoriaNombre: '' };
    var currentRequest = null;

    function ensureActiveTab() {
        var $active = $tabsCat.filter('.active');
        if ($active.length === 0 && $tabsCat.length > 0) {
            $tabsCat.removeClass('active');
            $tabsCat.eq(0).addClass('active');
        }
    }

    function getCategoriaActiva() {
        ensureActiveTab();
        var $btn = $tabsCat.filter('.active');
        var id = +($btn.data('categoria-id') || 0);
        var nombre = $btn.data('categoria-nombre') || '';
        if (!id && $tabsCat.length > 0) {
            var $first = $tabsCat.eq(0);
            id = +($first.data('categoria-id') || 0);
            nombre = $first.data('categoria-nombre') || '';
            $tabsCat.removeClass('active');
            $first.addClass('active');
        }
        ctx.categoriaId = id;
        ctx.categoriaNombre = nombre;
        return id;
    }

    function showLoading() {
        console.log('Mostrando loading...');
        $loadingIndicator.show();
        $tableContainer.hide();
    }

    function hideLoading() {
        console.log('Ocultando loading...');
        $loadingIndicator.hide();
        $tableContainer.show();
    }

    function init() {
        var catId0 = getCategoriaActiva();
        console.log('Inicializando con categoría:', catId0);

        showLoading();

        Promise.all([
            $.get(urls.frecuencias),
            $.get(urls.clases),
            $.get(urls.tiposActivos(catId0)),   // <- AQUÍ FALTABA LA COMA 👇
            $.get(urls.tiposMantenimiento),
            $.get(urls.unidadesActividad)
        ])
            .then(function ([frecs, cls, tas, tmList, umList]) {  // <- desestructurar los 5
                frecuencias = frecs || [];
                clases = cls || [];
                tiposActivos = (tas || []).map(x => ({
                    id: (x.id ?? x.tipoActivoID),
                    nombre: (x.nombre || x.Nombre || '')
                }));

                // NUEVO: mapeos correctos
                tiposMantenimiento = (tmList || []).map(x => ({
                    id: x.idTipoMantenimiento ?? x.IdTipoMantenimiento ?? x.id,
                    nombre: x.descripcionTipoMantenimiento || x.nombre || x.Nombre || ''
                }));

                unidadesActividad = (umList || []).map(x => ({
                    id: x.unidadMedidaActividadID ?? x.UnidadMedidaActividadID ?? x.id,
                    nombre: x.nombre || x.Nombre || ''
                }));

                console.log('Catálogos cargados:', {
                    frecuencias: frecuencias.length,
                    clases: clases.length,
                    tiposActivos: tiposActivos.length,
                    tiposMantenimiento: tiposMantenimiento.length,
                    unidadesActividad: unidadesActividad.length
                });

                buildTable();

                // SINGLE event handler para tabs
                $tabsCat.off('shown.bs.tab').on('shown.bs.tab', function (e) {
                    console.log('Tab clickeado:', $(this).data('categoria-id'));

                    var $target = $(e.target);
                    var categoriaId = $target.data('categoria-id');
                    var categoriaNombre = $target.data('categoria-nombre');

                    if (!categoriaId) {
                        console.warn('No se encontró categoria-id en el tab');
                        return;
                    }

                    console.log('Cambiando a categoría:', categoriaId, categoriaNombre);

                    // Actualizar contexto
                    ctx.categoriaId = categoriaId;
                    ctx.categoriaNombre = categoriaNombre;

                    // Actualizar clases visualmente
                    $tabsCat.removeClass('active');
                    $target.addClass('active');

                    // Cargar datos para la nueva categoría
                    loadCategoriaData(categoriaId);
                });

                $btnAgregar.on('click', onAgregar);
                validar();

            }).catch((error) => {
                console.error('Error inicializando:', error);
                hideLoading();
                Swal.fire('Error', 'No se pudieron cargar los catálogos iniciales.', 'error');
            });
    }

    function loadCategoriaData(categoriaId) {
        // Cancelar request anterior si existe
        if (currentRequest && currentRequest.abort) {
            console.log('Abortando request anterior');
            currentRequest.abort();
        }

        showLoading();

        console.log('Cargando datos para categoría:', categoriaId);

        currentRequest = $.get(urls.tiposActivos(categoriaId))
            .done(tas => {
                tiposActivos = (tas || []).map(x => ({
                    id: (x.id ?? x.tipoActivoID),
                    nombre: (x.nombre || x.Nombre || '')
                }));

                console.log('Tipos activos actualizados:', tiposActivos.length);
                rebuildTable();
            })
            .fail((xhr, status, error) => {
                if (status !== 'abort') {
                    console.error('Error cargando tipos activos:', error);
                    Swal.fire('Error', 'No se pudieron cargar los tipos de activos.', 'error');
                    hideLoading();
                }
            })
            .always(() => {
                currentRequest = null;
            });
    }

    function rebuildTable() {
        console.log('Reconstruyendo tabla...');

        // Destruir DataTable si existe de forma segura
        if (dt && $.fn.DataTable.isDataTable($t)) {
            try {
                console.log('Destruyendo DataTable existente');
                dt.destroy();
                dt = null;
            } catch (e) {
                console.warn('Error al destruir DataTable:', e);
            }
        }

        // Limpiar la tabla
        $t.empty();

        // Pequeño delay para asegurar que el DOM se actualice
        setTimeout(() => {
            buildTable();
        }, 50);
    }

    function buildColumns() {
        var cols = [
            {
                title: 'Acciones',
                data: 'actividadID',
                width: 120,
                orderable: false,
                render: function (id, type, row) {
                    return '<button class="btn btn-outline-primary btn-sm btn-edit" data-id="' + id + '"><i class="mdi mdi-pencil"></i></button>' +
                        '<button class="btn btn-outline-danger btn-sm ms-1 btn-del" data-id="' + id + '"><i class="mdi mdi-delete"></i></button>';
                }
            },
            { title: 'ID', data: 'actividadID', width: 70 },
            { title: 'Clase', data: 'claseActividadNombre', width: 160 },
            { title: 'Actividad', data: 'descripcionActividad' },
            { title: 'Frecuencia', data: 'frecuenciaNombre', width: 160 }
        ];

        (tiposActivos || []).forEach(ta => {
            cols.push({
                title: ta.nombre || 'Tipo activo',
                data: null,
                className: 'text-center',
                width: 90,
                orderable: false,
                render: function (v, type, row) {
                    var taId = ta.id;
                    var found = (row.tiposActivos || []).find(x => (x.tipoActivoID ?? x.id) === taId);
                    var checked = (found && found.aplica) ? ' checked' : '';
                    return '<input type="checkbox" class="chk-ta" data-af="' + row.actividadFrecuenciaID + '" data-ta="' + taId + '"' + checked + ' />';
                }
            });
        });

        console.log('Columnas construidas:', cols.length);
        return cols;
    }

    function buildTable() {
        var columns = buildColumns();
        var catId = ctx.categoriaId;

        console.log('Construyendo tabla para categoría:', catId);

        try {
            dt = $t.DataTable({
                ajax: {
                    url: urls.consultar(catId),
                    dataSrc: function (r) {
                        console.log('Datos recibidos para tabla:', r ? r.length : 0);
                        return r || [];
                    },
                    error: function (xhr, error, thrown) {
                        console.error('Error loading data:', error, thrown);
                        if (error !== 'abort') {
                            Swal.fire('Error', 'No se pudieron cargar los datos de la matriz', 'error');
                        }
                        hideLoading();
                    }
                },
                columns: columns,
                lengthChange: false,
                searching: true,
                dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip',
                order: [[1, 'asc'], [2, 'asc'], [3, 'asc']],
                language: {
                    emptyTable: "No hay actividades para esta categoría",
                    zeroRecords: "No se encontraron actividades que coincidan con el filtro",
                    info: "Mostrando _START_ a _END_ de _TOTAL_ actividades",
                    infoEmpty: "Mostrando 0 a 0 de 0 actividades",
                    infoFiltered: "(filtrado de _MAX_ actividades totales)",
                    search: "Buscar:",
                    loadingRecords: "Cargando...",
                    processing: "Procesando..."
                },
                initComplete: function (settings, json) {
                    console.log('DataTable inicializado completamente');
                    attachTableEvents();
                    // Ocultar loading cuando la tabla esté completamente inicializada
                    setTimeout(hideLoading, 100);
                },
                drawCallback: function (settings) {
                    console.log('Tabla redibujada - drawCallback');
                    attachTableEvents();
                },
                createdRow: function (row, data, dataIndex) {
                    // Asegurar que las filas sean visibles
                    $(row).css('visibility', 'visible');
                }
            });
        } catch (error) {
            console.error('Error al construir DataTable:', error);
            hideLoading();
            Swal.fire('Error', 'Error al inicializar la tabla de datos', 'error');
        }
    }

    function attachTableEvents() {
        console.log('Adjuntando eventos a la tabla...');

        // Remover eventos previos
        $t.off('change', '.chk-ta');
        $t.off('click', '.btn-edit');
        $t.off('click', '.btn-del');

        // Agregar nuevos eventos
        $t.on('change', '.chk-ta', onToggleCell);
        $t.on('click', '.btn-edit', function () {
            onEditar(+$(this).data('id'));
        });
        $t.on('click', '.btn-del', function () {
            onEliminar(+$(this).data('id'));
        });
    }

    // ... el resto de las funciones (onToggleCell, onAgregar, onEditar, onEliminar, validar) se mantienen igual
    function onToggleCell() {
        var $chk = $(this);
        var payload = {
            afId: +$chk.data('af'),
            tipoActivoId: +$chk.data('ta'),
            aplica: $chk.is(':checked')
        };

        console.log('Toggle celda:', payload);

        $.post({
            url: urls.toggle,
            contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            data: payload
        }).fail(function (xhr, status, error) {
            console.error('Error en toggle:', error);
            $chk.prop('checked', !$chk.prop('checked'));
            Swal.fire('Error', 'No fue posible guardar el cambio.', 'error');
        });
    }

    function onAgregar() {
        if (!ctx.categoriaId) {
            Swal.fire('Aviso', 'Selecciona una categoría.', 'info');
            return;
        }
        // Tipo mantenimiento
        var $tm = $('#ag-tipoManto').empty().append('<option value="">-- Seleccione --</option>');
        (tiposMantenimiento || []).forEach(tm => $tm.append(new Option(tm.nombre, tm.id)));

        // Unidad
        var $um = $('#ag-unidad').empty().append('<option value="">-- Seleccione --</option>');
        (unidadesActividad || []).forEach(um => $um.append(new Option(um.nombre, um.id)));
        $('#ag-categoria').text(ctx.categoriaNombre);
        var $clase = $('#ag-clase').empty().append('<option value="">-- Seleccione --</option>');
        (clases || []).forEach(c => $clase.append(new Option(c.nombre || c.Nombre, c.id ?? c.Id)));

        var $wrapF = $('#ag-chk-frecuencias').empty();
        (frecuencias || []).forEach(f => {
            var fid = (f.id ?? f.idFrecuencia), nombre = (f.nombre || f.descripcion || '');
            $wrapF.append('<div class="form-check me-3 mb-2"><input class="form-check-input ag-chk-frec" type="checkbox" data-fid="' + fid + '" id="ag_frec_' + fid + '"><label class="form-check-label" for="ag_frec_' + fid + '">' + nombre + '</label></div>');
        });

        var $wrapTA = $('#ag-chk-tiposactivos').empty();
        (tiposActivos || []).forEach(ta => {
            $wrapTA.append('<div class="form-check me-3 mb-2"><input class="form-check-input" type="checkbox" value="' + ta.id + '" id="ag_ta_' + ta.id + '"><label class="form-check-label" for="ag_ta_' + ta.id + '">' + ta.nombre + '</label></div>');
        });

        $('#modal-agregar').modal('show');
    }

    function onEditar(actividadId) {
        if (!dt) return;

        var rows = dt.rows().data().toArray().filter(r => r.actividadID === actividadId);
        if (!rows.length) {
            Swal.fire('Error', 'No se encontró la actividad.', 'error');
            return;
        }
        var anyRow = rows[0];

        $('#ed-categoria').text(ctx.categoriaNombre);
        $('#ed-id').val(actividadId);
        $('#ed-desc').val(anyRow.descripcionActividad || '');

        var $clase = $('#ed-clase').empty().append('<option value="">-- Seleccione --</option>');
        (clases || []).forEach(c => {
            var id = (c.id ?? c.Id), nombre = (c.nombre || c.Nombre);
            var selected = ((anyRow.claseActividadID || anyRow.claseId) === id);
            $clase.append(new Option(nombre, id, false, selected));
        });

        var frecSet = new Set(rows.map(r => r.idFrecuencia || r.frecuenciaId).filter(Boolean));
        var $wrapF = $('#ed-chk-frecuencias').empty();
        (frecuencias || []).forEach(fr => {
            var fid = (fr.id ?? fr.idFrecuencia), nombre = (fr.nombre || fr.descripcion || '');
            var checked = frecSet.has(fid) ? ' checked' : '';
            $wrapF.append('<div class="form-check me-3 mb-2"><input class="form-check-input ed-chk-frec" type="checkbox" data-fid="' + fid + '" id="ed_frec_' + fid + '"' + checked + '><label class="form-check-label" for="ed_frec_' + fid + '">' + nombre + '</label></div>');
        });

        var taIdsAplican = new Set();
        rows.forEach(r => (r.tiposActivos || []).forEach(x => {
            if (x.aplica) taIdsAplican.add(x.tipoActivoID ?? x.id);
        }));
        var $wrapTA = $('#ed-chk-tiposactivos').empty();
        (tiposActivos || []).forEach(ta => {
            var checked = taIdsAplican.has(ta.id) ? ' checked' : '';
            $wrapTA.append('<div class="form-check me-3 mb-2"><input class="form-check-input" type="checkbox" value="' + ta.id + '" id="ed_ta_' + ta.id + '"' + checked + '><label class="form-check-label" for="ed_ta_' + ta.id + '">' + ta.nombre + '</label></div>');
        });

        // Tipo mantenimiento
        var $tm = $('#ed-tipoManto').empty().append('<option value="">-- Seleccione --</option>');
        (tiposMantenimiento || []).forEach(tm => {
            var selected = (anyRow.idTipoMantenimiento && +anyRow.idTipoMantenimiento === +tm.id);
            $tm.append(new Option(tm.nombre, tm.id, false, !!selected));
        });

        // Unidad
        var $um = $('#ed-unidad').empty().append('<option value="">-- Seleccione --</option>');
        (unidadesActividad || []).forEach(um => {
            var selected = (anyRow.unidadMedidaActividadID && +anyRow.unidadMedidaActividadID === +um.id);
            $um.append(new Option(um.nombre, um.id, false, !!selected));
        });
        $.get('/ActividadesMantto/ConsultarActividad', { id: actividadId })
            .done(function (det) {
                var idTipo = det.idTipoMantenimiento ?? det.IdTipoMantenimiento;
                var idUnidad = det.unidadMedidaActividadID ?? det.UnidadMedidaActividadID;

                if (idTipo) { $('#ed-tipoManto').val(String(idTipo)); }
                if (idUnidad) { $('#ed-unidad').val(String(idUnidad)); }

             
                $('#ed-tipoManto').trigger('change');
                $('#ed-unidad').trigger('change');
            });
        $('#modal-editar').modal('show');
    }

    function onEliminar(actividadId) {
        Swal.fire({
            title: '¿Eliminar actividad?',
            text: 'Esta acción no se puede deshacer',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then(r => {
            if (!r.isConfirmed) return;
            $.ajax({ url: urls.eliminar(actividadId), method: 'DELETE' })
                .done(res => {
                    Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error');
                    if (res.success) reload();
                })
                .fail(() => Swal.fire('Error', 'Error en el servidor', 'error'));
        });
    }

    function reload() {
        var catId = ctx.categoriaId;
        if (!catId) return;

        console.log('Recargando datos para categoría:', catId);

        if (!dt || !$.fn.DataTable.isDataTable($t)) {
            buildTable();
            return;
        }

        showLoading();
        dt.ajax.reload(function () {
            setTimeout(hideLoading, 100);
        }, false);
    }

    function validar() {
        $('#form-agregar').validate({
            rules: {
                'ag-desc': { required: true, minlength: 3 },
                'ag-clase': { required: true },
                // Nuevo
                'ag-tipoManto': { required: true },
                'ag-unidad': { required: true }
            },
            messages: {
                'ag-desc': { required: 'La descripción es requerida', minlength: 'Mínimo 3 caracteres' },
                'ag-clase': { required: 'La clase es requerida' },
                'ag-tipoManto': { required: 'Debe seleccionar un tipo de mantenimiento' },
                'ag-unidad': { required: 'Debe seleccionar una unidad de medida' }
            },
            submitHandler: function (f, e) {
                e.preventDefault();
                var claseId = +($('#ag-clase').val() || 0);
                var frecsSel = [];
                $('#ag-chk-frecuencias .ag-chk-frec:checked').each(function () { frecsSel.push(+$(this).data('fid')); });

                var payload = {
                    actividadID: null,
                    categoriaID: ctx.categoriaId,
                    claseActividadID: claseId,
                    descripcion: $('#ag-desc').val(),
                    frecuenciasIds: frecsSel,
                    tiposActivos: [],
                    // NUEVO:
                    idTipoMantenimiento: +($('#ag-tipoManto').val() || 0) || null,
                    unidadMedidaActividadID: +($('#ag-unidad').val() || 0) || null,
                };
                $('#ag-chk-tiposactivos input[type=checkbox]').each(function () {
                    payload.tiposActivos.push({ tipoActivoID: +this.value, aplica: this.checked });
                });

                if (!claseId) return Swal.fire('Advertencia', 'Selecciona una clase.', 'warning');
                if (!payload.frecuenciasIds.length) return Swal.fire('Advertencia', 'Selecciona al menos una frecuencia.', 'warning');

                $.ajax({
                    url: urls.agregar,
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(payload)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-agregar').modal('hide');
                            reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });

        $('#form-editar').validate({
            rules: {
                'ed-desc': { required: true, minlength: 3 },
                'ed-clase': { required: true }
            },
            messages: {
                'ed-desc': { required: 'La descripción es requerida', minlength: 'Mínimo 3 caracteres' },
                'ed-clase': { required: 'La clase es requerida' }
            },
            submitHandler: function (f, e) {
                e.preventDefault();
                var id = +($('#ed-id').val() || 0);
                var claseId = +($('#ed-clase').val() || 0);

                var frecsSel = [];
                $('#ed-chk-frecuencias .ed-chk-frec:checked').each(function () { frecsSel.push(+$(this).data('fid')); });

                var payload = {
                    actividadID: id,
                    categoriaID: ctx.categoriaId,
                    claseActividadID: claseId,
                    descripcion: $('#ed-desc').val(),
                    frecuenciasIds: frecsSel,
                    tiposActivos: [],
                    idTipoMantenimiento: +($('#ed-tipoManto').val() || 0) || null,
                    unidadMedidaActividadID: +($('#ed-unidad').val() || 0) || null,
                };
                $('#ed-chk-tiposactivos input[type=checkbox]').each(function () {
                    payload.tiposActivos.push({ tipoActivoID: +this.value, aplica: this.checked });
                });

                if (!claseId) return Swal.fire('Advertencia', 'Selecciona una clase.', 'warning');
                if (!payload.frecuenciasIds.length) return Swal.fire('Advertencia', 'Selecciona al menos una frecuencia.', 'warning');

                $.ajax({
                    url: urls.actualizar(id),
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(payload)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-editar').modal('hide');
                            reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });

        $('#btn-guardar-agregar').on('click', function () { $('#form-agregar').submit(); });
        $('#btn-guardar-editar').on('click', function () { $('#form-editar').submit(); });
    }

    return {
        init: function () {
            console.log('Inicializando ActividadesManttoIndex');
            init();
        },
        reload: function () {
            reload();
        }
    };
})();

$(document).ready(function () {
    console.log('Document ready, inicializando módulo...');
    ActividadesManttoIndex.init();
});