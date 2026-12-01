import http from "node:http";
import { WebSocketServer, type WebSocket } from "ws";
import { QuarantineRoom } from "./QuarantineRoom.js";

const PORT = Number(process.env.PORT || 2567);

const activeRooms = new Map<string, QuarantineRoom>();
const inviteMap = new Map<string, QuarantineRoom>();
let roomSeq = 1;
let clientSeq = 1;

function createUniqueInviteCode(): string {
  for (let i = 0; i < 100; i++) {
    const code = String(Math.floor(100000 + Math.random() * 900000));
    if (!inviteMap.has(code)) return code;
  }
  return String(Date.now()).slice(-6);
}

function createRoomInstance(isPrivate: boolean): QuarantineRoom {
  const id = `qroom_${roomSeq++}`;
  const code = createUniqueInviteCode();
  const room = new QuarantineRoom(id, code, isPrivate, (disposed) => {
    activeRooms.delete(disposed.instanceId);
    inviteMap.delete(disposed.inviteCode);
  });
  activeRooms.set(id, room);
  inviteMap.set(code, room);
  return room;
}

const server = http.createServer((req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "*");
  if (req.url === "/health") {
    res.writeHead(200, { "Content-Type": "application/json" });
    res.end(JSON.stringify({ ok: true, activeRooms: activeRooms.size }));
    return;
  }
  res.writeHead(200);
  res.end("Quarantine Tangping Authoritative Multiplayer Server");
});

const wss = new WebSocketServer({ server });

wss.on("connection", (ws: WebSocket) => {
  const playerId = `u_${clientSeq++}_${Math.random().toString(36).slice(2, 6)}`;
  let boundRoom: QuarantineRoom | null = null;

  ws.on("message", (raw) => {
    let msg: any;
    try {
      msg = JSON.parse(raw.toString());
    } catch {
      return;
    }

    if (msg.type === "quick_match") {
      if (boundRoom) boundRoom.removeSocket(playerId);
      let target = Array.from(activeRooms.values()).find((r) => r.canAcceptQuickMatch());
      if (!target) target = createRoomInstance(false);
      boundRoom = target;
      target.addHumanPlayer(ws, playerId, msg.nickname || "", msg.loadout);
      return;
    }

    if (msg.type === "create_friend_room") {
      if (boundRoom) boundRoom.removeSocket(playerId);
      const target = createRoomInstance(true);
      boundRoom = target;
      target.addHumanPlayer(ws, playerId, msg.nickname || "", msg.loadout);
      return;
    }

    if (msg.type === "join_friend_room") {
      const code = String(msg.inviteCode || "").trim();
      const target = inviteMap.get(code);
      if (!target || !target.canAcceptInviteJoin()) {
        ws.send(
          JSON.stringify({
            type: "join_error",
            text: "房间号不存在、已满员或对局已经开始！",
          })
        );
        return;
      }
      if (boundRoom) boundRoom.removeSocket(playerId);
      boundRoom = target;
      target.addHumanPlayer(ws, playerId, msg.nickname || "", msg.loadout);
      return;
    }

    if (msg.type === "leave_room") {
      if (boundRoom) {
        boundRoom.removeSocket(playerId);
        boundRoom = null;
      }
      return;
    }

    if (boundRoom) {
      boundRoom.handleClientMessage(playerId, msg);
    }
  });

  ws.on("close", () => {
    if (boundRoom) {
      boundRoom.removeSocket(playerId);
      boundRoom = null;
    }
  });
});

server.listen(PORT, () => {
  console.log(`[QuarantineServer] Authoritative WS Server listening on ws://0.0.0.0:${PORT}`);
});
