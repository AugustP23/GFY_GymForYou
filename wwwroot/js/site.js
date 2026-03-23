// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function addToCart(shopId, accountId, quantity, antiForgeryToken) {
    console.log('addToCart called with:', shopId, accountId, quantity, antiForgeryToken); // Debug
    const button = event.target;
    button.disabled = true;
    button.textContent = 'Adding...';

    fetch('/Cart/AddToCart', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': antiForgeryToken
        },
        body: JSON.stringify({
            ShopId: shopId,
            AccountId: accountId,
            Quantity: quantity
        })
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
            const contentType = response.headers.get('content-type');
            if (!contentType || !contentType.includes('application/json')) {
                return response.text().then(text => {
                    throw new Error(`Response is not JSON: ${text}`);
                });
            }
            return response.json();
        })
        .then(data => {
            button.disabled = false;
            button.textContent = 'Add To Cart';

            if (data.success) {
                alert(data.message);
                if (data.cartCount) {
                    document.getElementById('cart-count')?.textContent = data.cartCount;
                }
            } else {
                alert(data.message || 'Không thể thêm vào giỏ hàng.');
            }
        })
        .catch(error => {
            button.disabled = false;
            button.textContent = 'Add To Cart';
            console.error('Lỗi AJAX:', error.message);
            alert('Đã xảy ra lỗi khi thêm vào giỏ hàng: ' + error.message);
        });
}

// Thêm debug để kiểm tra file được tải
console.log('site.js loaded successfully');