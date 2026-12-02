// Gestión de tema (light | dark | null = sistema) y almacenamiento de sesión para Memorias
window.memoriasTheme = (function () {
    const STORAGE_KEY = "memorias_theme";
    const mediaQuery = window.matchMedia("(prefers-color-scheme: dark)");
    let currentPreference = null;

    function resolveAndApply(pref) {
        currentPreference = pref === "light" || pref === "dark" ? pref : null;
        const shouldBeDark =
            currentPreference === "dark" ||
            (currentPreference === null && mediaQuery.matches);
        document.documentElement.classList.toggle("dark", shouldBeDark);
    }

    function apply(pref) {
        resolveAndApply(pref);
        try {
            if (currentPreference === null) {
                localStorage.removeItem(STORAGE_KEY);
            } else {
                localStorage.setItem(STORAGE_KEY, currentPreference);
            }
        } catch {
            // Ignorar si localStorage no está disponible
        }
    }

    function initFromStorage() {
        try {
            const saved = localStorage.getItem(STORAGE_KEY);
            resolveAndApply(saved);
        } catch {
            resolveAndApply(null);
        }
    }

    mediaQuery.addEventListener("change", function () {
        if (currentPreference === null) {
            resolveAndApply(null);
        }
    });

    // Aplicar tema inicial inmediatamente para evitar parpadeo
    initFromStorage();

    return {
        apply: apply,
        getStored: function () {
            try {
                return localStorage.getItem(STORAGE_KEY);
            } catch {
                return null;
            }
        }
    };
})();

window.memoriasStorage = {
    get: function (key) {
        try {
            return localStorage.getItem(key);
        } catch {
            return null;
        }
    },
    set: function (key, value) {
        try {
            localStorage.setItem(key, value);
        } catch {
            // Ignorar si localStorage no está disponible
        }
    },
    remove: function (key) {
        try {
            localStorage.removeItem(key);
        } catch {
            // Ignorar si localStorage no está disponible
        }
    }
};
