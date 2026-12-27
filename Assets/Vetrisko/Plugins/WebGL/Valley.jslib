// Page-local accessibility hints only. No account data, saved state or outbound requests.
mergeInto(LibraryManager.library, {
  ValleyInputPreferences: function() {
    var coarse = window.matchMedia && window.matchMedia('(pointer:coarse)').matches;
    var reduced = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    return (coarse ? 1 : 0) | (reduced ? 2 : 0);
  },
  ValleyPage: function(name, flags) {
    var state = document.body.dataset;
    state.panel = UTF8ToString(name);
    state.controls = (flags & 1) ? 'touch' : 'keyboard';
    state.motion = (flags & 2) ? 'reduced' : 'full';
    var language = (flags & 4) ? 'en' : 'sk';
    if (document.documentElement.lang !== language) {
      document.documentElement.lang = language;
      var help = document.getElementById('controls');
      if (help && help.dataset[language]) help.textContent = help.dataset[language];
    }
  },
  ValleyAnnounce: function(message) {
    var region = document.getElementById('valley-news');
    var text = UTF8ToString(message);
    if (region && text && region.textContent !== text) region.textContent = text;
  }
});
