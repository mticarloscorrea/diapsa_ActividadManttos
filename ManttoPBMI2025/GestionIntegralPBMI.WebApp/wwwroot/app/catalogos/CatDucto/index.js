const CatDuctoIndex = (function () {
    const $tabla = $('#tabla-instalaciones');
    const urls = {
        consultar: '/CatDucto/Consultar',
        consultarPorId: '/CatDucto/ConsultarPorId',
        agregar: '/CatDucto/Agregar',
        actualizar: id => `/CatDucto/Actualizar/${id}`,
        eliminar: id => `/CatDucto/Eliminar/${id}`,
        catalogos: '/CatDucto/ObtenerCatalogosDucto',
        cargarExcel: '/CatDucto/CargarArchivo',
        descargarExcel: '/CatDucto/DescargarFormato',
        obtenerActivos: '/Filtros/ObtenerActivos',
        obtenerMunicipios: '/Filtros/ObtenerMunicipios',
    };
    let datatable;
    let catalogos = {};

    const cargarCatalogos = async () => {
        const res = await $.get(urls.catalogos);
        catalogos = res;
        rellenarSelect('IdSubdireccion', catalogos.subdirecciones, true);
        rellenarSelect('IdEntidadFederativa', catalogos.entidades, true);
        rellenarSelect('Clase', catalogos.clases);
        rellenarSelect('DuctoDDV', catalogos.ductoDDVs);
        rellenarSelect('TipoZona', catalogos.tipoZonas);
        rellenarSelect('TipoDucto', catalogos.tipoDuctos);
        rellenarSelect('TipoServicio', catalogos.tipoServicios);
        rellenarSelect('Prioridad', catalogos.prioridades);
        rellenarSelect('Relevancia', catalogos.relevancias);
        rellenarSelect('CondicionOperativa', catalogos.condiciones);
    };

    const cargarCatalogosEditar = async (form, res) => {
        cargarComboActivos(form, res.idSubdireccion);
        cargarComboMunicipios(form, res.idEntidadFederativa);
    };

    const rellenarSelect = (name, items, esObjeto = false) => {
        $(`select[name=${name}]`).each(function () {
            const $sel = $(this);
            $sel.empty().append('<option value="">Seleccione</option>');
            items.forEach(x => {
                const val = esObjeto ? x.id : x;
                const text = esObjeto ? x.texto : x;
                $sel.append(`<option value="${val}">${text}</option>`);
            });
        });
    };

    const initDatatable = () => {
        $('#loader-overlay').hide();
        datatable = $tabla.DataTable({
            ajax: { url: urls.consultar, dataSrc: res => res },
            columns: [
                { data: 'idInstalacionUT' },
                { data: 'nombreActivo' },
                { data: 'descripcionInstalacionSAP' },
                { data: 'claveSAP' },
                { data: 'clase' },
                { data: 'ductoDDV' },
                { data: 'idEntidadFederativa' },
                { data: 'idMunicipioEntidad' },
                { data: 'origen' },
                { data: 'destino' },
                { data: 'nombreInstalacionDucto' },
                { data: 'tipoZona' },
                { data: 'longitudKM' },
                { data: 'diametro' },
                { data: 'longitudClase' },
                { data: 'especificacionTuberia' },
                { data: 'tipoServicio' },
                { data: 'tipoDucto' },
                { data: 'prioridad' },
                { data: 'relevancia' },
                { data: 'condicionOperativa' },
                {
                    data: 'idDucto',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="CatDuctoIndex.abrirModalEditar(${id})"><i class="mdi mdi-pencil"></i></button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatDuctoIndex.eliminar(${id})"><i class="mdi mdi-delete"></i></button>
                    `
                }
            ],
            lengthChange: false,
           
            dom: 'frtip',

            buttons: [{
                extend: 'excelHtml5',
                text: '<i class="mdi mdi-file-excel"></i> Exportar Excel',
                className: 'btn btn-success btn-sm',
                title: 'Catálogo de Ductos',
                filename: 'Catalogo_Ductos',
                exportOptions: { columns: ':visible', stripHtml: true, modifier: { search: 'applied' } }
            }],

            scrollX: true,
            autoWidth: false,

            initComplete: function () {
                const api = this.api();

                // 1) Tomamos el filtro de DataTables
                const $filter = $('#tabla-instalaciones_filter');
                const $label = $filter.find('label');

                // 2) Estilos compactos del filtro
                $filter.addClass('mb-2');
                $label.addClass('d-flex align-items-center gap-2 mb-0'); // input + botón en línea

                // 3) Mejora del input
                const $input = $label.find('input');
                $input.addClass('form-control form-control-sm').attr('placeholder', 'Buscar…').css('width', '260px');

                // 4) Mover los botones al lado del input (dentro del label)
                $(api.buttons().container())
                    .addClass('d-inline-block')               // para que no rompa el flujo
                    .appendTo($label);                        // queda a la derecha del input

                addTopScrollbar();
            },

            drawCallback: function () {
                // Si DataTables redibuja, re-ubicamos por si acaso
                const api = this.api();
                const $filter = $('#tabla-instalaciones_filter');
                const $label = $filter.find('label');

                if (!$.contains($label[0], api.buttons().container()[0])) {
                    $(api.buttons().container()).appendTo($label);
                }
                syncTopScrollbar();
            }
        });
    };
    const addTopScrollbar = () => {
        const $wrapper = $tabla.closest('.dataTables_wrapper');
        const $scroll = $wrapper.find('.dataTables_scroll');
        const $body = $wrapper.find('.dataTables_scrollBody');

        // crea solo una vez
        if (!$wrapper.find('.dt-top-scroll').length) {
            const $top = $('<div class="dt-top-scroll"><div></div></div>');
            $top.insertBefore($scroll);

            // sincroniza en ambos sentidos
            $top.on('scroll', function () { $body.scrollLeft(this.scrollLeft); });
            $body.on('scroll', function () { $top.scrollLeft(this.scrollLeft); });
        }

        syncTopScrollbar(); // ajusta anchos/posición
    };

    const syncTopScrollbar = () => {
        const $wrapper = $tabla.closest('.dataTables_wrapper');
        const bodyEl = $wrapper.find('.dataTables_scrollBody')[0];
        const $top = $wrapper.find('.dt-top-scroll');
        const $topInner = $top.children('div');

        if (!bodyEl) return;

        // ancho total de la tabla (no del viewport)
        const sw = bodyEl.scrollWidth || 0;
        $topInner.width(sw > 0 ? sw : 1);

        // alinea posiciones
        $top.scrollLeft(bodyEl.scrollLeft);
    };

    // re-sincroniza cuando cambie el layout
    $(window).on('resize', () => { syncTopScrollbar(); });

    const abrirModalAgregar = async () => {
        const $form = $('#form-agregar');
        $form[0].reset();
        await cargarCatalogos();
        $('#modal-agregar').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(`${urls.consultarPorId}/${id}`, async res => {
            if (res) {
                const $form = $('#form-editar');
                await cargarCatalogos();

                $form.find('[name=IdSubdireccion]').val(res.idSubdireccion);
                $form.find('[name=IdEntidadFederativa]').val(res.idEntidadFederativa);

                // No me cargan las segunda selecciones
                await cargarCatalogosEditar($form, res);

                $form.find('[name=Id]').val(res.idDucto);
                $form.find('[name=IdInstalacionUT]').val(res.idInstalacionUT);
                $form.find('[name=DescripcionInstalacionSAP]').val(res.descripcionInstalacionSAP);
                $form.find('[name=IdSubdireccion]').val(res.idSubdireccion);
                $form.find('[name=IdActivo]').val(res.idActivo);
                $form.find('[name=ClaveSAP]').val(res.claveSAP);
                $form.find('[name=Clase]').val(res.clase);
                $form.find('[name=DuctoDDV]').val(res.ductoDDV);
                $form.find('[name=Origen]').val(res.origen);
                $form.find('[name=Destino]').val(res.destino);
                $form.find('[name=NombreInstalacionDucto]').val(res.nombreInstalacionDucto);
                $form.find('[name=TipoZona]').val(res.tipoZona);
                $form.find('[name=LongitudKM]').val(res.longitudKM);
                $form.find('[name=Diametro]').val(res.diametro);
                $form.find('[name=LongitudClase]').val(res.longitudClase);
                $form.find('[name=EspecificacionTuberia]').val(res.especificacionTuberia);
                $form.find('[name=TipoServicio]').val(res.tipoServicio);
                $form.find('[name=TipoDucto]').val(res.tipoDucto);
                $form.find('[name=Prioridad]').val(res.prioridad);
                $form.find('[name=Relevancia]').val(res.relevancia);
                $form.find('[name=IdEntidadFederativa]').val(res.idEntidadFederativa);
                $form.find('[name=IdMunicipioEntidad]').val(res.idMunicipioEntidad);
                $form.find('[name=CondicionOperativa]').val(res.condicionOperativa);
                $('#modal-editar').modal('show');
            } else {
                Swal.fire('Error', 'No se pudo cargar la instalación.', 'error');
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

    const cargarComboActivos = function async(form, subdireccionId) {
        $.get(urls.obtenerActivos, { subdireccionId }, function (data) {
            const $combo = form.find('[name=IdActivo]');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const cargarComboMunicipios = function async(form, entidadId) {
        $.get(urls.obtenerMunicipios, { entidadId }, function (data) {
            const $combo = form.find('[name=IdMunicipioEntidad]');
            $combo.empty().append('<option value="">Seleccione...</option>');
            $.each(data, function (i, item) {
                $combo.append(`<option value="${item.id}">${item.descripcion}</option>`);
            });
        });
    };

    const bindEventos = function () {
        $('#form-agregar').find('[name=IdSubdireccion]').on('change', function () {
            const subdireccionId = $(this).val();
cc            cargarComboActivos($form, subdireccionId);
            $form.find('[name=IdActivo]').empty().append('<option value="">Seleccione...</option>');
        });

        $('#form-editar').find('[name=IdSubdireccion]').on('change', function () {
            const subdireccionId = $(this).val();
            const $form = $('#form-editar');
            cargarComboActivos($form, subdireccionId);
            $form.find('[name=IdActivo]').empty().append('<option value="">Seleccione...</option>');
        });

        $('#form-agregar').find('[name=IdEntidadFederativa]').on('change', function () {
            const entidadId = $(this).val();
            const $form = $('#form-agregar');
            cargarComboMunicipios($form, entidadId);
            $form.find('[name=IdMunicipioEntidad]').empty().append('<option value="">Seleccione...</option>');
        });

        $('#form-editar').find('[name=IdEntidadFederativa]').on('change', function () {
            const entidadId = $(this).val();
            const $form = $('#form-editar');
            cargarComboMunicipios($form, entidadId);
            $form.find('[name=IdMunicipioEntidad]').empty().append('<option value="">Seleccione...</option>');
        });
    };

    const validarForms = () => {
        ['agregar', 'editar'].forEach(formId => {
            $(`#form-${formId}`).validate({
                submitHandler: function (form, e) {
                    e.preventDefault();
                    const id = $(form).find('[name=Id]').val();
                    const data = {};
                    $(form).serializeArray().forEach(x => data[x.name] = x.value);

                    const url = formId === 'agregar' ? urls.agregar : urls.actualizar(id);

                    $.ajax({
                        url,
                        method: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify(data)
                    }).done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $(`#modal-${formId}`).modal('hide');
                            datatable.ajax.reload();
                        }
                    }).fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
                }
            });
        });

        $('#btnCargarArchivo').on('click', function () {

            var fileInput = $('#archivo')[0];
            if (!fileInput.files.length) {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: 'warning',
                    title: 'Selecciona un archivo.',
                    showConfirmButton: false,
                    timer: 2500
                });
                return;
            }

            // Mostrar loader
            $('#loader-overlay').fadeIn(150);
            var file = fileInput.files[0];
            var formData = new FormData();
            formData.append('file', file);
            $.ajax({
                url: urls.cargarExcel,
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {

                    $('#loader-overlay').fadeOut(150);
                    var disposition = xhr.getResponseHeader('Content-Disposition');
                    var contentType = xhr.getResponseHeader('Content-Type');
                    if (contentType && contentType.indexOf('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') !== -1) {
                        // Es un archivo Excel, forzar descarga
                        var blob = new Blob([data], { type: contentType });
                        var link = document.createElement('a');
                        link.href = window.URL.createObjectURL(blob);
                        link.download = 'Errores ductos.xlsx';
                        document.body.appendChild(link);
                        link.click();
                        document.body.removeChild(link);
                        Swal.fire({
                            toast: true,
                            position: 'top-end',
                            icon: 'warning',
                            title: 'Errores encontrados. Descarga el archivo para revisar.',
                            showConfirmButton: false,
                            timer: 3500
                        });
                    } else {
                        datatable.ajax.reload()
                        Swal.fire({
                            toast: true,
                            position: 'top-end',
                            icon: 'success',
                            title: 'Archivo procesado correctamente.',
                            showConfirmButton: false,
                            timer: 2500
                        });
                    }
                },
                error: function () {
                    $('#loader-overlay').fadeOut(150);
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'error',
                        title: 'Error al subir el archivo.',
                        showConfirmButton: false,
                        timer: 25000
                    });
                }
            });
        });

        // --- Descargar formato de carga masiva ---
        $('#btnDescargarFormato').on('click', function () {
            $(this).prop('disabled', true).text('Descargando Plantilla...');

            $.ajax({
                url: urls.descargarExcel,
                type: 'POST',
                processData: false,
                contentType: false,
                xhrFields: {
                    responseType: 'blob'
                },
                success: function (data, status, xhr) {
                    $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                    var contentType = xhr.getResponseHeader('Content-Type');
                    // Es un archivo Excel, forzar descarga
                    var blob = new Blob([data], { type: contentType });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = 'Carga Masiva Ductos.xlsx';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'success',
                        title: 'Plantilla descargada correctamente',
                        showConfirmButton: false,
                        timer: 3500
                    });
                },
                error: function () {
                    $('#btnDescargarFormato').prop('disabled', false).text('Descargar Plantilla');
                    Swal.fire({ icon: 'error', text: 'Error al descargar plantilla.' });
                }
            });


        });
    };

    return {
        init: function () {
            initDatatable();
            validarForms();
            bindEventos();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    CatDuctoIndex.init();
});
