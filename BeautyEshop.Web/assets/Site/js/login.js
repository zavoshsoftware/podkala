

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

//function validatePhoneNumber() {
//    const input = document.getElementById('phone-input');
//    const errorMessage = document.getElementById('number-error-message');
//    const phonePattern = /^(?:\+98|0)?[۹9][۰-۹0-9]{9}$/;

//    const convertedValue = convertPersianToEnglish(input.value.trim());
//    console.log(convertedValue);
//    if (phonePattern.test(convertedValue)) {
//        // Valid phone number
//        errorMessage.style.display = 'none';
//        input.setCustomValidity('');

//        const btnLogin = document.getElementById('btnlogin');
//        const spinner = btnLogin.querySelector('.notif-spinner');
//        btnLogin.disabled = true;
//        spinner.style.display = 'inline-block';

//        return true;
//    } else {
//        // Invalid phone number
//        errorMessage.style.display = 'block';
//        input.setCustomValidity('لطفا شماره تلفن خود را درست وارد کنید.');

//        return false;
//    }
//}


document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('login-form');
    const btn = document.getElementById('btnlogin');
    const input = document.getElementById('phone-input');
    const errorMessage = document.getElementById('number-error-message');

    function convertPersianToEnglish(str) {
        const persianNumbers = ['۰', '۱', '۲', '۳', '۴', '۵', '۶', '۷', '۸', '۹'];
        const englishNumbers = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
        return str.split('').map(c => persianNumbers.indexOf(c) !== -1 ? englishNumbers[persianNumbers.indexOf(c)] : c).join('');
    }

    form.addEventListener('submit', function (e) {
        const val = convertPersianToEnglish(input.value.trim());

    
        if (val.length !== 11 || !val.startsWith("09")) {
            e.preventDefault();
            errorMessage.style.display = 'block';
            return;
        }
        
        errorMessage.style.display = 'none';
        btn.disabled = true;
        btn.innerHTML = `<span class="spinner"></span>`;
    });
    
    input.addEventListener('input', function () {
        input.value = convertPersianToEnglish(input.value);
    });
});

document.addEventListener("DOMContentLoaded", function () {
    const fromActivate = sessionStorage.getItem("fromActivate");

    if (fromActivate === "true") {
        document.getElementById("activate-error-message").style.display = "block";

        
        sessionStorage.removeItem("fromActivate");
    }
});



