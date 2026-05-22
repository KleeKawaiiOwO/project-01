document.addEventListener("DOMContentLoaded", function () {
    const allToggles = document.querySelectorAll(".dropdown-toggle");
    const allMenus = document.querySelectorAll(".menu");
    const showAllButton = document.querySelector(".show-all");

    allToggles.forEach((toggle) => {
        const targetMenuId = toggle.getAttribute("data-target");
        const targetMenu = document.getElementById(targetMenuId);

        toggle.addEventListener("click", function (e) {
            e.preventDefault();

            const isActive = this.classList.contains("active");

            allToggles.forEach((t) => t.classList.remove("active"));
            allMenus.forEach((m) => m.classList.remove("active"));

            if (isActive) {
                return;
            }

            this.classList.add("active");

            if (targetMenu) {
                targetMenu.classList.add("active");
            }
        });
    });

    const postsContainer = document.querySelector(".posts-grid");
    const paginationContainer = document.getElementById("pagination-container");

    const postsPerPage = 6;
    const MAX_VISIBLE_PAGES = 5;

    const allPosts = Array.from(
        postsContainer.getElementsByClassName("post-card")
    );

    const totalPosts = allPosts.length;
    let totalPages = Math.ceil(totalPosts / postsPerPage);
    let currentPage = 1;

    function createButton(content, isDisabled, isActive, clickHandler) {
        const button = document.createElement("span");
        button.classList.add("page-button");

        if (
            typeof content === "string" &&
            (content.startsWith("<i") || content.includes("page"))
        ) {
            button.innerHTML = content;
        } else {
            button.textContent = content;
        }

        if (isDisabled) {
            button.classList.add("disabled");
        } else if (isActive) {
            button.classList.add("active");
        } else if (clickHandler) {
            button.addEventListener("click", clickHandler);
        }
        return button;
    }

    function displayAllPosts() {
        allPosts.forEach((post) => {
            post.classList.add("active-page");
        });
        paginationContainer.style.display = "none";
        window.scrollTo({ top: 0, behavior: "smooth" });
    }

    function hideAllPosts() {
        allPosts.forEach((post) => {
            post.classList.remove("active-page");
        });
        paginationContainer.style.display = "flex";
    }

    function displayPosts(page) {
        let targetPage = page;

        if (targetPage > totalPages) {
            targetPage = 1;
        } else if (targetPage < 1) {
            targetPage = totalPages;
        }

        currentPage = targetPage;

        hideAllPosts(); // Đảm bảo tất cả được ẩn trước khi hiển thị trang hiện tại

        const startIndex = (currentPage - 1) * postsPerPage;
        const endIndex = currentPage * postsPerPage;

        allPosts.forEach((post, index) => {
            if (index >= startIndex && index < endIndex) {
                post.classList.add("active-page");
            }
        });

        renderPaginationButtons();
        window.scrollTo({ top: 0, behavior: "smooth" });
    }

    function renderPaginationButtons() {
        paginationContainer.innerHTML = "";
        if (totalPages <= 1) return;

        const prevIcon = '<i class="fas fa-angle-left"></i>';
        const prevButton = createButton(prevIcon, false, false, () =>
            displayPosts(currentPage - 1)
        );
        paginationContainer.appendChild(prevButton);

        let startPage;
        let endPage;

        if (totalPages <= MAX_VISIBLE_PAGES) {
            startPage = 1;
            endPage = totalPages;
        } else {
            const halfWindow = Math.floor(MAX_VISIBLE_PAGES / 2);

            startPage = currentPage - halfWindow;

            if (startPage < 1) {
                startPage = 1;
            }

            endPage = startPage + MAX_VISIBLE_PAGES - 1;

            if (endPage > totalPages) {
                endPage = totalPages;
                startPage = Math.max(1, endPage - MAX_VISIBLE_PAGES + 1);
            }
        }

        if (startPage > 1) {
            const firstPageButton = createButton(1, false, false, () =>
                displayPosts(1)
            );
            paginationContainer.appendChild(firstPageButton);
            if (startPage > 2) {
                const dots = createButton("...", true, false, null);
                dots.classList.remove("disabled");
                paginationContainer.appendChild(dots);
            }
        }

        for (let i = startPage; i <= endPage; i++) {
            const pageButton = createButton(i, false, i === currentPage, () =>
                displayPosts(i)
            );
            paginationContainer.appendChild(pageButton);
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                const dots = createButton("...", true, false, null);
                dots.classList.remove("disabled");
                paginationContainer.appendChild(dots);
            }
            const lastPageButton = createButton(totalPages, false, false, () =>
                displayPosts(totalPages)
            );
            paginationContainer.appendChild(lastPageButton);
        }

        const nextContent = '<i class="fas fa-angle-right"></i>';
        const nextButton = createButton(nextContent, false, false, () =>
            displayPosts(currentPage + 1)
        );
        paginationContainer.appendChild(nextButton);
    }

    if (showAllButton) {
        showAllButton.addEventListener("click", function (e) {
            e.preventDefault();

            allToggles.forEach((t) => t.classList.remove("active"));
            allMenus.forEach((m) => m.classList.remove("active"));

            displayAllPosts();
        });
    }

    document.addEventListener("click", function (event) {
        let isClickOnToggle = Array.from(allToggles).some((toggle) =>
            toggle.contains(event.target)
        );
        let isClickInsideMenu = Array.from(allMenus).some((menu) =>
            menu.contains(event.target)
        );
        let isClickOnShowAll =
            showAllButton && showAllButton.contains(event.target);

        if (!isClickInsideMenu && !isClickOnToggle && !isClickOnShowAll) {
            allMenus.forEach((m) => m.classList.remove("active"));
            allToggles.forEach((t) => t.classList.remove("active"));
        }
    });

    if (totalPosts > 0) {
        displayPosts(1);
    }
});
