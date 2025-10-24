// Lógica JS para poblar combos en la vista Mantenimiento de FechaPot
$(document).ready(function () {
    // Poblar combo Región
    $.get('/FechaPot/GetRegiones', function (data) {
        var $cmbRegion = $('#cmbRegion');
        $cmbRegion.empty().append('<option value="">Seleccione...</option>');
        data.forEach(function (item) {
            $cmbRegion.append('<option value="' + item.value + '">' + item.text + '</option>');
        });
    });

    // Poblar combo Año
    $.get('/FechaPot/GetAnios', function (data) {
        var $cmbYear = $('#cmbYear');
        $cmbYear.empty().append('<option value="">Seleccione...</option>');
        data.forEach(function (item) {
            $cmbYear.append('<option value="' + item.value + '">' + item.text + '</option>');
        });
    });

    // Poblar combo Activo al cambiar Región
    $('#cmbRegion').on('change', function () {
        var regionId = $(this).val();
        var $cmbActivo = $('#cmbActivo');
        $cmbActivo.empty().append('<option value="">Seleccione...</option>');
        if (regionId) {
            $.get('/FechaPot/GetActivos', { regionId: regionId }, function (data) {
                data.forEach(function (item) {
                    $cmbActivo.append('<option value="' + item.value + '">' + item.text + '</option>');
                });
            });
        }
    });
});
