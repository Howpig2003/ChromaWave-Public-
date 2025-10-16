const form = document.getElementById('loginForm');
form.addEventListener('submit', async function (e) {
    e.preventDefault();

    const userName = document.getElementById('userName').value.trim();
    const userPassword = document.getElementById('userPassword').value;
    const validPattern = /^[A-Za-z0-9@]+$/;

    if (!validPattern.test(userName)) {
        document.getElementById('message').textContent = "帳號只能輸入英文字母、數字或 @";
        return;
    }
    if (!validPattern.test(userPassword)) {
        document.getElementById('message').textContent = "帳號只能輸入英文字母、數字或 @";
        return;
    }
    if (!userName || !userPassword) {
        document.getElementById('message').textContent = "請輸入帳號與密碼";
        return;
    }

    try {
        const response = await fetch(loginUrl, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ userName: userName, userPassword: userPassword })
        });

        const result = await response.json();

        if (result.data && result.data.success) {
            const msg = document.getElementById('message');
            msg.classList.remove('text-danger');
            msg.classList.add('text-success');
            const returnUrl = window.returnUrl;
            if (returnUrl && returnUrl.startsWith("/")) {
                msg.textContent = "登入成功，將自動跳先前頁面...";
                setTimeout(() => {
                    window.location.href = returnUrl;
                }, 1500);
            }
            else {
                msg.textContent = "登入成功，將自動跳轉回主頁...";
                setTimeout(() => {
                    window.location.href = homeUrl;
                }, 1500);
            }
        } else {
            document.getElementById('message').textContent = result.message || "登入失敗";
        }
    } catch (err) {
        console.error(err);
        document.getElementById('message').textContent = "登入失敗";
    }
});
