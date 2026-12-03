mergeInto(LibraryManager.library, {
  HOLLOWIsMobileOrTablet: function () {
    var agent = navigator.userAgent || "";
    var appleTablet = /Macintosh/i.test(agent) && navigator.maxTouchPoints > 1;
    return /Android|iPhone|iPad|iPod|Mobile|Tablet|Silk|PlayBook/i.test(agent) || appleTablet ? 1 : 0;
  },
  HOLLOWCanLockLandscape: function () {
    var agent = navigator.userAgent || "";
    var androidChrome = /Android/i.test(agent) && /Chrome\/[0-9.]+/i.test(agent) && !/EdgA|OPR\/|SamsungBrowser|Firefox/i.test(agent);
    return androidChrome && screen.orientation && typeof screen.orientation.lock === "function" ? 1 : 0;
  },
  HOLLOWRequestLandscape: function () {
    if (screen.orientation && typeof screen.orientation.lock === "function") {
      var lockRequest = screen.orientation.lock("landscape");
      if (lockRequest && typeof lockRequest.catch === "function") lockRequest.catch(function () {});
    }
  }
});
