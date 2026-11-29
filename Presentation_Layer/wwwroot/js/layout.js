
const sidebar = document.getElementById("sidebar");
const overlay = document.getElementById("sidebarOverlay");
const menuToggle = document.getElementById("menuToggle");

function closeSidebar() {
    sidebar.classList.remove("show");
    overlay.classList.remove("show");
}

menuToggle.addEventListener("click", function () {
    sidebar.classList.toggle("show");
    overlay.classList.toggle("show");
});

overlay.addEventListener("click", closeSidebar);
