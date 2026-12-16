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
