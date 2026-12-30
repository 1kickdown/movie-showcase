import { state } from './state.js';
import { getMovies } from './api.js';
import { createDetails, element } from './details.js';

const batchSize = 20;

export function createGallery(grid, sentinel, showError) {
    let page = 0;
    let loading = false;
    let request = new AbortController();
    const observer = new IntersectionObserver(entries => {
        if (entries[0].isIntersecting) {
            loadMore();
        }
    }, { rootMargin: '600px' });

    function watch() {
        observer.unobserve(sentinel);
        observer.observe(sentinel);
    }

    async function loadMore() {
        if (loading) {
            return;
        }

        loading = true;
        const { signal } = request;

        try {
            const movies = await getMovies(state, page + 1, batchSize, signal);
            page++;
            grid.append(...movies.map(createCard));
            showError(false);
            loading = false;
            watch();
        } catch (error) {
            if (error.name !== 'AbortError') {
                loading = false;
                showError(true);
            }
        }
    }

    return {
        reset() {
            request.abort();
            request = new AbortController();
            page = 0;
            loading = false;
            grid.replaceChildren();
            window.scrollTo(0, 0);
            watch();
        },
    };
}

function createCard(movie) {
    const card = element('article', 'card');
    const body = element('div', 'card-body');
    const content = element('div', '');
    const button = element('button', 'btn btn-sm btn-outline-primary', 'Details');
    button.type = 'button';

    button.addEventListener('click', () => {
        const open = card.classList.toggle('open');
        button.textContent = open ? 'Close' : 'Details';
        content.replaceChildren(...(open ? [createDetails(movie)] : createSummary(movie)));
    });

    content.append(...createSummary(movie));
    body.append(content, button);
    card.append(body);

    return card;
}

function createSummary(movie) {
    return [
        element('div', 'small text-body-secondary', `#${movie.index}`),
        element('h2', 'h5', movie.title),
        element('p', 'mb-1', `${movie.genre} · ${movie.year}`),
        element('p', 'small text-body-secondary', movie.actors.join(', ')),
    ];
}