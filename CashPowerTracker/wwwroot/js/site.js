// Cash Power Tracker: small helpers used on every page (no extra libraries).

// Section links (How it works, Features, FAQ). On phones the menu is closed first,
// then the page scrolls, so the section lands at the top of the screen.
document.querySelectorAll('.nav-section-link').forEach(function (link) {
    link.addEventListener('click', function (event) {
        var menu = document.getElementById('mainMenu');
        var target = document.getElementById(link.hash.substring(1));
        if (!target || link.pathname !== window.location.pathname) {
            return; // another page: let the browser go to the home page section
        }
        event.preventDefault();
        var go = function () {
            target.scrollIntoView({ behavior: 'smooth' });
            history.replaceState(null, '', link.hash);
        };
        if (menu && menu.classList.contains('show')) {
            menu.addEventListener('hidden.bs.collapse', go, { once: true });
            bootstrap.Collapse.getOrCreateInstance(menu).hide();
        } else {
            go();
        }
    });
});

// Success messages fade out by themselves after 5 seconds.
document.querySelectorAll('.alert.auto-hide').forEach(function (alert) {
    setTimeout(function () {
        bootstrap.Alert.getOrCreateInstance(alert).close();
    }, 5000);
});

// "Saving…" indicator: when a form is sent, its submit button shows a spinner
// and is disabled, so the form cannot be sent twice by accident.
document.querySelectorAll('form').forEach(function (form) {
    form.addEventListener('submit', function () {
        // If the form has errors (jQuery validation), do nothing: it will not be sent.
        if (window.jQuery && jQuery.fn.valid && jQuery(form).data('validator') && !jQuery(form).valid()) {
            return;
        }
        var button = form.querySelector('button[type="submit"]');
        if (!button || button.disabled) {
            return;
        }
        var text = button.getAttribute('data-loading-text') || 'Saving…';
        // Disable on the next tick so the button's own name/value is still sent with the form.
        setTimeout(function () {
            button.setAttribute('data-original-html', button.innerHTML);
            button.disabled = true;
            button.innerHTML = '<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>' + text;
        }, 0);
    });
});

// When the browser restores a page from its back/forward cache, re-enable the buttons.
window.addEventListener('pageshow', function (event) {
    if (event.persisted) {
        document.querySelectorAll('button[data-original-html]').forEach(function (button) {
            button.innerHTML = button.getAttribute('data-original-html');
            button.removeAttribute('data-original-html');
            button.disabled = false;
        });
    }
});

// Lists that reload as soon as an option is picked (e.g. "Sort by" on phones).
document.querySelectorAll('select[data-auto-submit]').forEach(function (select) {
    select.addEventListener('change', function () {
        select.form.submit();
    });
});
