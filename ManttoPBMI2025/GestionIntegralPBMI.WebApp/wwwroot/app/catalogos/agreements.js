// agreements.js - Modular JS para catálogo de Contratos (Agreements) con DataTables, Bootstrap Modal y SweetAlert
const AgreementsIndex = (function () {
    const $tabla = $('#tabla-agreements');
    let datatable;

    const urls = {
        consultar: '/Catalogs/ConsultarContratos',
        consultarPorId: '/Catalogs/ConsultarContratoPorId',
        agregar: '/Catalogs/AgregarContrato',
        actualizar: (id) => `/Catalogs/ActualizarContrato/${id}`,
        eliminar: (id) => `/Catalogs/EliminarContrato/${id}`
    };

    const initDatatable = () => {
        datatable = $tabla.DataTable({
            ajax: {
                url: urls.consultar,
                dataSrc: ''
            },
            columns: [
                { data: 'idContrato' },
                { data: 'numeroContrato' },
                { data: 'descripcionContrato' },
                { data: 'idEspecialidad' },
                { data: 'idGerencia' },
                { data: 'idCompania' },
                { data: 'idEstatusContrato' },
                { data: 'fechaInicioContractual', render: data => data ? data.split('T')[0] : '' },
                { data: 'fechaTerminoContractual', render: data => data ? data.split('T')[0] : '' },
                {
                    data: 'idContrato',
                    orderable: false,
                    render: function (id) {
                        return `
                            <button class="btn btn-sm btn-outline-primary" title="Editar" onclick="AgreementsIndex.abrirModalEditar(${id})">
                                <i class='ri-edit-2-line'></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger ms-1" title="Eliminar" onclick="AgreementsIndex.eliminar(${id})">
                                <i class='ri-delete-bin-2-line'></i>
                            </button>`;
                    }
                }
            ],
            lengthChange: false,
            dom: '<"row justify-content-end pe-3"<"col-md-4"f>>trip',
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json'
            }
        });
    };

    const abrirModalAgregar = () => {
        $('#form-agreement')[0].reset();
        $('#form-agreement input[name=IdContrato]').val('');
        $('#modalAgreementLabel').text('Agregar Contrato');
        $('#modal-agreement').modal('show');
    };

    const abrirModalEditar = (id) => {
        $.get(urls.consultarPorId + '/' + id, function (res) {
            if (res) {
                const form = $('#form-agreement');
                form.find('[name=IdContrato]').val(res.idContrato);
                form.find('[name=NumeroContrato]').val(res.numeroContrato);
                form.find('[name=DescripcionContrato]').val(res.descripcionContrato);
                form.find('[name=IdEspecialidad]').val(res.idEspecialidad);
                form.find('[name=IdGerencia]').val(res.idGerencia);
                form.find('[name=Comentarios]').val(res.comentarios);
                form.find('[name=NumeroSAPConsulta]').val(res.numeroSAPConsulta);
                form.find('[name=NumeroIniciativa]').val(res.numeroIniciativa);
                form.find('[name=IdCompania]').val(res.idCompania);
                form.find('[name=IdResidenciaAdministrativa]').val(res.idResidenciaAdministrativa);
                form.find('[name=IdEstatusContrato]').val(res.idEstatusContrato);
                form.find('[name=FechaInicioContractual]').val(res.fechaInicioContractual ? res.fechaInicioContractual.split('T')[0] : '');
                form.find('[name=FechaTerminoContractual]').val(res.fechaTerminoContractual ? res.fechaTerminoContractual.split('T')[0] : '');
                form.find('[name=FechaTerminoActual]').val(res.fechaTerminoActual ? res.fechaTerminoActual.split('T')[0] : '');
                form.find('[name=MontoMaximoContratadoMN]').val(res.montoMaximoContratadoMN);
                form.find('[name=MontoMaximoContratadoUSD]').val(res.montoMaximoContratadoUSD);
                form.find('[name=MontoMinimoContratadoMN]').val(res.montoMinimoContratadoMN);
                form.find('[name=MontoMinimoContratadoUSD]').val(res.montoMinimoContratadoUSD);
                form.find('[name=MontoMaximoActualMN]').val(res.montoMaximoActualMN);
                form.find('[name=MontoMaximoActualUSD]').val(res.montoMaximoActualUSD);
                form.find('[name=MontoEjercidoMN]').val(res.montoEjercidoMN);
                form.find('[name=MontoEjercidoUSD]').val(res.montoEjercidoUSD);
                form.find('[name=PlazoDias]').val(res.plazoDias);
                form.find('[name=DisponibleMN]').val(res.disponibleMN);
                form.find('[name=DisponibleUSD]').val(res.disponibleUSD);
                form.find('[name=DisponiblePorcentaje]').val(res.disponiblePorcentaje);
                $('#modalAgreementLabel').text('Editar Contrato');
                $('#modal-agreement').modal('show');
            } else {
                Swal.fire('Error', 'No se pudo cargar el registro.', 'error');
            }
        });
    };

    const eliminar = (id) => {
        Swal.fire({
            title: '¿Deseas eliminar este registro?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: urls.eliminar(id),
                    method: 'DELETE'
                })
                    .done(res => {
                        if (res.success) {
                            Swal.fire('Eliminado', res.message, 'success');
                            datatable.ajax.reload();
                        } else {
                            Swal.fire('Advertencia', res.message, 'warning');
                        }
                    })
                    .fail(() => Swal.fire('Error', 'Ocurrió un error al eliminar.', 'error'));
            }
        });
    };

    const validarForm = () => {
        $('#form-agreement').off('submit').on('submit', function (e) {
            e.preventDefault();
            const id = $(this).find('[name=IdContrato]').val();
            const data = {
                NumeroContrato: $(this).find('[name=NumeroContrato]').val(),
                DescripcionContrato: $(this).find('[name=DescripcionContrato]').val(),
                IdEspecialidad: $(this).find('[name=IdEspecialidad]').val(),
                IdGerencia: $(this).find('[name=IdGerencia]').val(),
                Comentarios: $(this).find('[name=Comentarios]').val(),
                NumeroSAPConsulta: $(this).find('[name=NumeroSAPConsulta]').val(),
                NumeroIniciativa: $(this).find('[name=NumeroIniciativa]').val(),
                IdCompania: $(this).find('[name=IdCompania]').val(),
                IdResidenciaAdministrativa: $(this).find('[name=IdResidenciaAdministrativa]').val(),
                IdEstatusContrato: $(this).find('[name=IdEstatusContrato]').val(),
                FechaInicioContractual: $(this).find('[name=FechaInicioContractual]').val(),
                FechaTerminoContractual: $(this).find('[name=FechaTerminoContractual]').val(),
                FechaTerminoActual: $(this).find('[name=FechaTerminoActual]').val(),
                MontoMaximoContratadoMN: $(this).find('[name=MontoMaximoContratadoMN]').val(),
                MontoMaximoContratadoUSD: $(this).find('[name=MontoMaximoContratadoUSD]').val(),
                MontoMinimoContratadoMN: $(this).find('[name=MontoMinimoContratadoMN]').val(),
                MontoMinimoContratadoUSD: $(this).find('[name=MontoMinimoContratadoUSD]').val(),
                MontoMaximoActualMN: $(this).find('[name=MontoMaximoActualMN]').val(),
                MontoMaximoActualUSD: $(this).find('[name=MontoMaximoActualUSD]').val(),
                MontoEjercidoMN: $(this).find('[name=MontoEjercidoMN]').val(),
                MontoEjercidoUSD: $(this).find('[name=MontoEjercidoUSD]').val(),
                PlazoDias: $(this).find('[name=PlazoDias]').val(),
                DisponibleMN: $(this).find('[name=DisponibleMN]').val(),
                DisponibleUSD: $(this).find('[name=DisponibleUSD]').val(),
                DisponiblePorcentaje: $(this).find('[name=DisponiblePorcentaje]').val()
            };
            let url, method;
            if (!id) {
                url = urls.agregar;
                method = 'POST';
            } else {
                url = urls.actualizar(id);
                method = 'POST';
            }
            $.ajax({
                url: url,
                method: method,
                contentType: 'application/json',
                data: JSON.stringify(data)
            })
                .done(res => {
                    if (res.success) {
                        Swal.fire('Éxito', res.message, 'success');
                        $('#modal-agreement').modal('hide');
                        datatable.ajax.reload();
                    } else {
                        Swal.fire('Advertencia', res.message, 'warning');
                    }
                })
                .fail(() => Swal.fire('Error', 'Ocurrió un error en el servidor.', 'error'));
        });
    };

    return {
        init: function () {
            initDatatable();
            validarForm();
        },
        abrirModalAgregar,
        abrirModalEditar,
        eliminar
    };
})();

$(document).ready(() => {
    AgreementsIndex.init();
});
