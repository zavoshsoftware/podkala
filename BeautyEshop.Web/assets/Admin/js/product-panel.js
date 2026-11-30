let currentDeletePanel;
let childPanelIndex = 1;

$('#addChildPanel').click(function () {
    let lastPanel = $('#childPanels .product-child-panel').last();
    let lastIndex = lastPanel.length ? parseInt(lastPanel.attr('data-index')) : -1;
    let newIndex = lastIndex + 1;

    const newPanel = $('.product-child-panel').first().clone();
    newPanel.attr('data-index', newIndex);

    newPanel.find('input, select').each(function () {
        const name = $(this).attr('name');
        const newName = name.replace(/\[\d+\]/g, '[' + newIndex + ']');
        $(this).attr('name', newName);
        $(this).attr('id', newName);
        $(this).val('');
    });

    if (!newPanel.find('.delete-child-btn').length) {
        newPanel.append('<div class="col-md-1"><button type="button" class="btn btn-danger delete-child-btn" data-bs-toggle="modal" data-bs-target="#deleteConfirmationChildProductModal">-</button></div>');
    }

    $('#childPanels').append(newPanel);
    newPanel.find(".form-select").select2();
});

$(document).on('click', '.delete-child-btn', function () {
    currentDeletePanel = $(this).closest('.product-child-panel');
});

$('#confirmDeleteChildProductButton').click(function () {
    if ($('.product-child-panel').length > 1) {
        currentDeletePanel.remove();
        $('#deleteConfirmationChildProductModal').modal('hide');
    } else {
        ErrorToast('کاربر گرامی امکان حذف همه پنل های زیرمجموعه وجود ندارد.');
        $('#deleteConfirmationChildProductModal').modal('hide');

    }
});


$('form').submit(function (e) {
    e.preventDefault();
    let selectedColors = [];
    let selectedBarcodes = [];
    let childData = [];
    let duplicateColorFound = false;
    let duplicateBarcodeFound = false;

    $('.product-child-panel select[name*="ChildColorId"]').each(function () {
        const selectedColor = $(this).val();
        if (selectedColors.includes(selectedColor)) {
            duplicateColorFound = true;
            return false;
        }
        selectedColors.push(selectedColor);
    });

    if (duplicateColorFound) {
        ErrorToast('رنگ‌های انتخاب شده تکراری هستند. لطفاً رنگ‌های متفاوت انتخاب کنید.');
        return;
    }
    $('.product-child-panel').each(function () {
        const childBarcode = $(this).find('input[name*="ChildBarcode"]').val();
        const childId = $(this).find('input[name*="ChildId"]').val();

        if (selectedBarcodes.includes(childBarcode)) {
            duplicateBarcodeFound = true;
            return false;
        }
        selectedBarcodes.push(childBarcode);
        childData.push({
            ChildId: childId ? childId : null,
            ChildBarcode: childBarcode
        });
    });

    if (duplicateBarcodeFound) {
        ErrorToast('بارکدهای وارد شده تکراری هستند. لطفاً بارکدهای متفاوت وارد کنید.');
        return;
    }
    $.ajax({
        type: 'POST',
        url: '/Admin/Products/CheckChildBarcodes',
        data: JSON.stringify(childData),
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response.success) {
                $('form')[0].submit();
            } else {
                ErrorToast('بارکدی که وارد کردید تکراری است.');
            }
        },
        error: function () {
            ErrorToast('خطایی در بررسی بارکدها رخ داده است.');
        }
    });
});
