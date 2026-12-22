mergeInto(LibraryManager.library, {
  StudioPin: function(i,x,y) { if(window.studioPin)window.studioPin(i,x,y); },
  StudioReady: function(json) { if(window.studioReady)window.studioReady(UTF8ToString(json)); }
});
