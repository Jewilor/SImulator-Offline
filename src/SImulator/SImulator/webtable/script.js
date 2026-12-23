let mediaToTrack;
let trackedMedia;
let readyTimer;
const boardLoadId = Date.now().toString(36) + Math.random().toString(36).slice(2);

window.chrome.webview.addEventListener('message', ({ data }) => {
    if (data?.type === 'hostReady' && data.id === boardLoadId) {
        clearInterval(readyTimer);
    } else if (data?.type === 'trackMediaCompletion') {
        mediaToTrack = data.contentType;
        trackedMedia = undefined;
    } else if (data?.type === 'content' && mediaToTrack) {
        const media = data.content.findLast(item => item.type === mediaToTrack);
        if (media) {
            trackedMedia = media;
            mediaToTrack = undefined;
        }
    }
});

globalThis.siHostlessMediaCompleted = function (type, value) {
    if (trackedMedia?.type === type && trackedMedia.value === value) {
        trackedMedia = undefined;
        window.chrome.webview.postMessage({ type: 'mediaCompleted' });
    }
};

try {
    sigame.run('reactHost', {
        selectQuestion: function (themeIndex, questionIndex) {
            window.chrome.webview.postMessage({ type: 'selectQuestion', themeIndex: themeIndex, questionIndex: questionIndex });

            return new Promise(function (resolve) {
                resolve(true);
            });
        },
        deleteTheme: function (themeIndex) {
            window.chrome.webview.postMessage({ type: 'deleteTheme', themeIndex: themeIndex });

            return new Promise(function (resolve) {
                resolve(true);
            });
        },
        sendAnswer: function (answer) {
            window.chrome.webview.postMessage({ type: 'sendAnswer', answer: answer });

            return new Promise(function (resolve) {
                resolve(true);
            });
        },
        selectPlayer: function (playerIndex) {
            window.chrome.webview.postMessage({ type: 'selectPlayer', playerIndex: playerIndex });

            return new Promise(function (resolve) {
                resolve(true);
            });
        },
        mediaLoaded: function () { }
    });

    const announceReady = () => window.chrome.webview.postMessage({ type: 'loaded', id: boardLoadId });
    readyTimer = setInterval(announceReady, 750);
    announceReady();
} catch (e) {
    window.chrome.webview.postMessage({ type: 'loadError', error: e });
}

window.addEventListener('click', function (e) {
    const option = e.target.closest('.answerOption');

    if (option) {
        return;
    }

    window.chrome.webview.postMessage({ type: 'move' });
});

window.addEventListener('keydown', function (e) {
    window.chrome.webview.postMessage({ type: 'keyPressed', key: e.key });
});
