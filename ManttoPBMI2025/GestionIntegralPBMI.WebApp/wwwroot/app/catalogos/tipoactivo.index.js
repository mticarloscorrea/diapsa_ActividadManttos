const CatTipoActivoIndex = (function () {
    const $tabla = $('#tabla-tipoactivo');
    const urls = {
        consultar: '/CatTipoActivoMantenimiento/Consultar',
        consultarPorId: '/CatTipoActivoMantenimiento/ConsultarPorClave',
        agregar: '/CatTipoActivoMantenimiento/Agregar',
        actualizar: (id) => `/CatTipoActivoMantenimiento/Actualizar/${id}`,
        eliminar: (id) => `/CatTipoActivoMantenimiento/Eliminar/${id}`,
        categorias: '/CatTipoActivoMantenimiento/ObtenerCategorias'
    };
    let datatable;

    const initDatatable = () => {
        console.log('Inicializando datatable...'); // Debug
        const q = '';

        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                data: { q },
                dataSrc: res => res
            },
            columns: [
                { data: 'tipoActivoID' },
                { data: 'nombre' },
                { data: 'categoria' },
                {
                    data: 'tipoActivoID',
                    render: id => `
                        <button class="btn btn-outline-primary btn-sm" onclick="CatTipoActivoIndex.abrirModalEditar(${id})">
                            <i class="mdi mdi-pencil"></i>
                        </button>
                        <button class="btn btn-outline-danger btn-sm ms-1" onclick="CatTipoActivoIndex.eliminar(${id})">
                            <i class="mdi mdi-delete"></i>
                        </button>
                    `
                }
            ],
            lengthChange: false,
            dom: '<"row g-2"<"col-md-3"f><"col-md-3 ms-auto"l>>trip'
        });
    };

    const cargarCategorias = async ($select, seleccionado = null) => {
        try {
            const res = await $.get(urls.categorias);
            $select.empty().append(`<option value="">Seleccione</option>`);
            res.forEach(c => {
                const sel = (seleccionado && +seleccionado === +c.categoriaID) ? 'selected' : '';
                $select.append(`<option value="${c.categoriaID}" ${sel}>${c.nombre}</option>`);
            });
        } catch (error) {
            console.error('Error cargando categorías:', error);
        }
    };

    const abrirModalAgregar = () => {
        console.log('Abriendo modal agregar...'); // Debug
        const $form = $('#form-agregar-tact');
        $form[0].reset();
        cargarCategorias($form.find('[name=CategoriaID]'));
        $('#modal-agregar-tact').modal('show');
    };

    const abrirModalEditar = (id) => {
        console.log('Abriendo modal editar para ID:', id); // Debug
        $.get(`${urls.consultarPorId}/${id}`, async res => {
            if (res) {
                const $form = $('#form-editar-tact');
                $form.find('[name=Id]').val(res.tipoActivoID);
                $form.find('[name=Nombre]').val(res.nombre);
                await cargarCategorias($form.find('[name=CategoriaID]'), res.categoriaID);
                $('#modal-editar-tact').modal('show');
            } else {
                Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
            }
        }).fail(error => {
            console.error('Error cargando datos:', error);
            Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
        });
    };

    const eliminar = (id) => {
        Swal.fire({
            title: '¿Eliminar?',
            text: '¿Estás seguro de que deseas eliminar este registro?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then(result => {
            if (result.isConfirmed) {
                $.ajax({
                    url: urls.eliminar(id),
                    method: 'DELETE'
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Error', res.message, res.success ? 'success' : 'error');
                        if (res.success) datatable.ajax.reload();
                    })
                    .fail(() => Swal.fire('Error', 'Error en el servidor al eliminar.', 'error'));
            }
        });
    };

    const validarForms = () => {
        console.log('Configurando validación de forms...'); // Debug

        // Verificar si jQuery Validation está disponible
        if (!$.fn.validate) {
            console.error('jQuery Validation no está cargado');
            return;
        }

        // Formulario Agregar
        $('#form-agregar-tact').validate({
            rules: {
                CategoriaID: { required: true },
                Nombre: { required: true, minlength: 2 }
            },
            messages: {
                CategoriaID: "Seleccione una categoría",
                Nombre: "Ingrese un nombre válido"
            },
            submitHandler: function (form, e) {
                e.preventDefault();
                console.log('Enviando formulario agregar...'); // Debug

                const data = {
                    Nombre: $(form).find('[name=Nombre]').val(),
                    CategoriaID: +$(form).find('[name=CategoriaID]').val() || 0
                };

                $.ajax({
                    url: urls.agregar,
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-agregar-tact').modal('hide');
                            datatable.ajax.reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });

        // Formulario Editar
        $('#form-editar-tact').validate({
            rules: {
                CategoriaID: { required: true },
                Nombre: { required: true, minlength: 2 }
            },
            messages: {
                CategoriaID: "Seleccione una categoría",
                Nombre: "Ingrese un nombre válido"
            },
            submitHandler: function (form, e) {
                e.preventDefault();
                console.log('Enviando formulario editar...'); // Debug

                const id = $(form).find('[name=Id]').val();
                const data = {
                    Nombre: $(form).find('[name=Nombre]').val(),
                    CategoriaID: +$(form).find('[name=CategoriaID]').val() || 0
                };

                $.ajax({
                    url: urls.actualizar(id),
                    method: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(data)
                })
                    .done(res => {
                        Swal.fire(res.success ? 'Éxito' : 'Advertencia', res.message, res.success ? 'success' : 'warning');
                        if (res.success) {
                            $('#modal-editar-tact').modal('hide');
                            datatable.ajax.reload();
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
            }
        });
    };

    return {
        init: () => {
            console.log('Inicializando CatTipoActivoIndex...'); // Debug
            initDatatable();
            validarForms();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    console.log('Documento listo, inicializando...'); // Debug
    CatTipoActivoIndex.init();
});