mergeInto(LibraryManager.library, {
  JC95_SyncIndexedDB: function () {
    try {
      if (typeof FS !== "undefined" && typeof FS.syncfs === "function") {
        FS.syncfs(false, function (err) {
          if (err) console.warn("JC95 FS.syncfs error:", err);
        });
      }
    } catch (e) {
      console.warn("JC95_SyncIndexedDB exception:", e);
    }
  }
});
