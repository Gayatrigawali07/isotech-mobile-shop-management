// IsoTech Frontend Interactions: Cart AJAX, Wishlist AJAX, Quick View Modal, Countdown
document.addEventListener('DOMContentLoaded', () => {
    // Countdown Timer for Limited Time Offers
    const dEl = document.getElementById('cd-days');
    const hEl = document.getElementById('cd-hours');
    const mEl = document.getElementById('cd-mins');
    if (dEl && hEl && mEl) {
        let totalSecs = (2 * 86400) + (14 * 3600) + (36 * 60);
        setInterval(() => {
            if (totalSecs > 0) totalSecs--;
            const d = Math.floor(totalSecs / 86400);
            const h = Math.floor((totalSecs % 86400) / 3600);
            const m = Math.floor((totalSecs % 3600) / 60);
            dEl.textContent = String(d).padStart(2, '0');
            hEl.textContent = String(h).padStart(2, '0');
            mEl.textContent = String(m).padStart(2, '0');
        }, 1000);
    }

    // Add to Cart AJAX
    document.querySelectorAll('.js-add-cart').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            const productId = btn.dataset.productId;
            const formData = new FormData();
            formData.append('productId', productId);
            formData.append('quantity', '1');
            formData.append('ajax', 'true');

            const res = await fetch('/Shop/AddToCart', { method: 'POST', body: formData });
            const data = await res.json();
            if (data.success) {
                const badge = document.getElementById('nav-cart-count');
                if (badge) badge.textContent = data.cartCount;
                showIsoToast(data.message);
            } else {
                showIsoToast(data.message || 'Unable to add product.', true);
            }
        });
    });

    // Wishlist Toggle AJAX
    document.querySelectorAll('.js-toggle-wishlist').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            const productId = btn.dataset.productId;
            const formData = new FormData();
            formData.append('productId', productId);

            const res = await fetch('/Shop/ToggleWishlist', { method: 'POST', body: formData });
            const data = await res.json();
            if (data.success) {
                btn.classList.toggle('active', data.added);
                const icon = btn.querySelector('i');
                if (icon) {
                    icon.className = data.added ? 'bi bi-heart-fill' : 'bi bi-heart';
                }
                showIsoToast(data.added ? 'Added to wishlist' : 'Removed from wishlist');
            }
        });
    });

    // Quick View Modal
    document.querySelectorAll('.js-quick-view').forEach(btn => {
        btn.addEventListener('click', async () => {
            const id = btn.dataset.productId;
            const res = await fetch(`/Shop/QuickViewJson?id=${id}`);
            if (!res.ok) return;
            const p = await res.json();

            document.getElementById('qv-img').src = p.imageUrl;
            document.getElementById('qv-brand').textContent = p.brand;
            document.getElementById('qv-name').textContent = p.name;
            document.getElementById('qv-desc').textContent = p.description || p.shortDescription;
            document.getElementById('qv-price').textContent = '₹' + Number(p.sellingPrice).toLocaleString('en-IN');
            document.getElementById('qv-old-price').textContent = '₹' + Number(p.originalPrice).toLocaleString('en-IN');
            document.getElementById('qv-stock').textContent = p.availableQuantity > 0 ? `In Stock (${p.availableQuantity})` : 'Out of Stock';
            document.getElementById('qv-details-link').href = `/Shop/Details/${p.productId}`;
            document.getElementById('qv-add-btn').dataset.productId = p.productId;

            const modal = new bootstrap.Modal(document.getElementById('quickViewModal'));
            modal.show();
        });
    });
});

function showIsoToast(msg, isError = false) {
    const container = document.getElementById('iso-toast-container');
    if (!container) return;
    const toastEl = document.createElement('div');
    toastEl.className = `toast align-items-center text-white ${isError ? 'bg-danger' : 'bg-dark'} border-0 show mb-2`;
    toastEl.innerHTML = `<div class="d-flex"><div class="toast-body">${msg}</div><button type="button" class="btn-close btn-close-white me-2 m-auto" onclick="this.closest('.toast').remove()"></button></div>`;
    container.appendChild(toastEl);
    setTimeout(() => toastEl.remove(), 3000);
}
