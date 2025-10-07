document.addEventListener('DOMContentLoaded', function() {
    // Initialize the app
    initWeatherApp();
});
 
function initWeatherApp() {
    // Set up hourly forecast view options
    setupHourlyViewOptions();
    
    // Set up forecast tabs
    setupForecastTabs();
    
    // Add weather-specific background elements
    setupWeatherBackground();
    
    // Add hover effects to cards
    setupCardHoverEffects();
    
    // Add search bar animations
    setupSearchBarAnimations();
}
 
function setupHourlyViewOptions() {
    const viewOptions = document.querySelectorAll('.view-option');
    if (!viewOptions.length) return;
    
    viewOptions.forEach(option => {
        option.addEventListener('click', function() {
            // Remove active class from all options
            viewOptions.forEach(opt => opt.classList.remove('active'));
            
            // Add active class to clicked option
            this.classList.add('active');
            
            // Get the view type
            const viewType = this.dataset.view;
            
            // Update hourly items display
            updateHourlyView(viewType);
        });
    });
}
 
function updateHourlyView(viewType) {
    const hourlyItems = document.querySelectorAll('.hourly-item');
    if (!hourlyItems.length) return;
    
    hourlyItems.forEach(item => {
        // Hide all data first
        item.querySelector('.hour-temp').style.display = 'none';
        item.querySelector('.hour-wind').style.display = 'none';
        item.querySelector('.hour-precip').style.display = 'none';
        
        // Show the selected data
        switch(viewType) {
            case 'temperature':
                item.querySelector('.hour-temp').style.display = 'block';
                break;
            case 'wind':
                item.querySelector('.hour-wind').style.display = 'block';
                break;
            case 'precipitation':
                item.querySelector('.hour-precip').style.display =
'block';
                break;
        }
    });
}
 
function setupForecastTabs() {
    const tabs = document.querySelectorAll('.forecast-tab');
    if (!tabs.length) return;
    
    tabs.forEach(tab => {
        tab.addEventListener('click', function() {
            // Remove active class from all tabs
            tabs.forEach(t => t.classList.remove('active'));
            
            // Add active class to clicked tab
            this.classList.add('active');
            
            // Get the tab type
            const tabType = this.dataset.tab;
            
            // Show the corresponding content
            document.getElementById('tomorrow-forecast').style.display =
'none';
            document.getElementById('weekly-forecast').style.display =
'none';
            document.getElementById(`${tabType}-forecast`).style.display =
'flex';
        });
    });
}
 
function setupWeatherBackground() {
    const weatherContainer = document.querySelector('.weather-container');
    if (!weatherContainer) return;
    
    const condition = weatherContainer.dataset.condition;
    const backgroundElements =
document.querySelector('.weather-background-elements');
    
    // Clear any existing classes
    backgroundElements.className = 'weather-background-elements';
    
    // Add class based on weather condition
    backgroundElements.classList.add(condition);
    
    // Add specific elements based on condition
    switch(condition) {
        case 'sunny':
            addSunElements(backgroundElements);
            break;
        case 'rainy':
            addRainElements(backgroundElements);
            break;
        case 'snow':
            addSnowElements(backgroundElements);
            break;
        case 'windy':
            addWindElements(backgroundElements);
            break;
        case 'cloudy':
            addCloudElements(backgroundElements);
            break;
    }
}
 
function addSunElements(container) {
    const sun = document.createElement('div');
    sun.className = 'sun';
    container.appendChild(sun);
}
 
function addRainElements(container) {
    for (let i = 0; i < 50; i++) {
        const drop = document.createElement('div');
        drop.className = 'raindrop';
        drop.style.left = `${Math.random() * 100}%`;
        drop.style.animationDuration = `${0.5 + Math.random() * 0.5}s`;
        drop.style.animationDelay = `${Math.random() * 0.5}s`;
        container.appendChild(drop);
    }
}
 
function addSnowElements(container) {
    for (let i = 0; i < 30; i++) {
        const flake = document.createElement('div');
        flake.className = 'snowflake';
        flake.innerHTML =
'❄'
;
        flake.style.left = `${Math.random() * 100}%`;
        flake.style.animationDuration = `${5 + Math.random() * 10}s`;
        flake.style.animationDelay = `${Math.random() * 5}s`;
        flake.style.opacity = Math.random();
        container.appendChild(flake);
    }
}
 
function addWindElements(container) {
    for (let i = 0; i < 5; i++) {
        const wind = document.createElement('div');
        wind.className = 'wind-line';
        wind.style.top = `${Math.random() * 100}%`;
        wind.style.animationDuration = `${3 + Math.random() * 4}s`;
        wind.style.animationDelay = `${Math.random() * 2}s`;
        container.appendChild(wind);
    }
}
 
function addCloudElements(container) {
    for (let i = 0; i < 3; i++) {
        const cloud = document.createElement('div');
        cloud.className = 'cloud';
        cloud.style.left = `${Math.random() * 100}%`;
        cloud.style.animationDuration = `${30 + Math.random() * 30}s`;
        cloud.style.animationDelay = `${Math.random() * 10}s`;
        container.appendChild(cloud);
    }
}
 
function setupCardHoverEffects() {
    const cards = document.querySelectorAll('.detail-card');
    if (!cards.length) return;
    
    cards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-5px)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = '';
        });
    });
}
 
function setupSearchBarAnimations() {
    const searchInput = document.querySelector('.search-input');
    if (!searchInput) return;
    
    searchInput.addEventListener('focus', function() {
        this.style.animation = 'none';
        this.style.boxShadow = '0 0 15px rgba(255, 255, 255, 0.3)';
    });
    
    searchInput.addEventListener('blur', function() {
        this.style.animation = 'pulse 2s infinite';
        this.style.boxShadow = '0 4px 15px rgba(0, 0, 0, 0.1)';
    });
}
 
// Function to update weather background based on condition
function updateWeatherBackground(condition) {
    const weatherContainer = document.querySelector('.weather-container');
    if (!weatherContainer) return;
    
    // Remove all weather classes
    const classes = ['sunny', 'rainy', 'snow', 'windy', 'cloudy',
'night'];
    classes.forEach(cls => weatherContainer.classList.remove(cls));
    
    // Add the current condition class
    weatherContainer.classList.add(condition);
    
    // Update background elements
    setupWeatherBackground();
}
