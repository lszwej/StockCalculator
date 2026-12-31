(() => {
    'use strict';

    const cookieLifetimeInSeconds = 365 * 24 * 60 * 60;
    const menuSelector = '.language-menu';

    const openMenu = () => document.querySelector(`${menuSelector}[open]`);

    const closeMenu = ({ restoreFocus }) => {
        const menu = openMenu();
        if (!menu) {
            return;
        }

        menu.open = false;
        if (restoreFocus) {
            menu.querySelector('summary').focus();
        }
    };

    const closeWhenOutsideMenu = ({ target }) => {
        if (!openMenu()?.contains(target)) {
            closeMenu({ restoreFocus: false });
        }
    };

    const applyLanguage = (language, cookieName, cookieValue) => {
        const secureAttribute = location.protocol === 'https:' ? '; secure' : '';
        document.cookie = `${cookieName}=${encodeURIComponent(cookieValue)}; path=/; max-age=${cookieLifetimeInSeconds}; samesite=lax${secureAttribute}`;
        document.documentElement.lang = language;
        closeMenu({ restoreFocus: true });
    };

    document.addEventListener('click', closeWhenOutsideMenu);
    document.addEventListener('focusin', closeWhenOutsideMenu);
    document.addEventListener('keydown', ({ key }) => {
        if (key === 'Escape') {
            closeMenu({ restoreFocus: true });
        }
    });

    window.stockCalculator = Object.freeze({ applyLanguage });
})();
