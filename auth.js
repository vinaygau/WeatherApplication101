document.addEventListener('DOMContentLoaded', function() {
    // Background images that will rotate
    const bgImages = [
        'https://images.unsplash.com/photo-1601134467661-3d775b999c8b?w=1000&auto=format&fit=crop',
        'https://images.unsplash.com/photo-1504608524841-42fe6f032b4b?w=1000&auto=format&fit=crop',
        'https://images.unsplash.com/photo-1561484930-974554019ade?w=1000&auto=format&fit=crop'
    ];

    // Add background image slider
    const addBackgroundSlider = () => {
        const bgContainer = document.createElement('div');
        bgContainer.className = 'auth-background-container';
        
        // Create image elements
        bgImages.forEach((img, index) => {
            const bg = document.createElement('div');
            bg.className = `auth-background ${index === 0 ? 'active' : ''}`;
            bg.style.backgroundImage = `url(${img})`;
            bgContainer.appendChild(bg);
        });
        
        document.querySelector('.auth-container').prepend(bgContainer);
        
        // Rotate images every 5 seconds
        let currentIndex = 0;
        const backgrounds = document.querySelectorAll('.auth-background');
        const backgroundInterval = setInterval(() => {
            backgrounds[currentIndex].classList.remove('active');
            currentIndex = (currentIndex + 1) % backgrounds.length;
            backgrounds[currentIndex].classList.add('active');
        }, 5000);

        // Clean up when leaving page
        window.addEventListener('beforeunload', () => {
            clearInterval(backgroundInterval);
        });
    };

    // Add glow effect to auth card
    const addGlowEffect = () => {
        const glow = document.createElement('div');
        glow.className = 'glow-effect';
        document.querySelector('.auth-card').appendChild(glow);
    };
    
    // Initialize floating labels
    const initFloatingLabels = () => {
        document.querySelectorAll('.form-group.floating').forEach(group => {
            const input = group.querySelector('.form-control');
            const label = group.querySelector('label');
            
            // Check initial value
            if (input.value) {
                label.classList.add('active');
            }
            
            // Focus/blur events
            input.addEventListener('focus', () => {
                label.classList.add('active');
                group.classList.add('focused');
            });
            
            input.addEventListener('blur', () => {
                group.classList.remove('focused');
                if (!input.value) {
                    label.classList.remove('active');
                }
            });
        });
    };
    
    // Button ripple effect
    const initRippleButtons = () => {
        document.querySelectorAll('.btn-auth').forEach(button => {
            button.addEventListener('click', function(e) {
                e.preventDefault();
                
                // Create ripple element
                const ripple = document.createElement('span');
                ripple.className = 'ripple';
                
                // Position ripple
                const rect = this.getBoundingClientRect();
                const x = e.clientX - rect.left;
                const y = e.clientY - rect.top;
                
                ripple.style.left = `${x}px`;
                ripple.style.top = `${y}px`;
                
                // Add ripple to button
                this.appendChild(ripple);
                
                // Remove ripple after animation
                setTimeout(() => {
                    ripple.remove();
                    this.closest('form').submit();
                }, 500);
            });
        });
    };
    
    // Password strength indicator
    const initPasswordStrength = () => {
        const passwordInput = document.getElementById('password-field');
        if (!passwordInput) return;
        
        const strengthMeter = document.querySelector('.strength-meter');
        const strengthText = document.querySelector('.strength-text');
        const strengthSuggestions = document.querySelector('.strength-suggestions');
        const submitBtn = document.getElementById('submit-btn');
        
        passwordInput.addEventListener('input', function() {
            const password = this.value;
            const result = calculatePasswordStrength(password);
            
            // Update meter
            strengthMeter.style.width = `${result.score * 25}%`;
            strengthMeter.className = 'strength-meter';
            strengthMeter.classList.add(`strength-${result.score}`);
            
            // Update text
            const strengthLabels = ['Very Weak', 'Weak', 'Moderate', 'Strong', 'Very Strong'];
            strengthText.textContent = `Password Strength: ${strengthLabels[result.score]}`;
            
            // Update suggestions
            strengthSuggestions.textContent = result.suggestions.length > 0 ? 
                `Suggestions: ${result.suggestions.join(', ')}` : '';
            
            // Toggle submit button
            if (result.score < 2 && password.length > 0) {
                submitBtn.disabled = true;
                submitBtn.style.opacity = '0.7';
                submitBtn.style.cursor = 'not-allowed';
            } else {
                submitBtn.disabled = false;
                submitBtn.style.opacity = '1';
                submitBtn.style.cursor = 'pointer';
            }
        });
    };
    
    // Password strength calculation
    const calculatePasswordStrength = (password) => {
        let score = 0;
        const suggestions = [];
        
        if (!password) return { score: 0, suggestions: [] };
        
        // Length check
        if (password.length >= 8) score++;
        if (password.length >= 12) score++;
        
        // Character variety
        if (/[A-Z]/.test(password)) score++;
        else suggestions.push("add uppercase letters");
        
        if (/\d/.test(password)) score++;
        else suggestions.push("add numbers");
        
        if (/[^A-Za-z0-9]/.test(password)) score++;
        else suggestions.push("add special characters");
        
        // Penalties for weak patterns
        if (password.length < 8) {
            suggestions.push("use at least 8 characters");
        }
        
        if (/password|123456|qwerty/i.test(password)) {
            score = Math.max(0, score - 2);
            suggestions.push("avoid common passwords");
        }
        
        return {
            score: Math.min(score, 4),
            suggestions: suggestions
        };
    };
    
    // Form submission validation
    const initFormValidation = () => {
        const form = document.getElementById('signup-form');
        if (!form) return;
        
        form.addEventListener('submit', function(e) {
            const passwordInput = document.getElementById('password-field');
            if (!passwordInput) return;
            
            const password = passwordInput.value;
            const result = calculatePasswordStrength(password);
            
            if (result.score < 2) {
                e.preventDefault();
                alert('Please choose a stronger password (at least 8 characters with uppercase, numbers, or symbols).');
                passwordInput.focus();
            }
        });
    };
    
    // Initialize all components
    addBackgroundSlider();
    addGlowEffect();
    initFloatingLabels();
    initRippleButtons();
    initPasswordStrength();
    initFormValidation();
});