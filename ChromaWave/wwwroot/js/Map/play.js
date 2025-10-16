let playMode = false;
let solutionSteps = [];

document.addEventListener("DOMContentLoaded", () => {
    const validateBtn = document.getElementById("validateBtn");
    const resetBtn = document.getElementById("resetBtn");
    const exitBtn = document.getElementById("exitBtn");
    const targetColorSelect = document.getElementById("targetColor");
    const message = document.getElementById("message");

    validateBtn.addEventListener("click", () => {
        playMode = true;
        solutionSteps = [];
        message.textContent = "驗證模式啟動，請開始遊玩";
    });

    resetBtn.addEventListener("click", () => {
        if (playMode) {
            solutionSteps = [];
            location.reload(); // 直接重整清空
        }
    });

    exitBtn.addEventListener("click", () => {
        playMode = false;
        message.textContent = "返回編輯模式";
    });

    document.getElementById("mapContainer").addEventListener("click", e => {
        if (!playMode || e.target.tagName !== "TD") return;

        const x = parseInt(e.target.dataset.x);
        const y = parseInt(e.target.dataset.y);
        const chosenColor = targetColorSelect.value;

        if (!grid[x][y] || grid[x][y] === "Block" || grid[x][y] === chosenColor) return;

        // BFS flood fill
        const originalColor = grid[x][y];
        const q = [[x, y]];
        const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];

        while (q.length > 0) {
            const [cx, cy] = q.shift();
            if (cx < 0 || cy < 0 || cx >= size || cy >= size) continue;
            if (grid[cx][cy] !== originalColor) continue;

            grid[cx][cy] = chosenColor;
            const cell = document.querySelector(`[data-x='${cx}'][data-y='${cy}']`);
            cell.style.backgroundColor = chosenColor;

            dirs.forEach(([dx, dy]) => q.push([cx + dx, cy + dy]));
        }

        solutionSteps.push([x, y, chosenColor]);

        // 檢查是否全部完成
        if (checkAllTarget(chosenColor)) {
            sendSolution();
        }
    });

    function checkAllTarget(target) {
        return grid.every(row => row.every(cell => cell === target || cell === "Block"));
    }

    async function sendSolution() {
        const body = {
            size: size,
            contentJson: grid,
            targetColor: targetColorSelect.value,
            solveProcessJson: solutionSteps
        };

        const resp = await fetch("/upload", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(body)
        });

        const result = await resp.json();

        if (result.data && result.data.success) {
            message.classList.remove("text-danger");
            message.classList.add("text-success");
            message.textContent = "上傳成功，將自動跳轉回主頁...";
            setTimeout(() => {
                window.location.href = homeUrl;
            }, 1500);
        } else {
            message.classList.add("text-danger");
            message.textContent = "驗證失敗: " + (result.message || "未知錯誤");
        }
    }
});
