// Opens a link on the browser's next pointer or key release. Browsers only launch a mail app (mailto:) or a new window from
// inside a real click, tap or key press, and Unity handles input a frame after the browser event, so the press arms this and
// the release that follows opens the link. The arming lapses after a second so a stray later click never opens it.
// A mailto: link is opened on the top-level page: opening it in the game's own frame would navigate the frame, which the
// portfolio page's frame-src policy blocks (killing the game). The game and page share an origin, so the top page is
// reachable; when the game runs on its own, the top page is the game itself.
mergeInto(LibraryManager.library, {
  OpenLinkOnNextRelease: function (urlPointer) {
    var url = UTF8ToString(urlPointer);
    var disarm;
    var open = function () {
      disarm();
      if (/^mailto:/i.test(url)) {
        try { window.top.location.href = url; } catch (e) { window.location.href = url; }
      } else {
        window.open(url, '_blank', 'noopener');
      }
    };
    disarm = function () {
      window.removeEventListener('pointerup', open, true);
      window.removeEventListener('keyup', open, true);
    };
    window.addEventListener('pointerup', open, true);
    window.addEventListener('keyup', open, true);
    setTimeout(disarm, 1000);
  }
});
