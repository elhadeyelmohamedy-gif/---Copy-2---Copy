// الهدى المحمدى - Egyptian Marble
// JavaScript للموقع الرئيسي

// تأثيرات بصرية للرخام
document.addEventListener('DOMContentLoaded', function() {
    // إضافة تأثير لمعان للبطاقات
    const cards = document.querySelectorAll('.product-card, .feature-card, .category-quick-item');
    
    cards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-5px) scale(1.02)';
            this.style.boxShadow = '0 15px 35px rgba(139, 115, 85, 0.2)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)';
            this.style.boxShadow = '0 4px 15px rgba(139, 115, 85, 0.1)';
        });
    });
    
    // تأثير تدرج الألوان للعناوين
    const gradientTexts = document.querySelectorAll('.text-gradient');
    gradientTexts.forEach(text => {
        text.style.background = 'linear-gradient(135deg, #8b7355, #d4af37)';
        text.style.webkitBackgroundClip = 'text';
        text.style.webkitTextFillColor = 'transparent';
        text.style.backgroundClip = 'text';
    });
    
    // تحديث عداد السلة
    updateCartBadge();
});

// تحديث عداد السلة
function updateCartBadge() {
    const cartBadge = document.getElementById('cartBadge');
    if (cartBadge) {
        // يمكن تحديث هذا من الخادم أو localStorage
        const cartCount = localStorage.getItem('cartCount') || 0;
        cartBadge.textContent = cartCount;
        cartBadge.style.display = cartCount > 0 ? 'inline-block' : 'none';
    }
}

// إضافة منتج للسلة مع تأثير بصري
function addToCartWithEffect(button) {
    // تأثير بصري عند الإضافة
    button.innerHTML = '<i class="bi bi-check-circle me-1"></i>تمت الإضافة';
    button.classList.remove('btn-primary');
    button.classList.add('btn-success');
    
    setTimeout(() => {
        button.innerHTML = '<i class="bi bi-cart-plus me-1"></i>أضف للسلة';
        button.classList.remove('btn-success');
        button.classList.add('btn-primary');
    }, 2000);
    
    // تحديث عداد السلة
    let cartCount = parseInt(localStorage.getItem('cartCount') || 0);
    cartCount++;
    localStorage.setItem('cartCount', cartCount);
    updateCartBadge();
}

// تأثير تمرير سلس للروابط الداخلية
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// تأثير تحميل الصور بشكل تدريجي
function lazyLoadImages() {
    const images = document.querySelectorAll('img[data-src]');
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.remove('lazy');
                imageObserver.unobserve(img);
            }
        });
    });
    
    images.forEach(img => imageObserver.observe(img));
}

// تشغيل تحميل الصور التدريجي
if ('IntersectionObserver' in window) {
    lazyLoadImages();
}
