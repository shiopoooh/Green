(() => {
    "use strict";

    const video = document.querySelector("video");
    const progress = document.getElementById("scan-progress");
    const abort = new AbortController();
    let controller;
    let progressTimer;
    let stopped = false;

    // MindAR は drawImage に video.width / height を渡す。CSS の表示寸法とは別に設定する。
    function syncVideoSize() {
        if (!video.videoWidth || !video.videoHeight) return;
        video.width = video.videoWidth;
        video.height = video.videoHeight;
    }

    window.stopScan = () => {
        if (stopped) return;
        stopped = true;
        clearInterval(progressTimer);
        progress.hidden = true;
        abort.abort();
        video.removeEventListener("resize", syncVideoSize);
        video.srcObject?.getTracks().forEach(track => track.stop());
        video.srcObject = null;
        controller?.dispose();
    };
    window.addEventListener("pagehide", window.stopScan);

    window.startScan = async (count, status, found) => {
        if (!navigator.mediaDevices?.getUserMedia) {
            status("カメラを利用するには HTTPS または localhost で開いてください。");
            return;
        }
        let failure = "カメラを起動できません。ブラウザーのカメラ許可を確認してください。";
        try {
            // MindAR 単体デモと同じ条件でカメラを開く。
            const stream = await navigator.mediaDevices.getUserMedia({
                audio: false, video: { facingMode: "environment" }
            });
            if (stopped) {
                stream.getTracks().forEach(track => track.stop());
                return;
            }
            video.srcObject = stream;
            await video.play();
            if (stopped) return;
            syncVideoSize();
            video.addEventListener("resize", syncVideoSize);

            failure = "マーカーを読み込めません。通信状況とビルド内容を確認してください。";
            status("マーカーを読み込んでいます…");
            const response = await fetch("StreamingAssets/GreenTargets.mind", { signal: abort.signal });
            if (!response.ok) throw new Error("HTTP " + response.status);
            const buffer = await response.arrayBuffer();
            if (stopped) return;

            failure = "MindAR を開始できません。端末の WebGL 設定とマーカーを確認してください。";
            let frames = 0;
            let lastFrame;
            controller = new window.MINDAR.IMAGE.Controller({
                inputWidth: video.videoWidth, inputHeight: video.videoHeight, maxTrack: 1,
                // スタンプは同じ対象を2フレーム追跡できた時点で確定する。
                warmupTolerance: 1,
                onUpdate: event => {
                    if (stopped) return;
                    if (event.type === "processDone") {
                        frames++;
                        lastFrame = performance.now();
                        return;
                    }
                    if (event.type !== "updateMatrix" || !event.worldMatrix) return;
                    window.stopScan();
                    found(event.targetIndex);
                }
            });
            const { dimensions } = controller.addImageTargetsFromBuffer(buffer);
            if (!count || dimensions.length !== count) throw new Error("マーカー件数が一致しません。");
            await controller.dummyRun(video);
            if (stopped) return;
            const start = performance.now();
            lastFrame = start;
            status("看板全体を枠の中央に映してください");
            progress.hidden = false;
            progress.textContent = "照合開始";
            progressTimer = setInterval(() => {
                const now = performance.now();
                if (now - lastFrame > 12000 || video.srcObject?.active === false) {
                    window.stopScan();
                    status("映像の照合が停止しました。ほかのカメラ画面を閉じて、もう一度お試しください。");
                    return;
                }
                progress.textContent = `照合中 · ${video.videoWidth}×${video.videoHeight} · ${frames}フレーム`;
                if (now - start > 6000)
                    status("看板が枠いっぱいに映るように、距離や角度を少し変えてください");
            }, 1000);
            controller.processVideo(video);
        } catch (error) {
            if (stopped) return;
            window.stopScan();
            console.error(error);
            status(failure);
        }
    };
})();
