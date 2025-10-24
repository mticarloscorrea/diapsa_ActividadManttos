// Lógica JS para poblar combos y manejar alta/edición de ACTIVIDADES_MANTTO en Pronóstico
$(document).ready(function () {
    poblarCombosAnios();
    cargarGridActividades();
    cargarGridPronostico();
    // Poblar combos al abrir modal
    $('#btnAgregar').on('click', function () {
        poblarCombos();
        poblarComboTipoCalculo();
        poblarComboContratos();
        $('#form-actividad')[0].reset();
        mostrarOcultarCamposPorTipoCalculo();
        $('#modal-actividad').modal('show');
    });

    function poblarCombos() {
        cargarCombo('/Pronostico/GetComboActivos', 'IdActivoProduccion');
        $('[name="IdActivoProduccion"]').off('change').on('change', function () {
            var idActivo = $(this).val();
            if (idActivo) {
                cargarCombo('/Pronostico/GetComboInstalacionesByActivo?idActivo=' + idActivo, 'IdInstalacion');
            } else {
                cargarCombo('/Pronostico/GetComboInstalaciones', 'IdInstalacion');
            }
            // Limpiar combos dependientes
            cargarCombo('/Pronostico/GetComboTiposEquipo', 'IdTipoEquipo');
            cargarCombo('/Pronostico/GetComboEquipos', 'IdEquipo');
        });

        $('[name="IdInstalacion"]').off('change').on('change', function () {
            var idInstalacion = $(this).val();
            if (idInstalacion) {
                cargarCombo('/Pronostico/GetComboTiposEquipoByInstalacion?idInstalacion=' + idInstalacion, 'IdTipoEquipo');
            } else {
                cargarCombo('/Pronostico/GetComboTiposEquipo', 'IdTipoEquipo');
            }
            cargarCombo('/Pronostico/GetComboEquipos', 'IdEquipo');
        });

        $('[name="IdTipoEquipo"]').off('change').on('change', function () {
            var idTipoEquipo = $(this).val();
            var idInstalacion = $('[name="IdInstalacion"]').val();
            if (idTipoEquipo) {
                cargarCombo('/Pronostico/GetComboEquiposByTipoEquipo?idTipoEquipo=' + idTipoEquipo + (idInstalacion ? '&idInstalacion=' + idInstalacion : ''), 'IdEquipo');
            } else {
                cargarCombo('/Pronostico/GetComboEquipos', 'IdEquipo');
            }
        });

        cargarCombo('/Pronostico/GetComboInstalaciones', 'IdInstalacion');
        cargarCombo('/Pronostico/GetComboTiposEquipo', 'IdTipoEquipo');
        cargarCombo('/Pronostico/GetComboEquipos', 'IdEquipo');
        cargarCombo('/Pronostico/GetComboTiposMantenimiento', 'IdTipoMantenimiento');
        cargarCombo('/Pronostico/GetComboProgramas', 'IdPrograma');
        cargarCombo('/Pronostico/GetComboTiposObjeto', 'IdTipoObjeto');
        //cargarCombo('/Pronostico/GetComboSubactividades', 'IdSubactividad');
        cargarCombo('/Pronostico/GetComboFrecuencia', 'IdFrecuencia');
        cargarCombo('/Pronostico/GetComboSubdirecciones', 'IdSubdireccion');
        $('[name="IdSubdireccion"]').off('change').on('change', function () {
            var idSubdireccion = $(this).val();
            if (idSubdireccion) {
                cargarCombo('/Pronostico/GetComboActivos?idSubdireccion=' + idSubdireccion, 'IdActivoProduccion');
            } else {
                cargarCombo('/Pronostico/GetComboActivos', 'IdActivoProduccion');
            }
            // Limpiar combos dependientes
            cargarCombo('/Pronostico/GetComboInstalaciones', 'IdInstalacion');
            cargarCombo('/Pronostico/GetComboTiposEquipo', 'IdTipoEquipo');
            cargarCombo('/Pronostico/GetComboEquipos', 'IdEquipo');
        });
        cargarCombo('/Pronostico/GetComboActividadesPrincipales', 'IdActividadPrincipal');
        cargarCombo('/Pronostico/GetComboSubactividades', 'IdSubactividad');
        // Eliminar dependencia entre combos
        // $('[name="IdActividadPrincipal"]').off('change').on('change', function () {
        //     var idActividadPrincipal = $(this).val();
        //     if (idActividadPrincipal) {
        //         cargarCombo('/Pronostico/GetComboSubactividades?idActividadPrincipal=' + idActividadPrincipal, 'IdSubactividad');
        //     } else {
        //         cargarCombo('/Pronostico/GetComboSubactividades', 'IdSubactividad');
        //     }
        // });
    }

    function cargarCombo(url, name) {
        var $combo = $('[name="' + name + '"]');
        $combo.empty().append('<option value="">Seleccione...</option>');
        $.get(url, function (data) {
            data.forEach(function (item) {
                $combo.append('<option value="' + item.value + '">' + item.text + '</option>');
            });
        });
    }

    // Guardar actividad (alta/edición)
    $('#form-actividad').on('submit', function (e) {
        e.preventDefault();
        var datos = $(this).serializeArray();
        var obj = {};
        var anioNuevo = null;
        // Listas para conversión de tipos
        var camposInt = [
            'IdActivoProduccion', 'IdInstalacion', 'IdTipoEquipo', 'IdEquipo',
            'IdTipoMantenimiento', 'IdPrograma', 'IdTipoObjeto', 'IdSubactividad',
            'IdActividadPrincipal', 'IdActividadGAE', 'IdFrecuencia', 'NO_VECES',
            'ENE', 'FEB', 'MAR', 'ABR', 'MAY', 'JUN', 'JUL', 'AGO', 'SEP', 'OCT', 'NOV', 'DIC'
        ];
        var camposFloat = ['PRECIO_UNIT_ADM', 'PRECIO_UNIT_TER'];
        var camposDate = ['FECHA_INICIO'];
        datos.forEach(function (item) {
            if (item.name === 'ANIO') anioNuevo = item.value;
            if (item.value === "") {
                obj[item.name] = null;
            } else if (camposInt.includes(item.name)) {
                obj[item.name] = parseInt(item.value);
            } else if (camposFloat.includes(item.name)) {
                obj[item.name] = parseFloat(item.value);
            } else if (camposDate.includes(item.name)) {
                obj[item.name] = item.value ? item.value : null;
            } else {
                obj[item.name] = item.value;
            }
        });
        $.ajax({
            url: '/Pronostico/GuardarActividad',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(obj),
            success: function (res) {
                if (res.success) {
                    $('#modal-actividad').modal('hide');
                    Swal.fire({
                        icon: 'success',
                        title: 'Guardado exitoso',
                        text: res.message,
                        timer: 1800,
                        showConfirmButton: false
                    });
                    poblarCombosAnios();
                    setTimeout(function() {
                        if (anioNuevo) {
                            $('#filtro-anio').val(anioNuevo).trigger('change');
                        }
                    }, 400);
                } else {
                    mostrarToastError(res.message);
                }
            },
            error: function (xhr) {
                mostrarToastError('Error inesperado al guardar.');
            }
        });
    });

    // Función para mostrar toast de error
    function mostrarToastError(msg) {
        $('#toastErrorMsg').text(msg);
        var toast = new bootstrap.Toast(document.getElementById('toastError'));
        toast.show();
    }

    // --- NUEVO: Poblar combos de año y manejar filtros ---
    function poblarCombosAnios() {
        $.get('/Pronostico/GetAniosActividades', function(anios) {
            var $anioCaptura = $('#filtro-anio');

            var $anioCaptura2 = $('#filtro-anio-Report');
            
            $anioCaptura.empty();
            $anioCaptura2.empty();
            if (!anios || anios.length === 0) {
                $anioCaptura.append('<option value="">Sin años</option>');
                $anioCaptura2.append('<option value="">Sin años</option>');
                return;
            }
            $anioCaptura.append('<option value="">Seleccione año...</option>');
            $anioCaptura2.append('<option value="">Seleccione año...</option>');
            anios.forEach(function(anio) {
                $anioCaptura.append('<option value="' + anio + '">' + anio + '</option>');
                $anioCaptura2.append('<option value="' + anio + '">' + anio + '</option>');
            });
            // Auto-seleccionar el primer año disponible si existe
            if (anios.length > 0) {
                $anioCaptura.val(anios[0]).trigger('change');
         
            }
        });
    }

    // --- NUEVO: Recargar ambos grids al cambiar año ---
    $('#filtro-anio').on('change', function() {
        cargarGridActividades();
        cargarGridPronostico();
    });

    // --- MODIFICADO: cargarGridActividades para filtrar por año ---
    function cargarGridActividades() {
        var anio = $('#filtro-anio').val();
        $.get('/Pronostico/GetActividadesDetalles', function (data) {
            if (anio) {
                data = data.filter(function(row) { return row.anio === anio; });
            }
            var $tbody = $('#tabla-actividades-detalles tbody');
            $tbody.empty();
            if (!data || data.length === 0) {
                $tbody.append('<tr><td colspan="13" class="text-center">Sin datos</td></tr>');
                $('#btnCalcularPronostico').prop('disabled', true);
                $('#btnEliminarCalculo').prop('disabled', true);
                return;
            }

            // NUEVO: Determinar si ya hay cálculo y si está bloqueado
            var tieneCalculo = data.some(function(row) { return row.tieneCalculo === true; });
            var estaBloqueado = data.some(function(row) { return row.estaBloqueado === true; });

            data.forEach(function (row) {
                $tbody.append('<tr>' +
                    '<td>' + (row.subdireccion ?? '') + '</td>' +
                    '<td>' + (row.activo ?? '') + '</td>' +
                    '<td>' + (row.instalacion ?? '') + '</td>' +
                    '<td>' + (row.tipoCalculo ?? '') + '</td>' +
                    '<td>' + (row.tipoEquipo ?? '') + '</td>' +
                    '<td>' + (row.equipo ?? '') + '</td>' +                  
                    '<td>' + (row.tipoMantenimiento ?? '') + '</td>' +
                    '<td>' + (row.programa ?? '') + '</td>' +
                    '<td>' + (row.actividadPrincipal ?? '') + '</td>' +
                    '<td>' + (row.subactividad ?? '') + '</td>' +
                    '<td>' + (row.frecuencia ?? '') + '</td>' +
                    '<td>' + (row.fechaInicio ? row.fechaInicio.split('T')[0] : '') + '</td>' +
                    '<td>' + (row.precioUnitario ?? '') + '</td>' +
                    '<td>' +
                        '<button class="btn btn-sm btn-outline-primary me-1" onclick="editarActividad(' + row.id + ')"><i class="ri-edit-2-line"></i></button>' +
                        '<button class="btn btn-sm btn-outline-danger" onclick="eliminarActividad(' + row.id + ')"><i class="ri-delete-bin-2-line"></i></button>' +
                    '</td>' +
                    '</tr>');
            });
            // Habilitar o deshabilitar botón Calcular pronóstico
            $('#btnCalcularPronostico').prop('disabled', data.length < 3 || estaBloqueado);
            // Habilitar o deshabilitar botón Eliminar cálculo
            $('#btnEliminarCalculo').prop('disabled', !tieneCalculo || estaBloqueado);
            $('#btnBloquearCalculo').prop('disabled', !tieneCalculo);
            actualizarBotonBloqueo(estaBloqueado);
        });
    }

    // --- NUEVO: Grid de Pronóstico (solo lectura, ENE-DIC) ---
    function cargarGridPronostico() {
        var anio = $('#filtro-anio').val(); // Usar el mismo filtro de año
        $.get('/Pronostico/GetActividadesDetalles', function (data) {
            if (anio) {
                data = data.filter(function(row) { return row.anio === anio; });
            }
            // Ordenar por frecuencia ascendente (M, T, S, A)
            data.sort(function(a, b) {
                const freqOrder = ['M', 'T', 'S', 'A'];
                const fa = freqOrder.indexOf((a.frecuencia || '').toUpperCase());
                const fb = freqOrder.indexOf((b.frecuencia || '').toUpperCase());
                return fa - fb;
            });
            window.pronosticoData = data; // Guardar datos completos para exportar
            var $tbody = $('#tabla-pronostico tbody');
            $tbody.empty();
            if (!data || data.length === 0) {
                $tbody.append('<tr><td colspan="25" class="text-center">Sin datos</td></tr>');
                return;
            }
            data.forEach(function (row) {
                function fmt(fecha) {
                    if (!fecha) return '';
                    var d = new Date(fecha);
                    if (isNaN(d)) return '';
                    return d.toLocaleDateString('es-MX');
                }
                $tbody.append('<tr>' +
                    '<td>' + (row.subdireccion ?? '') + '</td>' +
                    '<td>' + (row.activo ?? '') + '</td>' +
                    '<td>' + (row.instalacion ?? '') + '</td>' +
                    
                    '<td>' + (row.equipo ?? '') + '</td>' +
                    '<td>' + (row.tipoEquipo ?? '') + '</td>' +
                    '<td>' + (row.tipoMantenimiento ?? '') + '</td>' +
                    '<td>' + (row.programa ?? '') + '</td>' +
                    '<td>' + (row.actividadPrincipal ?? '') + '</td>' +
                    '<td>' + (row.subactividad ?? '') + '</td>' +
                    '<td>' + (row.frecuencia ?? '') + '</td>' +
                    '<td>' + (row.fechaInicio ? row.fechaInicio.split('T')[0] : '') + '</td>' +
                    '<td>' + (row.precioUnitario ?? '') + '</td>' +
                    '<td>' + fmt(row.ene_mantto) + '</td>' +
                    '<td>' + fmt(row.feb_mantto) + '</td>' +
                    '<td>' + fmt(row.mar_mantto) + '</td>' +
                    '<td>' + fmt(row.abr_mantto) + '</td>' +
                    '<td>' + fmt(row.may_mantto) + '</td>' +
                    '<td>' + fmt(row.jun_mantto) + '</td>' +
                    '<td>' + fmt(row.jul_mantto) + '</td>' +
                    '<td>' + fmt(row.ago_mantto) + '</td>' +
                    '<td>' + fmt(row.sep_mantto) + '</td>' +
                    '<td>' + fmt(row.oct_mantto) + '</td>' +
                    '<td>' + fmt(row.nov_mantto) + '</td>' +
                    '<td>' + fmt(row.dic_mantto) + '</td>' +
                    '</tr>');
            });
        });
    }

    function poblarComboTipoCalculo() {
        var $combo = $('[name="idTipoCalculo"]');
        $combo.empty().append('<option value="">Seleccione...</option>');
        $.get('/Pronostico/GetComboTipoCalculo', function (data) {
            data.forEach(function (item) {
                $combo.append('<option value="' + item.value + '">' + item.text + '</option>');
            });
        });
    }
    function poblarComboContratos() {
        var $combo = $('[name="IdContrato"]');
        $combo.empty().append('<option value="">Seleccione...</option>');
        $.get('/Pronostico/GetComboContratos', function (data) {
            data.forEach(function (item) {
                $combo.append('<option value="' + item.value + '">' + item.text + '</option>');
            });
        });
    }

    // Mostrar/ocultar campos según tipo de cálculo
    $(document).on('change', '[name="idTipoCalculo"]', function () {
        mostrarOcultarCamposPorTipoCalculo();
    });
    function mostrarOcultarCamposPorTipoCalculo() {
        var tipo = $('[name="idTipoCalculo"]').val();
        if (tipo === '2') { // Contrato (asume id 2 = Contrato, ajustar si necesario)
            $('#divContrato').removeClass('d-none');
            $('#divPrecioContrato').removeClass('d-none');
            $('.contrato-only').removeClass('d-none');
            $('.mantenimiento-only').addClass('d-none');
            $('[name="IdContrato"]').prop('required', true);
            $('[name="PRECIO_CONTRATO"]').prop('required', true);
            $('[name="IdTipoMantenimiento"], [name="PRECIO_UNIT_ADM"], [name="PRECIO_UNIT_TER"]').prop('required', false);
        } else {
            $('#divContrato').addClass('d-none');
            $('#divPrecioContrato').addClass('d-none');
            $('.contrato-only').addClass('d-none');
            $('.mantenimiento-only').removeClass('d-none');
            $('[name="IdContrato"], [name="PRECIO_CONTRATO"]').prop('required', false);
            $('[name="IdTipoMantenimiento"], [name="PRECIO_UNIT_ADM"], [name="PRECIO_UNIT_TER"]').prop('required', true);
        }
    }

    // --- MODIFICADO: Función para editar actividad ---
    window.editarActividad = function(id) {
        $.get('/Pronostico/GetActividadesDetalles', function(data) {
            var actividad = data.find(function(item) { return item.id === id; });
            if (!actividad) {
                mostrarToastError('No se encontró la actividad.');
                return;
            }
            poblarCombos();
            poblarComboTipoCalculo();
            poblarComboContratos();
            setTimeout(function() {
                for (var key in actividad) {
                    if (actividad.hasOwnProperty(key)) {
                        var $el = $('[name="' + key + '"]');
                        if ($el.length) {
                            $el.val(actividad[key]);
                        }
                    }
                }
                mostrarOcultarCamposPorTipoCalculo();
                $('#modal-actividad').modal('show');
            }, 400);
        });
    };

    // Función para eliminar actividad
    window.eliminarActividad = function(id) {
        Swal.fire({
            title: '¿Estás seguro?',
            text: 'Esta acción eliminará la actividad de forma permanente.',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then(function(result) {
            if (result.isConfirmed) {
                $.ajax({
                    url: '/Pronostico/EliminarActividad',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ id: id }),
                    success: function(res) {
                        if (res.success) {
                            Swal.fire('Eliminado', res.message, 'success');
                            cargarGridActividades();
                        } else {
                            mostrarToastError(res.message);
                        }
                    },
                    error: function() {
                        mostrarToastError('Error inesperado al eliminar.');
                    }
                });
            }
        });
    }

    // --- Exportar a Excel desde el grid de Pronóstico (POST con datos del grid) ---
    $('#btnExportarExcel').on('click', function() {
        var gridData = window.pronosticoData || [];
        if (!gridData || gridData.length === 0) {
            Swal.fire({ icon: 'warning', text: 'No hay datos para exportar.' });
            return;
        }
        fetch('/Pronostico/ExportarPronosticoExcel', {
            method: 'POST',
            body: JSON.stringify(gridData),
            headers: { 'Content-Type': 'application/json' }
        })
        .then(response => {
            if (!response.ok) throw new Error('Error al exportar');
            return response.blob();
        })
        .then(blob => {
            var url = window.URL.createObjectURL(blob);
            var a = document.createElement('a');
            a.href = url;
            a.download = 'Pronostico_export.xlsx';
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        })
        .catch(() => Swal.fire({ icon: 'error', text: 'Error al exportar.' }));
    });

    // --- Calcular Pronóstico ---
    $('#btnCalcularPronostico').on('click', function () {
        var anio = parseInt($('#filtro-anio').val());
        var anios = parseInt($('#input-anios').val()) || 1; // Toma el valor del input de años, por default 1
        // Obtener los IDs de las actividades a pronosticar (de la tabla de captura)
        var ids = [];
        $('#tabla-actividades-detalles tbody tr').each(function () {
            var $btn = $(this).find('button[onclick^="editarActividad"]');
            if ($btn.length) {
                var id = $btn.attr('onclick').match(/editarActividad\((\d+)\)/);
                if (id && id[1]) ids.push(parseInt(id[1]));
            }
        });
        if (ids.length === 0 || !anio) {
            Swal.fire({ icon: 'warning', text: 'Selecciona al menos una actividad y un año.' });
            return;
        }
        $(this).prop('disabled', true).text('Calculando...');
        $.ajax({
            url: '/Pronostico/CalcularPronostico',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                IdsActividadesMaestro: ids,
                Anios: anios,
                AnioInicio: anio
            }),
            success: function (res) {
                $('#btnCalcularPronostico').prop('disabled', false).text('Calcular pronóstico');
                if (res.success) {
                    Swal.fire({ icon: 'success', text: res.message });
                    cargarGridActividades(); // Refresca el estado de los botones y la tabla
                    cargarGridPronostico();
                } else {
                    Swal.fire({ icon: 'error', text: res.message });
                }
            },
            error: function () {
                $('#btnCalcularPronostico').prop('disabled', false).text('Calcular pronóstico');
                Swal.fire({ icon: 'error', text: 'Error al calcular el pronóstico.' });
            }
        });
    });

    // --- NUEVO: Eliminar Cálculo ---
    $('#btnEliminarCalculo').on('click', function () {
        var anio = parseInt($('#filtro-anio').val());
        var anios = parseInt($('#input-anios').val()) || 1;
        var ids = [];
        $('#tabla-actividades-detalles tbody tr').each(function () {
            var $btn = $(this).find('button[onclick^="editarActividad"]');
            if ($btn.length) {
                var id = $btn.attr('onclick').match(/editarActividad\((\d+)\)/);
                if (id && id[1]) ids.push(parseInt(id[1]));
            }
        });
        if (ids.length === 0 || !anio) {
            Swal.fire({ icon: 'warning', text: 'Selecciona al menos una actividad y un año.' });
            return;
        }
        $(this).prop('disabled', true).text('Eliminando...');
        $.ajax({
            url: '/Pronostico/EliminarCalculo',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                IdsActividadesMaestro: ids,
                Anios: anios,
                AnioInicio: anio
            }),
            success: function (res) {
                $('#btnEliminarCalculo').prop('disabled', false).text('Eliminar cálculo');
                if (res.success) {
                    Swal.fire({ icon: 'success', text: res.message });
                    cargarGridActividades(); // Refresca el estado de los botones y la tabla
                    cargarGridPronostico();
                } else {
                    Swal.fire({ icon: 'error', text: res.message });
                }
            },
            error: function () {
                $('#btnEliminarCalculo').prop('disabled', false).text('Eliminar cálculo');
                Swal.fire({ icon: 'error', text: 'Error al eliminar el cálculo.' });
            }
        });
    });

    // --- NUEVO: Bloquear/Desbloquear Cálculo ---
    $('#btnBloquearCalculo').on('click', function () {
        var anio = parseInt($('#filtro-anio').val());
        var anios = parseInt($('#input-anios').val()) || 1;
        var ids = [];
        $('#tabla-actividades-detalles tbody tr').each(function () {
            var $btn = $(this).find('button[onclick^="editarActividad"]');
            if ($btn.length) {
                var id = $btn.attr('onclick').match(/editarActividad\((\d+)\)/);
                if (id && id[1]) ids.push(parseInt(id[1]));
            }
        });
        if (ids.length === 0 || !anio) {
            Swal.fire({ icon: 'warning', text: 'Selecciona al menos una actividad y un año.' });
            return;
        }
        var desbloquear = $(this).data('bloqueado') === true;
        var url = desbloquear ? '/Pronostico/DesbloquearCalculo' : '/Pronostico/BloquearCalculo';
        var textoBtn = desbloquear ? 'Desbloqueando...' : 'Bloqueando...';
        $(this).prop('disabled', true).text(textoBtn);
        $.ajax({
            url: url,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                IdsActividadesMaestro: ids,
                Anios: anios,
                AnioInicio: anio
            }),
            success: function (res) {
                var btn = $('#btnBloquearCalculo');
                btn.prop('disabled', false);
                cargarGridActividades();
                cargarGridPronostico();
                if (res.success) {
                    Swal.fire({ icon: 'success', text: res.message });
                } else {
                    Swal.fire({ icon: 'error', text: res.message });
                }
            },
            error: function () {
                $('#btnBloquearCalculo').prop('disabled', false).text('Bloquear cálculo');
                Swal.fire({ icon: 'error', text: 'Error al bloquear/desbloquear el cálculo.' });
            }
        });
    });

    // Modifica el texto y el estado del botón según el estatus global
    function actualizarBotonBloqueo(estaBloqueado) {
        var btn = $('#btnBloquearCalculo');
        if (estaBloqueado) {
            btn.text('Desbloquear cálculo').data('bloqueado', true);
        } else {
            btn.text('Bloquear cálculo').data('bloqueado', false);
        }
    }

    // Llama a actualizarBotonBloqueo dentro de cargarGridActividades
    // ...existing code...
            $('#btnCalcularPronostico').prop('disabled', data.length < 3 || estaBloqueado);
            $('#btnEliminarCalculo').prop('disabled', !tieneCalculo || estaBloqueado);
            $('#btnBloquearCalculo').prop('disabled', !tieneCalculo);
            actualizarBotonBloqueo(estaBloqueado);
    // ...existing code...

    // Spinner de años de cálculo: botones + y -
    $('#btnAniosMenos').on('click', function() {
        var $input = $('#input-anios');
        var val = parseInt($input.val()) || 1;
        if (val > 1) $input.val(val - 1).trigger('input');
    });
    $('#btnAniosMas').on('click', function() {
        var $input = $('#input-anios');
        var val = parseInt($input.val()) || 1;
        if (val < 20) $input.val(val + 1).trigger('input');
    });
    $('#input-anios').on('input', function() {
        var val = parseInt(this.value) || 1;
        if (val < 1) this.value = 1;
        if (val > 20) this.value = 20;
    });
});
