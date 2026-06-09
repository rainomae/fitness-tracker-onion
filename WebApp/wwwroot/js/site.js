// =============================================================================
// FITNESS & NUTRITION TRACKER — SITE JS
// =============================================================================

// ---------------------------------------------------------------------------
// 1. SIDEBAR TOGGLE (mobile)
// ---------------------------------------------------------------------------
(function () {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    const toggle = document.getElementById('menuToggle');

    if (!sidebar || !toggle) return;

    function openSidebar() {
        sidebar.classList.add('open');
        if (overlay) overlay.classList.add('show');
        document.body.style.overflow = 'hidden';
    }

    function closeSidebar() {
        sidebar.classList.remove('open');
        if (overlay) overlay.classList.remove('show');
        document.body.style.overflow = '';
    }

    toggle.addEventListener('click', function () {
        sidebar.classList.contains('open') ? closeSidebar() : openSidebar();
    });

    if (overlay) overlay.addEventListener('click', closeSidebar);

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && sidebar.classList.contains('open')) closeSidebar();
    });

    window.addEventListener('resize', function () {
        if (window.innerWidth >= 992 && sidebar.classList.contains('open')) closeSidebar();
    });
})();

// ---------------------------------------------------------------------------
// 2. TOAST NOTIFICATION SYSTEM
// ---------------------------------------------------------------------------
window.FT = window.FT || {};

(function () {
    // Create toast container
    let container = document.querySelector('.ft-toast-container');
    if (!container) {
        container = document.createElement('div');
        container.className = 'ft-toast-container';
        document.body.appendChild(container);
    }

    const icons = {
        success: '<svg class="ft-toast-icon success" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><path d="m9 11 3 3L22 4"/></svg>',
        error: '<svg class="ft-toast-icon error" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="m15 9-6 6"/><path d="m9 9 6 6"/></svg>',
        warning: '<svg class="ft-toast-icon warning" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3"/><path d="M12 9v4"/><path d="M12 17h.01"/></svg>',
        info: '<svg class="ft-toast-icon info" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 16v-4"/><path d="M12 8h.01"/></svg>'
    };

    /**
     * Show a toast notification
     * @param {string} message
     * @param {string} type - 'success'|'error'|'warning'|'info'
     * @param {object} opts - { duration, undoCallback, undoLabel }
     */
    FT.toast = function (message, type, opts) {
        type = type || 'success';
        opts = opts || {};
        var duration = opts.duration || 4000;

        var toast = document.createElement('div');
        toast.className = 'ft-toast' + (type !== 'success' ? ' ft-toast-' + type : '');

        var html = (icons[type] || icons.info) +
            '<span class="ft-toast-msg">' + message + '</span>';

        if (opts.undoCallback) {
            html += '<button class="ft-toast-undo">' + (opts.undoLabel || 'Undo') + '</button>';
        }
        html += '<button class="ft-toast-close">&times;</button>';

        toast.innerHTML = html;
        container.appendChild(toast);

        var timer = setTimeout(function () { removeToast(toast); }, duration);

        toast.querySelector('.ft-toast-close').addEventListener('click', function () {
            clearTimeout(timer);
            removeToast(toast);
        });

        if (opts.undoCallback) {
            toast.querySelector('.ft-toast-undo').addEventListener('click', function () {
                clearTimeout(timer);
                opts.undoCallback();
                removeToast(toast);
            });
        }
    };

    function removeToast(el) {
        el.classList.add('removing');
        setTimeout(function () { el.remove(); }, 200);
    }

    // Check for server-side toast message (set via TempData)
    var serverToast = document.querySelector('meta[name="ft-toast"]');
    if (serverToast) {
        FT.toast(serverToast.content, serverToast.getAttribute('data-type') || 'success');
    }
})();

// ---------------------------------------------------------------------------
// 3. STYLED CONFIRMATION MODAL (replaces browser confirm())
// ---------------------------------------------------------------------------
(function () {
    /**
     * Show a styled confirmation modal
     * @param {string} title
     * @param {string} message
     * @param {object} opts - { confirmText, cancelText, danger }
     * @returns {Promise<boolean>}
     */
    FT.confirm = function (title, message, opts) {
        opts = opts || {};
        return new Promise(function (resolve) {
            var overlay = document.createElement('div');
            overlay.className = 'ft-modal-overlay';

            var iconType = opts.danger ? 'danger' : 'warning';
            var iconSvg = opts.danger
                ? '<svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 6h18"/><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/></svg>'
                : '<svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3"/><path d="M12 9v4"/><path d="M12 17h.01"/></svg>';

            overlay.innerHTML =
                '<div class="ft-modal">' +
                    '<div class="ft-modal-icon ' + iconType + '">' + iconSvg + '</div>' +
                    '<h4>' + title + '</h4>' +
                    '<p>' + message + '</p>' +
                    '<div class="ft-modal-actions">' +
                        '<button class="btn btn-outline-secondary ft-modal-cancel">' + (opts.cancelText || 'Cancel') + '</button>' +
                        '<button class="btn ' + (opts.danger ? 'btn-outline-danger' : 'btn-primary') + ' ft-modal-confirm">' + (opts.confirmText || 'Confirm') + '</button>' +
                    '</div>' +
                '</div>';

            document.body.appendChild(overlay);

            function close(result) {
                overlay.remove();
                resolve(result);
            }

            overlay.querySelector('.ft-modal-cancel').addEventListener('click', function () { close(false); });
            overlay.querySelector('.ft-modal-confirm').addEventListener('click', function () { close(true); });
            overlay.addEventListener('click', function (e) { if (e.target === overlay) close(false); });

            document.addEventListener('keydown', function handler(e) {
                if (e.key === 'Escape') {
                    document.removeEventListener('keydown', handler);
                    close(false);
                }
            });

            // Focus confirm button
            overlay.querySelector('.ft-modal-confirm').focus();
        });
    };
})();

// ---------------------------------------------------------------------------
// 4. INLINE FORM VALIDATION
// ---------------------------------------------------------------------------
(function () {
    document.querySelectorAll('form[data-validate]').forEach(function (form) {
        form.querySelectorAll('[required], [data-min], [data-max]').forEach(function (input) {
            input.addEventListener('blur', function () { validateField(input); });
            input.addEventListener('input', function () {
                if (input.classList.contains('is-invalid')) validateField(input);
            });
        });

        form.addEventListener('submit', function (e) {
            var valid = true;
            form.querySelectorAll('[required], [data-min], [data-max]').forEach(function (input) {
                if (!validateField(input)) valid = false;
            });
            if (!valid) e.preventDefault();
        });
    });

    function validateField(input) {
        var errorEl = input.parentElement.querySelector('.ft-field-error');
        var value = input.value.trim();
        var msg = '';

        if (input.hasAttribute('required') && !value) {
            msg = 'This field is required';
        } else if (input.type === 'number' || input.type === 'range') {
            var num = parseFloat(value);
            if (input.dataset.min && num < parseFloat(input.dataset.min)) {
                msg = 'Minimum value is ' + input.dataset.min;
            }
            if (input.dataset.max && num > parseFloat(input.dataset.max)) {
                msg = 'Maximum value is ' + input.dataset.max;
            }
        } else if (input.type === 'date') {
            // Check end date > start date
            var partner = input.dataset.after;
            if (partner) {
                var startInput = input.form.querySelector('[name="' + partner + '"]');
                if (startInput && startInput.value && value && value < startInput.value) {
                    msg = 'Must be after ' + partner.replace(/([A-Z])/g, ' $1').toLowerCase().trim();
                }
            }
        }

        if (msg) {
            input.classList.add('is-invalid');
            input.classList.remove('is-valid');
            if (errorEl) { errorEl.textContent = msg; errorEl.classList.add('show'); }
            return false;
        } else {
            input.classList.remove('is-invalid');
            if (value) input.classList.add('is-valid');
            if (errorEl) errorEl.classList.remove('show');
            return true;
        }
    }
})();

// ---------------------------------------------------------------------------
// 5. TAB STATE PRESERVATION (already done via asp-route-tab, this ensures
//    browser back/forward works and active tab syncs with URL)
// ---------------------------------------------------------------------------
(function () {
    var params = new URLSearchParams(window.location.search);
    var tab = params.get('tab');
    if (tab) {
        document.querySelectorAll('.nav-tabs .nav-link').forEach(function (link) {
            var href = link.getAttribute('href') || '';
            if (href.indexOf('tab=' + tab) !== -1) {
                link.classList.add('active');
            }
        });
    }
})();

// ---------------------------------------------------------------------------
// 6. KEYBOARD SHORTCUTS
// ---------------------------------------------------------------------------
(function () {
    document.addEventListener('keydown', function (e) {
        // Don't trigger when typing in inputs
        var tag = (e.target.tagName || '').toLowerCase();
        if (tag === 'input' || tag === 'textarea' || tag === 'select' || e.target.isContentEditable) return;

        // N = New entry (context-sensitive)
        if (e.key === 'n' && !e.ctrlKey && !e.metaKey && !e.altKey) {
            var newBtn = document.querySelector('.ft-page-header .btn-dark[href]') ||
                         document.querySelector('.ft-page-header a.btn-dark');
            if (newBtn) { e.preventDefault(); newBtn.click(); }
        }

        // G then D = Go to Dashboard
        if (e.key === 'g' && !e.ctrlKey && !e.metaKey) {
            FT._pendingG = true;
            setTimeout(function () { FT._pendingG = false; }, 500);
            return;
        }

        if (FT._pendingG) {
            FT._pendingG = false;
            var routes = {
                'd': '/', 'w': '/Workouts', 'u': '/Nutrition',
                'h': '/Health', 'o': '/Goals', 'c': '/Coaches'
            };
            if (routes[e.key]) { e.preventDefault(); window.location.href = routes[e.key]; }
        }

        // ? = Show shortcuts help
        if (e.key === '?' && !e.ctrlKey && !e.metaKey) {
            e.preventDefault();
            FT.confirm('Keyboard Shortcuts', [
                '<div style="text-align:left;font-size:.8125rem;line-height:2">',
                '<b>N</b> — New entry (workout/meal/health/goal)<br>',
                '<b>G then D</b> — Dashboard<br>',
                '<b>G then W</b> — Workouts<br>',
                '<b>G then U</b> — Nutrition<br>',
                '<b>G then H</b> — Health<br>',
                '<b>G then O</b> — Goals<br>',
                '<b>G then C</b> — Coaches<br>',
                '<b>Esc</b> — Close modals<br>',
                '<b>?</b> — This help</div>'
            ].join(''), { confirmText: 'Got it', cancelText: 'Close' });
        }
    });
})();

// ---------------------------------------------------------------------------
// 7. DEFAULT DATE FILTERS TO LAST 7 DAYS
// ---------------------------------------------------------------------------
(function () {
    document.querySelectorAll('input[type="date"][name="dateFrom"]').forEach(function (input) {
        if (!input.value && !new URLSearchParams(window.location.search).has('dateFrom')) {
            var d = new Date();
            d.setDate(d.getDate() - 7);
            input.value = d.toISOString().split('T')[0];
        }
    });
})();

// ---------------------------------------------------------------------------
// 8. UPGRADE DELETE BUTTONS to use styled confirm modal
// ---------------------------------------------------------------------------
(function () {
    // Replace all onclick="return confirm(...)" with styled modals
    document.querySelectorAll('[onclick*="confirm"]').forEach(function (el) {
        el.removeAttribute('onclick');
        el.addEventListener('click', async function (e) {
            e.preventDefault();
            e.stopPropagation();
            var confirmed = await FT.confirm(
                'Delete this item?',
                'This action cannot be undone.',
                { danger: true, confirmText: 'Delete', cancelText: 'Keep' }
            );
            if (confirmed) {
                // If it's a form submit button, submit the form
                if (el.type === 'submit' && el.form) {
                    el.form.submit();
                }
            }
        });
    });

    // Upgrade fetch-based delete buttons (workout/meal)
    document.querySelectorAll('.delete-workout-btn, .delete-meal-btn').forEach(function (btn) {
        // Remove existing click handlers by cloning
        var newBtn = btn.cloneNode(true);
        btn.parentNode.replaceChild(newBtn, btn);

        newBtn.addEventListener('click', async function (e) {
            e.stopPropagation();
            e.preventDefault();

            var confirmed = await FT.confirm(
                'Delete this entry?',
                'This action cannot be undone.',
                { danger: true, confirmText: 'Delete', cancelText: 'Keep' }
            );
            if (!confirmed) return;

            var id = newBtn.dataset.id;
            var isWorkout = newBtn.classList.contains('delete-workout-btn');
            var url = isWorkout
                ? '/Workouts/DeleteWorkoutEntry?id=' + id
                : '/Nutrition/DeleteMealEntry?id=' + id;

            var res = await fetch(url, { method: 'POST', credentials: 'same-origin' });
            if (res.ok) {
                FT.toast(isWorkout ? 'Workout deleted' : 'Meal deleted', 'success');
                // Animate row removal
                var row = newBtn.closest('.list-group-item');
                if (row) {
                    row.style.transition = 'opacity .3s, transform .3s';
                    row.style.opacity = '0';
                    row.style.transform = 'translateX(20px)';
                    setTimeout(function () { row.remove(); }, 300);
                }
            } else {
                FT.toast('Error deleting entry', 'error');
            }
        });
    });
})();

// ---------------------------------------------------------------------------
// 9. EXPANDABLE SECTIONS (shared handler for workout/meal)
// ---------------------------------------------------------------------------
(function () {
    document.querySelectorAll('.workout-expandable, .meal-expandable').forEach(function (el) {
        var header = el.querySelector('.workout-header, .meal-header');
        if (!header) return;
        header.addEventListener('click', function () {
            var details = el.querySelector('.workout-details, .meal-details');
            var icon = el.querySelector('.expand-icon');
            if (!details) return;
            var isOpen = details.style.display !== 'none';
            details.style.display = isOpen ? 'none' : 'block';
            if (icon) icon.style.transform = isOpen ? '' : 'rotate(90deg)';
        });
    });
})();

// ---------------------------------------------------------------------------
// 10. GOAL PROGRESS SLIDER SYNC
// ---------------------------------------------------------------------------
(function () {
    document.querySelectorAll('.ft-goal-slider').forEach(function (slider) {
        var form = slider.closest('form');
        var numberInput = form.querySelector('input[name="currentAmount"]');
        var display = form.querySelector('.ft-range-value');

        function sync() {
            if (numberInput) numberInput.value = slider.value;
            if (display) display.textContent = slider.value;
        }

        slider.addEventListener('input', sync);
        slider.addEventListener('change', sync);
        form.addEventListener('submit', sync);
    });
})();
