mergeInto(LibraryManager.library, {
    StartWebAR_Internal: function (request) {
        if (typeof window.webARStart === "function") {
            window.webARStart(JSON.parse(UTF8ToString(request)));
        } else {
            console.error("WebAR のテンプレートを確認してください。");
        }
    },
    WebARResult_Internal: function (message) {
        if (window.webARResult) window.webARResult(UTF8ToString(message));
    }
});
