
    document.addEventListener('DOMContentLoaded', function () {
    const timerElement = document.getElementById('timer');
    const resendCodeElement = document.getElementById('resendCode');
        const userCellNumber = document.getElementById('UserCellNumber');
        const input = document.getElementById('ActivationCode');
        const form = input.closest('form');
        const btn = document.getElementById('btn-activate');
    let timerInterval;
        let endTime;
        

        function convertPersianToEnglish(str) {
            const persianNumbers = ['۰', '۱', '۲', '۳', '۴', '۵', '۶', '۷', '۸', '۹'];
            const englishNumbers = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
            let output = '';
            for (let i = 0; i < str.length; i++) {
                let index = persianNumbers.indexOf(str[i]);
                if (index !== -1) {
                    output += englishNumbers[index];
                } else {
                    output += str[i];
                }
            }
            return output;
        }

        input.addEventListener('input', function () {
            setTimeout(() => {
                const code = convertPersianToEnglish(input.value.trim());
                input.value = code;

                if (code.length === 5) {
                    btn.disabled = true;
                    btn.innerHTML = `<span class="spinner"></span>`;
                    form.submit();
                }
            }, 0);
        });
    function startTimer() {
        resendCodeElement.style.display = 'none';
    timerElement.style.display = 'inline';

    endTime = new Date().getTime() + 60000; 

    if (timerInterval) {
        clearInterval(timerInterval);
        }

    timerInterval = setInterval(updateTimer, 100);
    }

    function updateTimer() {
        const now = new Date().getTime();
    const timeLeft = endTime - now;

        if (timeLeft > 0) {
            const totalSeconds = Math.ceil(timeLeft / 1000);
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = totalSeconds % 60;
    const formattedTime = `${minutes}:${seconds.toString().padStart(2, '0')}`;
    timerElement.textContent = `ارسال مجدد کد تا ${formattedTime}`;
        } else {
        clearInterval(timerInterval);
    timerElement.style.display = 'none';
    resendCodeElement.style.display = 'inline';
        }
    }

    startTimer();
    resendCodeElement.addEventListener('click', function (e) {
        e.preventDefault();
    GetNewActivateCode();
    startTimer();
    });

    function GetNewActivateCode() {
        $.ajax({
            url: "/Accounts/UpdateActivateCode",
            type: "GET",
            data: { userCellNumber: userCellNumber.value },
            dataType: "json",
            success: function (response) {
                /*console.log(response);*/
            },
            error: function () {
                // Handle network errors
                ErrorToast("خطا : دوباره تلاش کنید");
            }
        });
    }

        //input.addEventListener('input', function () {
        //    const code = convertPersianToEnglish(input.value.trim());

        //    input.value = code;

        //    if (code.length === 5) {
        //        btn.disabled = true;
        //        btn.innerHTML = `<span class = " spinner"></span>`
        //        form.submit();
        //    }
        //});

});

