document.addEventListener('DOMContentLoaded', function () {
    'use strict';

    const $table = $('#ordenesTable');
    if ($table.length === 0) return;

    
    var table = $table.DataTable({
        orderCellsTop: true,
        fixedHeader: true,
        paging: true,
        ordering: true,
        searching: true,
        autoWidth: false,
        columnDefs: [
            { orderable: false, targets: -1 }
        ],
        language: {
            decimal: ",",
            thousands: ".",
            processing: "Procesando...",
            search: "Buscar:",
            lengthMenu: "Mostrar _MENU_ entradas",
            info: "Mostrando _START_ a _END_ de _TOTAL_ entradas",
            infoEmpty: "Mostrando 0 a 0 de 0 entradas",
            infoFiltered: "(filtrado de _MAX_ entradas totales)",
            loadingRecords: "Cargando...",
            zeroRecords: "No se encontraron registros coincidentes",
            emptyTable: "No hay datos disponibles en la tabla",
            paginate: {
                first: "Primero",
                previous: "Anterior",
                next: "Siguiente",
                last: "Último"
            },
            aria: {
                sortAscending: ": activar para ordenar ascendente",
                sortDescending: ": activar para ordenar descendente"
            }
        },
       
    });
    (function () {
        var toastEl = document.getElementById('successToast');
        if (!toastEl) return;

        var toast = new bootstrap.Toast(toastEl, { delay: 1500 });
        toast.show();
    })();
});
