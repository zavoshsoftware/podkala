(function (e) {
    'use strict';
    $('.content-body').summernote({
        toolbar: [
            ['style', ['style']],
            ['font', ['bold', 'italic', 'underline', 'clear', 'strikethrough', 'superscript', 'subscript']],
/*            ['fontname', ['fontname']],*/
            ['fontsize', ['fontsize']],
            ['color', ['color']],
            ['para', ['ul', 'ol', 'paragraph']],
            ['height', ['height']],
            ['insert', ['picture', 'link', 'video', 'table', 'hr']],
            ['view', ['fullscreen', 'codeview', 'help']],
            ['history', ['undo', 'redo']]
        ],
        //fontNames: [
        //    'IRANSansWeb', 'IranYekan',
        //    'Arial', 'Arial Black', 'Comic Sans MS', 'Courier New', 'Helvetica', 'Impact', 'Tahoma',
        //    'Times New Roman', 'Verdana', 'Georgia', 'Palatino Linotype', 'Trebuchet MS', 'Lucida Sans'
        //],
        /*fontNamesIgnoreCheck: ['IRANSansWeb', 'IranYekan'],*/
        callbacks: {
            //onInit: function () {
            //    $('.note-editable').css('font-family', 'Tahoma');
            //},
            onChange: function (contents, $editable) {
                cleanUpSpans();
            }
        }
    });

    function cleanUpSpans() {
        $('.note-editable').find('span[style]').each(function () {
            var $span = $(this);
            var $parent = $span.parent();
            /*var fontFamily = $span.css('font-family');*/
            var fontSize = $span.css('font-size'); // Capture font-size

            if ($parent.is('p, h1, h2, h3, h4, h5, h6, li')) {
                /*$parent.css('font-family', fontFamily);*/
                $parent.css('font-size', fontSize); // Apply font-size
                $span.contents().unwrap();
            }
        });
    }
})();
