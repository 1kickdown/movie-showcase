const maxSeed = 18446744073709551615n;

export const state = { locale: 'en-US', seed: '42', likes: 3.7, reviews: 2, page: 1};

export function isValidSeed(text){
    return /^\d{1,20}$/.test(text) && BigInt(text) <= maxSeed;
}

export function randomSeed(){
    return crypto.getRandomValues(new BigUint64Array(1))[0].toString();
}