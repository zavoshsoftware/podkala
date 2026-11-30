function adjustAccordionScroll() {
    const accordionBody = document.querySelector('.accordion-body');
    const comments = accordionBody.querySelectorAll('.blog-user-comment');
    const singleCommentHeight = comments[0]?.offsetHeight || 0;

    if (comments.length > 7) {
        const maxHeight = singleCommentHeight * 7 + 'px';
        accordionBody.style.overflowY = 'scroll';
        accordionBody.style.maxHeight = maxHeight;
    } else {
        accordionBody.style.overflowY = 'unset';
        accordionBody.style.maxHeight = 'unset';
    }
}
// Call the function on page load
document.addEventListener('DOMContentLoaded', adjustAccordionScroll);




$('#commentSubmit').click(function () {
    var userName = $('#user-name').val().trim();
    var userComment = $('#blog-comment').val().trim();

    if (userName === '' || userComment === '') {
        ErrorToast("لطفا تمامی مقادیر را پر کنید");
        return;
    }
    var blogId = $("#blogId").val();
    $.ajax({
        url: '/blog-api/SubmitComment',
        type: 'POST',
        data: {
            name: userName,
            comment: userComment,
            blogId: blogId
        },
        success: function (response) {
            if (response == "success") {
                SuccessToast("دیدگاه شما با موفقیت ثبت شد و پس از تایید در سایت قرار میگیرد");
                $('#user-name').val('');
                $('#blog-comment').val('');
            } else {
                ErrorToast("مشکلی در ثبت دیدگاه شما به وجود آمده");
            }
        },
        error: function () {
            ErrorToast("مشکلی در ثبت دیدگاه شما به وجود آمده");
        }
    });
});


document.addEventListener("DOMContentLoaded", function () {
    const buttons = document.querySelectorAll(".accordion-button");

    buttons.forEach(btn => {
        btn.addEventListener("click", function () {
            const content = this.nextElementSibling;

            buttons.forEach(b => {
                if (b !== this) {
                    b.classList.remove("active");
                    b.nextElementSibling.style.display = "none";
                }
            });

            this.classList.toggle("active");

            if (content.style.display === "block") {
                content.style.display = "none";
            } else {
                content.style.display = "block";
            }
        });
    });
});