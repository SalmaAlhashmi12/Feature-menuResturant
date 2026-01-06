/**
 * Menu Muse - Restaurant Menu Website
 * Core application logic for menu data loading and management
 */

class MenuSystem {
    constructor() {
        this.menuData = null;
        this.currentFilters = new Set();
        this.currentSearchTerm = '';
        this.isLoading = false;
        
        // DOM elements
        this.elements = {
            restaurantName: document.getElementById('restaurant-name'),
            restaurantTagline: document.getElementById('restaurant-tagline'),
            categoryNav: document.getElementById('category-nav'),
            searchInput: document.getElementById('search-input'),
            filterContainer: document.getElementById('filter-container'),
            clearFiltersBtn: document.getElementById('clear-filters'),
            menuContent: document.getElementById('menu-content'),
            loadingState: document.getElementById('loading-state'),
            restaurantInfo: document.getElementById('restaurant-info'),
            modalOverlay: document.getElementById('modal-overlay'),
            modalContent: document.getElementById('modal-content'),
            modalClose: document.getElementById('modal-close')
        };
        
        this.init();
    }
    
    /**
     * Initialize the application
     */
    async init() {
        try {
            this.showLoading(true);
            await this.loadMenuData();
            this.setupEventListeners();
            this.renderRestaurantInfo();
            this.renderCategories();
            this.renderMenuItems();
            this.showLoading(false);
            
            // Initialize active category detection after content is rendered
            setTimeout(() => {
                this.updateActiveCategoryOnScroll();
            }, 100);
        } catch (error) {
            console.error('Failed to initialize Menu System:', error);
            this.showError('Failed to load menu data. Please refresh the page.');
        }
    }
    
    /**
     * Load menu data from JSON file
     */
    async loadMenuData() {
        try {
            const response = await fetch('./data/menu.json');
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            
            const data = await response.json();
            
            // Validate required data structure
            if (!data.restaurant || !data.categories) {
                throw new Error('Invalid menu data structure');
            }
            
            this.menuData = data;
            console.log('Menu data loaded successfully:', this.menuData);
            
        } catch (error) {
            console.error('Error loading menu data:', error);
            throw error;
        }
    }
    
    /**
     * Set up event listeners
     */
    setupEventListeners() {
        // Search functionality
        if (this.elements.searchInput) {
            this.elements.searchInput.addEventListener('input', 
                this.debounce((e) => this.handleSearch(e.target.value), 150)
            );
        }
        
        // Filter functionality
        if (this.elements.filterContainer) {
            this.elements.filterContainer.addEventListener('click', (e) => {
                if (e.target.classList.contains('filter-btn')) {
                    this.handleFilterToggle(e.target);
                }
            });
        }
        
        // Clear filters
        if (this.elements.clearFiltersBtn) {
            this.elements.clearFiltersBtn.addEventListener('click', () => {
                this.clearAllFilters();
            });
        }
        
        // Modal functionality
        if (this.elements.modalClose) {
            this.elements.modalClose.addEventListener('click', () => this.closeModal());
        }
        
        if (this.elements.modalOverlay) {
            this.elements.modalOverlay.addEventListener('click', (e) => {
                if (e.target === this.elements.modalOverlay) {
                    this.closeModal();
                }
            });
        }
        
        // Keyboard navigation
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && this.elements.modalOverlay.classList.contains('active')) {
                this.closeModal();
            }
        });
        
        // Menu item clicks
        if (this.elements.menuContent) {
            this.elements.menuContent.addEventListener('click', (e) => {
                const menuItem = e.target.closest('.menu-item');
                if (menuItem) {
                    const itemId = menuItem.dataset.itemId;
                    const categoryId = menuItem.dataset.categoryId;
                    this.openItemModal(categoryId, itemId);
                }
            });
        }
        
        // Scroll-based active category detection
        this.setupScrollListener();
        
        // Handle window resize for responsive behavior
        window.addEventListener('resize', this.debounce(() => {
            this.handleResize();
        }, 250));
    }
    
    /**
     * Handle window resize events
     */
    handleResize() {
        // Update active category on resize to handle orientation changes
        setTimeout(() => {
            this.updateActiveCategoryOnScroll();
        }, 100);
    }
    
    /**
     * Set up scroll listener for active category detection
     */
    setupScrollListener() {
        let ticking = false;
        
        const updateActiveOnScroll = () => {
            if (!ticking) {
                requestAnimationFrame(() => {
                    this.updateActiveCategoryOnScroll();
                    ticking = false;
                });
                ticking = true;
            }
        };
        
        window.addEventListener('scroll', updateActiveOnScroll, { passive: true });
    }
    
    /**
     * Update active category based on scroll position
     */
    updateActiveCategoryOnScroll() {
        if (!this.menuData?.categories) return;
        
        const categoryElements = this.menuData.categories
            .filter(category => category.items && category.items.length > 0)
            .map(category => ({
                id: category.id,
                element: document.getElementById(`category-${category.id}`)
            }))
            .filter(item => item.element);
        
        if (categoryElements.length === 0) return;
        
        const scrollPosition = window.scrollY + window.innerHeight * 0.3; // 30% from top
        let activeCategory = null;
        
        for (const category of categoryElements) {
            const rect = category.element.getBoundingClientRect();
            const elementTop = rect.top + window.scrollY;
            
            if (scrollPosition >= elementTop) {
                activeCategory = category.id;
            } else {
                break;
            }
        }
        
        if (activeCategory) {
            this.updateActiveCategory(activeCategory);
            this.scrollActiveCategoryIntoView(activeCategory);
        }
    }
    
    /**
     * Scroll active category button into view in the navigation
     */
    scrollActiveCategoryIntoView(categoryId) {
        const navContainer = this.elements.categoryNav?.querySelector('.category-nav-container');
        const activeBtn = navContainer?.querySelector(`[data-category="${categoryId}"]`);
        
        if (navContainer && activeBtn) {
            const containerRect = navContainer.getBoundingClientRect();
            const btnRect = activeBtn.getBoundingClientRect();
            
            // Check if button is outside the visible area
            if (btnRect.left < containerRect.left || btnRect.right > containerRect.right) {
                activeBtn.scrollIntoView({
                    behavior: 'smooth',
                    block: 'nearest',
                    inline: 'center'
                });
            }
        }
    }
    renderRestaurantInfo() {
        if (!this.menuData?.restaurant) return;
        
        const { restaurant } = this.menuData;
        
        // Update header
        if (this.elements.restaurantName) {
            this.elements.restaurantName.textContent = restaurant.name;
        }
        
        if (this.elements.restaurantTagline) {
            this.elements.restaurantTagline.textContent = restaurant.tagline;
        }
        
        // Update footer
        if (this.elements.restaurantInfo) {
            this.elements.restaurantInfo.innerHTML = `
                <div class="contact-info">
                    <p><strong>${restaurant.name}</strong></p>
                    <p>${restaurant.address}</p>
                    <p>Phone: ${restaurant.phone}</p>
                    <p>Hours: ${restaurant.hours}</p>
                    ${restaurant.social ? `
                        <div class="social-links">
                            ${restaurant.social.website ? `<a href="${restaurant.social.website}" target="_blank" rel="noopener">Website</a>` : ''}
                            ${restaurant.social.instagram ? `<a href="https://instagram.com/${restaurant.social.instagram.replace('@', '')}" target="_blank" rel="noopener">Instagram</a>` : ''}
                            ${restaurant.social.facebook ? `<a href="https://facebook.com/${restaurant.social.facebook}" target="_blank" rel="noopener">Facebook</a>` : ''}
                        </div>
                    ` : ''}
                </div>
            `;
        }
    }
    
    /**
     * Render category navigation
     */
    renderCategories() {
        if (!this.menuData?.categories || !this.elements.categoryNav) return;
        
        const navContainer = this.elements.categoryNav.querySelector('.category-nav-container');
        if (!navContainer) return;
        
        // Filter categories that have items (hide empty categories - Requirement 2.6)
        const categoriesWithItems = this.menuData.categories.filter(category => 
            category.items && category.items.length > 0
        );
        
        if (categoriesWithItems.length === 0) {
            navContainer.innerHTML = '';
            return;
        }
        
        navContainer.innerHTML = categoriesWithItems.map((category, index) => `
            <button 
                class="category-btn" 
                data-category="${category.id}"
                role="tab"
                aria-selected="false"
                aria-controls="category-${category.id}"
                tabindex="${index === 0 ? '0' : '-1'}"
                title="Navigate to ${category.title} section"
            >
                ${category.title}
            </button>
        `).join('');
        
        // Add click handlers for category navigation
        navContainer.addEventListener('click', (e) => {
            if (e.target.classList.contains('category-btn')) {
                const categoryId = e.target.dataset.category;
                this.handleCategoryClick(categoryId);
            }
        });
        
        // Add keyboard navigation for categories
        navContainer.addEventListener('keydown', (e) => {
            this.handleCategoryKeyNavigation(e);
        });
        
        // Set first category as active initially
        if (categoriesWithItems.length > 0) {
            this.updateActiveCategory(categoriesWithItems[0].id);
        }
    }
    
    /**
     * Handle category button click
     */
    handleCategoryClick(categoryId) {
        this.scrollToCategory(categoryId);
        this.updateActiveCategory(categoryId);
        
        // Update focus for accessibility
        const clickedBtn = this.elements.categoryNav.querySelector(`[data-category="${categoryId}"]`);
        if (clickedBtn) {
            this.updateTabIndex(clickedBtn);
        }
    }
    
    /**
     * Handle keyboard navigation for category buttons
     */
    handleCategoryKeyNavigation(e) {
        const categoryBtns = Array.from(this.elements.categoryNav.querySelectorAll('.category-btn'));
        const currentIndex = categoryBtns.findIndex(btn => btn.tabIndex === 0);
        let newIndex = currentIndex;
        
        switch (e.key) {
            case 'ArrowLeft':
            case 'ArrowUp':
                e.preventDefault();
                newIndex = currentIndex > 0 ? currentIndex - 1 : categoryBtns.length - 1;
                break;
            case 'ArrowRight':
            case 'ArrowDown':
                e.preventDefault();
                newIndex = currentIndex < categoryBtns.length - 1 ? currentIndex + 1 : 0;
                break;
            case 'Home':
                e.preventDefault();
                newIndex = 0;
                break;
            case 'End':
                e.preventDefault();
                newIndex = categoryBtns.length - 1;
                break;
            case 'Enter':
            case ' ':
                e.preventDefault();
                const categoryId = categoryBtns[currentIndex].dataset.category;
                this.handleCategoryClick(categoryId);
                return;
            default:
                return;
        }
        
        if (newIndex !== currentIndex) {
            this.updateTabIndex(categoryBtns[newIndex]);
            categoryBtns[newIndex].focus();
        }
    }
    
    /**
     * Update tab index for proper keyboard navigation
     */
    updateTabIndex(activeBtn) {
        const categoryBtns = this.elements.categoryNav.querySelectorAll('.category-btn');
        categoryBtns.forEach(btn => {
            btn.tabIndex = btn === activeBtn ? 0 : -1;
        });
    }
    
    /**
     * Render menu items
     */
    renderMenuItems() {
        if (!this.menuData?.categories || !this.elements.menuContent) return;
        
        const filteredCategories = this.getFilteredCategories();
        
        if (filteredCategories.length === 0) {
            this.elements.menuContent.innerHTML = `
                <div class="no-results">
                    <p>No menu items found matching your criteria.</p>
                    <p>Try adjusting your search or filters.</p>
                </div>
            `;
            return;
        }
        
        this.elements.menuContent.innerHTML = filteredCategories.map(category => `
            <section class="menu-category" id="category-${category.id}">
                <h2 class="category-title">${category.title}</h2>
                ${category.description ? `<p class="category-description">${category.description}</p>` : ''}
                <div class="menu-items">
                    ${category.items.map(item => this.renderMenuItem(item, category.id)).join('')}
                </div>
            </section>
        `).join('');
    }
    
    /**
     * Render individual menu item
     * Requirements: 3.1, 3.2, 10.3
     */
    renderMenuItem(item, categoryId) {
        const priceDisplay = this.formatPrice(item.price);
        const spiceLevel = this.renderSpiceLevel(item.spice || 0);
        const dietaryTags = this.renderDietaryTags(item.tags || []);
        const imageElement = this.renderItemImage(item);
        
        return `
            <article class="menu-item" 
                     data-item-id="${item.id}" 
                     data-category-id="${categoryId}"
                     tabindex="0"
                     role="button"
                     aria-label="View details for ${item.name}. Price: ${priceDisplay}. ${item.description}">
                ${imageElement}
                <div class="item-content">
                    <div class="item-header">
                        <h3 class="item-name">${this.highlightSearchTerm(item.name)}</h3>
                        <span class="item-price">${priceDisplay}</span>
                    </div>
                    <p class="item-description">${this.highlightSearchTerm(item.description)}</p>
                    <div class="item-meta">
                        ${dietaryTags}
                        ${spiceLevel}
                    </div>
                    ${item.featured ? '<div class="featured-badge" aria-label="Featured item">✨ Featured</div>' : ''}
                </div>
            </article>
        `;
    }
    
    /**
     * Render item image with elegant placeholder for missing images
     * Requirement: 10.3
     */
    renderItemImage(item) {
        if (item.image) {
            return `
                <div class="item-image-container">
                    <img src="${item.image}" 
                         alt="${item.name}" 
                         class="item-image"
                         loading="lazy"
                         onload="this.classList.add('loaded')"
                         onerror="this.parentElement.innerHTML='<div class=\\"item-image-placeholder\\"><span class=\\"placeholder-icon\\">🍽️</span><span class=\\"placeholder-text\\">Image not available</span></div>'">
                </div>
            `;
        } else {
            return `
                <div class="item-image-container">
                    <div class="item-image-placeholder">
                        <span class="placeholder-icon">🍽️</span>
                        <span class="placeholder-text">Image not available</span>
                    </div>
                </div>
            `;
        }
    }
    
    /**
     * Format price display with "from" indicator for variants
     * Requirements: 3.1, 3.2
     */
    formatPrice(price) {
        if (typeof price === 'number') {
            return `$${price}`;
        }
        
        if (typeof price === 'object' && price !== null) {
            const prices = Object.entries(price);
            if (prices.length === 1) {
                return `$${prices[0][1]}`;
            }
            
            const minPrice = Math.min(...Object.values(price));
            return `from $${minPrice}`;
        }
        
        return 'Price available upon request';
    }
    
    /**
     * Render dietary tags
     */
    renderDietaryTags(tags) {
        if (!tags || tags.length === 0) return '';
        
        const tagMap = {
            'V': 'Vegetarian',
            'VG': 'Vegan',
            'GF': 'Gluten-Free',
            'N': 'Contains Nuts'
        };
        
        return `
            <div class="item-tags">
                ${tags.map(tag => `
                    <span class="dietary-tag" title="${tagMap[tag] || tag}">${tag}</span>
                `).join('')}
            </div>
        `;
    }
    
    /**
     * Render spice level indicators
     */
    renderSpiceLevel(level) {
        if (level === 0) return '';
        
        return `
            <div class="spice-level" title="Spice level: ${level}/3">
                ${Array.from({ length: 3 }, (_, i) => `
                    <span class="spice-dot ${i < level ? 'active' : ''}"></span>
                `).join('')}
            </div>
        `;
    }
    
    /**
     * Get filtered categories based on search and filters
     */
    getFilteredCategories() {
        if (!this.menuData?.categories) return [];
        
        return this.menuData.categories
            .map(category => ({
                ...category,
                items: category.items.filter(item => this.itemMatchesFilters(item))
            }))
            .filter(category => category.items.length > 0);
    }
    
    /**
     * Check if item matches current filters and search
     */
    itemMatchesFilters(item) {
        // Search filter
        if (this.currentSearchTerm) {
            const searchTerm = this.currentSearchTerm.toLowerCase();
            const nameMatch = item.name.toLowerCase().includes(searchTerm);
            const descriptionMatch = item.description.toLowerCase().includes(searchTerm);
            
            if (!nameMatch && !descriptionMatch) {
                return false;
            }
        }
        
        // Dietary filters
        if (this.currentFilters.size > 0) {
            const itemTags = new Set((item.tags || []).map(tag => tag.toLowerCase()));
            
            for (const filter of this.currentFilters) {
                switch (filter) {
                    case 'vegan':
                        if (!itemTags.has('vg')) return false;
                        break;
                    case 'vegetarian':
                        if (!itemTags.has('v') && !itemTags.has('vg')) return false;
                        break;
                    case 'gluten-free':
                        if (!itemTags.has('gf')) return false;
                        break;
                    case 'spicy':
                        if (!item.spice || item.spice === 0) return false;
                        break;
                }
            }
        }
        
        return true;
    }
    
    /**
     * Handle search input
     */
    handleSearch(searchTerm) {
        this.currentSearchTerm = searchTerm.trim();
        this.renderMenuItems();
    }
    
    /**
     * Handle filter toggle
     */
    handleFilterToggle(filterBtn) {
        const filter = filterBtn.dataset.filter;
        const isPressed = filterBtn.getAttribute('aria-pressed') === 'true';
        
        if (isPressed) {
            this.currentFilters.delete(filter);
            filterBtn.setAttribute('aria-pressed', 'false');
        } else {
            this.currentFilters.add(filter);
            filterBtn.setAttribute('aria-pressed', 'true');
        }
        
        this.updateClearFiltersVisibility();
        this.renderMenuItems();
    }
    
    /**
     * Clear all filters
     */
    clearAllFilters() {
        this.currentFilters.clear();
        this.currentSearchTerm = '';
        
        // Reset UI
        if (this.elements.searchInput) {
            this.elements.searchInput.value = '';
        }
        
        const filterBtns = this.elements.filterContainer.querySelectorAll('.filter-btn');
        filterBtns.forEach(btn => btn.setAttribute('aria-pressed', 'false'));
        
        this.updateClearFiltersVisibility();
        this.renderMenuItems();
    }
    
    /**
     * Update clear filters button visibility
     */
    updateClearFiltersVisibility() {
        if (this.elements.clearFiltersBtn) {
            const hasActiveFilters = this.currentFilters.size > 0 || this.currentSearchTerm;
            this.elements.clearFiltersBtn.style.display = hasActiveFilters ? 'block' : 'none';
        }
    }
    
    /**
     * Highlight search terms in text
     */
    highlightSearchTerm(text) {
        if (!this.currentSearchTerm) return text;
        
        const regex = new RegExp(`(${this.escapeRegExp(this.currentSearchTerm)})`, 'gi');
        return text.replace(regex, '<mark>$1</mark>');
    }
    
    /**
     * Escape special regex characters
     */
    escapeRegExp(string) {
        return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    }
    
    /**
     * Scroll to category section
     */
    scrollToCategory(categoryId) {
        const categoryElement = document.getElementById(`category-${categoryId}`);
        if (categoryElement) {
            // Account for sticky navigation height
            const navHeight = this.elements.categoryNav?.offsetHeight || 0;
            const elementPosition = categoryElement.offsetTop - navHeight - 20; // 20px extra padding
            
            window.scrollTo({
                top: elementPosition,
                behavior: 'smooth'
            });
        }
    }
    
    /**
     * Update active category in navigation
     */
    updateActiveCategory(categoryId) {
        const categoryBtns = this.elements.categoryNav.querySelectorAll('.category-btn');
        categoryBtns.forEach(btn => {
            const isActive = btn.dataset.category === categoryId;
            btn.classList.toggle('active', isActive);
            btn.setAttribute('aria-selected', isActive.toString());
            
            if (isActive) {
                // Announce category change to screen readers
                btn.setAttribute('aria-current', 'true');
            } else {
                btn.removeAttribute('aria-current');
            }
        });
    }
    
    /**
     * Open item modal
     */
    openItemModal(categoryId, itemId) {
        const category = this.menuData.categories.find(cat => cat.id === categoryId);
        const item = category?.items.find(itm => itm.id === itemId);
        
        if (!item) return;
        
        this.elements.modalContent.innerHTML = `
            <h2 id="modal-title">${item.name}</h2>
            <div id="modal-description">
                ${item.image ? `<img src="${item.image}" alt="${item.name}" class="modal-image">` : ''}
                <div class="modal-details">
                    <p class="modal-description">${item.description}</p>
                    <div class="modal-price">${this.formatPrice(item.price)}</div>
                    ${this.renderDietaryTags(item.tags || [])}
                    ${this.renderSpiceLevel(item.spice || 0)}
                    ${item.allergens && item.allergens.length > 0 ? `
                        <div class="allergen-info">
                            <strong>Allergens:</strong> ${item.allergens.join(', ')}
                        </div>
                    ` : ''}
                </div>
            </div>
        `;
        
        this.elements.modalOverlay.classList.add('active');
        this.elements.modalOverlay.setAttribute('aria-hidden', 'false');
        
        // Focus management
        this.elements.modalClose.focus();
    }
    
    /**
     * Close item modal
     */
    closeModal() {
        this.elements.modalOverlay.classList.remove('active');
        this.elements.modalOverlay.setAttribute('aria-hidden', 'true');
    }
    
    /**
     * Show/hide loading state
     */
    showLoading(show) {
        if (this.elements.loadingState) {
            this.elements.loadingState.style.display = show ? 'block' : 'none';
        }
        
        if (this.elements.menuContent && show) {
            this.elements.menuContent.style.display = 'none';
        } else if (this.elements.menuContent) {
            this.elements.menuContent.style.display = 'block';
        }
    }
    
    /**
     * Show error message
     */
    showError(message) {
        if (this.elements.menuContent) {
            this.elements.menuContent.innerHTML = `
                <div class="error-state">
                    <p>${message}</p>
                </div>
            `;
        }
        this.showLoading(false);
    }
    
    /**
     * Debounce utility function
     */
    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }
}

// Initialize the application when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    window.menuSystem = new MenuSystem();
});