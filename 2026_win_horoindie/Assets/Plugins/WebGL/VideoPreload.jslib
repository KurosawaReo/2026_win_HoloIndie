/*
	- VideoPreload.jslib -
	動画を丸ごとダウンロードし、ブラウザ内だけで使えるURLにする。
*/
var VideoPreloadLibrary = {
	$videoPreload: { url: "", isLoading: false },

	VideoPreloadStart: function (urlPointer) {
		if (videoPreload.isLoading || videoPreload.url) return; //二重に読まない.

		videoPreload.isLoading = true;
		fetch(UTF8ToString(urlPointer))
			.then(function (response) {
				if (!response.ok) throw new Error("HTTP " + response.status);
				return response.blob();
			})
			.then(function (blob) {
				videoPreload.url = URL.createObjectURL(blob);
			})
			.catch(function (error) {
				console.warn(error); //失敗した時は元のURLで再生する.
			})
			.then(function () {
				videoPreload.isLoading = false;
			});
	},

	VideoPreloadIsLoading: function () {
		return videoPreload.isLoading;
	},

	VideoPreloadGetUrl: function () {
		var size = lengthBytesUTF8(videoPreload.url) + 1;
		var buffer = _malloc(size);
		stringToUTF8(videoPreload.url, buffer, size);
		return buffer;
	},
};

autoAddDeps(VideoPreloadLibrary, "$videoPreload");
mergeInto(LibraryManager.library, VideoPreloadLibrary);
