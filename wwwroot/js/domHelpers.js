// Small DOM helpers for Blazor components (loaded with dynamic import()).

/** Scroll an element into view inside its scroll container without moving keyboard focus. */
export function scrollIntoView(element) {
    element?.scrollIntoView?.({ block: 'nearest', inline: 'nearest' });
}
