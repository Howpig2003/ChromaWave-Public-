
const form = document.getElementById('registerForm');
form.addEventListener('submit', async function (e) {
    e.preventDefault();

    const userName = document.getElementById('userName').value.trim();
    const userPassword = document.getElementById('userPassword').value;
    const confirmPassword = document.getElementById('confirmPassword').value;

    if (userPassword !== confirmPassword){
        document.getElementById('message').textContent = "密碼不一致，請重新輸入";
        return;
    }

    if (!userName || !userPassword || !confirmPassword) {
        document.getElementById('message').textContent = "請輸入帳號與密碼";
        return;
    }

    try {
        const response = await fetch(registerUrl, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ userName: userName, userPassword: userPassword })
        });

        const result = await response.json();

        if (result.data.success) {
            const msg = document.getElementById('message');
            msg.classList.remove('text-danger');
            msg.classList.add('text-success');
            msg.textContent = "註冊成功，將自動跳轉回主頁...";
            setTimeout(() => {
                window.location.href = homeUrl;
            }, 1500);
        } else {
            document.getElementById('message').textContent = result.data.message || "註冊失敗";
        }
    } catch (err) {
        console.error(err);
        document.getElementById('message').textContent = result.data.message || "網路錯誤，請稍後再試";
    }
});
