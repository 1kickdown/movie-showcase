const patterns = {
    none: { kick: [], snare: [] },
    pulse: { kick: [0, 1, 2, 3], snare: [] },
    march: { kick: [0, 2], snare: [1, 3, 3.5] },
    break: { kick: [0, 2.5], snare: [1, 3] },
};
const volume = 0.6;

export function createMusic(music, duration) {
    let band = [];
    function unlock() {
        Tone.start();
    }

    function start() {
        stop();

        const output = new Tone.Gain(volume).toDestination();
        const melody = new Tone.Synth({ oscillator: { type: 'triangle' }, volume: -8 }).connect(output);
        const bass = new Tone.Synth({ oscillator: { type: 'sawtooth' }, volume: -20 }).connect(output);
        const kick = new Tone.MembraneSynth({ volume: -8 }).connect(output);
        const snare = new Tone.NoiseSynth({ volume: -18, envelope: { decay: 0.12, sustain: 0 } }).connect(output);
        const boom = new Tone.MembraneSynth({ volume: -4, octaves: 6, envelope: { decay: 1.2, sustain: 0 } }).connect(output);
        band = [melody, bass, kick, snare, boom, output];

        const from = Tone.now();
        const beat = 60 / music.bpm;
        const pitch = semitones => Tone.Frequency(music.root + semitones, 'midi').toFrequency();

        for (let count = 0; count * beat < duration; count++) {
            const at = from + count * beat;
            melody.triggerAttackRelease(pitch(music.melody[count % 8] + 24), beat * 0.8, at);
            if (count % 2 === 0) {
                bass.triggerAttackRelease(pitch(music.bass[(count / 2) % 4]), beat * 1.8, at);
            }
        }

        const drums = patterns[music.drums];
        for (let bar = 0; bar * 4 * beat < duration; bar++) {
            for (const hit of drums.kick) {
                kick.triggerAttackRelease('C2', 0.2, from + (bar * 4 + hit) * beat);
            }

            for (const hit of drums.snare) {
                snare.triggerAttackRelease(0.1, from + (bar * 4 + hit) * beat);
            }
        }

        for (const at of music.booms) {
            boom.triggerAttackRelease('C1', 1.2, from + at);
        }

        output.gain.setValueAtTime(volume, from + duration - 0.5);
        output.gain.linearRampToValueAtTime(0, from + duration);
    }

    function stop() {
        band.forEach(node => node.dispose());
        band = [];
    }

    return { unlock, start, stop };
}