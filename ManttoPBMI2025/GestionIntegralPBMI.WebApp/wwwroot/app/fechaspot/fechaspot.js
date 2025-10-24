const FechaPotIndex = (function () {
    const urls = {
        obtenerAnios: '/FechaPot/ObtenerAnios',
        obtenerFechas: '/FechaPot/ObtenerFechas',
        guardarFechas: '/FechaPot/GuardarFechas'
    };

    const init = function () {
        cargarComboAnios();
        bindEventos();
    };

    const cargarComboAnios = function () {
        $.get(urls.obtenerAnios, function (data) {
            const $combo = $('#comboAnio');
            $combo.empty();
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.value}">${item.text}</option>`);
            });
            $combo.val(new Date().getFullYear()).trigger('change');
        });
    };

    const bindEventos = function () {
        $('#comboAnio').on('change', function () {
            const anio = $(this).val();
            for (let tipo = 1; tipo <= 3; tipo++) {
                cargarContenido(tipo, anio);
            }
        });

        $(document).on('submit', '.form-fechas', function (e) {
            e.preventDefault();
            const $form = $(this);
            const fechas = [];

            //$form.find('.row-fecha').each(function () {
            //    const row = $(this);
            //    fechas.push({
            //        FechaInicioPots: row.find('[name="FechaInicio"]').val(),
            //        FechaFinalPots: row.find('[name="FechaFin"]').val(),
            //        FechaCierrePots: row.find('[name="FechaCierre"]').val(),
            //        NumPots: row.find('[name="NumPot"]').val(),
            //        tipo_asignacion: row.find('[name="TipoAsignacion"]').val(),
            //        years: $('#comboAnio').val()
            //    });
            //});
            //let fechas = [];
            let errorValidacion = false;

   

            // Guardamos las fechas para validaciones cruzadas
            const potFechas = {};

         

            $form.find('.row-fecha').each(function () {
                const row = $(this);
                const numPot = row.find('[name="NumPot"]').val();

                const fechaInicio = row.find('[name="FechaInicio"]').val();
                const fechaFin = row.find('[name="FechaFin"]').val();
                const fechaCierre = row.find('[name="FechaCierre"]').val();

                const fInicio = flatpickr.parseDate(fechaInicio, 'd/m/Y');
                const fFin = flatpickr.parseDate(fechaFin, 'd/m/Y');
                const fCierre = flatpickr.parseDate(fechaCierre, 'd/m/Y');

                // Validación de campos vacíos
                if (!fechaInicio || !fechaFin || !fechaCierre) {
                    errorValidacion = true;
                    row.addClass('border border-danger');
                    return; // skip el resto de la fila
                }

                // Validación base: inicio <= fin y <= cierre
                if ((fFin && fInicio > fFin) || (fCierre && fInicio > fCierre)) {
                    errorValidacion = true;
                    row.addClass('border border-danger');
                } else {
                    row.removeClass('border border-danger');
                }

                potFechas[numPot] = { fInicio, fFin, row };

                fechas.push({
                    FechaInicioPots: fechaInicio,
                    FechaFinalPots: fechaFin,
                    FechaCierrePots: fechaCierre,
                    NumPots: numPot,
                    tipo_asignacion: row.find('[name="TipoAsignacion"]').val(),
                    years: $('#comboAnio').val()
                });
            });

            // Validación cruzada: Inicio N > Fin N-1
            for (let i = 2; i <= 4; i++) {
                const prev = potFechas[i - 1];
                const curr = potFechas[i];

                if (prev && curr && curr.fInicio && prev.fFin && curr.fInicio <= prev.fFin) {
                    errorValidacion = true;
                    curr.row.addClass('border border-danger');
                }
            }

            if (errorValidacion) {
                Swal.fire('Validación', 'Verifica:\n- Que las fechas no estén vacías\n- Que Inicio no sea mayor a Fin o Cierre\n- Que Inicio 2 > Fin 1, etc.', 'warning');
                return;
            }

       
            $.ajax({
                url: urls.guardarFechas,
                method: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(fechas),
                success: function () {
                    Swal.fire('Éxito', 'Fechas guardadas correctamente.', 'success');
                },
                error: function () {
                    Swal.fire('Error', 'Ocurrió un error al guardar.', 'error');
                }
            });
        });
    };

    const cargarContenido = function (tipo, anio) {
        $.post(urls.obtenerFechas, { tipo, anio }, function (html) {
            $(`#contenido-${tipo}`).html(html);
            inicializarDatePickers($(`#contenido-${tipo}`));
        });
    };

 
        //const inicializarDatePickers = function (scope) {
        //    scope.find('.fecha-input').each(function () {
        //        flatpickr(this, {
        //            dateFormat: 'd/m/Y',
        //            locale: 'es',
        //            allowInput: true
        //        });
        //    });
        //};
    const inicializarDatePickers = function (scope) {
        scope.find('.flatpickr-container').each(function () {
            const container = $(this);
            const input = container.find('.fecha-input')[0];
            const boton = container.find('.btn-fecha');

            const picker = flatpickr(input, {
                dateFormat: 'd/m/Y',
                locale: 'es',
                allowInput: true
            });

            boton.on('click', function () {
                picker.open();
            });
        });
    };

    return {
        init: init
    };
})();

$(document).ready(() => {
    FechaPotIndex.init();
});