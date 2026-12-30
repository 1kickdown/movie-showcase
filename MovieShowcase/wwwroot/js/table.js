import { createDetails } from './details.js';

export function showRows(body, movies) {
    body.replaceChildren(...movies.flatMap(createRows));
}


function createRows(movie) {
    const row = document.createElement('tr');
    const values = [movie.index, movie.genre, movie.title, movie.actors.join(', '), movie.year];

    for (const value of values) {
        const cell = document.createElement('td');
        cell.textContent = value;
        row.append(cell);
    }

    const detailsRow = document.createElement('tr');
    const detailsCell = document.createElement('td');
    detailsCell.colSpan = values.length;
    detailsRow.append(detailsCell);
    detailsRow.hidden = true;

    row.className = 'movie-row';
    row.tabIndex = 0;
    row.setAttribute('aria-expanded', 'false');

    const toggle = () => {
        const open = detailsRow.hidden;
        detailsRow.hidden = !open;
        row.setAttribute('aria-expanded', open);
        row.classList.toggle('table-active', open);
        detailsCell.replaceChildren(...(open ? [createDetails(movie)] : []));
    };

    row.addEventListener('click', toggle);
    row.addEventListener('keydown', event => {
        if (event.key === 'Enter' || event.key === ' ') {
            event.preventDefault();
            toggle();
        }
    });

    return [row, detailsRow];
}