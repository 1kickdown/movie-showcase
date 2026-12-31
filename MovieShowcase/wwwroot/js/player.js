import { createMusic } from './music.js';

const width = 960;
const height = 540;
const transitionSeconds = 0.3;

const filters = {
    none: 'none',
    noir: 'grayscale(1) contrast(1.25)',
    warm: 'sepia(0.35) saturate(1.4)',
    cold: 'saturate(0.8) hue-rotate(20deg) brightness(0.95)',
    punch: 'contrast(1.3) saturate(1.5)',
    faded: 'saturate(0.6) contrast(0.85) brightness(1.1)',
};


let current;

export function createPlayer(container, trailer, title) {
    const screen = createCanvas();
    const overlay = createCanvas();
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'btn btn-light player-button';
    container.classList.add('player');
    container.append(screen, overlay, button);

    const picture = screen.getContext('2d');
    const words = overlay.getContext('2d');
    const videos = trailer.shots.map(shot => createVideo(shot.file));
    const ready = Promise.all(videos.map(loaded));
    const music = createMusic(trailer.music, trailer.duration);
    let frameRequest = 0;

    let run = 0;

    const player = { play, stop };
    button.addEventListener('click', () => container.classList.contains('playing') ? stop() : play());
    setPlaying(false);
    showPoster();

    async function showPoster() {
        const mine = run;
        const [shot] = trailer.shots;
        await ready;
        await seek(videos[0], shot.start + trailer.posterTime * shot.speed);
        if (mine !== run) {
            return;
        }

        drawShot(0, trailer.posterTime);
        words.clearRect(0, 0, width, height);
        drawCard(trailer.cards.at(-1), 1, true);
    }

    async function play() {
        if (current !== player) {
            current?.stop();
            current = player;
        }

        const mine = ++run;
        music.unlock();
        setPlaying(true);
        await ready;
        await Promise.all(videos.map((video, index) => seek(video, trailer.shots[index].start)));
        
        
        if (mine !== run) {
            return;
        }

        const startedAt = performance.now();
        let active = -1;
        let activeFrom = 0;

        music.start();

        function frame(now) {
            const time = Math.max(0, (now - startedAt) / 1000);

            if (time >= trailer.duration || screen.offsetParent === null) {
                stop();
                return;
            }

            const { index, from } = shotAt(time);
            if (index !== active) {
                videos[active]?.pause();
                active = index;
                activeFrom = from;
                videos[index].playbackRate = trailer.shots[index].speed;
                videos[index].play().catch(() => {});
            }

            drawShot(active, time - activeFrom);
            drawWords(time);
            frameRequest = requestAnimationFrame(frame);
        }

        frameRequest = requestAnimationFrame(frame);
    }

    function stop() {
        run++;
        cancelAnimationFrame(frameRequest);
        music.stop();
        videos.forEach(video => video.pause());
        setPlaying(false);
        showPoster();
    }

    function setPlaying(playing) {
        container.classList.toggle('playing', playing);
        button.textContent = playing ? '■' : '▶';
        button.setAttribute('aria-label', `${playing ? 'Stop' : 'Play'} the trailer of ${title}`);
    }


    function shotAt(time) {
        let from = 0;
        let index = 0;
        while (index < trailer.shots.length - 1 && time >= from + trailer.shots[index].length) {
            from += trailer.shots[index].length;
            index++;
        }

        
        
        return { index, from };
    }

    function drawShot(index, time) {
        const shot = trailer.shots[index];
        const video = videos[index];
        const entered = index === 0 ? 1 : Math.min(1, time / transitionSeconds);
        screen.style.filter = filters[shot.filter];

        if (video.error || video.videoWidth === 0) {
            picture.fillStyle = '#334';
            picture.fillRect(0, 0, width, height);
            return;
        }

        const zoom = shot.zoomFrom + (shot.zoomTo - shot.zoomFrom) * Math.min(1, time / shot.length);
        const cropWidth = video.videoWidth / zoom;
        const cropHeight = video.videoHeight / zoom;
        const x = (video.videoWidth - cropWidth) * (1 + shot.panX) / 2;
        const y = (video.videoHeight - cropHeight) * (1 + shot.panY) / 2;

        picture.save();
        if (shot.transition === 'fade' && entered < 1) {
            picture.fillStyle = '#000';
            picture.fillRect(0, 0, width, height);
            picture.globalAlpha = entered;
        }

        if (shot.transition === 'wipe') {
            picture.beginPath();
            picture.rect(0, 0, width * entered, height);
            picture.clip();
        }

        picture.drawImage(video, x, y, cropWidth, cropHeight, 0, 0, width, height);
        picture.restore();

        if (shot.transition === 'flash' && entered < 1) {
            picture.fillStyle = `rgba(255, 255, 255, ${1 - entered})`;
            picture.fillRect(0, 0, width, height);
        }
    }

    function drawWords(time) {
        words.clearRect(0, 0, width, height);
        const index = trailer.cards.findIndex(card => time >= card.at && time < card.at + card.length);
        if (index >= 0) {
            const card = trailer.cards[index];
            drawCard(card, time - card.at, index === trailer.cards.length - 1);
        }
    }

    function drawCard(card, time, isTitle) {
        const appear = Math.min(1, time / 0.5);
        const size = isTitle ? 68 : 40;
        let x = width / 2;

        let scale = 1 + time * 0.02;

        words.save();
        words.font = `bold ${size}px system-ui, sans-serif`;
        words.textBaseline = 'middle';
        words.shadowColor = 'rgba(0, 0, 0, 0.85)';
        words.shadowBlur = 16;

        if (card.animation === 'fade' || card.animation === 'zoom') {
            words.globalAlpha = appear;
        }

        if (card.animation === 'zoom') {
            scale *= 1 + (1 - appear) * (0.5 + card.param);
        }

        if (card.animation === 'slide') {
            x += (1 - appear) ** 2 * width * (card.param < 0.5 ? -1 : 1);
        }

        const lines = wrap(words, card.text, width * 0.85);
        let letters = card.animation === 'typewriter'
            ? Math.ceil(card.text.length * Math.min(1, time / (0.5 + card.param / 2)))
            : card.text.length;

        words.translate(x, isTitle ? height / 2 : height * 0.78);
        words.scale(scale, scale);

        lines.forEach((line, number) => {
            const part = line.slice(0, Math.max(0, letters));
            letters -= line.length + 1;
            const left = -words.measureText(line).width / 2;
            const top = (number - (lines.length - 1) / 2) * size * 1.2;

            if (card.animation === 'glitch' && appear < 1) {
                const shift = Math.sin(time * 90) * 24 * (1 - appear);
                words.fillStyle = '#f0f';
                words.fillText(part, left - shift, top);
                words.fillStyle = '#0ff';
                words.fillText(part, left + shift, top);
            }

            words.fillStyle = '#fff';
            words.fillText(part, left, top);
        });

        words.restore();
    }

    return player;
}

function createCanvas() {
    const canvas = document.createElement('canvas');
    canvas.width = width;
    canvas.height = height;
    return canvas;
}

function createVideo(file) {
    const video = document.createElement('video');
    video.muted = true;
    video.playsInline = true;
    video.preload = 'auto';
    video.src = file;
    return video;
}


function loaded(video) {
    return new Promise(resolve => {
        video.addEventListener('canplaythrough', resolve, { once: true });
        video.addEventListener('error', resolve, { once: true });
        setTimeout(resolve, 8000);
    });
}

function seek(video, time) {
    return new Promise(resolve => {
        if (video.readyState === 0) {
            resolve();
            return;
        }

        video.addEventListener('seeked', resolve, { once: true });
        video.currentTime = time;
        setTimeout(resolve, 2000);
    });
}

function wrap(context, text, maxWidth) {
    const lines = [];
    for (const word of text.split(' ')) {
        const longer = `${lines.at(-1)} ${word}`;
        if (lines.length > 0 && context.measureText(longer).width <= maxWidth) {
            lines[lines.length - 1] = longer;
        } else {
            lines.push(word);
        }
    }

    return lines;
}