// 手機版側邊欄收合/展開。用 classList.toggle 加減一個 class(sidebar-open),
// 實際「滑出來」的動畫效果是 site.css 裡用 CSS transition 做的,這裡只負責
// 開關那個 class,不用像 jQuery 那樣自己操作動畫。
document.addEventListener('DOMContentLoaded', function () {
    var toggleButton = document.getElementById('ewSidebarToggle');
    var backdrop = document.getElementById('ewSidebarBackdrop');

    function closeSidebar() {
        document.body.classList.remove('sidebar-open');
    }

    if (toggleButton) {
        toggleButton.addEventListener('click', function () {
            document.body.classList.toggle('sidebar-open');
        });
    }

    // 點側邊欄以外的半透明背景(手機版展開時才看得到)也要能收合,
    // 不然使用者只能靠再點一次漢堡按鈕才關得掉。
    if (backdrop) {
        backdrop.addEventListener('click', closeSidebar);
    }
});
