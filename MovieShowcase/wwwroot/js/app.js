import { state, isValidSeed, randomSeed } from './state.js';
import { getLocales, getMovies } from './api.js';
import { showRows } from './table.js';
import { createGallery } from './gallery.js';

const pageSize = 10;
const byId = id => document.getElementById(id);
let request;
let timer;

const gallery = createGallery(byId('gallery'), byId('more'), visible => {
    byId('error').hidden = !visible;
});

async function load() {
    request?.abort();
    request = new AbortController();

    try {
        const movies = await getMovies(state, state.page, pageSize, request.signal);
        showRows(byId('rows'), movies);
        showPages();
        byId('error').hidden = true;
    } catch (error) {
        if (error.name !== 'AbortError') {
            byId('error').hidden = false;
        }
    }
}

function change(values) {
    Object.assign(state, values, { page: 1 });
    clearTimeout(timer);
    timer = setTimeout(reload, 300);
}

function reload() {
    load();
    gallery.reset();
}

function show(view) {
    const isGallery = view === 'gallery';
    byId('table-view').hidden = isGallery;
    byId('gallery-view').hidden = !isGallery;
    byId('show-table').classList.toggle('active', !isGallery);
    byId('show-gallery').classList.toggle('active', isGallery);
    window.scrollTo(0, 0);
}

function goTo(page) {
    state.page = page;
    window.scrollTo(0, 0);
    load();
}

function showPages() {
    const first = Math.max(1, state.page - 2);
    const items = [
        pageItem('«', 1, state.page === 1),
        pageItem('‹', state.page - 1, state.page === 1),
    ];

    for (let page = first; page < first + 5; page++) {
        items.push(pageItem(page, page, false, page === state.page));
    }

    items.push(pageItem('›', state.page + 1, false));
    byId('pages').replaceChildren(...items);
}

function pageItem(label, page, disabled, active = false) {
    const item = document.createElement('li');
    item.className = 'page-item';
    item.classList.toggle('disabled', disabled);
    item.classList.toggle('active', active);

    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'page-link';
    button.textContent = label;
    button.disabled = disabled;
    button.addEventListener('click', () => goTo(page));

    item.append(button);
    return item;
}

function mark(input, valid) {
    input.classList.toggle('is-invalid', !valid);
    return valid;
}

byId('locale').addEventListener('change', event => change({ locale: event.target.value }));

byId('seed').addEventListener('input', event => {
    const seed = event.target.value;
    if (mark(event.target, isValidSeed(seed))) {
        change({ seed });
    }
});

byId('random').addEventListener('click', () => {
    const seed = randomSeed();
    byId('seed').value = seed;
    mark(byId('seed'), true);
    change({ seed });
});

byId('likes').addEventListener('input', event => {
    const likes = event.target.valueAsNumber;
    byId('likes-value').textContent = likes.toFixed(1);
    change({ likes });
});

byId('reviews').addEventListener('input', event => {
    const reviews = event.target.valueAsNumber;
    if (mark(event.target, reviews >= 0 && reviews <= 10)) {
        change({ reviews });
    }
});

byId('show-table').addEventListener('click', () => show('table'));
byId('show-gallery').addEventListener('click', () => show('gallery'));

async function start() {
    const locales = await getLocales();
    byId('locale').replaceChildren(...locales.map(locale => new Option(locale.name, locale.code)));

    byId('locale').value = state.locale;
    byId('seed').value = state.seed;
    byId('likes').value = state.likes;
    byId('likes-value').textContent = state.likes.toFixed(1);
    byId('reviews').value = state.reviews;

    reload();
}

start();