import {
  MAP_COLS,
  MAP_ROWS,
  TILE_BULKHEAD,
  TILE_CAGE_FLOOR,
  TILE_CORRIDOR,
  TILE_DOOR,
  TILE_HEAD_CAB,
  TILE_PLATFORM,
  TILE_ROOM_FLOOR,
  TILE_ROOM_WALKWAY,
  type QuarantineMapData,
} from "./mapData.js";

export function findGridPath(
  map: QuarantineMapData,
  startCol: number,
  startRow: number,
  goalCol: number,
  goalRow: number,
  canEnterClosedDoors: boolean,
  closedRoomIds: Set<number>,
  closedBulkheadRows?: Set<number>,
  stationOpen = false,
  headCabOpen = false
): Array<{ x: number; y: number }> {
  const sc = Math.max(0, Math.min(MAP_COLS - 1, Math.floor(startCol)));
  const sr = Math.max(0, Math.min(MAP_ROWS - 1, Math.floor(startRow)));
  const gc = Math.max(0, Math.min(MAP_COLS - 1, Math.floor(goalCol)));
  const gr = Math.max(0, Math.min(MAP_ROWS - 1, Math.floor(goalRow)));

  if (sc === gc && sr === gr) {
    return [{ x: gc + 0.5, y: gr + 0.5 }];
  }

  const total = MAP_COLS * MAP_ROWS;
  const visited = new Uint8Array(total);
  const parent = new Int32Array(total).fill(-1);
  const queue: number[] = [];

  const startIdx = sr * MAP_COLS + sc;
  const goalIdx = gr * MAP_COLS + gc;
  visited[startIdx] = 1;
  queue.push(startIdx);

  const dirs = [
    [0, 1],
    [0, -1],
    [1, 0],
    [-1, 0],
  ];

  let head = 0;
  let found = false;
  while (head < queue.length) {
    const curr = queue[head++];
    if (curr === goalIdx) {
      found = true;
      break;
    }
    const cx = curr % MAP_COLS;
    const cy = Math.floor(curr / MAP_COLS);

    for (const [dx, dy] of dirs) {
      const nx = cx + dx;
      const ny = cy + dy;
      if (nx < 0 || nx >= MAP_COLS || ny < 0 || ny >= MAP_ROWS) continue;
      const nIdx = ny * MAP_COLS + nx;
      if (visited[nIdx]) continue;

      const tile = map.tiles[nIdx];
      const rId = map.roomIdGrid[nIdx];

      let passable =
        tile === TILE_CORRIDOR ||
        tile === TILE_CAGE_FLOOR ||
        tile === TILE_ROOM_FLOOR ||
        tile === TILE_ROOM_WALKWAY ||
        tile === TILE_DOOR ||
        (tile === TILE_BULKHEAD && !(closedBulkheadRows && closedBulkheadRows.has(ny))) ||
        (tile === TILE_PLATFORM && stationOpen) ||
        (tile === TILE_HEAD_CAB && headCabOpen) ||
        nIdx === goalIdx;

      if (
        passable &&
        tile === TILE_DOOR &&
        rId >= 0 &&
        closedRoomIds.has(rId) &&
        !canEnterClosedDoors &&
        nIdx !== goalIdx
      ) {
        passable = false;
      }

      if (passable) {
        visited[nIdx] = 1;
        parent[nIdx] = curr;
        queue.push(nIdx);
      }
    }
  }

  if (!found) {
    return [{ x: gc + 0.5, y: gr + 0.5 }];
  }

  const path: Array<{ x: number; y: number }> = [];
  let trace = goalIdx;
  while (trace !== -1 && trace !== startIdx) {
    const px = trace % MAP_COLS;
    const py = Math.floor(trace / MAP_COLS);
    path.push({ x: px + 0.5, y: py + 0.5 });
    trace = parent[trace];
  }
  path.reverse();
  return path;
}
