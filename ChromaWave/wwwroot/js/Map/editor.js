let selectedColor = "Red";
let size = 10;
let grid = [];

document.addEventListener("DOMContentLoaded", () => {
    const sizeSelect = document.getElementById("sizeSelect");
    const createMapBtn = document.getElementById("createMapBtn");
    const mapContainer = document.getElementById("mapContainer");

    // 選擇顏色
    document.querySelectorAll(".color-btn").forEach(btn => {
        btn.addEventListener("click", () => {
            selectedColor = btn.dataset.color;
        });
    });

    // 建立地圖
    createMapBtn.addEventListener("click", () => {
        size = parseInt(sizeSelect.value);
        grid = Array.from({ length: size }, () => Array(size).fill(""));

        renderGrid();
    });

    function renderGrid() {
        mapContainer.innerHTML = "";
        const table = document.createElement("table");
        table.classList.add("table", "table-bordered");

        for (let i = 0; i < size; i++) {
            const row = document.createElement("tr");
            for (let j = 0; j < size; j++) {
                const cell = document.createElement("td");
                cell.style.width = "30px";
                cell.style.height = "30px";
                cell.style.cursor = "pointer";
                cell.dataset.x = i;
                cell.dataset.y = j;

                cell.addEventListener("click", () => {
                    grid[i][j] = selectedColor;
                    updateCell(cell, selectedColor);
                });

                row.appendChild(cell);
            }
            table.appendChild(row);
        }
        mapContainer.appendChild(table);
    }

    function updateCell(cell, color) {
        if (color === "Block") {
            cell.style.backgroundColor = "darkgray";
        } else {
            cell.style.backgroundColor = color;
        }
    }
});
