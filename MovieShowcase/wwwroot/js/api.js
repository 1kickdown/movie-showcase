export async  function getLocales(){
    const response = await fetch('/api/locales');
    return response.json();
}

export async function getMovies({locale, seed, likes, reviews}, page, size, signal) {
    const query = new URLSearchParams({ locale, seed, page, size, likes, reviews});
    const response =  await fetch(`/api/movies?${query}`, { signal });

    if (!response.ok){
        throw new Error(`Server answered ${response.status}`);
    }

    return (await response.json()).movies;
}