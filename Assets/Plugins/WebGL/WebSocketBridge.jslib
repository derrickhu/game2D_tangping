mergeInto(LibraryManager.library, {
  WS_Connect: function (urlPtr, gameObjNamePtr) {
    var url = UTF8ToString(urlPtr);
    var goName = UTF8ToString(gameObjNamePtr);
    var rootObj = (typeof GameGlobal !== "undefined") ? GameGlobal : window;

    function notifyUnity(objName, method, arg) {
      var safeArg = (typeof arg === "string") ? arg : "";
      if (typeof SendMessage === "function") {
        SendMessage(objName, method, safeArg);
      } else if (typeof Module !== "undefined" && typeof Module.SendMessage === "function") {
        Module.SendMessage(objName, method, safeArg);
      } else if (rootObj && rootObj.Module && typeof rootObj.Module.SendMessage === "function") {
        rootObj.Module.SendMessage(objName, method, safeArg);
      } else if (typeof WXGameKit !== "undefined" && WXGameKit.loader && WXGameKit.loader.module && typeof WXGameKit.loader.module.SendMessage === "function") {
        WXGameKit.loader.module.SendMessage(objName, method, safeArg);
      } else if (rootObj && rootObj.manager && rootObj.manager.gameInstance && typeof rootObj.manager.gameInstance.SendMessage === "function") {
        rootObj.manager.gameInstance.SendMessage(objName, method, safeArg);
      }
    }

    if (rootObj._quarantineWS) {
      try { rootObj._quarantineWS.close(); } catch (e) {}
      rootObj._quarantineWS = null;
    }

    // Priority 1: Native WeChat Mini Game SocketTask (wx.connectSocket)
    if (typeof wx !== "undefined" && typeof wx.connectSocket === "function") {
      try {
        var task = wx.connectSocket({ url: url });
        var wrapper = {
          isWx: true,
          readyState: 0,
          task: task,
          send: function (msgStr) {
            if (this.readyState === 1) {
              task.send({ data: msgStr });
            }
          },
          close: function () {
            this.readyState = 3;
            try { task.close({}); } catch (e) {}
          }
        };
        rootObj._quarantineWS = wrapper;

        task.onOpen(function () {
          if (rootObj._quarantineWS === wrapper) {
            wrapper.readyState = 1;
            notifyUnity(goName, "OnWebGLOpen", "");
          }
        });
        task.onMessage(function (res) {
          if (res && typeof res.data === "string") {
            notifyUnity(goName, "OnWebGLMessage", res.data);
          }
        });
        task.onError(function (err) {
          var errMsg = (err && err.errMsg) ? err.errMsg : "wx.connectSocket失败(真机请开启右上角调试模式并连同WiFi)";
          notifyUnity(goName, "OnWebGLError", errMsg);
        });
        task.onClose(function () {
          if (rootObj._quarantineWS === wrapper) {
            wrapper.readyState = 3;
          }
          notifyUnity(goName, "OnWebGLClose", "");
        });
        return;
      } catch (wxErr) {
        notifyUnity(goName, "OnWebGLError", "wx.connectSocket异常: " + wxErr);
        return;
      }
    }

    // Priority 2: Standard Browser WebSocket fallback
    var ws = new WebSocket(url);
    rootObj._quarantineWS = ws;
    ws.onopen = function () {
      notifyUnity(goName, "OnWebGLOpen", "");
    };
    ws.onmessage = function (evt) {
      if (typeof evt.data === "string") {
        notifyUnity(goName, "OnWebGLMessage", evt.data);
      }
    };
    ws.onerror = function () {
      notifyUnity(goName, "OnWebGLError", "WebSocket connection error");
    };
    ws.onclose = function () {
      notifyUnity(goName, "OnWebGLClose", "");
    };
  },

  WS_Send: function (jsonPtr) {
    var msg = UTF8ToString(jsonPtr);
    var rootObj = (typeof GameGlobal !== "undefined") ? GameGlobal : window;
    var conn = rootObj._quarantineWS;
    if (conn && conn.readyState === 1) {
      conn.send(msg);
    }
  },

  WS_Close: function () {
    var rootObj = (typeof GameGlobal !== "undefined") ? GameGlobal : window;
    if (rootObj._quarantineWS) {
      try { rootObj._quarantineWS.close(); } catch (e) {}
      rootObj._quarantineWS = null;
    }
  }
});
