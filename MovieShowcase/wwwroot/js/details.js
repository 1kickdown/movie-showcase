import { createPlayer } from "./player.js";

export function createDetails(movie){
    const box = element('div', 'py-2 px-md-4');
    
    const reviews = movie.reviews.length > 0 ? movie.reviews.map(createReview) : [element('p', 'text-body-secondary', 'No reviews yet.')];

    const screen = element('div', 'mb-3');
    
    createPlayer(screen, movie.trailer, movie.title);

    box.append(screen,
        element('h2', 'h5 mb-1', movie.title),
        element('p', 'text-body-secondary mb-2', `${movie.genre} · ${movie.year} · ${movie.actors.join(', ')}`),
        element('span', 'badge text-bg-primary rounded-pill mb-3', `👍 ${movie.likes}`),
        ...reviews);

    return box;
}

function createReview(review) {
    const figure = element('figure', 'mb-3');
    figure.append(
        element('blockquote', 'mb-1', review.text),
        element('figcaption', 'small text-body-secondary', `— ${review.author}`));

    return figure;
}

export function element(tag, className, text) {
    const node = document.createElement(tag);
    node.className = className;
    if (text !== undefined) {
        node.textContent = text;
    }

    return node;
}