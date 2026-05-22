var sliders = document.querySelectorAll(".card-wrapper");

sliders.forEach((sliderElement) => {
    new Swiper(sliderElement, {
        loop: true,
        spaceBetween: 30,

        pagination: {
            el: sliderElement.querySelector(".swiper-pagination"),
            clickable: true,
            dynamicBullets: true,
        },
        navigation: {
            nextEl: sliderElement.querySelector(".swiper-button-next"),
            prevEl: sliderElement.querySelector(".swiper-button-prev"),
        },

        breakpoints: {
            0: { slidesPerView: 1 },
            768: { slidesPerView: 2 },
            1024: { slidesPerView: 3 },
        },
    });
});
