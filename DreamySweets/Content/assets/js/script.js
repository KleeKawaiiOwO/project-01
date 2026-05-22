const searchModal = document.getElementById("searchModal");
const loginModal = document.getElementById("loginModal");
const registerModal = document.getElementById("registerModal");
const voucherModal = document.getElementById("voucherModal");

const openSearchBtn = document.getElementById("searchButton");
const btn = document.getElementById("openLoginButton");
const registerBtn = document.getElementById("openRegisterButton");
const openVoucherBtn = document.getElementById("open-voucher-modal-btn");

const closeButtons = document.getElementsByClassName("close-button");
const showRegisterLink = document.getElementById("showRegisterLink");
const showLoginLink = document.getElementById("showLoginLink");

const guestControls = document.getElementById("guest-controls");
const userControls = document.getElementById("user-controls");
const logoutButton = document.getElementById("logout-btn");

function formatCurrency(amount) {
    if (typeof amount !== "number" || isNaN(amount)) { amount = 0; }
    return Math.round(amount).toLocaleString("vi-VN") + "đ";
}

function showLoggedInUser() {
    if (guestControls) guestControls.classList.add("hidden");
    if (userControls) userControls.classList.remove("hidden");
}

function showGuestUser() {
    if (guestControls) guestControls.classList.remove("hidden");
    if (userControls) userControls.classList.add("hidden");
}

function openLoginModal() {
    closeAllModals();
    if (loginModal) loginModal.style.display = "flex";
    document.body.classList.add("modal-active");
}

function openRegisterModal() {
    closeAllModals();
    if (registerModal) registerModal.style.display = "flex";
    document.body.classList.add("modal-active");
}

function openSearchModal() {
    closeAllModals();
    if (searchModal) searchModal.style.display = "flex";
    document.body.classList.add("modal-active");
}

function openVoucherModal() {
    closeAllModals();
    if (voucherModal) voucherModal.style.display = "flex";
    document.body.classList.add("modal-active");
}

function closeAllModals() {
    if (loginModal) loginModal.style.display = "none";
    if (registerModal) registerModal.style.display = "none";
    if (searchModal) searchModal.style.display = "none";
    if (voucherModal) voucherModal.style.display = "none";
    document.body.classList.remove("modal-active");
}

function handleNavScroll() {
    const mainNav = document.getElementById("mainNavbar");
    if (mainNav) {
        if (window.scrollY > 50) {
            mainNav.classList.add("scrolled");
            mainNav.classList.remove("navbar-dark");
            mainNav.classList.add("navbar-light");
        } else {
            mainNav.classList.remove("scrolled");
            mainNav.classList.add("navbar-dark");
            mainNav.classList.remove("navbar-light");
        }
    }
}

function showLoginSuccess() {
    if (typeof Swal !== "undefined") {
        Swal.fire({
            icon: "success",
            title: "Yay! Thành công!",
            text: "Chào mừng bạn đến với tiệm bánh!",
            confirmButtonText: "Tuyệt vời <3",
            confirmButtonColor: "#F48FB1",
            timer: 2000,
            timerProgressBar: true,
            customClass: { popup: "cute-alert" },
        }).then(() => {
            closeAllModals();
            showLoggedInUser();
        });
    }
}

function showLoginError(errorMessage = "Sai tên đăng nhập hoặc mật khẩu mất rồi!") {
    if (typeof Swal !== "undefined") {
        Swal.fire({
            icon: "error",
            title: "Úi! Có lỗi...",
            text: errorMessage,
            confirmButtonText: "Thử lại nha 🥺",
            confirmButtonColor: "#F48FB1",
            customClass: { popup: "cute-alert" },
        });
    }
}

function startCountdown(hours = 0, minutes = 0, seconds = 0, isAdmin = false) {
    const fastSaleSection = document.querySelector("#fast-sale");
    const hoursEl = document.getElementById("hours");
    const minutesEl = document.getElementById("minutes");
    const secondsEl = document.getElementById("seconds");
    if (!hoursEl || !minutesEl || !secondsEl || !fastSaleSection) return;

    let endTime = new Date().getTime() + (hours * 3600 + minutes * 60 + seconds) * 1000;

    const interval = setInterval(function () {
        const now = new Date().getTime();
        const distance = endTime - now;
        if (distance < 0) {
            clearInterval(interval);
            fastSaleSection.style.display = "none";
            return;
        }
        hoursEl.textContent = String(Math.floor(distance / 3600000)).padStart(2, "0");
        minutesEl.textContent = String(Math.floor((distance % 3600000) / 60000)).padStart(2, "0");
        secondsEl.textContent = String(Math.floor((distance % 60000) / 1000)).padStart(2, "0");
    }, 1000);
}

function updateCartCount(quantityToAdd) {
    const cartCountElements = document.querySelectorAll(".cart");
    let currentCount = localStorage.getItem("cartCount") ? parseInt(localStorage.getItem("cartCount"), 10) : 0;
    currentCount += quantityToAdd;
    localStorage.setItem("cartCount", currentCount.toString());
    cartCountElements.forEach((el) => { el.textContent = currentCount; });
    if (typeof Swal !== "undefined") {
        Swal.fire({ icon: "success", title: "Đã thêm vào giỏ!", text: `Đã thêm ${quantityToAdd} sản phẩm.`, showConfirmButton: false, timer: 1500 });
    }
}

document.addEventListener("DOMContentLoaded", function () {
    if (window.loginStatus === "success") {
        showLoginSuccess();
    } else if (window.loginStatus === "error") {
        showLoginError();
    }

    if (btn) btn.onclick = openLoginModal;
    if (registerBtn) registerBtn.onclick = openRegisterModal;
    if (openSearchBtn) openSearchBtn.onclick = openSearchModal;
    if (showRegisterLink) showRegisterLink.onclick = openRegisterModal;
    if (showLoginLink) showLoginLink.onclick = openLoginModal;
    if (openVoucherBtn) openVoucherBtn.onclick = openVoucherModal;

    for (var i = 0; i < closeButtons.length; i++) {
        closeButtons[i].onclick = closeAllModals;
    }

    window.onclick = function (event) {
        if (event.target == loginModal || event.target == registerModal || event.target == searchModal || event.target == voucherModal) {
            closeAllModals();
        }
    };

    window.addEventListener("scroll", handleNavScroll);
    handleNavScroll();

    if (typeof Sakura !== "undefined") {
        new Sakura("body", {
            colors: [
                {
                    gradientColorStart: "rgba(255, 183, 197, 0.9)",
                    gradientColorEnd: "rgba(255, 197, 208, 0.9)",
                    gradientColorDegree: 120,
                },
                {
                    gradientColorStart: "rgba(255, 240, 245, 0.6)",
                    gradientColorEnd: "rgba(255, 220, 230, 0.6)",
                    gradientColorDegree: 120,
                },
                {
                    gradientColorStart: "rgba(255, 255, 255, 0.4)",
                    gradientColorEnd: "rgba(255, 240, 245, 0.4)",
                    gradientColorDegree: 120,
                },
            ],
            delay: 400,
            minSize: 12,
            maxSize: 30,
            fallSpeed: 0.8,
            maxBlur: 2,
        });
    }

    document.addEventListener("click", function (e) {
        const container = document.createElement("div");
        container.className = "tap-container";
        container.style.left = `${e.pageX}px`;
        container.style.top = `${e.pageY}px`;
        const icon = document.createElement("div");
        icon.className = "tap-icon";
        icon.innerText = "🌸";
        container.appendChild(icon);
        document.body.appendChild(container);
        setTimeout(() => { container.remove(); }, 500);
    });

    startCountdown(0, 1, 0, true);

    const mainImage = document.getElementById("mainProductImage");
    const thumbnails = document.querySelectorAll(".product-thumbnail");
    if (mainImage && thumbnails.length > 0) {
        thumbnails.forEach((thumbnail) => {
            thumbnail.addEventListener("click", function () {
                mainImage.src = this.getAttribute("data-src");
                thumbnails.forEach((thumb) => thumb.classList.remove("active"));
                this.classList.add("active");
            });
        });
    }

    //const detailForm = document.querySelector(".col-lg-5 form");
    //const quantitySelect = document.querySelector(".col-lg-5 select.form-select");
    //if (detailForm && quantitySelect) {
    //    detailForm.addEventListener("submit", function (e) {
    //        e.preventDefault();
    //        updateCartCount(parseInt(quantitySelect.value, 10));
    //    });
    //}
});