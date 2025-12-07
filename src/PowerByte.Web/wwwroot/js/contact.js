// Contact form functionality
$(document).ready(function() {
    // Wait for jQuery to be fully loaded
    if (typeof $ === 'undefined' || typeof jQuery === 'undefined') {
        return;
    }
    
    // Contact form submission
    $('#contact-form').on('submit', function(e) {
        e.preventDefault();
        submitContactForm();
    });
    
    // Contact submit button click
    $('#contact-submit').on('click', function(e) {
        e.preventDefault();
        submitContactForm();
    });
    
    function submitContactForm() {
        console.log('=== submitContactForm ejecutándose ===');

        var name = $('#name').val().trim();
        var email = $('#email').val().trim();
        var whatsapp = $('#whatsapp').val().trim();
        var message = $('#message').val().trim();
        var submitBtn = $('#contact-submit');
        var originalHtml = submitBtn.html();
        
        // Validación mejorada para evitar placeholders
        if (!name || name.length === 0 || name === 'Nombre*' || name === 'Name*') {
            showContactMessage('Por favor, ingresa tu nombre completo.', 'error');
            return;
        }
        
        if (!email || email.length === 0 || email === 'Correo electrónico*' || email === 'Email*') {
            showContactMessage('Por favor, ingresa tu correo electrónico.', 'error');
            return;
        }
        
        if (!whatsapp || whatsapp.length === 0 || whatsapp === 'WhatsApp') {
            showContactMessage('Por favor, ingresa tu número de WhatsApp.', 'error');
            return;
        }
        
        if (!message || message.length === 0 || message === 'Mensaje*' || message === 'Message*') {
            showContactMessage('Por favor, escribe tu mensaje.', 'error');
            return;
        }
        
        if (name.length < 5) {
            showContactMessage('El nombre debe tener al menos 5 caracteres.', 'error');
            return;
        }
        
        if (!isValidEmail(email)) {
            showContactMessage('Por favor, ingresa un email válido.', 'error');
            return;
        }
        
        if (message.length < 10) {
            showContactMessage('El mensaje debe tener al menos 10 caracteres.', 'error');
            return;
        }
        
        if (message.length > 1000) {
            showContactMessage('El mensaje no puede exceder 1000 caracteres.', 'error');
            return;
        }
        
        if (!isValidWhatsApp(whatsapp)) {
            showContactMessage('Por favor, ingresa un número de WhatsApp válido.', 'error');
            return;
        }
        
        // Disable button and show loading spinner (igual que newsletter)
        submitBtn.css('pointer-events', 'none').css('opacity', '0.8');
        submitBtn.html('<span>Enviando...</span><i class="fa fa-spinner fa-spin"></i>');
        
        // Send request using fetch API
        const controller = new AbortController();
        const timeoutId = setTimeout(() => controller.abort(), 30000); // 30 seconds timeout
        
        fetch('/Home/Contact', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ 
                name: name, 
                email: email, 
                whatsapp: whatsapp,
                message: message 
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
                showContactMessage(data.message, 'success');
                // Clear form
                $('#name').val('');
                $('#email').val('');
                $('#whatsapp').val('');
                $('#message').val('');
            } else {
                showContactMessage(data.message, 'error');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            showContactMessage('Error al enviar el mensaje. Intenta más tarde.', 'error');
        })
        .finally(() => {
            // Clear timeout
            clearTimeout(timeoutId);
            // Re-enable button and restore original content
            submitBtn.css('pointer-events', 'auto').css('opacity', '1');
            submitBtn.html(originalHtml);
        });
    }
});

// Email validation function
function isValidEmail(email) {
    var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

// WhatsApp validation function
function isValidWhatsApp(whatsapp) {
    var whatsappRegex = /^\+?[1-9]\d{1,14}$/;
    return whatsappRegex.test(whatsapp);
}

// Show message function for contact form
function showContactMessage(message, type) {
    // Remove existing messages
    $('.contact-message').remove();
    
    var alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
    var iconClass = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    
    var messageHtml = '<div class="contact-message alert ' + alertClass + ' alert-dismissible fade show" role="alert" style="margin-bottom: 15px; animation: slideDown 0.3s ease-out;">' +
        '<i class="fa ' + iconClass + '"></i> ' + message +
        '<button type="button" class="close" onclick="$(this).closest(\'.contact-message\').fadeOut(300, function(){$(this).remove();})" aria-label="Close">' +
        '<span aria-hidden="true">&times;</span>' +
        '</button>' +
        '</div>';
    
    // Insert message after the form (more visible)
    $('#contact-form').after(messageHtml);
    
    // Auto-hide after 3 seconds
    setTimeout(function() {
        $('.contact-message').fadeOut(500, function() {
            $(this).remove();
        });
    }, 3000);
}