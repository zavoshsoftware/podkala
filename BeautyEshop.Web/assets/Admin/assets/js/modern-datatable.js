//______Data-Table

$('.table-modern').DataTable({
    "order": [
        [0, "desc"]
    ],
    order: [],
    columnDefs: [{ orderable: false, targets: [0, 4, 5] }],
    language: {
        searchPlaceholder: 'جستجو',
        sSearch: '',
        "lengthMenu": "نمایش _MENU_ رکورد",
        "zeroRecords": "داده‌ای برای نمایش وجود ندارد",
        "info": "نمایش _START_ تا _END_ از _TOTAL_ رکورد",
        "infoEmpty": "نمایش 0 تا 0 از 0 رکورد",
        "infoFiltered": "(فیلتر شده از _MAX_ رکورد)",
        "emptyTable": "داده‌ای در جدول موجود نیست",
        "paginate": {
            "first": "اولین",
            "last": "آخرین",
            "next": "بعدی",
            "previous": "قبلی"
        }
    }
});


// Select2

$('.dataTables_length select').select2({
    minimumResultsForSearch: Infinity
});