export const MAP_COLS = 28;
export const MAP_ROWS = 38;

// Tile codes shared with Unity QuarantineWorldController
export const TILE_VOID = 0;
export const TILE_WALL = 1;
export const TILE_CORRIDOR = 2;      // Red-carpet train aisle & dining lounge
export const TILE_ROOM_FLOOR = 3;    // Buildable '+' sleeper cabin floor
export const TILE_ROOM_WALKWAY = 4;  // Non-buildable cabin doorway buffer
export const TILE_DOOR = 5;          // Compartment sliding door
export const TILE_BED = 6;           // Causal sleeper berth
export const TILE_CAGE_FLOOR = 7;    // Tail car red-mist conductor vestibule
export const TILE_TRACK = 8;         // Exterior scrolling railway tracks & inter-car gaps
export const TILE_PLATFORM = 9;      // Left-side eerie station platform (accessible during STATION_STOP)
export const TILE_BULKHEAD = 10;     // Inter-carriage electromagnetic bulkhead gate tile
export const TILE_HEAD_CAB = 11;     // Locomotive head master brake cabin

export interface BedSlotDef {
  bedIndex: number;
  col: number;
  row: number;
}

export type RoomTraitId =
  | "DUAL_SYNC"       // 双人软卧：两人同铺假寐产币 +25%
  | "FIRE_CONTROL"    // 头等全景窗：舱内武器射程 +1.2
  | "POWER_GRID"      // 受电弓包厢：天生免费 +2 电力/s
  | "SCAVENGE_BOOST"  // 餐车邻座：站台/餐车搜刮收益 +30%
  | "ARMOR_COAT";     // 装甲尾厢：包厢门血量 +30% 且每秒自愈 1.5%

export interface RoomDef {
  roomId: number;
  name: string;
  traitId: RoomTraitId;
  traitLabel: string;
  isDualSuite: boolean;
  doorCol: number;
  doorRow: number;
  outsideCol: number;
  outsideRow: number;
  insideCol: number;
  insideRow: number;
  beds: BedSlotDef[];
  interiorTiles: Array<{ col: number; row: number; buildable: boolean }>;
}

export interface BulkheadDef {
  gateId: number;
  row: number;
  cols: number[]; // Aisle columns blocked when bulkhead is closed
  switchX: number;
  switchY: number;
}

export interface QuarantineMapData {
  cols: number;
  rows: number;
  tiles: number[];
  roomIdGrid: number[];
  survivorSpawn: { x: number; y: number };
  tyrantCageSpawn: { x: number; y: number };
  healingVats: Array<{ x: number; y: number }>;
  lootSpawnPoints: Array<{ x: number; y: number; stationOnly: boolean }>;
  bulkheads: BulkheadDef[];
  headBrakePos: { x: number; y: number };
  stationDoorTiles: Array<{ col: number; row: number }>;
  rooms: RoomDef[];
}

export function buildQuarantineMap(): QuarantineMapData {
  const tiles = new Array<number>(MAP_COLS * MAP_ROWS).fill(TILE_TRACK);
  const roomIdGrid = new Array<number>(MAP_COLS * MAP_ROWS).fill(-1);

  const setTile = (c: number, r: number, val: number) => {
    if (c >= 0 && c < MAP_COLS && r >= 0 && r < MAP_ROWS) {
      tiles[r * MAP_COLS + c] = val;
    }
  };
  const getTile = (c: number, r: number): number => {
    if (c < 0 || c >= MAP_COLS || r < 0 || r >= MAP_ROWS) return TILE_VOID;
    return tiles[r * MAP_COLS + c];
  };
  const fillRect = (c0: number, r0: number, c1: number, r1: number, val: number) => {
    for (let r = r0; r <= r1; r++) {
      for (let c = c0; c <= c1; c++) {
        setTile(c, r, val);
      }
    }
  };

  // =========================================================================
  // 1. CARVE 3-CARRIAGE WIDE HEAVY ARMORED EXPRESS SILHOUETTE (x = 2..25)
  // Outer columns x=0..1 and x=26..27 remain TILE_TRACK (scrolling rails!)
  // =========================================================================

  // Carriage 3 (Tail Baggage & Armored Hard-Sleeper Car): y = 6..12, x = 2..25
  fillRect(2, 6, 25, 12, TILE_WALL);
  // Carriage 2 (Central Midnight Dining & Soft-Sleeper Car): y = 14..24, x = 2..25
  fillRect(2, 14, 25, 24, TILE_WALL);
  // Carriage 1 (First-Class & Pantograph Power Car): y = 26..33, x = 2..25
  fillRect(2, 26, 25, 33, TILE_WALL);

  // Tail Red-Mist Conductor Vestibule (y = 1..5, x = 10..17)
  fillRect(10, 1, 17, 5, TILE_WALL);
  fillRect(11, 2, 16, 4, TILE_CAGE_FLOOR);

  // Tapered Bullet-Locomotive Nose at Top (y = 34..36, x = 9..18)
  fillRect(9, 34, 18, 36, TILE_WALL);
  fillRect(11, 37, 16, 37, TILE_WALL);
  fillRect(11, 34, 16, 35, TILE_HEAD_CAB);

  // Inter-carriage narrow armored vestibule walls around left & right aisles at y=13 and y=25
  for (const couplingRow of [13, 25]) {
    fillRect(7, couplingRow, 10, couplingRow, TILE_WALL);
    fillRect(17, couplingRow, 20, couplingRow, TILE_WALL);
  }

  // =========================================================================
  // 2. CARVE DUAL AISLES & CROSS-CORRIDORS
  // Left Aisle: x = 8..9 | Right Aisle: x = 18..19 (y = 6..33)
  // =========================================================================
  fillRect(8, 6, 9, 33, TILE_CORRIDOR);
  fillRect(18, 6, 19, 33, TILE_CORRIDOR);

  // Tail entrance into Carriage 3 bottom cross-aisle
  fillRect(13, 5, 14, 5, TILE_CORRIDOR);
  fillRect(8, 6, 19, 7, TILE_CORRIDOR);

  // Carriage 2 Dining Lounge & Cross-Aisles
  fillRect(8, 14, 19, 17, TILE_CORRIDOR); // Grand Midnight Dining Hall (x=8..19, y=14..17)!
  fillRect(8, 24, 19, 24, TILE_CORRIDOR);

  // Carriage 1 Cross-Aisles & Locomotive Head Entrance
  fillRect(8, 26, 19, 26, TILE_CORRIDOR);
  fillRect(8, 33, 19, 33, TILE_CORRIDOR);
  fillRect(13, 33, 14, 34, TILE_HEAD_CAB); // Entrance into Locomotive Cab

  // Mark Inter-Carriage Electromagnetic Bulkhead Tiles at y=13 and y=25
  for (const couplingRow of [13, 25]) {
    setTile(8, couplingRow, TILE_BULKHEAD);
    setTile(9, couplingRow, TILE_BULKHEAD);
    setTile(18, couplingRow, TILE_BULKHEAD);
    setTile(19, couplingRow, TILE_BULKHEAD);
  }

  // Left-Side Eerie Station Platform & Vestibule at Carriage 2 (y = 14..17, x = 0..7)
  fillRect(0, 14, 1, 17, TILE_PLATFORM);
  fillRect(3, 15, 7, 16, TILE_CORRIDOR); // Vestibule hallway from Left Aisle to Station Side-Door
  const stationDoorTiles = [
    { col: 2, row: 15 },
    { col: 2, row: 16 },
  ];
  for (const sd of stationDoorTiles) {
    setTile(sd.col, sd.row, TILE_PLATFORM);
  }

  // Right-Side Carriage 2 Pantry Alcove (x = 20..24, y = 15..16) for symmetry & loot chest
  fillRect(20, 15, 24, 16, TILE_CORRIDOR);

  // =========================================================================
  // 3. STAMP 9 SLEEPER COMPARTMENTS WITH DISTINCT TRAIN TRAITS
  // =========================================================================
  const rooms: RoomDef[] = [];

  function stampRoom(cfg: {
    roomId: number;
    name: string;
    traitId: RoomTraitId;
    traitLabel: string;
    isDualSuite: boolean;
    wallRect: [number, number, number, number];
    door: [number, number];
    outside: [number, number];
    inside: [number, number];
    beds: Array<[number, number]>;
  }) {
    const [c0, r0, c1, r1] = cfg.wallRect;
    for (let r = r0; r <= r1; r++) {
      for (let c = c0; c <= c1; c++) {
        const isEdge = r === r0 || r === r1 || c === c0 || c === c1;
        setTile(c, r, isEdge ? TILE_WALL : TILE_ROOM_FLOOR);
        roomIdGrid[r * MAP_COLS + c] = isEdge ? -1 : cfg.roomId;
      }
    }

    const [dc, dr] = cfg.door;
    const [ic, ir] = cfg.inside;
    setTile(dc, dr, TILE_DOOR);
    roomIdGrid[dr * MAP_COLS + dc] = cfg.roomId;
    setTile(ic, ir, TILE_ROOM_WALKWAY);
    roomIdGrid[ir * MAP_COLS + ic] = cfg.roomId;

    const bedDefs: BedSlotDef[] = cfg.beds.map(([bc, br], idx) => {
      setTile(bc, br, TILE_BED);
      roomIdGrid[br * MAP_COLS + bc] = cfg.roomId;
      return { bedIndex: idx, col: bc, row: br };
    });

    const interiorTiles: Array<{ col: number; row: number; buildable: boolean }> = [];
    for (let r = r0 + 1; r <= r1 - 1; r++) {
      for (let c = c0 + 1; c <= c1 - 1; c++) {
        if (roomIdGrid[r * MAP_COLS + c] === cfg.roomId) {
          const t = getTile(c, r);
          if (t === TILE_ROOM_FLOOR || t === TILE_ROOM_WALKWAY) {
            interiorTiles.push({
              col: c,
              row: r,
              buildable: t === TILE_ROOM_FLOOR,
            });
          }
        }
      }
    }

    rooms.push({
      roomId: cfg.roomId,
      name: cfg.name,
      traitId: cfg.traitId,
      traitLabel: cfg.traitLabel,
      isDualSuite: cfg.isDualSuite,
      doorCol: dc,
      doorRow: dr,
      outsideCol: cfg.outside[0],
      outsideRow: cfg.outside[1],
      insideCol: ic,
      insideRow: ir,
      beds: bedDefs,
      interiorTiles,
    });
  }

  // Room 0: Carriage 2 Central Dual Soft-Sleeper (right above Dining Lounge spawn!)
  stampRoom({
    roomId: 0,
    name: "2车·双人软卧A",
    traitId: "DUAL_SYNC",
    traitLabel: "合住产币+25%",
    isDualSuite: true,
    wallRect: [10, 18, 17, 23],
    door: [13, 18],
    outside: [13, 17],
    inside: [13, 19],
    beds: [[11, 22], [16, 22]],
  });

  // Room 1: Carriage 3 Central Dual Soft-Sleeper
  stampRoom({
    roomId: 1,
    name: "3车·双人软卧B",
    traitId: "DUAL_SYNC",
    traitLabel: "合住产币+25%",
    isDualSuite: true,
    wallRect: [10, 8, 17, 13],
    door: [13, 13],
    outside: [13, 14],
    inside: [13, 12],
    beds: [[11, 9], [16, 9]],
  });

  // Room 2: Carriage 1 First-Class Panoramic Dual Suite
  stampRoom({
    roomId: 2,
    name: "1车·头等双人舱",
    traitId: "FIRE_CONTROL",
    traitLabel: "全塔射程+1.2",
    isDualSuite: true,
    wallRect: [10, 27, 17, 32],
    door: [13, 27],
    outside: [13, 26],
    inside: [13, 28],
    beds: [[11, 31], [16, 31]],
  });

  // Room 3: Carriage 1 Left Pantograph Power Cabin
  stampRoom({
    roomId: 3,
    name: "1车·左受电包厢",
    traitId: "POWER_GRID",
    traitLabel: "自带+2电力/s",
    isDualSuite: false,
    wallRect: [2, 26, 7, 32],
    door: [7, 29],
    outside: [8, 29],
    inside: [6, 29],
    beds: [[3, 31]],
  });

  // Room 4: Carriage 1 Right Pantograph Power Cabin
  stampRoom({
    roomId: 4,
    name: "1车·右广播包厢",
    traitId: "POWER_GRID",
    traitLabel: "自带+2电力/s",
    isDualSuite: false,
    wallRect: [20, 26, 25, 32],
    door: [20, 29],
    outside: [19, 29],
    inside: [21, 29],
    beds: [[24, 31]],
  });

  // Room 5: Carriage 2 Left Dining-Adjacent Cabin
  stampRoom({
    roomId: 5,
    name: "2车·站台邻座舱",
    traitId: "SCAVENGE_BOOST",
    traitLabel: "搜刮收益+30%",
    isDualSuite: false,
    wallRect: [2, 18, 7, 24],
    door: [7, 21],
    outside: [8, 21],
    inside: [6, 21],
    beds: [[3, 23]],
  });

  // Room 6: Carriage 2 Right Dining-Adjacent Cabin
  stampRoom({
    roomId: 6,
    name: "2车·餐车邻座舱",
    traitId: "SCAVENGE_BOOST",
    traitLabel: "搜刮收益+30%",
    isDualSuite: false,
    wallRect: [20, 18, 25, 24],
    door: [20, 21],
    outside: [19, 21],
    inside: [21, 21],
    beds: [[24, 23]],
  });

  // Room 7: Carriage 3 Left Armored Baggage Cabin
  stampRoom({
    roomId: 7,
    name: "3车·左装甲货舱",
    traitId: "ARMOR_COAT",
    traitLabel: "门血+30%且自愈",
    isDualSuite: false,
    wallRect: [2, 7, 7, 12],
    door: [7, 9],
    outside: [8, 9],
    inside: [6, 9],
    beds: [[3, 11]],
  });

  // Room 8: Carriage 3 Right Medical Baggage Cabin
  stampRoom({
    roomId: 8,
    name: "3车·右医疗尾舱",
    traitId: "ARMOR_COAT",
    traitLabel: "门血+30%且自愈",
    isDualSuite: false,
    wallRect: [20, 7, 25, 12],
    door: [20, 9],
    outside: [19, 9],
    inside: [21, 9],
    beds: [[24, 11]],
  });

  const bulkheads: BulkheadDef[] = [
    {
      gateId: 0,
      row: 13,
      cols: [8, 9, 18, 19],
      switchX: 10.5,
      switchY: 14.5,
    },
    {
      gateId: 1,
      row: 25,
      cols: [8, 9, 18, 19],
      switchX: 17.5,
      switchY: 24.5,
    },
  ];

  return {
    cols: MAP_COLS,
    rows: MAP_ROWS,
    tiles,
    roomIdGrid,
    survivorSpawn: { x: 14.0, y: 16.0 },
    tyrantCageSpawn: { x: 14.0, y: 3.5 },
    healingVats: [
      { x: 14.0, y: 3.5 },
      { x: 8.5, y: 33.2 },
      { x: 19.5, y: 33.2 },
    ],
    lootSpawnPoints: [
      // Station Platform & Airlock Vestibule (only during STATION stop!)
      { x: 1.0, y: 14.8, stationOnly: true },
      { x: 1.0, y: 16.8, stationOnly: true },
      { x: 4.8, y: 15.8, stationOnly: true },
      // Carriage 2 Dining Hall, Pantry & Aisles (never under spawn 14,16 or doorways!)
      { x: 11.2, y: 15.8, stationOnly: false },
      { x: 16.8, y: 15.8, stationOnly: false },
      { x: 22.8, y: 15.8, stationOnly: false },
      { x: 13.5, y: 24.5, stationOnly: false },
      { x: 9.0, y: 18.8, stationOnly: false },
      // Carriage 1 First-Class & Locomotive Fore-Corridor
      { x: 11.2, y: 26.5, stationOnly: false },
      { x: 16.8, y: 26.5, stationOnly: false },
      { x: 10.5, y: 33.5, stationOnly: false },
      { x: 17.5, y: 33.5, stationOnly: false },
      // Carriage 3 Tail Baggage & Lower Aisles
      { x: 11.0, y: 6.8, stationOnly: false },
      { x: 17.0, y: 6.8, stationOnly: false },
      { x: 9.0, y: 11.5, stationOnly: false },
      { x: 19.0, y: 11.5, stationOnly: false },
    ],
    bulkheads,
    headBrakePos: { x: 14.0, y: 35.0 },
    stationDoorTiles,
    rooms,
  };
}
