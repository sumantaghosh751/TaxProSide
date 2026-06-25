/* ============================================================
   TaxProSide — Main JavaScript
   ============================================================ */

// ── Footer Date & Time (live clock) ────────────────────────
(function initFooterClock() {
    const dateEl = document.getElementById('footerDate');
    const timeEl = document.getElementById('footerTime');
    if (!dateEl || !timeEl) return;

    function padZ(n) { return String(n).padStart(2, '0'); }

    function updateClock() {
        const now = new Date();
        // Date: DD/MM/YYYY
        const day   = padZ(now.getDate());
        const month = padZ(now.getMonth() + 1);
        const year  = now.getFullYear();
        dateEl.textContent = `${day}/${month}/${year}`;

        // Time: hh:mm:ss AM/PM
        let hr   = now.getHours();
        const mn = padZ(now.getMinutes());
        const sc = padZ(now.getSeconds());
        const ampm = hr >= 12 ? 'PM' : 'AM';
        hr = hr % 12 || 12;
        timeEl.textContent = `${padZ(hr)}:${mn}:${sc} ${ampm}`;
    }
    updateClock();
    setInterval(updateClock, 1000);
})();

// ── Mobile Nav Toggle ────────────────────────────────────────
(function initMobileNav() {
    const toggle = document.getElementById('navToggle');
    const menu   = document.getElementById('navMenu');
    if (!toggle || !menu) return;
    toggle.addEventListener('click', () => menu.classList.toggle('open'));
})();

// ── Free Quote Modal ─────────────────────────────────────────
(function initQuoteModal() {
    const modal = document.getElementById('quoteModal');
    const openBtns = document.querySelectorAll('#openQuoteModal');
    const closeBtn = document.getElementById('closeQuoteModal');
    if (!modal) return;

    openBtns.forEach(btn => btn.addEventListener('click', () => modal.classList.add('open')));

    if (closeBtn) closeBtn.addEventListener('click', () => modal.classList.remove('open'));

    // Close on backdrop click
    modal.addEventListener('click', function (e) {
        if (e.target === modal) modal.classList.remove('open');
    });

    // Escape key
    document.addEventListener('keydown', e => {
        if (e.key === 'Escape') modal.classList.remove('open');
    });

    // Quote Form Submit
    const form = document.getElementById('freeQuoteForm');
    const successBox = document.getElementById('quoteSuccess');
    const successMsg = document.getElementById('quoteSuccessMsg');
    const submitBtn  = document.getElementById('submitQuoteBtn');
    if (!form) return;

    form.addEventListener('submit', async function (e) {
        e.preventDefault();
        clearErrors();

        const data = {
            FullName:     document.getElementById('q_FullName').value.trim(),
            Email:        document.getElementById('q_Email').value.trim(),
            Phone:        document.getElementById('q_Phone').value.trim(),
            CompanyName:  document.getElementById('q_CompanyName').value.trim(),
            ServiceType:  document.getElementById('q_ServiceType').value,
            TurnoverRange: document.getElementById('q_TurnoverRange').value,
            Message:      document.getElementById('q_Message').value.trim()
        };

        let isValid = true;
        if (!data.FullName)    { showErr('err_FullName', 'Full name is required.'); isValid = false; }
        if (!data.Email || !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(data.Email)) { showErr('err_Email', 'Valid email required.'); isValid = false; }
        if (!data.Phone)       { showErr('err_Phone', 'Phone number is required.'); isValid = false; }
        if (!data.CompanyName) { showErr('err_CompanyName', 'Company name is required.'); isValid = false; }
        if (!data.ServiceType) { showErr('err_ServiceType', 'Please select a service.'); isValid = false; }
        if (!isValid) return;

        submitBtn.disabled = true;
        submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Submitting...';

        try {
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
            const response = await fetch('/Home/SaveFreeQuote', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token || ''
                },
                body: JSON.stringify(data)
            });

            const result = await response.json();

            if (result.success) {
                form.style.display = 'none';
                if (successBox && successMsg) {
                    successMsg.textContent = result.message;
                    successBox.style.display = 'flex';
                }
                // Auto-close modal after 3 seconds
                setTimeout(() => {
                    modal.classList.remove('open');
                    form.style.display = 'block';
                    successBox.style.display = 'none';
                    form.reset();
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = '<i class="fas fa-paper-plane"></i> Submit Request';
                }, 3500);
            } else {
                alert(result.message || 'Submission failed. Please try again.');
                submitBtn.disabled = false;
                submitBtn.innerHTML = '<i class="fas fa-paper-plane"></i> Submit Request';
            }
        } catch (err) {
            console.error('Quote form error:', err);
            alert('Network error. Please try again.');
            submitBtn.disabled = false;
            submitBtn.innerHTML = '<i class="fas fa-paper-plane"></i> Submit Request';
        }
    });

    function showErr(id, msg) {
        const el = document.getElementById(id);
        if (el) el.textContent = msg;
    }
    function clearErrors() {
        document.querySelectorAll('.err-msg').forEach(el => el.textContent = '');
    }
})();

// ── Scroll Reveal Animation ──────────────────────────────────
(function initScrollReveal() {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('revealed');
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll('.service-card, .product-card, .product-full-card, .value-card, .team-card, .service-detail-card').forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(24px)';
        el.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
        observer.observe(el);
    });

    // Add .revealed style
    const style = document.createElement('style');
    style.textContent = '.revealed { opacity: 1 !important; transform: translateY(0) !important; }';
    document.head.appendChild(style);
})();
