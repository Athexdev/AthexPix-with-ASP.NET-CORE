// Wallpaper Data - Supports database-loaded wallpapers or defaults to static demo wallpapers
const wallpapers = window.dbWallpapers || [
    { id: 2, title: "Misty Mountains", category: "Nature", resolution: "HD", src: "https://images.unsplash.com/photo-1472214103451-9374bd1c798e?auto=format&fit=crop&w=800&q=80" },
    { id: 21, title: "Linux Distro", category: "Linux", resolution: "4K", src: "/uploads/uwp4876369.png" },
    { id: 4, title: "McLaren P1", category: "Cars", resolution: "4K", src: "https://pixelz.cc/wp-content/uploads/2023/11/mclaren-artura-trophy-uhd-4k-wallpaper.jpg" },
    { id: 22, title: "Tux Minimal", category: "Linux", resolution: "4K", src: "/uploads/uwp4876370.png" },
    { id: 5, title: "Minimal Abstract", category: "Minimal", resolution: "4K", src: "https://images.unsplash.com/photo-1494438639946-1ebd1d20bf85?auto=format&fit=crop&w=800&q=80" },
    { id: 23, title: "Arch Linux", category: "Linux", resolution: "4K", src: "/uploads/uwp4876371.png" },
    { id: 6, title: "Deep Space", category: "Space", resolution: "8K", src: "https://images.unsplash.com/photo-1451187580459-43490279c0fa?auto=format&fit=crop&w=800&q=80" },
    { id: 24, title: "Kali Dragon", category: "Linux", resolution: "4K", src: "/uploads/uwp4876372.png" },
    { id: 7, title: "Asta Black-Clover", category: "Anime", resolution: "HD", src: "https://4kwallpapers.com/images/walls/thumbs_2t/22972.jpg" },
    { id: 25, title: "System Code", category: "Linux", resolution: "4K", src: "/uploads/uwp4876373.png" },
    { id: 10, title: "Forest Path", category: "Nature", resolution: "HD", src: "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?auto=format&fit=crop&w=800&q=80" },
    { id: 26, title: "Debian Swirl", category: "Linux", resolution: "4K", src: "/uploads/uwp4876374.png" },
    { id: 11, title: "JDM Legend", category: "Cars", resolution: "4K", src: "https://images.unsplash.com/photo-1568605117036-5fe5e7bab0b7?auto=format&fit=crop&w=800&q=80" },
    { id: 27, title: "Ubuntu Splash", category: "Linux", resolution: "4K", src: "/uploads/uwp4876375.png" },
    { id: 13, title: "Clean Desk", category: "Minimal", resolution: "4K", src: "https://images.unsplash.com/photo-1499951360447-b19be8fe80f5?auto=format&fit=crop&w=800&q=80" },
    { id: 28, title: "Fedora Blue", category: "Linux", resolution: "4K", src: "/uploads/uwp4876376.png" },
    { id: 14, title: "Nebula", category: "Space", resolution: "4K", src: "https://images.unsplash.com/photo-1462331940025-496dfbfc7564?auto=format&fit=crop&w=800&q=80" },
    { id: 29, title: "Linux Mint", category: "Linux", resolution: "4K", src: "/uploads/uwp4876377.png" },
    { id: 17, title: "Winter Snow", category: "Nature", resolution: "4K", src: "https://images.unsplash.com/photo-1478131143081-80f7f84ca84d?auto=format&fit=crop&w=800&q=80" },
    { id: 30, title: "Luffy One-Piece", category: "Anime", resolution: "HD", src: "https://4kwallpapers.com/images/walls/thumbs_2t/22500.jpg" },
    { id: 18, title: "Ferrari", category: "Cars", resolution: "HD", src: "https://images.unsplash.com/photo-1592198084033-aade902d1aae?auto=format&fit=crop&w=800&q=80" },
    { id: 31, title: "Sung JinWoo", category: "Anime", resolution: "HD", src: "https://4kwallpapers.com/images/walls/thumbs/19518.png" },
    { id: 20, title: "White Space", category: "Minimal", resolution: "4K", src: "https://images.unsplash.com/photo-1512314889357-e157c22f938d?auto=format&fit=crop&w=800&q=80" }
];

// State
let currentCategory = 'all';
let searchQuery = '';
let likedWallpapers = JSON.parse(localStorage.getItem('athexpix_likes')) || [];

// DOM Elements
const galleryGrid = document.getElementById('wallpaperGrid');
const filterBtns = document.querySelectorAll('.filter-btn');
const searchInput = document.getElementById('searchInput');
const loadingSpinner = document.getElementById('loading');
const noResults = document.getElementById('noResults');

const modal = document.getElementById('imageModal');
const modalImage = document.getElementById('modalImage');
const modalTitle = document.getElementById('modalTitle');
const modalCategory = document.getElementById('modalCategory');
const modalResolution = document.getElementById('modalResolution');
const modalLikeBtn = document.getElementById('modalLikeBtn');
const modalDownloadBtn = document.getElementById('modalDownloadBtn');
const closeModal = document.querySelector('.close-modal');

// Initial Render
document.addEventListener('DOMContentLoaded', () => {
    if (galleryGrid) {
        renderWallpapers();
        setupEventListeners();
    }
    setupAlerts();
    setupAdminUploadPreview();
});

// Render Function
function renderWallpapers() {
    if (!galleryGrid) return;
    
    // Show Loading
    galleryGrid.innerHTML = '';
    loadingSpinner.classList.remove('hidden');
    noResults.classList.add('hidden');

    // Filter Data
    let filteredData = wallpapers.filter(item => {
        const matchesCategory = currentCategory === 'all' || item.category.toLowerCase() === currentCategory.toLowerCase();
        const matchesSearch = item.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
            item.category.toLowerCase().includes(searchQuery.toLowerCase());
        return matchesCategory && matchesSearch;
    });

    // Simulate Network Delay for smooth feel
    setTimeout(() => {
        loadingSpinner.classList.add('hidden');

        if (filteredData.length === 0) {
            noResults.classList.remove('hidden');
            return;
        }

        filteredData.forEach(wallpaper => {
            const card = document.createElement('div');
            card.className = 'card animate-up';
            
            // Handle correct sizing or unsplash queries
            const finalSrc = wallpaper.src;
            
            card.innerHTML = `
                <img src="${finalSrc}" alt="${wallpaper.title}" loading="lazy">
                <div class="card-overlay">
                    <div class="card-info">
                        <h3>${wallpaper.title}</h3>
                        <p>${wallpaper.category} • ${wallpaper.resolution}</p>
                    </div>
                    <div class="card-actions">
                        <button class="card-btn download-btn" onclick="downloadWallpaper('${finalSrc}')">
                            <i class="fa-solid fa-download"></i>
                        </button>
                        <button class="card-btn like-btn ${isLiked(wallpaper.id) ? 'liked' : ''}" onclick="toggleLike(${wallpaper.id}, this)">
                            <i class="${isLiked(wallpaper.id) ? 'fa-solid' : 'fa-regular'} fa-heart"></i>
                        </button>
                    </div>
                </div>
            `;

            // Open Modal on click (excluding buttons)
            card.addEventListener('click', (e) => {
                if (!e.target.closest('button')) {
                    openModal(wallpaper);
                }
            });

            galleryGrid.appendChild(card);
        });
    }, 400); // 400ms delay
}

// Event Listeners
function setupEventListeners() {
    // Category Filters
    filterBtns.forEach(btn => {
        btn.addEventListener('click', (e) => {
            // Check if we are on index page
            if (galleryGrid) {
                e.preventDefault();
                // Update Active Class
                filterBtns.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');

                // Update State
                currentCategory = btn.dataset.category;
                renderWallpapers();
            }
        });
    });

    // Search
    if (searchInput) {
        searchInput.addEventListener('input', (e) => {
            searchQuery = e.target.value.trim();
            renderWallpapers();
        });
    }

    // Modal Close
    if (closeModal) {
        closeModal.addEventListener('click', () => {
            modal.classList.remove('show');
        });
    }

    // Close Modal on Outside Click
    window.addEventListener('click', (e) => {
        if (e.target == modal) {
            modal.classList.remove('show');
        }
    });

    // Smooth Scroll for "Explore" button
    window.scrollToGallery = function () {
        const galleryEl = document.getElementById('gallery');
        if (galleryEl) {
            galleryEl.scrollIntoView({ behavior: 'smooth' });
        }
    }
}

// Modal Logic
let currentModalId = null;

function openModal(wallpaper) {
    if (!modal) return;
    
    // Higher res for preview if Unsplash, otherwise use the path directly
    const highResSrc = wallpaper.src.includes('unsplash.com') 
        ? wallpaper.src.replace('&w=800', '&w=1600') 
        : wallpaper.src;
        
    modalImage.src = highResSrc;
    modalTitle.textContent = wallpaper.title;
    modalCategory.textContent = wallpaper.category;
    modalResolution.textContent = wallpaper.resolution;

    // Update Like Button in Modal
    currentModalId = wallpaper.id;
    updateModalLikeBtn(wallpaper.id);

    // Update Download Button
    modalDownloadBtn.onclick = () => downloadWallpaper(wallpaper.src);

    modal.classList.add('show');
}

// Like Feature
function isLiked(id) {
    return likedWallpapers.includes(id);
}

function toggleLike(id, btnElement) {
    if (likedWallpapers.includes(id)) {
        likedWallpapers = likedWallpapers.filter(itemId => itemId !== id);
        if (btnElement) {
            btnElement.classList.remove('liked');
            btnElement.querySelector('i').classList.replace('fa-solid', 'fa-regular');
        }
    } else {
        likedWallpapers.push(id);
        if (btnElement) {
            btnElement.classList.add('liked');
            btnElement.querySelector('i').classList.replace('fa-regular', 'fa-solid');
        }
    }

    // Save to LocalStorage
    localStorage.setItem('athexpix_likes', JSON.stringify(likedWallpapers));

    // If modal is open, update its button too
    if (modal && modal.classList.contains('show') && currentModalId === id) {
        updateModalLikeBtn(id);
    }
}

// Like Button in Modal
if (modalLikeBtn) {
    modalLikeBtn.addEventListener('click', () => {
        if (currentModalId) {
            toggleLike(currentModalId, null);
            updateModalLikeBtn(currentModalId);
            // Refresh grid icons if visible
            renderWallpapers();
        }
    });
}

function updateModalLikeBtn(id) {
    if (!modalLikeBtn) return;
    if (isLiked(id)) {
        modalLikeBtn.classList.add('liked');
        modalLikeBtn.querySelector('i').classList.replace('fa-regular', 'fa-solid');
    } else {
        modalLikeBtn.classList.remove('liked');
        modalLikeBtn.querySelector('i').classList.replace('fa-solid', 'fa-regular');
    }
}

// Download Feature
window.downloadWallpaper = function (url) {
    // 1. Try to fetch as Blob for a direct download (works for local files and CORS-friendly images)
    fetch(url)
        .then(response => {
            if (!response.ok) throw new Error('Network response was not ok');
            return response.blob();
        })
        .then(blob => {
            const blobUrl = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = blobUrl;
            
            // Extract filename or give standard name
            let filename = url.split('/').pop().split('?')[0] || 'wallpaper';
            if (!filename.includes('.')) {
                filename += '.png'; // default fallback extension
            }
            
            link.download = filename;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            window.URL.revokeObjectURL(blobUrl);
        })
        .catch(err => {
            // 2. Fallback: If blocked by cross-origin CORS rules, open in new tab so user can right-click & save
            const link = document.createElement('a');
            link.href = url;
            link.target = '_blank';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        });
}
// Custom Alert Auto-Dismiss
function setupAlerts() {
    const alerts = document.querySelectorAll('.custom-alert');
    alerts.forEach(alert => {
        // Auto dismiss after 4 seconds
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transform = 'translateX(50px)';
            alert.style.transition = 'all 0.5s ease';
            setTimeout(() => {
                alert.remove();
            }, 500);
        }, 4000);

        // Click to dismiss
        alert.addEventListener('click', () => {
            alert.remove();
        });
    });
}

// File Upload Image Preview
function setupAdminUploadPreview() {
    const fileInput = document.getElementById('wallpaperFile');
    const uploadPreview = document.getElementById('uploadPreview');
    const uploadPlaceholder = document.getElementById('uploadPlaceholder');

    if (fileInput && uploadPreview) {
        fileInput.addEventListener('change', function() {
            const file = this.files[0];
            if (file) {
                const reader = new FileReader();
                reader.addEventListener('load', function() {
                    uploadPreview.src = this.result;
                    uploadPreview.classList.remove('hidden');
                    if (uploadPlaceholder) {
                        uploadPlaceholder.classList.add('hidden');
                    }
                });
                reader.readAsDataURL(file);
            }
        });
    }
}

// Toggle Password Visibility Helper
window.togglePasswordVisibility = function (inputId, btnElement) {
    const input = document.getElementById(inputId);
    if (!input) return;
    const icon = btnElement.querySelector('i');
    if (input.type === 'password') {
        input.type = 'text';
        if (icon) {
            icon.classList.replace('fa-eye', 'fa-eye-slash');
        }
    } else {
        input.type = 'password';
        if (icon) {
            icon.classList.replace('fa-eye-slash', 'fa-eye');
        }
    }
};

