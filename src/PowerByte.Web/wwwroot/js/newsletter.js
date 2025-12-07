// Newsletter subscription functionality
$(document).ready(function() {
    // Wait for jQuery to be fully loaded
    if (typeof $ === 'undefined' || typeof jQuery === 'undefined') {
        return;
    }
    
    // Newsletter form submission
    $('#newsletter-form').on('submit', function(e) {
        e.preventDefault();
        submitNewsletterForm();
    });
    
    // Newsletter submit button click
    $('#newsletter-submit').on('click', function(e) {
        e.preventDefault();
        submitNewsletterForm();
    });
    
    function submitNewsletterForm() {
        var email = $('#newsletter-email').val().trim();
        var submitBtn = $('#newsletter-submit');
        var originalHtml = submitBtn.html(); // Cambiado de .text() a .html()
        
        // Basic email validation
        if (!email || !isValidEmail(email)) {
            showMessage('Por favor, ingresa un email válido.', 'error');
            return;
        }
        
        // Disable button and show loading
        submitBtn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i>');
        
        // Send request using fetch API instead of jQuery AJAX
        const controller = new AbortController();
        const timeoutId = setTimeout(() => controller.abort(), 30000); // 30 seconds timeout
        
        fetch('/api/newsletter/subscribe', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ 
                email: email,
                source: 'website'
            }),
            signal: controller.signal
        })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(data => {
            if (data.success) {
                showMessage(data.message, 'success');
                $('#newsletter-email').val(''); // Clear form
            } else {
                showMessage(data.message, 'error');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            showMessage('Error al procesar la suscripción. Intenta más tarde.', 'error');
        })
        .finally(() => {
            // Clear timeout
            clearTimeout(timeoutId);
            // Re-enable button and restore original icon
            submitBtn.prop('disabled', false).html(originalHtml); // Cambiado de .text() a .html()
        });
    }
});

// Email validation function
function isValidEmail(email) {
    var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

// Show message function
function showMessage(message, type) {
    // Remove existing messages
    $('.newsletter-message').remove();
    
    var alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
    var iconClass = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    
    var messageHtml = '<div class="newsletter-message alert ' + alertClass + ' alert-dismissible fade show" role="alert" style="margin-bottom: 15px; animation: slideDown 0.3s ease-out;">' +
        '<i class="fa ' + iconClass + '"></i> ' + message +
        '<button type="button" class="close" onclick="$(this).closest(\'.newsletter-message\').fadeOut(300, function(){$(this).remove();})" aria-label="Close">' +
        '<span aria-hidden="true">&times;</span>' +
        '</button>' +
        '</div>';
    
    // Insert message after the form (more visible)
    $('#newsletter-form').after(messageHtml);
    
    // Auto-hide after 3 seconds
    setTimeout(function() {
        $('.newsletter-message').fadeOut(500, function() {
            $(this).remove();
        });
    }, 3000);
}

