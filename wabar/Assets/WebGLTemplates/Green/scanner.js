(() => {
    "use strict";

    const video = document.querySelector("video");
    const abort = new AbortController();
    let controller;
    let stopped = false;

    window.stopScan = () => {
        if (stopped) return;
        stopped = true;
        abort.abort();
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
            const stream = await navigator.mediaDevices.getUserMedia({
                audio: false, video: { facingMode: "environment", width: { ideal: 960 }, height: { ideal: 720 } }
            });
            if (stopped) {
                stream.getTracks().forEach(track => track.stop());
                return;
            }
            video.srcObject = stream;
            await video.play();
            if (stopped) return;

            failure = "マーカーを読み込めません。通信状況とビルド内容を確認してください。";
            status("マーカーを読み込んでいます…");
            const response = await fetch("StreamingAssets/GreenTargets.mind", { signal: abort.signal });
            if (!response.ok) throw new Error("HTTP " + response.status);
            const buffer = await response.arrayBuffer();
            if (stopped) return;

            failure = "MindAR を開始できません。端末の WebGL 設定とマーカーを確認してください。";
            controller = new window.MINDAR.IMAGE.Controller({
                inputWidth: video.videoWidth, inputHeight: video.videoHeight, maxTrack: 1,
                onUpdate: event => {
                    if (stopped || event.type !== "updateMatrix" || !event.worldMatrix) return;
                    window.stopScan();
                    found(event.targetIndex);
                }
            });
            const { dimensions } = controller.addImageTargetsFromBuffer(buffer);
            if (!count || dimensions.length !== count) throw new Error("マーカー件数が一致しません。");
            await controller.dummyRun(video);
            if (stopped) return;
            status("看板全体が枠に入るようにカメラを向けてください");
            controller.processVideo(video);
        } catch (error) {
            if (stopped) return;
            window.stopScan();
            console.error(error);
            status(failure);
        }
    };
})();
