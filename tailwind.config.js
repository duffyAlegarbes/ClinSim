// Tailwind CSS v3 build config (Phase 18: replaces the CDN script). Build with:
//   npx --yes tailwindcss@3.4.19 -c tailwind.config.js -i Styles/tailwind.css -o wwwroot/css/tailwind.css --minify
// Rebuild after adding classes to Razor, C# or JS files; CI rebuilds it before publishing.
/** @type {import('tailwindcss').Config} */
module.exports = {
    content: [
        './Pages/**/*.razor',
        './Components/**/*.razor',
        './Components/**/*.cs',
        './Layout/**/*.razor',
        './App.razor',
        './Services/**/*.cs',
        './Models/**/*.cs',
        './wwwroot/index.html',
        './wwwroot/js/*.js',
        './wwwroot/js/viewer/*.js',
    ],
    theme: {
        extend: {
            colors: {
                archealth: {
                    teal: '#133E36',
                    tealCard: '#18473E',
                    tealMuted: '#A7C4BD',
                    mint: '#34D399',
                },
                studio: {
                    bg: '#F8FAFC',
                    surface: '#FFFFFF',
                    border: '#E8EDF2',
                    dark: '#0F172A',
                    muted: '#64748B',
                    blue: '#1E60F2',
                    cyan: '#00C2CB',
                    orbit: '#38BDF8',
                },
            },
            fontFamily: {
                sans: ['"Plus Jakarta Sans"', 'system-ui', 'sans-serif'],
                mono: ['"JetBrains Mono"', 'monospace'],
            },
            // Design scales (Phase 16). Spacing is Tailwind's 4 px scale; text uses Tailwind's
            // sizes plus "caption" (11 px) for labels; corners use lg/xl/2xl plus card and panel.
            fontSize: {
                caption: ['11px', { lineHeight: '16px' }],
            },
            borderRadius: {
                card: '24px',
                panel: '32px',
            },
            boxShadow: {
                soft: '0 8px 30px -4px rgba(0, 0, 0, 0.04), 0 2px 6px -1px rgba(0, 0, 0, 0.02)',
                floating: '0 20px 40px -8px rgba(30, 96, 242, 0.15)',
            },
        },
    },
    plugins: [],
};
