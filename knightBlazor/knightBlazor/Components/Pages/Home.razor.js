let unlockHomeAudio = null;

export function startHomeMusic() {
    const audio = document.getElementById('homeMusic');
    if (!audio) return;

    audio.volume = 0.5;

    audio.play().catch(() => {
        unlockHomeAudio = () => {
            const currentAudio = document.getElementById('homeMusic');
            if (currentAudio) {
                currentAudio.play();
            }
            cleanHomeAudioListeners();
        };
        document.addEventListener('click', unlockHomeAudio);
        document.addEventListener('keydown', unlockHomeAudio);
    });
}

export function stopHomeMusic() {
    const audio = document.getElementById('homeMusic');
    if (audio) {
        audio.pause();
        audio.currentTime = 0;
    }
    cleanHomeAudioListeners();
}

function cleanHomeAudioListeners() {
    if (unlockHomeAudio) {
        document.removeEventListener('click', unlockHomeAudio);
        document.removeEventListener('keydown', unlockHomeAudio);
        unlockHomeAudio = null;
    }
}

export function playStartSound() {
    const sfx = document.getElementById('startSound');
    if (sfx) {
        sfx.volume = 1.0;
        sfx.currentTime = 0.3; // Démarre directement à 0,3 seconde
        sfx.play();
    }
}
