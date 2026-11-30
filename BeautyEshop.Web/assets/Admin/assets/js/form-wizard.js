(function ($) {
    "use strict";

    // WIZARD 1
    $('#wizard1').steps({
        headerTag: 'h3',
        bodyTag: 'section',
        autoFocus: true,
        titleTemplate: '<span class="number">#index#<\/span> <span class="title">#title#<\/span>',
             onStepChanging: function(event, currentIndex, newIndex) {
            if (currentIndex < newIndex) {
                // Step 1 form validation
               
                if (currentIndex === 0) {
                   /* var productTitle = $('#product-title');*/
                    var productTitle = document.getElementById("product-title");
                    var productTag = document.getElementById("product-tag");
                    var productTitleVal = $('#product-title').val();
                    var productTagVal = $('#product-tag').val();

                    var mainCategory = document.getElementById("mainCategory");
                    var mainCategoryVal = $('#mainCategory').val();

                    var subCategory = document.getElementById("subCategory");
                    var subCategoryVal = $('#subCategory').val();

                  /*  var lname = $('#lastname').parsley();*/
                    if (productTitleVal && productTagVal && subCategoryVal > 0 && mainCategoryVal > 0) {
                        showSuccess("good");
                        return true;

                    } else {
                        /*productTitle.validate();*/
                        /*  lname.validate();*/
                       
                        showError("Please fill in all fields with an asterisk");
                        if (!productTitleVal) {
                            productTitle.style.borderColor = "red";
                        }
                        if (!productTagVal) {
                            productTag.style.borderColor = "red";
                        }
                        if (mainCategoryVal == 0) {
                            mainCategory.style.borderColor = "red";
                        }
                        if (subCategoryVal == 0) {
                            subCategory.style.borderColor = "red";
                        }
                        return false;
                    }
                }
                // Step 2 form validation
                if (currentIndex === 1) {
                   
                    /* var productTitle = $('#product-title');*/
                    var selectUnit = document.getElementById("select-unit");
                    var selectUnitVal = document.getElementById("select-unit").value;
                    var amountRangeMin = document.getElementById("amount-range-min");
                    var amountRangeMinVal = $('#amount-range-min').val(); 
                    var amountRangeMax = document.getElementById("amount-range-max");
                    var amountRangeMaxVal = $('#amount-range-max').val();
                    var price = document.getElementById("price");
                    var priceVal = $('#price').val();
                    var estimatedDelivery = document.getElementById("estimated-delivery");
                    var estimatedDeliveryVal = $('#estimated-delivery').val();
                    console.log('selectUnitVal', selectUnitVal);
                    /*  var lname = $('#lastname').parsley();*/
                    if (amountRangeMinVal && selectUnitVal > 0 && amountRangeMaxVal && priceVal && estimatedDeliveryVal) {
                        showSuccess("good");
                        return true;

                    } else {
                        /*productTitle.validate();*/
                        /*  lname.validate();*/
                      
                        showError("Please fill in all fields with an asterisk");
                        if (selectUnitVal == 0) {
                            selectUnit.style.borderColor = "red";
                        }
                        if (!amountRangeMinVal) {
                            amountRangeMin.style.borderColor = "red";
                        }
                        if (!amountRangeMaxVal) {
                            amountRangeMax.style.borderColor = "red";
                        }
                        if (!priceVal) {
                            price.style.borderColor = "red";
                        }
                        
                        if (!estimatedDeliveryVal) {
                            estimatedDelivery.style.borderColor = "red";
                        }
                       
                        return false;
                    }
                }
                // Step 3 form validation
                if (currentIndex === 2) {
                    return true;
                }
                // Step 4 form validation
                if (currentIndex === 3) {
                   

                    var location = document.getElementById("location");
                    var locationVal = $('#location').val();

                    /*  var lname = $('#lastname').parsley();*/
                    if (locationVal > 0) {
                        showSuccess("good");
                        return true;

                    } else {
                        /*productTitle.validate();*/
                        /*  lname.validate();*/

                        showError("Please fill in all fields with an asterisk");
                        if (locationVal == 0) {
                            location.style.borderColor = "red";
                        }
                    
                        return false;
                    }
                }
                // Step 5 form validation
                if (currentIndex === 4) {
                    return true;
                }
                // Always allow step back to the previous step even if the current step is not valid.
            } else {
                return true;
            }
        }
        
    
    });

    // WIZARD 2
    $('#wizard2').steps({
        headerTag: 'h3',
        bodyTag: 'section',
        autoFocus: true,
        titleTemplate: '<span class="number">#index#<\/span> <span class="title">#title#<\/span>',
        //onStepChanging: function(event, currentIndex, newIndex) {
        //    if (currentIndex < newIndex) {
        //        // Step 1 form validation
        //        if (currentIndex === 0) {
        //            var fname = $('#firstname').parsley();
        //            var lname = $('#lastname').parsley();
        //            if (fname.isValid() && lname.isValid()) {
        //                return true;
        //            } else {
        //                fname.validate();
        //                lname.validate();
        //            }
        //        }
        //        // Step 2 form validation
        //        if (currentIndex === 1) {
        //            var email = $('#email').parsley();
        //            if (email.isValid()) {
        //                return true;
        //            } else {
        //                email.validate();
        //            }
        //        }
        //        // Always allow step back to the previous step even if the current step is not valid.
        //    } else {
        //        return true;
        //    }
        //}

    });
    // WIZARD 3
    $('#wizard3').steps({
        headerTag: 'h3',
        bodyTag: 'section',
        autoFocus: true,
        titleTemplate: '<span class="number">#index#<\/span> <span class="title">#title#<\/span>'
        /* stepsOrientation: 1*/
    });
    $('#wizard4').steps({
        headerTag: 'h3',
        bodyTag: 'section',
        autoFocus: true,
        titleTemplate: '<span class="number">#index#<\/span> <span class="title">#title#<\/span>'
    });


    // DROPIFY
    $('.dropify-clear').on('click', function () {
        $('.dropify-render img').remove();
        $(".dropify-preview").css("display", "none");
        $(".dropify-clear").css("display", "none");
    });

    // ACCORDION WIZARD
    var options = {
        mode: 'wizard',
        autoButtonsNextClass: 'btn btn-primary float-end',
        autoButtonsPrevClass: 'btn btn-light',
        stepNumberClass: 'badge rounded-pill bg-primary me-1',
        onSubmit: function () {
            alert('Form submitted!');
            return true;
        }
    }
    $("#form").accWizard(options);

})(jQuery);

//Function to show image before upload

function readURL(input) {
    'use strict'

    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            $('.dropify-render img').remove();
            var img = $('<img id="dropify-img">'); //Equivalent: $(document.createElement('img'))
            img.attr('src', e.target.result);
            img.appendTo('.dropify-render');
            $(".dropify-preview").css("display", "block");
            $(".dropify-clear").css("display", "block");
        };
        reader.readAsDataURL(input.files[0]);
    }
}