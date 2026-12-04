import type { WebSocket } from "ws";
import {
  AI_SURVIVOR_NAMES,
  BED_LEVELS,
  BUILDING_DEFS,
  DOOR_LEVELS,
  PASSENGER_ROLES,
  QUEST_STEPS,
  STATION_NAMES,
  TICKET_CHIPS,
  TRAIN_RULES,
  TYRANT_LEVELS,
} from "./gameCatalog.js";
import {
  MAP_COLS,
  MAP_ROWS,
  TILE_BED,
  TILE_BULKHEAD,
  TILE_CAGE_FLOOR,
  TILE_CORRIDOR,
  TILE_DOOR,
  TILE_HEAD_CAB,
  TILE_PLATFORM,
  TILE_ROOM_FLOOR,
  TILE_ROOM_WALKWAY,
  buildQuarantineMap,
  type QuarantineMapData,
} from "./mapData.js";
import { findGridPath } from "./bfsPath.js";

export interface StructureRuntime {
  id: string;
  col: number;
  row: number;
  typeId: string;
  level: number;
  ownerId: string;
  stunTimer: number;
  fireCd: number;
  altarCd?: number;
}

export interface BedRuntime {
  bedIndex: number;
  col: number;
  row: number;
  occupantId: string;
  level: number;
}

export interface RoomRuntime {
  roomId: number;
  name: string;
  isDualSuite: boolean;
  doorCol: number;
  doorRow: number;
  doorClosed: boolean;
  doorBroken: boolean;
  doorLevel: number;
  doorHp: number;
  doorMaxHp: number;
  repairBuffTimer: number;
  shieldTimer: number;
  beds: BedRuntime[];
  structures: Map<string, StructureRuntime>;
}

export interface LootCrateRuntime {
  id: string;
  x: number;
  y: number;
  kind: "ticket_chest" | "vending" | "pass_box";
  stationOnly: boolean;
  active: boolean;
  searched: boolean;
  searchPct: number;
  searchedAge: number;
}

export interface GroundDropRuntime {
  id: string;
  x: number;
  y: number;
  originX: number;
  originY: number;
  kind: "gold_bag" | "soul_blue" | "pass_gold";
  val: number;
  age: number;
}

export interface BulkheadRuntime {
  gateId: number;
  row: number;
  switchX: number;
  switchY: number;
  closedTimer: number;
  cooldown: number;
  decrypted: boolean;
  searchPct: number;
}

export interface PlayerRuntime {
  id: string;
  slotIndex: number;
  name: string;
  avatarIdx: number;
  roleId: string; // scavenger | mechanic | guard | medium
  isConductorPlayer: boolean;
  isBot: boolean;
  ready: boolean;
  alive: boolean;
  isGhost: boolean;
  inBed: boolean;
  roomId: number;
  bedIndex: number;
  savedBedLevel: number;
  x: number;
  y: number;
  gold: number;
  power: number;
  hasPass: number; // 特许通行证数量
  frenzyTimer: number;
  usedRuleThisWave: boolean;
  chips: string[];
  pendingChips: string[];
  chipRerolls: number;
  repairSkillCd: number;
  questStep: number;
  questClaimable: boolean;
  ws?: WebSocket;

  // Meta-progression & Daily Black Market Loadout
  unlockedBuildings: string[];
  unlockedRoles: string[];
  activeItems: Array<{ id: string; charges: number }>;
  passiveItems: string[];
  lockpickTimer: number;
  freePaperBagUsed: boolean;
  damageDealt: number;
  cratesOpened: number;
  deathReason: string;

  // Bot AI
  botTargetRoomId: number;
  botTargetBedIdx: number;
  botPath: Array<{ x: number; y: number }>;
  botThinkCd: number;
  botScavengeTargetId: string;
}

export interface TyrantRuntime {
  level: number;
  title: string;
  hp: number;
  maxHp: number;
  x: number;
  y: number;
  state: "CAGED" | "HUNTING" | "ATTACKING" | "FLEEING" | "DEAD";
  targetRoomId: number;
  berserkTimer: number;
  slowTimer: number;
  decoyLureTimer: number;
  xpHits: number;
  attackCd: number;
  skillCd: number;
  skill1Cd: number;
  skill2Cd: number;
  skill3Cd: number;
  retargetCd: number;
  path: Array<{ x: number; y: number }>;
  pathRefreshCd: number;
  healVatTarget: { x: number; y: number } | null;
}

export class QuarantineRoom {
  public readonly instanceId: string;
  public readonly inviteCode: string;
  public readonly isPrivateFriendRoom: boolean;
  public phase: "MATCHING" | "ROAMING" | "HUNTING" | "ENDED" = "MATCHING";
  public trainCycle: "TUNNEL" | "STATION" = "STATION";
  public cycleTimer = 42;
  public waveIndex = 0;
  public stationName = STATION_NAMES[0];
  public activeRuleId = "";
  public activeRuleText = "";
  public stationOpen = true;
  public headCabOpen = false;
  public brakeDecryptPct = 0;
  public brakeHoldSec = 0;
  public readonly brakeRequiredSec = 10;
  public conductorPlayerId = "";

  public countdownSec = 14;
  public matchElapsedSec = 0;
  public readonly matchDurationSec = 210; // 3分30秒高能紧凑爽局
  public winner: "" | "SURVIVORS" | "TYRANT" = "";
  public endKind = "";
  public endTitle = "";
  public endReason = "";

  public readonly map: QuarantineMapData;
  public readonly rooms: RoomRuntime[] = [];
  public readonly players = new Map<string, PlayerRuntime>();
  public readonly lootCrates: LootCrateRuntime[] = [];
  public readonly groundDrops: GroundDropRuntime[] = [];
  public readonly bulkheads: BulkheadRuntime[] = [];
  public readonly tyrant: TyrantRuntime;
  public decoyBeacon: { x: number; y: number; timer: number } | null = null;

  private tickHandle: NodeJS.Timeout;
  private econAccumSec = 0;
  private botFillTimer = 0.6;
  private botSeq = 1;
  private lootSeq = 1;
  private dropSeq = 1;
  private lastCrateCoordKeys = new Set<string>();
  private midTunnelSpawnTimer = 0;
  private onEmptyDispose: (room: QuarantineRoom) => void;

  constructor(
    instanceId: string,
    inviteCode: string,
    isPrivate: boolean,
    onDispose: (r: QuarantineRoom) => void
  ) {
    this.instanceId = instanceId;
    this.inviteCode = inviteCode;
    this.isPrivateFriendRoom = isPrivate;
    this.onEmptyDispose = onDispose;
    this.map = buildQuarantineMap();

    for (const rd of this.map.rooms) {
      const armorMul = rd.traitId === "ARMOR_COAT" ? 1.3 : 1.0;
      const baseHp = Math.round((DOOR_LEVELS[0].maxHp || 95) * armorMul);
      this.rooms.push({
        roomId: rd.roomId,
        name: rd.name,
        isDualSuite: rd.isDualSuite,
        doorCol: rd.doorCol,
        doorRow: rd.doorRow,
        doorClosed: false,
        doorBroken: false,
        doorLevel: 1,
        doorHp: baseHp,
        doorMaxHp: baseHp,
        repairBuffTimer: 0,
        shieldTimer: 0,
        beds: rd.beds.map((b) => ({
          bedIndex: b.bedIndex,
          col: b.col,
          row: b.row,
          occupantId: "",
          level: 1,
        })),
        structures: new Map(),
      });
    }

    for (const bh of this.map.bulkheads) {
      this.bulkheads.push({
        gateId: bh.gateId,
        row: bh.row,
        switchX: bh.switchX,
        switchY: bh.switchY,
        closedTimer: 0,
        cooldown: 0,
        decrypted: false,
        searchPct: 0,
      });
    }

    // No pre-spawned crates or ground items before match starts!
    // Crates spawn randomly across carriages during TUNNEL & STATION phases.

    this.tyrant = {
      level: 1,
      title: TYRANT_LEVELS[0].title,
      hp: TYRANT_LEVELS[0].maxHp,
      maxHp: TYRANT_LEVELS[0].maxHp,
      x: this.map.tyrantCageSpawn.x,
      y: this.map.tyrantCageSpawn.y,
      state: "CAGED",
      targetRoomId: -1,
      berserkTimer: 0,
      slowTimer: 0,
      decoyLureTimer: 0,
      xpHits: 0,
      attackCd: 1.0,
      skillCd: 15.0,
      skill1Cd: 0,
      skill2Cd: 0,
      skill3Cd: 0,
      retargetCd: 18.0,
      path: [],
      pathRefreshCd: 0,
      healVatTarget: null,
    };

    this.tickHandle = setInterval(() => this.tick(1 / 15), 66);
  }

  public canAcceptQuickMatch(): boolean {
    return (
      !this.isPrivateFriendRoom &&
      this.phase === "MATCHING" &&
      this.getHumanCount() < 6 &&
      this.players.size < 6
    );
  }

  public canAcceptInviteJoin(): boolean {
    return this.phase === "MATCHING" && this.getHumanCount() < 6;
  }

  public addHumanPlayer(ws: WebSocket, playerId: string, nickname: string, rawLoadout?: any): PlayerRuntime | null {
    if (this.players.size >= 6) {
      const botToReplace = Array.from(this.players.values()).find((p) => p.isBot);
      if (!botToReplace) return null;
      this.players.delete(botToReplace.id);
    }

    const usedSlots = new Set<number>(Array.from(this.players.values()).map((p) => p.slotIndex));
    let slot = 0;
    while (usedSlots.has(slot) && slot < 6) slot++;

    const spawnOffsets = [
      [-1.1, 0.3],
      [1.1, 0.3],
      [-0.5, -0.4],
      [0.5, -0.4],
      [-1.6, -0.3],
      [1.6, -0.3],
    ];
    const [ox, oy] = spawnOffsets[slot % 6];

    const starterBlds = ["sentry_gun", "fusion_gen", "repair_bench"];
    const unlockedBuildings = Array.from(
      new Set<string>([
        ...starterBlds,
        ...(Array.isArray(rawLoadout?.unlockedBuildings) ? rawLoadout.unlockedBuildings.map(String) : []),
      ])
    );
    const unlockedRoles = Array.from(
      new Set<string>([
        "mechanic",
        ...(Array.isArray(rawLoadout?.unlockedRoles) ? rawLoadout.unlockedRoles.map(String) : []),
      ])
    );
    const wantedRole = typeof rawLoadout?.roleId === "string" ? rawLoadout.roleId : "mechanic";
    const defaultRole = unlockedRoles.includes(wantedRole) ? wantedRole : "mechanic";

    const passiveItems: string[] = Array.isArray(rawLoadout?.passiveItems)
      ? Array.from(new Set<string>(rawLoadout.passiveItems.map(String))).slice(0, 4)
      : [];

    const activeItems: Array<{ id: string; charges: number }> = [];
    let startingPasses = 0;
    if (Array.isArray(rawLoadout?.activeItems)) {
      for (const entry of rawLoadout.activeItems.slice(0, 2)) {
        const id = String(entry?.id || "");
        const charges = Math.max(1, Math.min(9, Number(entry?.charges) || 1));
        if (!id) continue;
        if (id === "act_fake_pass") {
          startingPasses += charges;
        }
        activeItems.push({ id, charges });
      }
    }

    const startGold = passiveItems.includes("pas_double_ticket") ? 50 : 0;
    const startPower = passiveItems.includes("pas_spirit_bell") ? 12 : 0;

    const p: PlayerRuntime = {
      id: playerId,
      slotIndex: slot,
      name: (nickname || "").trim().slice(0, 8) || `乘客${slot + 1}`,
      avatarIdx: slot % 2,
      roleId: defaultRole,
      isConductorPlayer: false,
      isBot: false,
      ready: false,
      alive: true,
      isGhost: false,
      inBed: false,
      roomId: -1,
      bedIndex: -1,
      savedBedLevel: 1,
      x: this.map.survivorSpawn.x + ox,
      y: this.map.survivorSpawn.y + oy,
      gold: startGold,
      power: startPower,
      hasPass: startingPasses,
      frenzyTimer: 0,
      usedRuleThisWave: false,
      chips: [],
      pendingChips: [],
      chipRerolls: 2,
      repairSkillCd: 0,
      questStep: 0,
      questClaimable: false,
      ws,
      unlockedBuildings,
      unlockedRoles,
      activeItems,
      passiveItems,
      lockpickTimer: 0,
      freePaperBagUsed: false,
      damageDealt: 0,
      cratesOpened: 0,
      deathReason: "",
      botTargetRoomId: -1,
      botTargetBedIdx: 0,
      botPath: [],
      botThinkCd: 0.5,
      botScavengeTargetId: "",
    };
    this.players.set(playerId, p);

    this.sendTo(ws, {
      type: "map_init",
      selfId: playerId,
      inviteCode: this.inviteCode,
      isPrivate: this.isPrivateFriendRoom,
      cols: this.map.cols,
      rows: this.map.rows,
      tiles: this.map.tiles,
      rooms: this.map.rooms,
      headBrakeX: this.map.headBrakePos.x,
      headBrakeY: this.map.headBrakePos.y,
    });

    this.broadcastState();
    return p;
  }

  public removeSocket(playerId: string) {
    const p = this.players.get(playerId);
    if (!p) return;
    p.ws = undefined;
    if (this.conductorPlayerId === playerId) {
      this.conductorPlayerId = "";
      p.isConductorPlayer = false;
    }

    if (this.phase === "MATCHING") {
      this.players.delete(playerId);
    } else {
      p.isBot = true;
    }

    if (this.getConnectedSocketCount() === 0) {
      this.dispose();
    }
  }

  public dispose() {
    clearInterval(this.tickHandle);
    this.onEmptyDispose(this);
  }

  public handleClientMessage(playerId: string, msg: any) {
    const p = this.players.get(playerId);
    if (!p) return;

    switch (msg.type) {
      case "select_role": {
        if (this.phase !== "MATCHING") return;
        const wanted = String(msg.roleId || "");
        if (wanted === "conductor") {
          if (this.conductorPlayerId === p.id) {
            this.conductorPlayerId = "";
            p.isConductorPlayer = false;
          } else {
            this.players.forEach((other) => {
              other.isConductorPlayer = false;
            });
            this.conductorPlayerId = p.id;
            p.isConductorPlayer = true;
          }
        } else if (PASSENGER_ROLES.some((r) => r.roleId === wanted)) {
          if (!p.isBot && !p.unlockedRoles.includes(wanted)) {
            this.sendToastTo(p, "该身份尚未解锁！请先在大厅【图纸库】用荣誉票解锁。");
            return;
          }
          if (this.conductorPlayerId === p.id) {
            this.conductorPlayerId = "";
          }
          p.isConductorPlayer = false;
          p.roleId = wanted;
        }
        this.broadcastState();
        break;
      }
      case "set_ready": {
        if (this.phase !== "MATCHING") return;
        p.ready = true;
        this.checkStartRoaming();
        break;
      }
      case "force_start_friend_room": {
        if (this.phase !== "MATCHING") return;
        this.players.forEach((pl) => {
          if (!pl.isBot) pl.ready = true;
        });
        this.fillRemainingSlotsWithBots();
        this.startRoamingPhase();
        break;
      }
      case "move_input": {
        if (this.phase !== "ROAMING" && this.phase !== "HUNTING") return;
        const dx = Math.max(-1, Math.min(1, Number(msg.dx) || 0));
        const dy = Math.max(-1, Math.min(1, Number(msg.dy) || 0));
        const len = Math.hypot(dx, dy);
        if (len <= 0.01) return;
        const ndx = dx / Math.max(1, len);
        const ndy = dy / Math.max(1, len);

        // 1v6 Human Conductor Movement!
        if (p.isConductorPlayer && this.conductorPlayerId === p.id) {
          if (this.phase !== "HUNTING" || this.tyrant.state === "DEAD") return;
          const lvlDef = TYRANT_LEVELS[Math.min(TYRANT_LEVELS.length - 1, this.tyrant.level - 1)];
          const slowMul = this.tyrant.slowTimer > 0 ? 0.65 : 1.0;
          const berserkMul = this.tyrant.berserkTimer > 0 ? 1.28 : 1.0;
          const step = lvlDef.moveSpeed * slowMul * berserkMul * (1 / 15);
          this.tryMoveEntity(this.tyrant, this.tyrant.x + ndx * step, this.tyrant.y + ndy * step, true);
          p.x = this.tyrant.x;
          p.y = this.tyrant.y;
          return;
        }

        // Ghost Spirit Crane free flight!
        if (p.isGhost) {
          const gStep = 5.6 * (1 / 15);
          p.x = Math.max(1.5, Math.min(MAP_COLS - 1.5, p.x + ndx * gStep));
          p.y = Math.max(1.5, Math.min(MAP_ROWS - 1.5, p.y + ndy * gStep));
          return;
        }

        if (!p.alive || p.inBed) return;
        let speedMul = 1.0;
        if (p.roleId === "scavenger") speedMul += 0.25;
        if (p.chips.includes("chip_runner")) speedMul += 0.3;
        if (p.passiveItems.includes("pas_watch")) speedMul += 0.18;
        const speed = 4.9 * speedMul * (1 / 15);
        this.tryMoveEntity(p, p.x + ndx * speed, p.y + ndy * speed, false);
        break;
      }
      case "toggle_door": {
        if (!p.alive || p.isConductorPlayer) return;
        const rId = this.getCurrentTileRoomId(p.x, p.y);
        const room = rId >= 0 ? this.rooms[rId] : p.roomId >= 0 ? this.rooms[p.roomId] : undefined;
        if (!room || room.doorBroken) return;
        if (room.doorClosed && this.phase === "HUNTING" && room.beds.some((b) => b.occupantId !== "" && b.occupantId !== p.id)) {
          return;
        }
        room.doorClosed = !room.doorClosed;
        this.broadcastFx("door_slam", room.doorCol + 0.5, room.doorRow + 0.5, 0, "");
        break;
      }
      case "enter_bed": {
        if (!p.alive || p.inBed || p.isConductorPlayer) return;
        const rId = this.getCurrentTileRoomId(p.x, p.y);
        if (rId < 0) return;
        const room = this.rooms[rId];
        if (!room || room.doorBroken) return;

        let bestBed: BedRuntime | undefined;
        let bestDist = 2.6;
        for (const b of room.beds) {
          if (b.occupantId !== "") continue;
          const d = Math.hypot(b.col + 0.5 - p.x, b.row + 0.5 - p.y);
          if (d <= bestDist) {
            bestDist = d;
            bestBed = b;
          }
        }
        if (!bestBed) return;

        bestBed.occupantId = p.id;
        bestBed.level = Math.max(bestBed.level, p.savedBedLevel);
        p.savedBedLevel = bestBed.level;
        p.inBed = true;
        p.roomId = room.roomId;
        p.bedIndex = bestBed.bedIndex;
        p.x = bestBed.col + 0.5;
        p.y = bestBed.row + 0.5;

        // Apply mechanic role door MaxHP bonus if first entering
        if (p.roleId === "mechanic") {
          this.recalcRoomDoorMaxHp(room, true);
        }

        if (!room.doorClosed) {
          room.doorClosed = true;
          this.broadcastFx("door_slam", room.doorCol + 0.5, room.doorRow + 0.5, 0, "");
        }
        this.refreshPlayerQuest(p);
        break;
      }
      case "leave_bed": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        const room = this.rooms[p.roomId];
        const rd = this.map.rooms[p.roomId];
        if (!room || !rd) return;
        const bed = room.beds[p.bedIndex];
        if (bed && bed.occupantId === p.id) {
          p.savedBedLevel = bed.level;
          bed.occupantId = "";
        }
        p.inBed = false;
        const roommateStillSleeping = room.beds.some((b) => b.occupantId !== "");
        if (roommateStillSleeping) {
          // Step cleanly outside without opening roommate's locked door!
          p.x = rd.outsideCol + 0.5;
          p.y = rd.outsideRow + 0.5;
        } else {
          room.doorClosed = false;
          p.x = rd.outsideCol + 0.5;
          p.y = rd.outsideRow + 0.5;
          this.broadcastFx("door_slam", room.doorCol + 0.5, room.doorRow + 0.5, 0, "");
        }
        this.sendToastTo(p, this.trainCycle === "STATION" ? "已下铺！趁靠站快去站台或餐车搜刮补给！" : "警告：当前正在红雾隧道中，小心乘务长追击！");
        break;
      }
      case "interact_world": {
        this.handleWorldInteraction(p);
        break;
      }
      case "rule_action": {
        this.handleRuleAction(p);
        break;
      }
      case "use_shop_item": {
        this.handleUseShopItem(p, String(msg.itemId || ""));
        break;
      }
      case "select_chip": {
        const chipId = String(msg.chipId || "");
        if (!p.pendingChips.includes(chipId)) return;
        this.applyChipToPlayer(p, chipId);
        break;
      }
      case "reroll_chips": {
        if (!p.alive || p.isConductorPlayer || p.pendingChips.length === 0 || p.chipRerolls <= 0) return;
        p.chipRerolls -= 1;
        const prevSet = new Set(p.pendingChips);
        const freshPool = TICKET_CHIPS.filter((c) => !p.chips.includes(c.chipId) && !prevSet.has(c.chipId));
        const fallbackPool = TICKET_CHIPS.filter((c) => !p.chips.includes(c.chipId));
        const src = freshPool.length >= 3 ? freshPool : fallbackPool.length >= 3 ? fallbackPool : TICKET_CHIPS;
        p.pendingChips = [...src].sort(() => Math.random() - 0.5).slice(0, 3).map((c) => c.chipId);
        this.broadcastState();
        break;
      }
      case "boss_skill": {
        if (!p.isConductorPlayer || this.conductorPlayerId !== p.id || this.phase !== "HUNTING") return;
        this.handleHumanConductorSkill(Number(msg.skillIdx) || 1);
        break;
      }
      case "upgrade_bed": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        this.tryUpgradeBed(p);
        break;
      }
      case "upgrade_door": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        this.tryUpgradeDoor(p);
        break;
      }
      case "build_structure": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        this.tryBuildStructure(p, Number(msg.col), Number(msg.row), String(msg.typeId || ""));
        break;
      }
      case "upgrade_structure": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        this.tryUpgradeStructure(p, Number(msg.col), Number(msg.row));
        break;
      }
      case "sell_structure": {
        if (!p.alive || !p.inBed || p.roomId < 0) return;
        this.trySellStructure(p, Number(msg.col), Number(msg.row));
        break;
      }
      case "use_repair_skill": {
        if (!p.alive || !p.inBed || p.roomId < 0 || p.repairSkillCd > 0) return;
        const room = this.rooms[p.roomId];
        if (!room || room.doorBroken) return;
        p.repairSkillCd = p.roleId === "mechanic" ? 20 : 28;
        room.repairBuffTimer = 5.0;
        if (p.roleId === "mechanic") room.shieldTimer = Math.max(room.shieldTimer, 3.5);
        if (p.roleId === "guard") p.frenzyTimer = Math.max(p.frenzyTimer, 5.5);
        this.sendToastTo(
          p,
          p.roleId === "guard"
            ? "开启紧急封门 + 押车齐射（全塔攻速暴涨5秒）！"
            : "开启符文封门修复（持续恢复门血量）！"
        );
        break;
      }
      case "claim_quest": {
        if (!p.alive || !p.questClaimable) return;
        const q = QUEST_STEPS[p.questStep];
        if (q) {
          p.gold += q.rewardGold;
          p.power += q.rewardPower;
          p.questStep = Math.min(QUEST_STEPS.length - 1, p.questStep + 1);
          p.questClaimable = false;
          this.refreshPlayerQuest(p);
        }
        break;
      }
      case "quick_signal": {
        const text = String(msg.text || "请求火力支援！").slice(0, 22);
        this.broadcastBanner(`◆[${p.name}]：${text}`);
        break;
      }
    }
  }

  private handleWorldInteraction(p: PlayerRuntime) {
    if (this.phase !== "ROAMING" && this.phase !== "HUNTING") return;

    // Ghost Spirit Crane support skill!
    if (p.isGhost) {
      if (p.repairSkillCd > 0) return;
      p.repairSkillCd = 9;
      this.tyrant.slowTimer = Math.max(this.tyrant.slowTimer, 2.5);
      // Heal nearest occupied intact room door
      let bestRoom: RoomRuntime | undefined;
      let bestDist = 999;
      for (const r of this.rooms) {
        if (r.doorBroken || !r.beds.some((b) => b.occupantId !== "")) continue;
        const d = Math.hypot(r.doorCol + 0.5 - p.x, r.doorRow + 0.5 - p.y);
        if (d < bestDist) {
          bestDist = d;
          bestRoom = r;
        }
      }
      if (bestRoom) {
        bestRoom.doorHp = Math.min(bestRoom.doorMaxHp, bestRoom.doorHp + bestRoom.doorMaxHp * 0.16);
        this.broadcastFx("res_pop", bestRoom.doorCol + 0.5, bestRoom.doorRow + 0.5, 16, "heal");
      }
      this.sendToastTo(p, "灵能纸鹤释放【护门冰咒】：减速乘务长并为队友修门！");
      return;
    }

    if (!p.alive || p.inBed || p.isConductorPlayer) return;

    // 1. Check nearby unsearched Loot Crate (instant complete if tapped manually)
    for (const c of this.lootCrates) {
      if (!c.active || c.searched) continue;
      if (Math.hypot(c.x - p.x, c.y - p.y) <= 2.3) {
        this.completeCrateSearchAndPopDrops(c, p);
        return;
      }
    }

    // 2. Check nearby Bulkhead Gate Switch & Head-Cab Decryption Box
    for (const bh of this.bulkheads) {
      if (Math.hypot(bh.switchX - p.x, bh.switchY - p.y) <= 2.5) {
        let msgParts: string[] = [];
        if (!bh.decrypted) {
          bh.decrypted = true;
          this.brakeDecryptPct = Math.min(100, this.brakeDecryptPct + 50);
          p.gold += 60;
          msgParts.push(`破译控速电箱(${this.brakeDecryptPct}%) +60币`);
          if (this.brakeDecryptPct >= 100 && !this.headCabOpen) {
            this.headCabOpen = true;
            this.broadcastBanner("【车头】1号车顶【车头驾驶室】已解锁！冲入车头拉闸即可通关下车！");
          }
        }
        if (bh.cooldown <= 0) {
          bh.closedTimer = 10.0;
          bh.cooldown = 22.0;
          msgParts.push("已拉下风挡气密闸门封路10秒");
          this.broadcastFx("door_slam", bh.switchX, bh.row + 0.5, 0, "");
        }
        if (msgParts.length > 0) {
          this.broadcastBanner(`★ [${p.name}] ${msgParts.join("，")}！`);
        } else {
          this.sendToastTo(p, `风挡闸门冷却中(${Math.ceil(bh.cooldown)}s)`);
        }
        return;
      }
    }

    // 3. Check Locomotive Head Emergency Brake Console
    if (this.headCabOpen && Math.hypot(this.map.headBrakePos.x - p.x, this.map.headBrakePos.y - p.y) <= 2.6) {
      this.brakeHoldSec = Math.min(this.brakeRequiredSec, this.brakeHoldSec + 2.5);
      this.broadcastFx("res_pop", this.map.headBrakePos.x, this.map.headBrakePos.y, Math.round((this.brakeHoldSec / this.brakeRequiredSec) * 100), "power");
      if (this.brakeHoldSec >= this.brakeRequiredSec) {
        this.endMatch(
          "SURVIVORS",
          "BRAKE_ESCAPED",
          "车头拉闸 · 提前下车大胜！",
          `【${p.name}】冲入1号车头拉满紧急制动阀，强行停靠黎明终点站！`
        );
      } else {
        this.broadcastBanner(`【车头】[${p.name}] 正在拉动车头紧急制动阀 (${Math.round((this.brakeHoldSec / this.brakeRequiredSec) * 100)}%)！`);
      }
    }
  }

  private handleRuleAction(p: PlayerRuntime) {
    if (!p.alive || p.isConductorPlayer || this.phase !== "HUNTING" || this.trainCycle !== "TUNNEL") return;
    if (p.usedRuleThisWave) {
      this.sendToastTo(p, "本轮隧道守则已响应过了！");
      return;
    }
    p.usedRuleThisWave = true;

    if (p.hasPass > 0) {
      p.hasPass -= 1;
      const bonusGold = 200;
      const bonusPower = 45;
      p.gold += bonusGold;
      p.power += bonusPower;
      p.frenzyTimer = Math.max(p.frenzyTimer, 9.0);

      // Reverse-fleece stun & true damage on Conductor!
      const shockDmg = Math.max(120, Math.round(this.tyrant.maxHp * 0.06));
      this.tyrant.hp = Math.max(1, this.tyrant.hp - shockDmg);
      p.damageDealt += shockDmg;
      this.tyrant.slowTimer = Math.max(this.tyrant.slowTimer, 3.0);
      this.broadcastFx("res_pop", p.x, p.y, bonusGold, "gold");
      this.broadcastBanner(`★ [${p.name}] 亮出特许通行证逆转守则！反薅乘务长 +${bonusGold}币 +${bonusPower}电！`);
      // Keep active item charge count synced if player brought act_fake_pass from Black Market
      const passItem = p.activeItems.find((a) => a.id === "act_fake_pass" && a.charges > 0);
      if (passItem) passItem.charges = Math.max(0, passItem.charges - 1);
    } else {
      if (p.roomId >= 0 && this.rooms[p.roomId] && !this.rooms[p.roomId].doorBroken) {
        const room = this.rooms[p.roomId];
        room.doorHp = Math.min(room.doorMaxHp, room.doorHp + room.doorMaxHp * 0.28);
        room.shieldTimer = Math.max(room.shieldTimer, 8.0);
      }
      p.gold += 30;
      this.sendToastTo(p, "遵守乘车守则：熄灯装睡！房门恢复28%血量并获8秒50%减伤护盾！");
    }
  }

  private handleUseShopItem(p: PlayerRuntime, itemId: string) {
    if (!p.alive || p.isConductorPlayer || (this.phase !== "ROAMING" && this.phase !== "HUNTING")) return;
    const entry = p.activeItems.find((a) => a.id === itemId && a.charges > 0);
    if (!entry) {
      this.sendToastTo(p, "该补给主动道具已用尽！");
      return;
    }

    if (itemId === "act_fake_pass") {
      if (this.phase !== "HUNTING" || this.trainCycle !== "TUNNEL") {
        this.sendToastTo(p, "【特许通行证】需在红雾隧道查票期间使用以发动【亮证反薅】！");
        return;
      }
      if (p.hasPass <= 0) p.hasPass = 1;
      this.handleRuleAction(p);
      return;
    }

    if (itemId === "act_brake_ring") {
      if (this.phase !== "HUNTING" || this.tyrant.state === "DEAD") {
        this.sendToastTo(p, "发车后乘务长现身时再拉动紧急制动拉环！");
        return;
      }
      entry.charges--;
      const dx = this.tyrant.x - p.x;
      const dy = this.tyrant.y - p.y;
      const len = Math.max(0.1, Math.hypot(dx, dy));
      this.tryMoveEntity(this.tyrant, this.tyrant.x + (dx / len) * 4.0, this.tyrant.y + (dy / len) * 4.0, true);
      this.tyrant.slowTimer = Math.max(this.tyrant.slowTimer, 3.5);
      this.broadcastFx("brake_wave", this.tyrant.x, this.tyrant.y, 35, "");
      this.broadcastBanner(`★ [${p.name}] 拉响【紧急制动拉环】！乘务长被震退定身3.5秒！`);
      return;
    }

    if (itemId === "act_cinnabar") {
      const room = p.roomId >= 0 ? this.rooms[p.roomId] : undefined;
      if (!room || room.doorBroken) {
        this.sendToastTo(p, "请先进入一间完好包厢后再使用【朱砂护盾包】！");
        return;
      }
      entry.charges--;
      room.doorHp = Math.min(room.doorMaxHp, room.doorHp + Math.round(room.doorMaxHp * 0.45));
      room.shieldTimer = Math.max(room.shieldTimer, 5.0);
      this.broadcastFx("cinnabar_shield", room.doorCol + 0.5, room.doorRow + 0.5, 45, `${room.roomId}`);
      this.broadcastBanner(`★ [${p.name}] 撒出【朱砂护盾包】！【${room.name}】门血+45%并获5秒护盾！`);
      return;
    }

    if (itemId === "act_decoy_lamp") {
      if (this.phase !== "HUNTING" || this.tyrant.state === "DEAD") {
        this.sendToastTo(p, "需在乘务长巡逻阶段抛出【星蓝诱饵灯】！");
        return;
      }
      entry.charges--;
      // Place visible glowing decoy lantern on a nearby corridor tile so player sees it & watches Boss get lured!
      let lx = p.x;
      let ly = p.y;
      if (p.roomId >= 0 && this.map.rooms[p.roomId]) {
        const rd = this.map.rooms[p.roomId];
        const baseCol = rd.outsideCol + 0.5;
        const baseRow = rd.outsideRow + 0.5;
        const offsets = [
          [0, -3],
          [0, 3],
          [0, -2],
          [0, 2],
          [0, 0],
        ];
        lx = baseCol;
        ly = baseRow;
        for (const [ox, oy] of offsets) {
          const tx = baseCol + ox;
          const ty = baseRow + oy;
          if (this.isWalkable(tx, ty, false) && this.getCurrentTileRoomId(tx, ty) < 0) {
            lx = tx;
            ly = ty;
            break;
          }
        }
      }
      this.decoyBeacon = { x: lx, y: ly, timer: 9.0 };
      this.tyrant.decoyLureTimer = Math.max(this.tyrant.decoyLureTimer, 9.0);
      this.tyrant.targetRoomId = -1;
      this.tyrant.path = [];
      this.broadcastFx("decoy_drop", lx, ly, 9, "");
      this.broadcastBanner(`★ [${p.name}] 抛出【星蓝诱饵灯】！星蓝诱饵灯在过道亮起并诱敌9秒！`);
      return;
    }

    if (itemId === "act_lockpick") {
      entry.charges--;
      p.lockpickTimer = Math.max(p.lockpickTimer, 18.0);
      p.gold += 35;
      this.broadcastFx("lockpick_buff", p.x, p.y, 35, "");
      this.sendToastTo(p, "启用【机械开箱器】：+35币，18秒内搜刮宝箱与破译电箱速度翻倍！");
      return;
    }

    if (itemId === "act_gate_key") {
      let bestBh: BulkheadRuntime | undefined;
      let bestDist = 999;
      for (const bh of this.bulkheads) {
        if (bh.closedTimer > 0) continue;
        const d = Math.hypot(bh.switchX - p.x, bh.switchY - p.y);
        if (d < bestDist) {
          bestDist = d;
          bestBh = bh;
        }
      }
      if (!bestBh) {
        this.sendToastTo(p, "所有风挡气密闸门当前均已封锁！");
        return;
      }
      entry.charges--;
      bestBh.closedTimer = 10.0;
      bestBh.cooldown = 16.0;
      this.broadcastFx("gate_shock", bestBh.switchX, bestBh.row + 0.5, 10, "");
      this.broadcastBanner(`★ [${p.name}] 使用【备用风挡密钥】远程落下风挡气密闸门封路10秒！`);
    }
  }

  private handleHumanConductorSkill(skillIdx: number) {
    const t = this.tyrant;
    if (t.state === "DEAD") return;

    if (skillIdx === 1 && t.skill1Cd <= 0) {
      t.skill1Cd = 15;
      t.berserkTimer = 5.0;
      this.broadcastBanner("◆乘务长开启【狂暴检票】！攻速与移速暴涨！");
      this.broadcastFx("tyrant_roar", t.x, t.y, 0, "");
    } else if (skillIdx === 2 && t.skill2Cd <= 0) {
      t.skill2Cd = 18;
      for (const r of this.rooms) {
        r.structures.forEach((s) => {
          if (Math.hypot(s.col + 0.5 - t.x, s.row + 0.5 - t.y) <= 6.2) {
            s.stunTimer = 3.0;
          }
        });
      }
      this.broadcastBanner("★ 乘务长释放【断电咆哮】！周围包厢武器瘫痪3秒！");
      this.broadcastFx("tyrant_roar", t.x, t.y, 0, "");
    } else if (skillIdx === 3 && t.skill3Cd <= 0) {
      const occ = this.rooms.filter((r) => !r.doorBroken && r.beds.some((b) => b.occupantId !== ""));
      if (occ.length > 0) {
        t.skill3Cd = 22;
        const pick = occ[Math.floor(Math.random() * occ.length)];
        const rd = this.map.rooms[pick.roomId];
        t.x = rd.outsideCol + 0.5;
        t.y = rd.outsideRow + 0.5;
        t.targetRoomId = pick.roomId;
        this.broadcastBanner(`◆乘务长化作红雾瞬移至【${pick.name}】门外！`);
        this.broadcastFx("tyrant_roar", t.x, t.y, 0, "");
      }
    }
  }

  private offerChipChoicesToSurvivors() {
    this.players.forEach((p) => {
      if (!p.alive || p.isConductorPlayer) return;
      if (p.pendingChips.length > 0) return;
      const pool = TICKET_CHIPS.filter((c) => !p.chips.includes(c.chipId));
      const source = pool.length >= 3 ? pool : TICKET_CHIPS;
      const shuffled = [...source].sort(() => Math.random() - 0.5).slice(0, 3);
      p.pendingChips = shuffled.map((c) => c.chipId);

      if (p.isBot && p.pendingChips.length > 0) {
        this.applyChipToPlayer(p, p.pendingChips[0]);
      }
    });
  }

  private applyChipToPlayer(p: PlayerRuntime, chipId: string) {
    p.pendingChips = [];
    if (!p.chips.includes(chipId)) p.chips.push(chipId);

    if (chipId === "chip_door_fort" && p.roomId >= 0) {
      const room = this.rooms[p.roomId];
      if (room && !room.doorBroken) {
        this.recalcRoomDoorMaxHp(room, true);
        room.doorHp = room.doorMaxHp;
      }
    } else if (chipId === "chip_power_surge") {
      p.power += 80;
    } else if (chipId === "chip_vip_pass") {
      p.gold += 220;
      p.hasPass += 1;
    }

    const def = TICKET_CHIPS.find((c) => c.chipId === chipId);
    if (def && !p.isBot) {
      this.sendToastTo(p, `已刻印车票词条：【${def.name}】！`);
    }
  }

  private shuffleArray<T>(arr: T[]): T[] {
    const out = arr.slice();
    for (let i = out.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      const tmp = out[i];
      out[i] = out[j];
      out[j] = tmp;
    }
    return out;
  }

  private spawnRandomizedStationLoot() {
    this.lootCrates.length = 0;

    const stationPool = this.shuffleArray(this.map.lootSpawnPoints.filter((s) => s.stationOnly));
    const carPoolAll = this.map.lootSpawnPoints.filter((s) => !s.stationOnly);
    // Prefer spots NOT used in the previous station stop so crates genuinely rotate around the train!
    const freshCar = this.shuffleArray(carPoolAll.filter((s) => !this.lastCrateCoordKeys.has(`${s.x},${s.y}`)));
    const prevCar = this.shuffleArray(carPoolAll.filter((s) => this.lastCrateCoordKeys.has(`${s.x},${s.y}`)));
    const carPool = [...freshCar, ...prevCar];

    const picked: Array<{ x: number; y: number; stationOnly: boolean }> = [];

    // 1~2 random Station Platform crates
    const stationCount = Math.random() < 0.55 ? 2 : 1;
    for (const sp of stationPool) {
      if (picked.length >= stationCount) break;
      picked.push(sp);
    }

    // 4 random Carriage interior crates spread cleanly across 1车/2车/3车 (>= 4.0 tiles apart)
    const targetInterior = 4;
    let interiorAdded = 0;
    for (const sp of carPool) {
      if (interiorAdded >= targetInterior) break;
      const tooClose = picked.some((p) => Math.hypot(p.x - sp.x, p.y - sp.y) < 4.0);
      if (tooClose) continue;
      picked.push(sp);
      interiorAdded++;
    }

    const kindDeck = this.shuffleArray<Array<"ticket_chest" | "vending" | "pass_box">[number]>([
      "pass_box",
      "ticket_chest",
      "vending",
      "ticket_chest",
      "pass_box",
      "vending",
    ]);

    this.lastCrateCoordKeys.clear();
    for (let i = 0; i < picked.length; i++) {
      const sp = picked[i];
      if (!sp.stationOnly) this.lastCrateCoordKeys.add(`${sp.x},${sp.y}`);
      this.lootCrates.push({
        id: `loot_${this.lootSeq++}`,
        x: sp.x,
        y: sp.y,
        kind: kindDeck[i % kindDeck.length],
        stationOnly: sp.stationOnly,
        active: true,
        searched: false,
        searchPct: 0,
        searchedAge: 0,
      });
    }
  }

  private spawnMidTunnelSurpriseLoot() {
    const activeInterior = this.lootCrates.filter((c) => !c.searched && !c.stationOnly);
    const toSpawn = Math.max(0, 2 - activeInterior.length);
    if (toSpawn <= 0) return;

    const carPool = this.shuffleArray(this.map.lootSpawnPoints.filter((s) => !s.stationOnly));
    const kinds: Array<"ticket_chest" | "vending" | "pass_box"> = ["ticket_chest", "pass_box", "vending"];
    let spawned = 0;
    for (const sp of carPool) {
      if (spawned >= toSpawn) break;
      const nearExisting = this.lootCrates.some((c) => Math.hypot(c.x - sp.x, c.y - sp.y) < 4.2);
      const nearBoss = Math.hypot(this.tyrant.x - sp.x, this.tyrant.y - sp.y) < 3.5;
      if (nearExisting || nearBoss) continue;
      this.lootCrates.push({
        id: `loot_${this.lootSeq++}`,
        x: sp.x,
        y: sp.y,
        kind: kinds[Math.floor(Math.random() * kinds.length)],
        stationOnly: false,
        active: true,
        searched: false,
        searchPct: 0,
        searchedAge: 0,
      });
      this.lastCrateCoordKeys.add(`${sp.x},${sp.y}`);
      spawned++;
    }
    if (spawned > 0) {
      this.broadcastBanner("★ 车厢过道随机刷出了神秘补给箱！（左上雷达黄点可见）");
    }
  }

  private completeCrateSearchAndPopDrops(c: LootCrateRuntime, opener?: PlayerRuntime) {
    if (c.searched) return;
    c.searched = true;
    c.searchPct = 100;

    let mul = opener && opener.roleId === "scavenger" ? 1.35 : 1.0;
    if (opener && opener.roomId >= 0 && this.map.rooms[opener.roomId]?.traitId === "SCAVENGE_BOOST") {
      mul += 0.25;
    }

    // Burst 2~3 physical glowing Ground Loot Drops onto nearby walkable floor tiles (like Ref Screenshot 5!)
    const offsets = [
      [-1.32, -0.22],
      [1.32, -0.22],
      [0.0, -1.35],
      [-1.15, 0.85],
      [1.15, 0.85],
      [0.0, 1.28],
    ];
    const validSpots: Array<{ x: number; y: number }> = [];
    for (const [ox, oy] of offsets) {
      const tx = c.x + ox;
      const ty = c.y + oy;
      if (this.isWalkable(tx, ty, false)) {
        validSpots.push({ x: tx, y: ty });
      }
    }
    if (opener) {
      validSpots.sort(
        (a, b) => Math.hypot(b.x - opener.x, b.y - opener.y) - Math.hypot(a.x - opener.x, a.y - opener.y)
      );
    }
    if (validSpots.length === 0) {
      validSpots.push({ x: c.x - 0.6, y: c.y }, { x: c.x + 0.6, y: c.y }, { x: c.x, y: c.y + 0.6 });
    }

    // Drop 1 & 2: Two glowing blue spirit-flame orbs + coin pouch!
    const s0 = validSpots[0 % validSpots.length];
    const s1 = validSpots[1 % validSpots.length];
    this.groundDrops.push({
      id: `drop_${this.dropSeq++}`,
      x: s0.x,
      y: s0.y,
      originX: c.x,
      originY: c.y,
      kind: "soul_blue",
      val: Math.round(28 * mul),
      age: 0,
    });
    this.groundDrops.push({
      id: `drop_${this.dropSeq++}`,
      x: s1.x,
      y: s1.y,
      originX: c.x,
      originY: c.y,
      kind: "gold_bag",
      val: Math.round(75 * mul),
      age: 0,
    });

    const passChance =
      opener && opener.chips.includes("chip_runner")
        ? 0.55
        : c.kind === "pass_box"
          ? opener?.roleId === "scavenger"
            ? 0.6
            : 0.35
          : opener?.roleId === "scavenger"
            ? 0.28
            : 0.14;
    const spawnPass = Math.random() < passChance;
    if (spawnPass) {
      const s2 = validSpots[2 % validSpots.length];
      this.groundDrops.push({
        id: `drop_${this.dropSeq++}`,
        x: s2.x,
        y: s2.y,
        originX: c.x,
        originY: c.y,
        kind: "pass_gold",
        val: 1,
        age: 0,
      });
    }

    this.broadcastFx("crate_burst", c.x, c.y, 0, c.kind);
  }

  private updateProximitySearchAndDrops(dt: number) {
    const walkers = Array.from(this.players.values()).filter(
      (p) => p.alive && !p.inBed && !p.isConductorPlayer && !p.isBot
    );

    // 1. Proximity Auto-Progress Ring on Loot Crates (only during HUNTING, auto-despawn opened boxes after 3.5s!)
    for (let i = this.lootCrates.length - 1; i >= 0; i--) {
      const c = this.lootCrates[i];
      if (c.searched) {
        c.searchedAge += dt;
        if (c.searchedAge >= 3.5) {
          this.lootCrates.splice(i, 1);
        }
        continue;
      }
      if (!c.active || this.phase !== "HUNTING") continue;
      const searcher = walkers.find((p) => Math.hypot(c.x - p.x, c.y - p.y) <= 1.85);
      if (searcher) {
        const lpMul = searcher.lockpickTimer > 0 ? 2.2 : 1.0;
        const spd = (searcher.roleId === "scavenger" ? 95 : 75) * lpMul;
        c.searchPct = Math.min(100, c.searchPct + spd * dt);
        if (c.searchPct >= 100) {
          searcher.cratesOpened += 1;
          this.completeCrateSearchAndPopDrops(c, searcher);
        }
      } else if (c.searchPct > 0) {
        c.searchPct = Math.max(0, c.searchPct - 40 * dt);
      }
    }

    // 2. Proximity Auto-Progress Ring on Bulkhead Switches / Decryption Boxes!
    for (const bh of this.bulkheads) {
      if (bh.decrypted && bh.cooldown > 0) {
        bh.searchPct = 0;
        continue;
      }
      const actor = walkers.find((p) => Math.hypot(bh.switchX - p.x, bh.switchY - p.y) <= 1.95);
      if (actor) {
        const lpMul = actor.lockpickTimer > 0 ? 2.2 : 1.0;
        bh.searchPct = Math.min(100, bh.searchPct + 75 * lpMul * dt);
        if (bh.searchPct >= 100) {
          bh.searchPct = 0;
          this.handleWorldInteraction(actor);
        }
      } else if (bh.searchPct > 0) {
        bh.searchPct = Math.max(0, bh.searchPct - 45 * dt);
      }
    }

    // 3. Walk-Over Ground Loot Drop Magnet Pickup!
    const allWalkers = Array.from(this.players.values()).filter(
      (p) => p.alive && !p.inBed && !p.isConductorPlayer
    );
    for (let i = this.groundDrops.length - 1; i >= 0; i--) {
      const d = this.groundDrops[i];
      d.age += dt;
      if (d.age < 0.65) continue; // Brief pop-out grace period so player sees glowing drops burst onto floor!
      if (d.age > 45) {
        this.groundDrops.splice(i, 1);
        continue;
      }
      const picker = allWalkers.find((p) => Math.hypot(d.x - p.x, d.y - p.y) <= 0.88);
      if (picker) {
        this.groundDrops.splice(i, 1);
        if (d.kind === "gold_bag") {
          picker.gold += d.val;
          this.broadcastFx("loot_pickup", d.x, d.y, d.val, `${picker.id},gold_bag`);
        } else if (d.kind === "soul_blue") {
          picker.power += d.val;
          this.broadcastFx("loot_pickup", d.x, d.y, d.val, `${picker.id},soul_blue`);
        } else if (d.kind === "pass_gold") {
          picker.hasPass += 1;
          picker.gold += 35;
          this.broadcastFx("loot_pickup", d.x, d.y, 1, `${picker.id},pass_gold`);
          this.sendToastTo(picker, "拾取【免检金章】！获得 1 张特许通行证 + 35列车币！");
        }
      }
    }
  }

  private checkStartRoaming() {
    const humans = Array.from(this.players.values()).filter((x) => !x.isBot);
    if (humans.length === 0) return;
    if (humans.every((h) => h.ready)) {
      this.fillRemainingSlotsWithBots();
      this.startRoamingPhase();
    }
  }

  private fillRemainingSlotsWithBots() {
    const usedSlots = new Set<number>(Array.from(this.players.values()).map((p) => p.slotIndex));
    const usedNames = new Set<string>(Array.from(this.players.values()).map((p) => p.name));
    const spawnOffsets = [
      [-1.1, 0.3],
      [1.1, 0.3],
      [-0.5, -0.4],
      [0.5, -0.4],
      [-1.6, -0.3],
      [1.6, -0.3],
    ];

    for (let slot = 0; slot < 6; slot++) {
      if (usedSlots.has(slot)) continue;
      const nameCandidate = AI_SURVIVOR_NAMES.find((n) => !usedNames.has(n)) || `乘客B${slot}`;
      usedNames.add(nameCandidate);
      const [ox, oy] = spawnOffsets[slot];
      const botId = `bot_${this.botSeq++}`;
      const roleId = PASSENGER_ROLES[slot % PASSENGER_ROLES.length].roleId;
      this.players.set(botId, {
        id: botId,
        slotIndex: slot,
        name: nameCandidate,
        avatarIdx: slot % 2,
        roleId,
        isConductorPlayer: false,
        isBot: true,
        ready: true,
        alive: true,
        isGhost: false,
        inBed: false,
        roomId: -1,
        bedIndex: -1,
        savedBedLevel: 1,
        x: this.map.survivorSpawn.x + ox,
        y: this.map.survivorSpawn.y + oy,
        gold: 0,
        power: 0,
        hasPass: 0,
        frenzyTimer: 0,
        usedRuleThisWave: false,
        chips: [],
        pendingChips: [],
        chipRerolls: 2,
        repairSkillCd: 0,
        questStep: 0,
        questClaimable: false,
        unlockedBuildings: Object.keys(BUILDING_DEFS),
        unlockedRoles: PASSENGER_ROLES.map((r) => r.roleId),
        activeItems: [],
        passiveItems: [],
        lockpickTimer: 0,
        freePaperBagUsed: false,
        damageDealt: 0,
        cratesOpened: 0,
        deathReason: "",
        botTargetRoomId: -1,
        botTargetBedIdx: 0,
        botPath: [],
        botThinkCd: 0.4 + slot * 0.2,
        botScavengeTargetId: "",
      });
    }
  }

  private startRoamingPhase() {
    this.phase = "ROAMING";
    this.trainCycle = "TUNNEL";
    this.stationOpen = false;
    this.countdownSec = 14;
    this.lootCrates.length = 0;
    this.groundDrops.length = 0;
    this.lastCrateCoordKeys.clear();
    this.midTunnelSpawnTimer = 0;
    this.decoyBeacon = null;

    // Position human Conductor inside Tail Red-Mist Vestibule!
    if (this.conductorPlayerId) {
      const cp = this.players.get(this.conductorPlayerId);
      if (cp) {
        cp.x = this.map.tyrantCageSpawn.x;
        cp.y = this.map.tyrantCageSpawn.y;
      }
    }

    this.assignInitialBotRooms();
    this.broadcastBanner("【发车倒计时】14秒后驶入红雾！快找空包厢锁门上床发育！");
    this.broadcastState();

    // Immediate visible match-start feedback for carried Black Market passives & unlocked wonders!
    this.players.forEach((p) => {
      if (p.isBot || p.isConductorPlayer) return;
      if (p.passiveItems.includes("pas_double_ticket")) {
        this.broadcastFx("shop_buff_pop", p.x, p.y, 50, "pas_double_ticket");
      }
      if (p.passiveItems.includes("pas_watch")) {
        this.broadcastFx("shop_buff_pop", p.x, p.y, 18, "pas_watch");
      }
      const unlockedBmNames: string[] = [];
      for (const def of Object.values(BUILDING_DEFS)) {
        if (def.category === "blackmarket" && def.requiresPassiveItem && p.passiveItems.includes(def.requiresPassiveItem)) {
          unlockedBmNames.push(def.name);
        }
      }
      if (unlockedBmNames.length > 0) {
        this.sendToastTo(p, `今日限定建筑已解锁：${unlockedBmNames.join("、")}（进包厢点地板[+]→今日补给建造！）`);
      }
    });
  }

  private assignInitialBotRooms() {
    const preferredOrder = [3, 4, 5, 6, 7, 8, 1, 2, 0];
    const availableBeds: Array<{ roomId: number; bedIdx: number }> = [];
    for (const rId of preferredOrder) {
      const r = this.rooms[rId];
      for (const b of r.beds) {
        availableBeds.push({ roomId: rId, bedIdx: b.bedIndex });
      }
    }

    let idx = 0;
    this.players.forEach((p) => {
      if (!p.isBot || p.isConductorPlayer) return;
      const pick = availableBeds[idx++ % availableBeds.length];
      p.botTargetRoomId = pick.roomId;
      p.botTargetBedIdx = pick.bedIdx;
      const bed = this.rooms[pick.roomId].beds[pick.bedIdx];
      p.botPath = findGridPath(
        this.map,
        p.x,
        p.y,
        bed.col,
        bed.row,
        true,
        new Set(),
        this.getClosedBulkheadSet(),
        this.stationOpen,
        this.headCabOpen
      );
    });
  }

  private enterTunnelPhase() {
    this.trainCycle = "TUNNEL";
    this.stationOpen = false;
    this.cycleTimer = 38;
    this.waveIndex += 1;
    // Despawn Station Platform crates & opened boxes; schedule a mid-Tunnel random surprise drop!
    for (let i = this.lootCrates.length - 1; i >= 0; i--) {
      if (this.lootCrates[i].stationOnly || this.lootCrates[i].searched) {
        this.lootCrates.splice(i, 1);
      }
    }
    this.midTunnelSpawnTimer = 13 + Math.random() * 6;

    // Sweep anyone still standing outside on the platform (x < 2.2) back into the vestibule with a warning!
    this.players.forEach((p) => {
      p.usedRuleThisWave = false;
      if (p.alive && !p.inBed && !p.isConductorPlayer && p.x < 2.3) {
        p.x = 3.6;
        p.y = 15.5;
        this.sendToastTo(p, "发车气密门强行关闭！你被气浪推回车厢玄关！");
      }
    });

    const rule = TRAIN_RULES[(this.waveIndex - 1) % TRAIN_RULES.length];
    this.activeRuleId = rule.ruleId;
    this.activeRuleText = rule.broadcastText;
    this.broadcastBanner(`【红雾查票 · 别出门】乘务长出笼！躺床锁门造炮台防御！`);
    this.broadcastFx("tyrant_roar", this.tyrant.x, this.tyrant.y, 0, "");
  }

  private enterStationPhase() {
    this.trainCycle = "STATION";
    this.stationOpen = true;
    this.cycleTimer = 18;
    this.activeRuleId = "";
    this.activeRuleText = "";
    this.stationName = STATION_NAMES[this.waveIndex % STATION_NAMES.length];

    // Conductor retreats to Tail Car during Station Stop so passengers can pick chips & scavenge!
    this.tyrant.targetRoomId = -1;
    this.tyrant.state = "HUNTING";
    this.tyrant.path = findGridPath(
      this.map,
      this.tyrant.x,
      this.tyrant.y,
      this.map.tyrantCageSpawn.x,
      this.map.tyrantCageSpawn.y,
      false,
      this.getClosedRoomSet(),
      this.getClosedBulkheadSet(),
      false,
      this.headCabOpen
    );

    this.midTunnelSpawnTimer = 0;
    this.spawnRandomizedStationLoot();
    this.offerChipChoicesToSurvivors();

    this.broadcastBanner(`【安全靠站 · 18秒】各节车厢随机刷新补给箱！快点右下[下铺搜刮]开箱/破电箱！`);
  }

  private tick(dt: number) {
    if (this.phase === "ENDED") return;

    if (this.phase === "MATCHING") {
      if (!this.isPrivateFriendRoom && this.players.size < 6) {
        this.botFillTimer -= dt;
        if (this.botFillTimer <= 0) {
          this.botFillTimer = 0.65;
          this.spawnOneMatchingBot();
        }
      }
      this.broadcastState();
      return;
    }

    // Update Bulkhead timers & Decoy Beacon
    for (const bh of this.bulkheads) {
      if (bh.closedTimer > 0) bh.closedTimer = Math.max(0, bh.closedTimer - dt);
      if (bh.cooldown > 0) bh.cooldown = Math.max(0, bh.cooldown - dt);
    }
    if (this.decoyBeacon) {
      this.decoyBeacon.timer -= dt;
      if (this.decoyBeacon.timer <= 0) this.decoyBeacon = null;
    }

    if (this.phase === "ROAMING") {
      // Fast-forward boring waiting once all human passengers are tucked safely into bed!
      const humanPassengers = Array.from(this.players.values()).filter((p) => !p.isBot && !p.isConductorPlayer && p.alive);
      if (humanPassengers.length > 0 && humanPassengers.every((p) => p.inBed) && this.countdownSec > 3.2) {
        this.countdownSec = 3.2;
      }

      const prevCeil = Math.ceil(this.countdownSec);
      this.countdownSec = Math.max(0, this.countdownSec - dt);
      const currCeil = Math.ceil(this.countdownSec);
      if (currCeil <= 6 && currCeil > 0 && currCeil < prevCeil) {
        this.broadcastFx("countdown_beep", 0, 0, currCeil, "");
      }

      this.updateBotRoaming(dt);
      this.updateEconomyAndStructures(dt);

      if (this.countdownSec <= 0) {
        this.phase = "HUNTING";
        this.tyrant.state = "HUNTING";
        this.enterTunnelPhase();
      }
      this.broadcastState();
      return;
    }

    // Phase === "HUNTING"
    this.matchElapsedSec += dt;
    if (this.trainCycle === "TUNNEL" && this.midTunnelSpawnTimer > 0) {
      this.midTunnelSpawnTimer -= dt;
      if (this.midTunnelSpawnTimer <= 0) {
        this.spawnMidTunnelSurpriseLoot();
      }
    }
    const prevCycleCeil = Math.ceil(this.cycleTimer);
    this.cycleTimer -= dt;
    const currCycleCeil = Math.ceil(this.cycleTimer);
    if (this.trainCycle === "STATION" && currCycleCeil <= 6 && currCycleCeil > 0 && currCycleCeil < prevCycleCeil) {
      if (currCycleCeil === 6) {
        this.broadcastBanner("[警报] 汽笛拉响！6秒后发车进红雾，在外乘客快跑回包厢锁门！");
      }
      this.broadcastFx("countdown_beep", 0, 0, currCycleCeil, "");
    }
    if (this.cycleTimer <= 0) {
      if (this.trainCycle === "TUNNEL") this.enterStationPhase();
      else this.enterTunnelPhase();
    }

    // Passive Head-Cab Brake Hold progress when any alive survivor stands at the brake console!
    if (this.headCabOpen) {
      const holder = Array.from(this.players.values()).find(
        (p) => p.alive && !p.inBed && !p.isConductorPlayer && Math.hypot(this.map.headBrakePos.x - p.x, this.map.headBrakePos.y - p.y) <= 2.4
      );
      if (holder) {
        this.brakeHoldSec = Math.min(this.brakeRequiredSec, this.brakeHoldSec + dt * 1.4);
        if (this.brakeHoldSec >= this.brakeRequiredSec) {
          this.endMatch(
            "SURVIVORS",
            "BRAKE_ESCAPED",
            "车头拉闸 · 提前下车大胜！",
            `【${holder.name}】冲入1号车头拉满紧急制动阀，强行停靠黎明终点站！`
          );
          return;
        }
      }
    }

    this.updateBotRoaming(dt);
    this.updateProximitySearchAndDrops(dt);
    this.updateEconomyAndStructures(dt);
    this.updateBotBuildingAI(dt);
    if (this.conductorPlayerId) {
      this.updateHumanConductorCombat(dt);
    } else {
      this.updateTyrantAI(dt);
    }

    // Final Dawn Terminal Arrival at 3m30s (210s)
    if (this.matchElapsedSec >= this.matchDurationSec && (this.phase as string) !== "ENDED") {
      this.endMatch(
        "SURVIVORS",
        "DAWN_SURVIVED",
        "抵达黎明终点站 · 生还获胜！",
        "你们成功熬过 3分30秒 红雾死循环，专列安全抵达黎明站点！"
      );
    }

    this.broadcastState();
  }

  private spawnOneMatchingBot() {
    const usedSlots = new Set<number>(Array.from(this.players.values()).map((p) => p.slotIndex));
    const usedNames = new Set<string>(Array.from(this.players.values()).map((p) => p.name));
    for (let slot = 0; slot < 6; slot++) {
      if (usedSlots.has(slot)) continue;
      const nameCandidate = AI_SURVIVOR_NAMES.find((n) => !usedNames.has(n)) || `乘客B${slot}`;
      const botId = `bot_${this.botSeq++}`;
      const roleId = PASSENGER_ROLES[slot % PASSENGER_ROLES.length].roleId;
      this.players.set(botId, {
        id: botId,
        slotIndex: slot,
        name: nameCandidate,
        avatarIdx: slot % 2,
        roleId,
        isConductorPlayer: false,
        isBot: true,
        ready: true,
        alive: true,
        isGhost: false,
        inBed: false,
        roomId: -1,
        bedIndex: -1,
        savedBedLevel: 1,
        x: this.map.survivorSpawn.x,
        y: this.map.survivorSpawn.y,
        gold: 0,
        power: 0,
        hasPass: 0,
        frenzyTimer: 0,
        usedRuleThisWave: false,
        chips: [],
        pendingChips: [],
        chipRerolls: 2,
        repairSkillCd: 0,
        questStep: 0,
        questClaimable: false,
        unlockedBuildings: Object.keys(BUILDING_DEFS),
        unlockedRoles: PASSENGER_ROLES.map((r) => r.roleId),
        activeItems: [],
        passiveItems: [],
        lockpickTimer: 0,
        freePaperBagUsed: false,
        damageDealt: 0,
        cratesOpened: 0,
        deathReason: "",
        botTargetRoomId: -1,
        botTargetBedIdx: 0,
        botPath: [],
        botThinkCd: 0.5,
        botScavengeTargetId: "",
      });
      return;
    }
  }

  private updateBotRoaming(dt: number) {
    const closedSet = this.getClosedRoomSet();
    const closedBh = this.getClosedBulkheadSet();

    this.players.forEach((p) => {
      if (!p.isBot || !p.alive || p.inBed || p.isConductorPlayer) return;

      const targetRoom = p.botTargetRoomId >= 0 ? this.rooms[p.botTargetRoomId] : undefined;
      const targetBed = targetRoom?.beds[p.botTargetBedIdx];
      if (!targetRoom || targetRoom.doorBroken || !targetBed || targetBed.occupantId !== "") {
        const alt = this.findFreeBedForBot();
        if (!alt) return;
        p.botTargetRoomId = alt.roomId;
        p.botTargetBedIdx = alt.bedIdx;
        const b = this.rooms[alt.roomId].beds[alt.bedIdx];
        p.botPath = findGridPath(this.map, p.x, p.y, b.col, b.row, false, closedSet, closedBh, this.stationOpen, this.headCabOpen);
      }

      if (p.botPath.length > 0) {
        const wp = p.botPath[0];
        const dx = wp.x - p.x;
        const dy = wp.y - p.y;
        const dist = Math.hypot(dx, dy);
        const step = 4.7 * dt;
        if (dist <= step) {
          p.x = wp.x;
          p.y = wp.y;
          p.botPath.shift();
        } else {
          p.x += (dx / dist) * step;
          p.y += (dy / dist) * step;
        }
      } else {
        const r = this.rooms[p.botTargetRoomId];
        const b = r?.beds[p.botTargetBedIdx];
        if (r && b && b.occupantId === "" && !r.doorBroken) {
          b.occupantId = p.id;
          b.level = Math.max(b.level, p.savedBedLevel);
          p.inBed = true;
          p.roomId = r.roomId;
          p.bedIndex = b.bedIndex;
          p.x = b.col + 0.5;
          p.y = b.row + 0.5;
          r.doorClosed = true;
        }
      }
    });
  }

  private findFreeBedForBot(): { roomId: number; bedIdx: number } | null {
    for (const r of this.rooms) {
      if (r.doorBroken) continue;
      for (const b of r.beds) {
        if (b.occupantId === "") return { roomId: r.roomId, bedIdx: b.bedIndex };
      }
    }
    return null;
  }

  private updateEconomyAndStructures(dt: number) {
    this.players.forEach((p) => {
      if (p.repairSkillCd > 0) p.repairSkillCd = Math.max(0, p.repairSkillCd - dt);
      if (p.frenzyTimer > 0) p.frenzyTimer = Math.max(0, p.frenzyTimer - dt);
      if (p.lockpickTimer > 0) p.lockpickTimer = Math.max(0, p.lockpickTimer - dt);
    });

    if (this.tyrant.skill1Cd > 0) this.tyrant.skill1Cd = Math.max(0, this.tyrant.skill1Cd - dt);
    if (this.tyrant.skill2Cd > 0) this.tyrant.skill2Cd = Math.max(0, this.tyrant.skill2Cd - dt);
    if (this.tyrant.skill3Cd > 0) this.tyrant.skill3Cd = Math.max(0, this.tyrant.skill3Cd - dt);

    for (const r of this.rooms) {
      if (r.doorBroken) continue;
      const rd = this.map.rooms[r.roomId];
      if (r.shieldTimer > 0) r.shieldTimer = Math.max(0, r.shieldTimer - dt);

      if (r.repairBuffTimer > 0) {
        r.repairBuffTimer = Math.max(0, r.repairBuffTimer - dt);
        r.doorHp = Math.min(r.doorMaxHp, r.doorHp + r.doorMaxHp * 0.055 * dt);
      }
      if (rd.traitId === "ARMOR_COAT") {
        r.doorHp = Math.min(r.doorMaxHp, r.doorHp + r.doorMaxHp * 0.015 * dt);
      }

      // Check chip_dual_soul passive door heal
      const hasDualSoul = r.beds.some((b) => {
        const occ = b.occupantId ? this.players.get(b.occupantId) : undefined;
        return occ && occ.chips.includes("chip_dual_soul");
      });
      if (hasDualSoul) {
        r.doorHp = Math.min(r.doorMaxHp, r.doorHp + r.doorMaxHp * 0.025 * dt);
      }

      r.structures.forEach((s) => {
        if (s.stunTimer > 0) s.stunTimer = Math.max(0, s.stunTimer - dt);
        if (s.altarCd && s.altarCd > 0) s.altarCd = Math.max(0, s.altarCd - dt);
        if (s.typeId === "repair_bench" && s.stunTimer <= 0) {
          const def = BUILDING_DEFS.repair_bench.levels[Math.min(1, s.level - 1)];
          r.doorHp = Math.min(r.doorMaxHp, r.doorHp + r.doorMaxHp * (def.repairPctPerSec || 0.025) * dt);
        }
      });
    }

    // 1.0-second discrete resource ticks
    this.econAccumSec += dt;
    if (this.econAccumSec >= 1.0) {
      this.econAccumSec -= 1.0;
      for (const r of this.rooms) {
        if (r.doorBroken) continue;
        const rd = this.map.rooms[r.roomId];
        const activeSleepers = r.beds.filter((b) => b.occupantId !== "" && this.players.get(b.occupantId)?.alive).length;
        const dualSyncBonus = rd.traitId === "DUAL_SYNC" && activeSleepers >= 2 ? 0.25 : 0;

        // Compute room-wide auras from built Black Market Wonders (bm_gold_clock & bm_spirit_bell)
        let roomBedGoldAura = 0;
        let roomPowerAura = 0;
        r.structures.forEach((s) => {
          if (s.stunTimer > 0) return;
          const cat = BUILDING_DEFS[s.typeId];
          if (!cat) return;
          const lvl = cat.levels[Math.min(cat.levels.length - 1, s.level - 1)];
          if (lvl.bedGoldAuraPct) roomBedGoldAura += lvl.bedGoldAuraPct;
          if (lvl.powerAuraPct) roomPowerAura += lvl.powerAuraPct;
        });

        for (const b of r.beds) {
          if (!b.occupantId) continue;
          const p = this.players.get(b.occupantId);
          if (!p || !p.alive) continue;
          const bedDef = BED_LEVELS[Math.min(BED_LEVELS.length - 1, b.level - 1)];
          let goldMul =
            1.0 +
            dualSyncBonus +
            roomBedGoldAura +
            (p.chips.includes("chip_bed_boost") ? 0.35 : 0);
          const addG = Math.max(1, Math.round((bedDef.goldPerSec || 2) * goldMul));
          p.gold += addG;
          this.broadcastFx("res_pop", b.col + 0.5, b.row + 0.5, addG, "gold");

          // Built-in Pantograph Power Cabin + Medium Role innate power!
          let innatePower = (rd.traitId === "POWER_GRID" ? 2 : 0) + (p.roleId === "medium" ? 1 : 0);
          if (innatePower > 0) {
            p.power += innatePower;
            this.broadcastFx("res_pop", b.col + 0.5, b.row + 0.5, innatePower, "power");
          }
        }

        r.structures.forEach((s) => {
          const owner = this.players.get(s.ownerId);
          if (!owner || !owner.alive) return;
          const cat = BUILDING_DEFS[s.typeId];
          if (!cat) return;
          const lvl = cat.levels[Math.min(cat.levels.length - 1, s.level - 1)];
          if (lvl.powerPerSec && lvl.powerPerSec > 0) {
            const pMul =
              1.0 +
              (owner.chips.includes("chip_power_surge") ? 0.45 : 0) +
              (s.typeId === "bm_spirit_bell" ? 0 : roomPowerAura);
            const addP = Math.max(1, Math.round(lvl.powerPerSec * pMul));
            owner.power += addP;
            this.broadcastFx("res_pop", s.col + 0.5, s.row + 0.5, addP, "power");
          }
          if (lvl.goldPerSec && lvl.goldPerSec > 0) {
            owner.gold += lvl.goldPerSec;
            this.broadcastFx("res_pop", s.col + 0.5, s.row + 0.5, lvl.goldPerSec, "gold");
          }
        });
      }
    }

    // Combat vs Conductor Boss
    if (this.tyrant.state === "CAGED" || this.tyrant.state === "DEAD") return;

    const surgeRuleBonus = this.trainCycle === "TUNNEL" && this.activeRuleId === "rule_surge" ? 0.4 : 0;

    for (const r of this.rooms) {
      if (r.doorBroken) continue;
      const rd = this.map.rooms[r.roomId];
      let roomAuraBonus = 0;
      const roomRangeBonus =
        (rd.traitId === "FIRE_CONTROL" ? 1.2 : 0) +
        (r.beds.some((b) => b.occupantId && this.players.get(b.occupantId)?.chips.includes("chip_dual_soul")) ? 1.5 : 0);

      r.structures.forEach((s) => {
        if (s.typeId === "overclock_core") {
          const st = BUILDING_DEFS.overclock_core.levels[Math.min(1, s.level - 1)];
          roomAuraBonus += st.speedAuraPct || 0;
        } else if (s.typeId === "emp_slow") {
          const st = BUILDING_DEFS.emp_slow.levels[Math.min(1, s.level - 1)];
          if (Math.hypot(this.tyrant.x - (s.col + 0.5), this.tyrant.y - (s.row + 0.5)) <= (st.range || 5) + roomRangeBonus) {
            this.tyrant.slowTimer = Math.max(this.tyrant.slowTimer, 0.5);
          }
        }
      });

      r.structures.forEach((s) => {
        if (s.stunTimer > 0) return;
        if (s.typeId !== "sentry_gun" && s.typeId !== "steam_valve" && s.typeId !== "eye_drone" && s.typeId !== "bm_flare_cannon") return;

        const cat = BUILDING_DEFS[s.typeId];
        const def = cat.levels[Math.min(cat.levels.length - 1, s.level - 1)];
        const owner = this.players.get(s.ownerId);
        const ownerSpdBonus =
          (owner?.chips.includes("chip_turret_spd") ? 0.25 : 0) + (owner && owner.frenzyTimer > 0 ? 0.6 : 0);

        s.fireCd -= dt * (1 + roomAuraBonus + ownerSpdBonus);
        if (s.fireCd > 0) return;

        const dist = Math.hypot(this.tyrant.x - (s.col + 0.5), this.tyrant.y - (s.row + 0.5));
        if (dist <= (def.range || 4.6) + roomRangeBonus) {
          s.fireCd = def.fireInterval || 0.8;
          let dmgMul = 1.0 + (owner?.roleId === "guard" ? 0.2 : 0) + (owner?.chips.includes("chip_vip_pass") ? 0.35 : 0);
          let isExecuteCrit = false;
          if (s.typeId === "bm_flare_cannon" && this.tyrant.hp < this.tyrant.maxHp * 0.5) {
            dmgMul += def.executeBonusPct || 0.5;
            isExecuteCrit = true;
          }
          if (s.typeId === "eye_drone" || s.typeId === "bm_flare_cannon") dmgMul += surgeRuleBonus;
          let dmg = Math.round((def.damage || 6) * dmgMul);
          if (owner?.chips.includes("chip_thunder")) dmg += 22;

          this.tyrant.hp = Math.max(0, this.tyrant.hp - dmg);
          if (owner) owner.damageDealt += dmg;

          // Steam Valve Knockback!
          if (s.typeId === "steam_valve" && def.knockbackDist) {
            const kdx = this.tyrant.x - (s.col + 0.5);
            const kdy = this.tyrant.y - (s.row + 0.5);
            const kl = Math.max(0.1, Math.hypot(kdx, kdy));
            this.tryMoveEntity(
              this.tyrant,
              this.tyrant.x + (kdx / kl) * def.knockbackDist,
              this.tyrant.y + (kdy / kl) * def.knockbackDist,
              true
            );
            this.tyrant.slowTimer = Math.max(this.tyrant.slowTimer, 0.9);
          }

          // Eye Drone steals 3 Ticket Coins per hit!
          if (s.typeId === "eye_drone" && owner) {
            owner.gold += 3;
          }

          if (s.typeId === "bm_flare_cannon") {
            this.broadcastFx(
              "flare_shot",
              s.col + 0.5,
              s.row + 0.5,
              dmg,
              `${this.tyrant.x.toFixed(2)},${this.tyrant.y.toFixed(2)},${s.level},${isExecuteCrit ? 1 : 0}`
            );
          } else {
            this.broadcastFx(
              "bullet_shot",
              s.col + 0.5,
              s.row + 0.5,
              dmg,
              `${this.tyrant.x.toFixed(2)},${this.tyrant.y.toFixed(2)},${s.typeId === "eye_drone" ? 6 : s.level}`
            );
          }

          if (this.tyrant.hp <= 0 && this.tyrant.state !== "DEAD") {
            this.tyrant.state = "DEAD";
            const killer = owner ? owner.name : "乘客防线";
            this.endMatch(
              "SURVIVORS",
              "BOSS_KILLED",
              "击溃无面乘务长 · 乘客大胜！",
              `【${killer}】的防线炮火完成最后一击，彻底击溃无面乘务长！`
            );
          }
        } else {
          s.fireCd = 0.12;
        }
      });
    }
  }

  private updateHumanConductorCombat(dt: number) {
    const t = this.tyrant;
    if (t.state === "DEAD") return;
    if (t.berserkTimer > 0) t.berserkTimer = Math.max(0, t.berserkTimer - dt);
    if (t.slowTimer > 0) t.slowTimer = Math.max(0, t.slowTimer - dt);

    const lvlDef = TYRANT_LEVELS[Math.min(TYRANT_LEVELS.length - 1, t.level - 1)];
    t.attackCd = Math.max(0, t.attackCd - dt);

    // 1. Hit any survivor caught walking in corridors!
    const corridorPrey = Array.from(this.players.values()).find(
      (p) => p.alive && !p.inBed && !p.isConductorPlayer && Math.hypot(p.x - t.x, p.y - t.y) < 0.95
    );
    if (corridorPrey && t.attackCd <= 0) {
      t.attackCd = 0.7;
      this.eliminateSurvivor(corridorPrey, "在过道逗留时被无面乘务长正面抓获！");
      return;
    }

    // 2. Auto-strike nearby closed occupied compartment door!
    let nearRoom: RoomRuntime | undefined;
    for (const r of this.rooms) {
      if (r.doorBroken || !r.doorClosed) continue;
      if (Math.hypot(r.doorCol + 0.5 - t.x, r.doorRow + 0.5 - t.y) <= 1.55) {
        nearRoom = r;
        break;
      }
    }

    if (nearRoom) {
      t.state = "ATTACKING";
      t.targetRoomId = nearRoom.roomId;
      if (t.attackCd <= 0) {
        const berserkMul = t.berserkTimer > 0 ? 0.48 : 1.0;
        const slowMul = t.slowTimer > 0 ? 1.45 : 1.0;
        t.attackCd = lvlDef.attackInterval * berserkMul * slowMul;
        this.applyConductorDoorStrike(nearRoom, lvlDef.damage);
      }
    } else {
      t.state = "HUNTING";
      t.targetRoomId = -1;
    }
  }

  private applyConductorDoorStrike(r: RoomRuntime, rawDmg: number) {
    const t = this.tyrant;
    const shieldMul = r.shieldTimer > 0 ? 0.5 : 1.0;
    let rivetReduce = 0;
    r.structures.forEach((s) => {
      if (s.typeId === "bm_rivet_wall" && s.stunTimer <= 0) {
        const def = BUILDING_DEFS.bm_rivet_wall.levels[Math.min(2, s.level - 1)];
        rivetReduce += def.doorReducePct || 0.15;
      }
    });
    rivetReduce = Math.min(0.55, rivetReduce);
    const actualDmg = Math.max(1, Math.round(rawDmg * shieldMul * (1.0 - rivetReduce)));
    r.doorHp = Math.max(0, r.doorHp - actualDmg);
    t.xpHits += 1;
    this.broadcastFx("claw_hit", r.doorCol + 0.5, r.doorRow + 0.5, actualDmg, "");
    if (rivetReduce > 0) {
      this.broadcastFx("rivet_spark", r.doorCol + 0.5, r.doorRow + 0.5, Math.round(rivetReduce * 100), "");
    }

    // Thorns Reflection (talisman_thorn + chip_vamp_door)!
    let thornsTotal = 0;
    r.structures.forEach((s) => {
      if (s.typeId === "talisman_thorn" && s.stunTimer <= 0) {
        const st = BUILDING_DEFS.talisman_thorn.levels[Math.min(2, s.level - 1)];
        thornsTotal += st.thornsDmg || 30;
      }
    });
    for (const b of r.beds) {
      const occ = b.occupantId ? this.players.get(b.occupantId) : undefined;
      if (occ && occ.chips.includes("chip_vamp_door")) {
        thornsTotal += r.doorLevel * 35;
      }
    }
    if (thornsTotal > 0) {
      t.hp = Math.max(0, t.hp - thornsTotal);
      this.broadcastFx("bullet_shot", r.doorCol + 0.5, r.doorRow + 0.5, thornsTotal, `${t.x.toFixed(2)},${t.y.toFixed(2)},5`);
      if (t.hp <= 0 && t.state !== "DEAD") {
        t.state = "DEAD";
        this.endMatch(
          "SURVIVORS",
          "BOSS_KILLED",
          "击溃无面乘务长 · 乘客大胜！",
          `【${r.name}】的雷符与反震门环反伤完成了最后一击，彻底轰碎乘务长！`
        );
        return;
      }
    }

    // Level up Conductor smoothly
    const desiredLvl = Math.min(
      TYRANT_LEVELS.length,
      Math.max(1 + Math.floor(t.xpHits / 20), 1 + Math.floor(this.matchElapsedSec / 55))
    );
    if (desiredLvl > t.level) {
      const nextDef = TYRANT_LEVELS[desiredLvl - 1];
      const hpDiff = nextDef.maxHp - t.maxHp;
      t.level = desiredLvl;
      t.title = nextDef.title;
      t.maxHp = nextDef.maxHp;
      t.hp = Math.min(t.maxHp, t.hp + hpDiff);
      this.broadcastBanner(`◆无面乘务长异化升级：${t.title}`);
      this.broadcastFx("tyrant_roar", t.x, t.y, t.level, "");
    }

    // Check Paper Altar (rechargeable Black Market wonder) and Paper Decoy before shattering door!
    if (r.doorHp <= 0) {
      let readyAltar: StructureRuntime | undefined;
      r.structures.forEach((s) => {
        if (s.typeId === "bm_paper_altar" && (s.altarCd || 0) <= 0 && !readyAltar) {
          readyAltar = s;
        }
      });
      if (readyAltar) {
        const aDef = BUILDING_DEFS.bm_paper_altar.levels[Math.min(2, readyAltar.level - 1)];
        const revPct = aDef.reviveDoorPct || 0.65;
        readyAltar.altarCd = aDef.reviveCdSec || 45;
        r.doorHp = Math.round(r.doorMaxHp * revPct);
        r.shieldTimer = Math.max(r.shieldTimer, 4.5);
        t.slowTimer = Math.max(t.slowTimer, 2.8);
        if (readyAltar.level >= 3) {
          const dx = t.x - (r.doorCol + 0.5);
          const dy = t.y - (r.doorRow + 0.5);
          const len = Math.max(0.1, Math.hypot(dx, dy));
          this.tryMoveEntity(t, t.x + (dx / len) * 2.8, t.y + (dy / len) * 2.8, true);
        }
        this.broadcastBanner(`★【${r.name}】千纸替身台触发免死！房门回血${Math.round(revPct * 100)}%（${readyAltar.altarCd}秒后自动重充）！`);
        this.broadcastFx("altar_revive", readyAltar.col + 0.5, readyAltar.row + 0.5, Math.round(revPct * 100), `${r.doorCol + 0.5},${r.doorRow + 0.5}`);
        return;
      }

      let decoyKey = "";
      let revivePct = 0;
      r.structures.forEach((s, k) => {
        if (s.typeId === "paper_decoy" && !decoyKey) {
          decoyKey = k;
          const dDef = BUILDING_DEFS.paper_decoy.levels[Math.min(1, s.level - 1)];
          revivePct = dDef.reviveDoorPct || 0.6;
        }
      });

      if (decoyKey) {
        r.structures.delete(decoyKey);
        r.doorHp = Math.round(r.doorMaxHp * revivePct);
        r.shieldTimer = 4.0;
        t.slowTimer = 2.5;
        this.broadcastBanner(`★【${r.name}】替身纸人炸裂挡灾！包厢门瞬间恢复${Math.round(revivePct * 100)}%血量！`);
        this.broadcastFx("altar_revive", r.doorCol + 0.5, r.doorRow + 0.5, Math.round(revivePct * 100), `${r.doorCol + 0.5},${r.doorRow + 0.5}`);
        return;
      }

      this.shatterRoomDoorAndEliminate(r);
    }
  }

  private updateBotBuildingAI(dt: number) {
    this.players.forEach((p) => {
      if (!p.isBot || !p.alive || !p.inBed || p.roomId < 0) return;
      p.botThinkCd -= dt;
      if (p.botThinkCd > 0) return;
      // Slower & bounded bot defense so AI teammates never off-screen melt the Conductor before the human feels pressure!
      p.botThinkCd = 2.0 + Math.random() * 1.1;

      const room = this.rooms[p.roomId];
      if (!room || room.doorBroken) return;
      const bed = room.beds[p.bedIndex];
      if (!bed) return;

      const underAttack = this.tyrant.targetRoomId === room.roomId;

      if (underAttack && room.doorHp < room.doorMaxHp * 0.45 && p.repairSkillCd <= 0) {
        p.repairSkillCd = 28;
        room.repairBuffTimer = 5.0;
      }

      if (room.doorLevel < Math.min(5, DOOR_LEVELS.length)) {
        const nextDoor = DOOR_LEVELS[room.doorLevel];
        if ((underAttack || room.doorLevel <= bed.level) && p.gold >= nextDoor.costGold && p.power >= nextDoor.costPower) {
          this.tryUpgradeDoor(p);
          return;
        }
      }

      let turrets = 0;
      let gens = 0;
      room.structures.forEach((s) => {
        if (s.ownerId === p.id) {
          if (s.typeId === "sentry_gun") turrets++;
          if (s.typeId === "fusion_gen") gens++;
        }
      });

      if (turrets < 2 && p.gold >= 8) {
        const spot = this.pickBotBuildSpot(room, true);
        if (spot && this.tryBuildStructure(p, spot.col, spot.row, "sentry_gun")) return;
      }

      if (!underAttack && bed.level < Math.min(5, BED_LEVELS.length)) {
        const nextBed = BED_LEVELS[bed.level];
        if ((!nextBed.reqDoorLevel || room.doorLevel >= nextBed.reqDoorLevel) && p.gold >= nextBed.costGold && p.power >= nextBed.costPower) {
          if (this.tryUpgradeBed(p)) return;
        }
      }

      if (bed.level >= 3 && gens < 1 && p.gold >= 110) {
        const spot = this.pickBotBuildSpot(room, false);
        if (spot && this.tryBuildStructure(p, spot.col, spot.row, "fusion_gen")) return;
      }

      const maxBotTurretLv = this.matchElapsedSec > 120 ? 4 : 3;
      for (const s of room.structures.values()) {
        if (s.ownerId !== p.id || s.level >= maxBotTurretLv) continue;
        const cat = BUILDING_DEFS[s.typeId];
        if (!cat || s.level >= cat.levels.length) continue;
        const nxt = cat.levels[s.level];
        if (p.gold >= nxt.costGold && p.power >= nxt.costPower) {
          if (this.tryUpgradeStructure(p, s.col, s.row)) return;
        }
      }
    });
  }

  private pickBotBuildSpot(room: RoomRuntime, nearDoor: boolean): { col: number; row: number } | null {
    const rd = this.map.rooms[room.roomId];
    const free = rd.interiorTiles.filter((t) => t.buildable && !room.structures.has(`${t.col}_${t.row}`));
    if (free.length === 0) return null;
    free.sort((a, b) => {
      const da = Math.hypot(a.col - room.doorCol, a.row - room.doorRow);
      const db = Math.hypot(b.col - room.doorCol, b.row - room.doorRow);
      return nearDoor ? da - db : db - da;
    });
    return free[0];
  }

  private updateTyrantAI(dt: number) {
    const t = this.tyrant;
    if (t.state === "DEAD") return;

    if (t.berserkTimer > 0) t.berserkTimer = Math.max(0, t.berserkTimer - dt);
    if (t.slowTimer > 0) t.slowTimer = Math.max(0, t.slowTimer - dt);
    if (t.decoyLureTimer > 0) t.decoyLureTimer = Math.max(0, t.decoyLureTimer - dt);

    const lvlDef = TYRANT_LEVELS[Math.min(TYRANT_LEVELS.length - 1, t.level - 1)];
    const closedRooms = this.getClosedRoomSet();
    const closedBh = this.getClosedBulkheadSet();

    // During Decoy Lantern Lure (while not in STATION_STOP), lure Conductor straight to the visible glowing lantern!
    if (this.trainCycle !== "STATION" && this.decoyBeacon && this.decoyBeacon.timer > 0) {
      t.targetRoomId = -1;
      t.state = "HUNTING";
      if (Math.hypot(this.decoyBeacon.x - t.x, this.decoyBeacon.y - t.y) > 0.75) {
        if (t.path.length === 0) {
          t.path = findGridPath(
            this.map,
            t.x,
            t.y,
            this.decoyBeacon.x,
            this.decoyBeacon.y,
            false,
            closedRooms,
            closedBh,
            false,
            this.headCabOpen
          );
        }
        this.moveAlongPath(t, lvlDef.moveSpeed * 0.85 * dt);
      }
      return;
    }

    // During STATION_STOP or fallback Decoy Lure, Conductor retreats to Tail Vestibule & patrols tail car!
    if (this.trainCycle === "STATION" || t.decoyLureTimer > 0) {
      t.targetRoomId = -1;
      t.state = "HUNTING";
      if (Math.hypot(this.map.tyrantCageSpawn.x - t.x, this.map.tyrantCageSpawn.y - t.y) > 0.8) {
        if (t.path.length === 0) {
          t.path = findGridPath(
            this.map,
            t.x,
            t.y,
            this.map.tyrantCageSpawn.x,
            this.map.tyrantCageSpawn.y,
            false,
            closedRooms,
            closedBh,
            false,
            this.headCabOpen
          );
        }
        this.moveAlongPath(t, lvlDef.moveSpeed * 0.9 * dt);
      } else {
        t.hp = Math.min(t.maxHp, t.hp + t.maxHp * 0.04 * dt);
      }
      return;
    }
    const stationMul = 1.0;

    if (t.state !== "FLEEING" && t.hp > 0 && t.hp < t.maxHp * 0.25) {
      t.state = "FLEEING";
      t.targetRoomId = -1;
      t.berserkTimer = 0;
      let bestVat = this.map.healingVats[0];
      let bestDist = Infinity;
      for (const v of this.map.healingVats) {
        const d = Math.hypot(v.x - t.x, v.y - t.y);
        if (d < bestDist) {
          bestDist = d;
          bestVat = v;
        }
      }
      t.healVatTarget = bestVat;
      t.path = findGridPath(this.map, t.x, t.y, bestVat.x, bestVat.y, false, closedRooms, closedBh, false, this.headCabOpen);
      this.broadcastBanner("无面乘务长受重创退回尾车修补！");
    }

    if (t.state === "FLEEING" && t.healVatTarget) {
      this.moveAlongPath(t, lvlDef.moveSpeed * 1.2 * dt);
      if (Math.hypot(t.healVatTarget.x - t.x, t.healVatTarget.y - t.y) < 0.8 || t.path.length === 0) {
        t.hp = Math.min(t.maxHp, t.hp + t.maxHp * 0.22 * dt);
        if (t.hp >= t.maxHp * 0.88) {
          t.state = "HUNTING";
          t.healVatTarget = null;
          this.pickNextTyrantTarget();
        }
      }
      return;
    }

    // Hunt stranded corridor passengers during TUNNEL (ignores platform area x < 2.2)
    const corridorPrey = Array.from(this.players.values()).find(
      (p) => p.alive && !p.inBed && !p.isConductorPlayer && p.x >= 2.2 && this.getCurrentTileRoomId(p.x, p.y) === -1
    );
    if (corridorPrey && this.trainCycle === "TUNNEL") {
      t.pathRefreshCd -= dt;
      if (t.pathRefreshCd <= 0) {
        t.pathRefreshCd = 0.6;
        t.path = findGridPath(this.map, t.x, t.y, corridorPrey.x, corridorPrey.y, false, closedRooms, closedBh, false, this.headCabOpen);
      }
      this.moveAlongPath(t, lvlDef.moveSpeed * stationMul * (t.slowTimer > 0 ? 0.65 : 1.0) * dt);
      if (Math.hypot(corridorPrey.x - t.x, corridorPrey.y - t.y) < 0.78) {
        this.eliminateSurvivor(corridorPrey, "红雾查票期间留在过道，被无面乘务长当场抓获！");
      }
      return;
    }

    t.retargetCd -= dt;
    const targetRoom = t.targetRoomId >= 0 ? this.rooms[t.targetRoomId] : undefined;
    const roomHasAlive = targetRoom && !targetRoom.doorBroken && targetRoom.beds.some((b) => b.occupantId !== "");

    if (!roomHasAlive || t.retargetCd <= 0) {
      this.pickNextTyrantTarget();
      t.retargetCd = 12 + Math.random() * 5;
    }

    if (t.targetRoomId < 0) return;
    const r = this.rooms[t.targetRoomId];
    const rd = this.map.rooms[t.targetRoomId];
    const goalX = rd.outsideCol + 0.5;
    const goalY = rd.outsideRow + 0.5;

    const distToDoorStand = Math.hypot(goalX - t.x, goalY - t.y);
    if (distToDoorStand > 0.38) {
      t.state = "HUNTING";
      const spd = lvlDef.moveSpeed * stationMul * (t.slowTimer > 0 ? 0.65 : 1.0);
      this.moveAlongPath(t, spd * dt);
      if (t.path.length === 0) {
        t.path = findGridPath(this.map, t.x, t.y, rd.outsideCol, rd.outsideRow, false, closedRooms, closedBh, false, this.headCabOpen);
      }
    } else {
      t.x = goalX;
      t.y = goalY;
      t.state = "ATTACKING";

      t.skillCd -= dt;
      if (t.skillCd <= 0 && this.trainCycle === "TUNNEL") {
        t.skillCd = 16 + Math.random() * 5;
        if (Math.random() < 0.6) {
          t.berserkTimer = 4.5;
          this.broadcastBanner("◆无面乘务长进入狂暴检票状态！");
          this.broadcastFx("tyrant_roar", t.x, t.y, 0, "");
        } else {
          r.structures.forEach((s) => {
            if (s.typeId === "sentry_gun" || s.typeId === "steam_valve") s.stunTimer = 2.5;
          });
          this.broadcastBanner("★ 无面乘务长摇响摄魂铃，震慑部分武器！");
        }
      }

      const berserkMul = t.berserkTimer > 0 ? 0.48 : 1.0;
      const slowMul = t.slowTimer > 0 ? 1.45 : 1.0;
      const cycleAtkMul = 1.0;
      t.attackCd -= dt;
      if (t.attackCd <= 0) {
        t.attackCd = lvlDef.attackInterval * berserkMul * slowMul * cycleAtkMul;
        this.applyConductorDoorStrike(r, lvlDef.damage);
      }
    }
  }

  private pickNextTyrantTarget() {
    const candidates = this.rooms.filter((r) => !r.doorBroken && r.beds.some((b) => b.occupantId !== ""));
    if (candidates.length === 0) {
      this.tyrant.targetRoomId = -1;
      return;
    }

    const others = candidates.filter((r) => r.roomId !== this.tyrant.targetRoomId);
    const pool = others.length > 0 ? others : candidates;
    const humanRoomIds = new Set<number>();
    this.players.forEach((p) => {
      if (!p.isBot && p.alive && p.roomId >= 0) humanRoomIds.add(p.roomId);
    });

    let chosen = pool[Math.floor(Math.random() * pool.length)];
    const humanCandidates = pool.filter((r) => humanRoomIds.has(r.roomId));
    if (humanCandidates.length > 0 && Math.random() < 0.68) {
      chosen = humanCandidates[Math.floor(Math.random() * humanCandidates.length)];
    }

    this.tyrant.targetRoomId = chosen.roomId;
    const rd = this.map.rooms[chosen.roomId];
    this.tyrant.path = findGridPath(
      this.map,
      this.tyrant.x,
      this.tyrant.y,
      rd.outsideCol,
      rd.outsideRow,
      false,
      this.getClosedRoomSet(),
      this.getClosedBulkheadSet(),
      false,
      this.headCabOpen
    );
  }

  private moveAlongPath(t: TyrantRuntime, maxStep: number) {
    if (t.path.length === 0) return;
    const wp = t.path[0];
    // Stop if walking into a newly closed bulkhead row!
    if (this.getClosedBulkheadSet().has(Math.floor(wp.y)) && Math.floor(t.y) !== Math.floor(wp.y)) {
      return;
    }
    const dx = wp.x - t.x;
    const dy = wp.y - t.y;
    const dist = Math.hypot(dx, dy);
    if (dist <= maxStep) {
      t.x = wp.x;
      t.y = wp.y;
      t.path.shift();
    } else {
      t.x += (dx / dist) * maxStep;
      t.y += (dy / dist) * maxStep;
    }
  }

  private shatterRoomDoorAndEliminate(room: RoomRuntime) {
    room.doorBroken = true;
    room.doorClosed = false;
    room.doorHp = 0;
    room.structures.clear();

    for (const b of room.beds) {
      if (b.occupantId) {
        const victim = this.players.get(b.occupantId);
        b.occupantId = "";
        if (victim) this.eliminateSurvivor(victim, `【${room.name}】房门被无面乘务长砸破，防线失守！`);
      }
    }
    this.pickNextTyrantTarget();
  }

  private eliminateSurvivor(p: PlayerRuntime, reason = "被无面乘务长检票淘汰！") {
    if (!p.alive || p.isConductorPlayer) return;
    p.alive = false;
    p.inBed = false;
    p.pendingChips = [];
    p.deathReason = reason;
    this.broadcastFx("claw_hit", p.x, p.y, 999, "kill");

    const alivePassengers = Array.from(this.players.values()).filter((x) => !x.isConductorPlayer && x.alive);

    if (alivePassengers.length === 0) {
      this.endMatch(
        "TYRANT",
        "ALL_ELIMINATED",
        "全车失守 · 检票抹杀",
        `最后一名乘客【${p.name}】已被淘汰（${reason}）`
      );
      return;
    }

    // Transform fallen survivor into Spirit Paper Crane so they stay in the game!
    p.isGhost = true;
    this.broadcastBanner(`★ 乘客 ${p.name} 被淘汰，魂魄化为【灵能纸鹤】继续协助队友守门！`);
    this.sendToastTo(p, `你已被淘汰（${reason}），魂魄化作【灵能纸鹤】可继续助战或退出结算！`);
  }

  private tryMoveEntity(ent: { x: number; y: number }, nx: number, ny: number, isBoss: boolean) {
    if (this.isWalkable(nx, ny, isBoss)) {
      ent.x = nx;
      ent.y = ny;
    } else if (this.isWalkable(nx, ent.y, isBoss)) {
      ent.x = nx;
    } else if (this.isWalkable(ent.x, ny, isBoss)) {
      ent.y = ny;
    }
  }

  private isWalkable(x: number, y: number, isBoss: boolean): boolean {
    const c = Math.floor(x);
    const r = Math.floor(y);
    if (c < 0 || c >= MAP_COLS || r < 0 || r >= MAP_ROWS) return false;
    const idx = r * MAP_COLS + c;
    const tile = this.map.tiles[idx];

    if (tile === TILE_BULKHEAD) {
      if (this.getClosedBulkheadSet().has(r)) return false;
      return true;
    }
    if (tile === TILE_PLATFORM) {
      return !isBoss && this.stationOpen;
    }
    if (tile === TILE_HEAD_CAB) {
      return this.headCabOpen;
    }
    if (tile === TILE_DOOR) {
      const rId = this.map.roomIdGrid[idx];
      if (rId >= 0) {
        const room = this.rooms[rId];
        if (isBoss) return !room.doorClosed || room.doorBroken;
        const hasFreeBed = room.beds.some((b) => b.occupantId === "");
        if (room.doorClosed && !hasFreeBed) return false;
      }
      return true;
    }
    return (
      tile === TILE_CORRIDOR ||
      tile === TILE_ROOM_FLOOR ||
      tile === TILE_ROOM_WALKWAY ||
      tile === TILE_BED ||
      tile === TILE_CAGE_FLOOR
    );
  }

  private getCurrentTileRoomId(x: number, y: number): number {
    const c = Math.floor(x);
    const r = Math.floor(y);
    if (c < 0 || c >= MAP_COLS || r < 0 || r >= MAP_ROWS) return -1;
    return this.map.roomIdGrid[r * MAP_COLS + c];
  }

  private getClosedRoomSet(): Set<number> {
    const s = new Set<number>();
    for (const r of this.rooms) {
      if (r.doorClosed && !r.doorBroken) s.add(r.roomId);
    }
    return s;
  }

  private getClosedBulkheadSet(): Set<number> {
    const s = new Set<number>();
    for (const bh of this.bulkheads) {
      if (bh.closedTimer > 0) s.add(bh.row);
    }
    return s;
  }

  private recalcRoomDoorMaxHp(room: RoomRuntime, healDiff: boolean) {
    const base = DOOR_LEVELS[Math.min(DOOR_LEVELS.length - 1, room.doorLevel - 1)].maxHp || 95;
    const rd = this.map.rooms[room.roomId];
    let mul = rd.traitId === "ARMOR_COAT" ? 1.3 : 1.0;
    for (const b of room.beds) {
      const occ = b.occupantId ? this.players.get(b.occupantId) : undefined;
      if (!occ) continue;
      if (occ.roleId === "mechanic") mul += 0.25;
      if (occ.chips.includes("chip_door_fort")) mul += 0.35;
    }
    room.structures.forEach((s) => {
      if (s.typeId === "bm_rivet_wall") {
        const def = BUILDING_DEFS.bm_rivet_wall.levels[Math.min(2, s.level - 1)];
        mul += def.doorHpAuraPct || 0.22;
      }
    });
    const nextMax = Math.round(base * mul);
    const diff = Math.max(0, nextMax - room.doorMaxHp);
    room.doorMaxHp = nextMax;
    if (healDiff) room.doorHp = Math.min(room.doorMaxHp, room.doorHp + diff);
    else room.doorHp = Math.min(room.doorMaxHp, room.doorHp);
  }

  private tryUpgradeBed(p: PlayerRuntime): boolean {
    const room = this.rooms[p.roomId];
    const bed = room?.beds[p.bedIndex];
    if (!room || !bed || bed.level >= BED_LEVELS.length) return false;

    const next = BED_LEVELS[bed.level];
    if (next.reqDoorLevel && room.doorLevel < next.reqDoorLevel) {
      this.sendToastTo(p, `需要先加固包厢门至 Lv.${next.reqDoorLevel}`);
      return false;
    }
    if (p.gold < next.costGold || p.power < next.costPower) {
      this.sendToastTo(p, "列车币或灵能不足");
      return false;
    }
    p.gold -= next.costGold;
    p.power -= next.costPower;
    bed.level += 1;
    p.savedBedLevel = bed.level;

    // Trigger Ticket Chip 3-choice milestone at Bed Lv.3 and Lv.5!
    if ((bed.level === 3 || bed.level === 5) && p.pendingChips.length === 0) {
      const pool = TICKET_CHIPS.filter((c) => !p.chips.includes(c.chipId));
      p.pendingChips = (pool.length >= 3 ? pool : TICKET_CHIPS)
        .sort(() => Math.random() - 0.5)
        .slice(0, 3)
        .map((c) => c.chipId);
      if (p.isBot && p.pendingChips.length > 0) this.applyChipToPlayer(p, p.pendingChips[0]);
    }

    this.refreshPlayerQuest(p);
    return true;
  }

  private tryUpgradeDoor(p: PlayerRuntime): boolean {
    const room = this.rooms[p.roomId];
    if (!room || room.doorBroken || room.doorLevel >= DOOR_LEVELS.length) return false;
    const next = DOOR_LEVELS[room.doorLevel];
    const goldCost = p.passiveItems.includes("pas_rivet_box") ? Math.floor(next.costGold * 0.85) : next.costGold;
    if (p.gold < goldCost || p.power < next.costPower) {
      this.sendToastTo(p, "列车币或灵能电力不足");
      return false;
    }
    p.gold -= goldCost;
    p.power -= next.costPower;
    room.doorLevel += 1;
    this.recalcRoomDoorMaxHp(room, true);

    this.players.forEach((pl) => {
      if (pl.roomId === room.roomId) this.refreshPlayerQuest(pl);
    });
    return true;
  }

  private tryBuildStructure(p: PlayerRuntime, col: number, row: number, typeId: string): boolean {
    const room = this.rooms[p.roomId];
    if (!room || room.doorBroken) return false;
    const cat = BUILDING_DEFS[typeId];
    if (!cat) return false;

    if (cat.category === "blackmarket" && cat.requiresPassiveItem) {
      if (!p.isBot && !p.passiveItems.includes(cat.requiresPassiveItem)) {
        this.sendToastTo(p, `【${cat.name}】为今日限定装置，请先在3号车补给站淘货携带入局！`);
        return false;
      }
    } else if (!p.isBot && !p.unlockedBuildings.includes(typeId)) {
      this.sendToastTo(p, `【${cat.name}】图纸未解锁！请先在大厅【图纸库】用荣誉票解锁。`);
      return false;
    }

    const rd = this.map.rooms[room.roomId];
    const tileOk = rd.interiorTiles.some((t) => t.col === col && t.row === row && t.buildable);
    if (!tileOk) return false;

    const key = `${col}_${row}`;
    if (room.structures.has(key)) return false;

    if (cat.maxPerRoom > 0) {
      let count = 0;
      room.structures.forEach((s) => {
        if (s.typeId === typeId) count++;
      });
      if (count >= cat.maxPerRoom) {
        this.sendToastTo(p, `本包厢最多放置 ${cat.maxPerRoom} 座${cat.name}`);
        return false;
      }
    }

    const st = cat.levels[0];
    const disc = p.roleId === "medium" && (cat.category === "hitech" || cat.category === "blacktech" || typeId === "talisman_thorn") ? 0.85 : 1.0;
    const costG = Math.floor(st.costGold * disc);
    const costP = Math.floor(st.costPower * disc);

    if (p.gold < costG || p.power < costP) {
      this.sendToastTo(p, costP > 0 && p.power < costP ? "灵能电力不足，请造受电箱或住受电包厢" : "列车币不足");
      return false;
    }

    p.gold -= costG;
    p.power -= costP;
    room.structures.set(key, {
      id: key,
      col,
      row,
      typeId,
      level: 1,
      ownerId: p.id,
      stunTimer: 0,
      fireCd: 0.2,
      altarCd: 0,
    });
    if (typeId === "bm_rivet_wall") {
      this.recalcRoomDoorMaxHp(room, true);
      this.broadcastFx("rivet_spark", room.doorCol + 0.5, room.doorRow + 0.5, 22, "");
    }
    if (cat.category === "blackmarket") {
      this.broadcastFx("bm_build", col + 0.5, row + 0.5, 1, typeId);
    }
    this.refreshPlayerQuest(p);
    return true;
  }

  private tryUpgradeStructure(p: PlayerRuntime, col: number, row: number): boolean {
    const room = this.rooms[p.roomId];
    if (!room || room.doorBroken) return false;
    const s = room.structures.get(`${col}_${row}`);
    if (!s || s.ownerId !== p.id) return false;

    const cat = BUILDING_DEFS[s.typeId];
    if (!cat || s.level >= cat.levels.length) return false;
    const nxt = cat.levels[s.level];
    if (p.gold < nxt.costGold || p.power < nxt.costPower) {
      this.sendToastTo(p, "资源不足，无法升级");
      return false;
    }
    p.gold -= nxt.costGold;
    p.power -= nxt.costPower;
    s.level += 1;
    if (s.typeId === "bm_rivet_wall") {
      this.recalcRoomDoorMaxHp(room, true);
      this.broadcastFx("rivet_spark", room.doorCol + 0.5, room.doorRow + 0.5, s.level, "");
    }
    if (cat.category === "blackmarket") {
      this.broadcastFx("bm_build", col + 0.5, row + 0.5, s.level, s.typeId);
    }
    return true;
  }

  private trySellStructure(p: PlayerRuntime, col: number, row: number): boolean {
    const room = this.rooms[p.roomId];
    if (!room || room.doorBroken) return false;
    const key = `${col}_${row}`;
    const s = room.structures.get(key);
    if (!s || s.ownerId !== p.id) return false;

    const cat = BUILDING_DEFS[s.typeId];
    const baseG = cat?.levels[0].costGold || 8;
    p.gold += Math.max(4, Math.floor(baseG * 0.5 * s.level));
    room.structures.delete(key);
    if (s.typeId === "bm_rivet_wall") {
      this.recalcRoomDoorMaxHp(room, false);
    }
    return true;
  }

  private refreshPlayerQuest(p: PlayerRuntime) {
    if (p.isBot || p.questClaimable || p.roomId < 0) return;
    const room = this.rooms[p.roomId];
    const bed = room?.beds[p.bedIndex];
    if (!room || !bed) return;

    let myDefs = 0;
    let myGens = 0;
    room.structures.forEach((s) => {
      if (s.ownerId === p.id) {
        if (s.typeId === "sentry_gun" || s.typeId === "talisman_thorn" || s.typeId === "steam_valve" || s.typeId === "bm_flare_cannon") myDefs++;
        if (s.typeId === "fusion_gen" || s.typeId === "bm_spirit_bell") myGens++;
      }
    });

    if (p.questStep === 0 && p.inBed) p.questClaimable = true;
    else if (p.questStep === 1 && bed.level >= 2) p.questClaimable = true;
    else if (p.questStep === 2 && room.doorLevel >= 2) p.questClaimable = true;
    else if (p.questStep === 3 && myDefs >= 2) p.questClaimable = true;
    else if (p.questStep === 4 && bed.level >= 3) p.questClaimable = true;
    else if (p.questStep === 5 && (myGens >= 1 || p.power >= 30)) p.questClaimable = true;
  }

  private endMatch(winner: "SURVIVORS" | "TYRANT", endKind: string, endTitle: string, reason: string) {
    if (this.phase === "ENDED") return;
    this.phase = "ENDED";
    this.winner = winner;
    this.endKind = endKind;
    this.endTitle = endTitle;
    this.endReason = reason;
    this.broadcastBanner(reason);
    this.broadcastState();
  }

  private broadcastState() {
    const playersArr = Array.from(this.players.values())
      .sort((a, b) => a.slotIndex - b.slotIndex)
      .map((p) => {
        const qDef = QUEST_STEPS[Math.min(QUEST_STEPS.length - 1, p.questStep)];
        return {
          id: p.id,
          slotIndex: p.slotIndex,
          name: p.name,
          avatarIdx: p.avatarIdx,
          roleId: p.roleId,
          isConductorPlayer: p.isConductorPlayer,
          isBot: p.isBot,
          ready: p.ready,
          alive: p.alive,
          isGhost: p.isGhost,
          inBed: p.inBed,
          roomId: p.roomId,
          bedIndex: p.bedIndex,
          x: Number(p.x.toFixed(2)),
          y: Number(p.y.toFixed(2)),
          gold: Math.floor(p.gold),
          power: Math.floor(p.power),
          hasPass: p.hasPass,
          usedRuleThisWave: p.usedRuleThisWave,
          chips: p.chips,
          pendingChips: p.pendingChips,
          chipRerolls: p.chipRerolls,
          repairSkillCd: Math.ceil(p.repairSkillCd),
          questText: qDef ? qDef.desc : "",
          questClaimable: p.questClaimable,
          activeItems: p.activeItems.map((a) => ({ id: a.id, charges: a.charges })),
          passiveItems: p.passiveItems,
          damageDealt: Math.round(p.damageDealt),
          cratesOpened: p.cratesOpened,
          deathReason: p.deathReason,
        };
      });

    const roomsArr = this.rooms.map((r) => ({
      roomId: r.roomId,
      doorClosed: r.doorClosed,
      doorBroken: r.doorBroken,
      doorLevel: r.doorLevel,
      doorHp: Math.ceil(r.doorHp),
      doorMaxHp: r.doorMaxHp,
      repairing: r.repairBuffTimer > 0 || r.shieldTimer > 0,
      shieldSec: Math.ceil(r.shieldTimer),
      beds: r.beds.map((b) => ({
        bedIndex: b.bedIndex,
        col: b.col,
        row: b.row,
        occupantId: b.occupantId,
        level: b.level,
      })),
      structures: Array.from(r.structures.values()).map((s) => ({
        col: s.col,
        row: s.row,
        typeId: s.typeId,
        level: s.level,
        ownerId: s.ownerId,
        stunned: s.stunTimer > 0,
        altarCd: Math.ceil(s.altarCd || 0),
      })),
    }));

    const lootArr = this.lootCrates
      .filter((c) => c.active)
      .map((c) => ({
        id: c.id,
        x: Number(c.x.toFixed(2)),
        y: Number(c.y.toFixed(2)),
        kind: c.kind,
        searched: c.searched,
        searchPct: Math.round(c.searchPct),
      }));

    const dropArr = this.groundDrops.map((d) => ({
      id: d.id,
      x: Number(d.x.toFixed(2)),
      y: Number(d.y.toFixed(2)),
      originX: Number(d.originX.toFixed(2)),
      originY: Number(d.originY.toFixed(2)),
      kind: d.kind,
      val: d.val,
    }));

    const bulkheadArr = this.bulkheads.map((bh) => ({
      gateId: bh.gateId,
      row: bh.row,
      switchX: bh.switchX,
      switchY: bh.switchY,
      closed: bh.closedTimer > 0,
      closedSec: Math.ceil(bh.closedTimer),
      decrypted: bh.decrypted,
      searchPct: Math.round(bh.searchPct),
    }));

    const payload = JSON.stringify({
      type: "state_sync",
      phase: this.phase,
      trainCycle: this.trainCycle,
      cycleSec: Math.ceil(this.cycleTimer),
      stationName: this.stationName,
      stationOpen: this.stationOpen,
      activeRuleId: this.activeRuleId,
      activeRuleText: this.activeRuleText,
      headCabOpen: this.headCabOpen,
      brakeDecryptPct: this.brakeDecryptPct,
      brakePct: Math.min(100, Math.round((this.brakeHoldSec / this.brakeRequiredSec) * 100)),
      conductorPlayerId: this.conductorPlayerId,
      inviteCode: this.inviteCode,
      countdownSec: Math.ceil(this.countdownSec),
      elapsedSec: Math.floor(this.matchElapsedSec),
      remainSec: Math.max(0, this.matchDurationSec - Math.floor(this.matchElapsedSec)),
      winner: this.winner,
      endKind: this.endKind,
      endTitle: this.endTitle,
      endReason: this.endReason,
      tyrant: {
        level: this.tyrant.level,
        title: this.tyrant.title,
        hp: Math.ceil(this.tyrant.hp),
        maxHp: this.tyrant.maxHp,
        x: Number(this.tyrant.x.toFixed(2)),
        y: Number(this.tyrant.y.toFixed(2)),
        state: this.tyrant.state,
        targetRoomId: this.tyrant.targetRoomId,
        berserk: this.tyrant.berserkTimer > 0,
        skill1Cd: Math.ceil(this.tyrant.skill1Cd),
        skill2Cd: Math.ceil(this.tyrant.skill2Cd),
        skill3Cd: Math.ceil(this.tyrant.skill3Cd),
      },
      players: playersArr,
      rooms: roomsArr,
      lootCrates: lootArr,
      groundDrops: dropArr,
      bulkheads: bulkheadArr,
      decoyX: this.decoyBeacon ? Number(this.decoyBeacon.x.toFixed(2)) : -1,
      decoyY: this.decoyBeacon ? Number(this.decoyBeacon.y.toFixed(2)) : -1,
      decoySec: this.decoyBeacon ? Math.ceil(this.decoyBeacon.timer) : 0,
    });

    this.players.forEach((p) => {
      if (p.ws && p.ws.readyState === 1) {
        p.ws.send(payload);
      }
    });
  }

  private broadcastBanner(text: string) {
    this.broadcastRaw({ type: "banner", text });
  }

  private sendToastTo(p: PlayerRuntime, text: string) {
    if (p.ws && p.ws.readyState === 1) {
      p.ws.send(JSON.stringify({ type: "toast", text }));
    }
  }

  private broadcastFx(fxType: string, x: number, y: number, val: number, extra: string) {
    this.broadcastRaw({
      type: "fx",
      fxType,
      x: Number(x.toFixed(2)),
      y: Number(y.toFixed(2)),
      val,
      extra,
    });
  }

  private broadcastRaw(obj: object) {
    const str = JSON.stringify(obj);
    this.players.forEach((p) => {
      if (p.ws && p.ws.readyState === 1) p.ws.send(str);
    });
  }

  private sendTo(ws: WebSocket, obj: object) {
    if (ws.readyState === 1) ws.send(JSON.stringify(obj));
  }

  private getHumanCount(): number {
    let n = 0;
    this.players.forEach((p) => {
      if (!p.isBot) n++;
    });
    return n;
  }

  private getConnectedSocketCount(): number {
    let n = 0;
    this.players.forEach((p) => {
      if (p.ws && p.ws.readyState === 1) n++;
    });
    return n;
  }
}
