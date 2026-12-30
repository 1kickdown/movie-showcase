export function showRows(body, movies){
    body.replaceChildren(...movies.map(createRow));
}

function createRow(movie){
    const row = document.createElement('tr');
    const values = [movie.index, movie.genre, movie.title, movie.actors.join(', '), movie.year];

    for (const value of values){
        const cell = document.createElement('td');
        cell.textContent = value;
        row.append(cell);
    }

    return row;
}