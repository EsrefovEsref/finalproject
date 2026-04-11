


$(".yuxari a").click(function () {
    $(".axtaris").slideToggle(1000)
})

$("#search").keyup(function () {
    $(".esas .mehsul p").each(function () {

        if ($(this).text().toUpperCase().includes($("#search").val().toUpperCase())) {
            $(this).parents(".mehsul").show()
        }
        else {
            $(this).parents(".mehsul").hide();
        }
    })

})

var swiper = new Swiper(".mySwiper", {
    spaceBetween: 30,
    centeredSlides: true,
    loop: true,
    autoplay: {
        delay: 2500,
        disableOnInteraction: false,
    },
    pagination: {
        el: ".swiper-pagination",
        clickable: true,
    },
    navigation: {
        nextEl: ".swiper-button-next",
        prevEl: ".swiper-button-prev",
    },
});
