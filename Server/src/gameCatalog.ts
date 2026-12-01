export interface LevelUpgradeDef {
  level: number;
  name: string;
  costGold: number;
  costPower: number;
  reqDoorLevel?: number;
  reqBedLevel?: number;
  goldPerSec?: number;
  powerPerSec?: number;
  maxHp?: number;
  damage?: number;
  range?: number;
  fireInterval?: number;
  repairPctPerSec?: number;
  slowPct?: number;
  speedAuraPct?: number;
  thornsDmg?: number;
  knockbackDist?: number;
  reviveDoorPct?: number;
}

export interface BuildingCategoryItem {
  typeId: string;
  category: "basic" | "energy" | "hitech" | "blacktech";
  name: string;
  desc: string;
  maxPerRoom: number;
  levels: LevelUpgradeDef[];
}

export interface PassengerRoleDef {
  roleId: string;
  name: string;
  badge: string;
  desc: string;
}

export interface TrainRuleDef {
  ruleId: string;
  title: string;
  broadcastText: string;
  obeyBtnLabel: string;
  reverseBtnLabel: string;
}

export interface TicketChipDef {
  chipId: string;
  name: string;
  rarity: "blue" | "purple" | "gold";
  desc: string;
}

export const PASSENGER_ROLES: PassengerRoleDef[] = [
  {
    roleId: "scavenger",
    name: "资深逃票客",
    badge: "逃票",
    desc: "移速+25%，站台搜刮+40%，开局自带1张【假乘务证】",
  },
  {
    roleId: "mechanic",
    name: "铁道机械师",
    badge: "机械",
    desc: "包厢门血量+25%，封门维修冷却缩短30%且附带减伤",
  },
  {
    roleId: "guard",
    name: "退役押车员",
    badge: "押车",
    desc: "所有攻击武器伤害+20%，封门技能同步触发全塔狂暴",
  },
  {
    roleId: "medium",
    name: "民俗通灵师",
    badge: "通灵",
    desc: "天生+1灵能电力/s，建造符文与黑科技装置耗资-15%",
  },
];

export const STATION_NAMES: string[] = [
  "第1站·荒原无人站",
  "第2站·404号废弃医院",
  "第3站·倒悬钟楼站",
  "第4站·纸人喜轿台",
  "第5站·无尽红雾渊",
];

export const TRAIN_RULES: TrainRuleDef[] = [
  {
    ruleId: "rule_quiet",
    title: "守则01·深夜禁喧哗",
    broadcastText: "【守则01】隧道查票严禁喧哗！可熄灯装睡护门，持假证可亮证反薅！",
    obeyBtnLabel: "熄灯装睡\n(回血减伤)",
    reverseBtnLabel: "亮证反薅!\n(爆200币)",
  },
  {
    ruleId: "rule_cart",
    title: "守则02·红衣推车经过",
    broadcastText: "【守则02】红衣餐车经过过道！切勿直视，持证者可强征推车物资！",
    obeyBtnLabel: "拉帘回避\n(门护盾)",
    reverseBtnLabel: "强征推车!\n(+180币45电)",
  },
  {
    ruleId: "rule_surge",
    title: "守则03·受电弓高压过载",
    broadcastText: "【守则03】全车受电弓过载！本轮电系与符文伤害+40%！",
    obeyBtnLabel: "稳压护门\n(回门血30%)",
    reverseBtnLabel: "借电超频!\n(攻速+60%)",
  },
  {
    ruleId: "rule_gate",
    title: "守则04·风挡气密落锁",
    broadcastText: "【守则04】车厢连接风挡已充能！拉下电闸可封堵乘务长去路！",
    obeyBtnLabel: "加固插销\n(回血减伤)",
    reverseBtnLabel: "远程落闸!\n(封路+赏金)",
  },
];

export const TICKET_CHIPS: TicketChipDef[] = [
  { chipId: "chip_bed_boost", name: "软卧金票", rarity: "blue", desc: "卧铺每秒产出的列车币永久 +35%" },
  { chipId: "chip_turret_spd", name: "发条齿轮", rarity: "blue", desc: "名下所有炮台与蒸汽阀攻击速度 +25%" },
  { chipId: "chip_door_fort", name: "铆钉封条", rarity: "blue", desc: "立即恢复满房门血量，且房门最大血量 +35%" },
  { chipId: "chip_runner", name: "逃票滑板", rarity: "purple", desc: "走廊移速 +30%，每次搜刮补给箱额外送1张【假乘务证】" },
  { chipId: "chip_thunder", name: "五雷符印", rarity: "purple", desc: "炮台每次命中额外附带 22 点雷电真实伤害并微弱麻痹" },
  { chipId: "chip_vamp_door", name: "噬魂门环", rarity: "purple", desc: "乘务长每次砸本包厢门都会受到门等级×35的反震伤害" },
  { chipId: "chip_power_surge", name: "永动电枢", rarity: "purple", desc: "立刻获得 +80 灵能电力，且所有发电设施产量 +45%" },
  { chipId: "chip_vip_pass", name: "列车长金章", rarity: "gold", desc: "立刻获得 +260 列车币与 2 张【假乘务证】，全塔暴击伤害 +35%" },
  { chipId: "chip_dual_soul", name: "同车共命契", rarity: "gold", desc: "全包厢炮台射程 +1.5 格，且每秒自动恢复房门 2.5% 生命" },
];

export const BED_LEVELS: LevelUpgradeDef[] = [
  { level: 1, name: "绿皮硬卧铺 Lv.1", costGold: 0, costPower: 0, goldPerSec: 2 },
  { level: 2, name: "绒布软卧铺 Lv.2", costGold: 25, costPower: 0, goldPerSec: 4 },
  { level: 3, name: "安神檀香铺 Lv.3", costGold: 50, costPower: 0, reqDoorLevel: 2, goldPerSec: 8 },
  { level: 4, name: "镇魂符文铺 Lv.4", costGold: 100, costPower: 0, reqDoorLevel: 3, goldPerSec: 16 },
  { level: 5, name: "灵能锚定舱 Lv.5", costGold: 200, costPower: 30, reqDoorLevel: 4, goldPerSec: 32 },
  { level: 6, name: "因果免检舱 Lv.6", costGold: 400, costPower: 80, reqDoorLevel: 5, goldPerSec: 64 },
  { level: 7, name: "头等专列王座 Lv.7", costGold: 800, costPower: 200, reqDoorLevel: 6, goldPerSec: 128 },
  { level: 8, name: "无限列车主宰舱 Lv.8", costGold: 1600, costPower: 450, reqDoorLevel: 7, goldPerSec: 256 },
];

export const DOOR_LEVELS: LevelUpgradeDef[] = [
  { level: 1, name: "木制包厢推拉门 Lv.1", costGold: 0, costPower: 0, maxHp: 95 },
  { level: 2, name: "铁皮插销门 Lv.2", costGold: 16, costPower: 0, maxHp: 210 },
  { level: 3, name: "铆钉车厢门 Lv.3", costGold: 36, costPower: 0, maxHp: 460 },
  { level: 4, name: "气密转轮钢门 Lv.4", costGold: 80, costPower: 0, maxHp: 1000 },
  { level: 5, name: "镇邪防爆闸门 Lv.5", costGold: 180, costPower: 25, maxHp: 2200 },
  { level: 6, name: "液压装甲隔断 Lv.6", costGold: 400, costPower: 70, maxHp: 4800 },
  { level: 7, name: "雷符电磁屏障 Lv.7", costGold: 850, costPower: 180, maxHp: 10500 },
  { level: 8, name: "因果律绝对车门 Lv.8", costGold: 1800, costPower: 400, maxHp: 23000 },
];

export const BUILDING_DEFS: Record<string, BuildingCategoryItem> = {
  sentry_gun: {
    typeId: "sentry_gun",
    category: "basic",
    name: "发条哨戒枪",
    desc: "360°索敌扫射走廊内的无面乘务长",
    maxPerRoom: 0,
    levels: [
      { level: 1, name: "发条哨戒枪 Lv.1", costGold: 8, costPower: 0, damage: 6, range: 4.6, fireInterval: 0.85 },
      { level: 2, name: "双联钉枪 Lv.2", costGold: 16, costPower: 0, damage: 13, range: 4.9, fireInterval: 0.80 },
      { level: 3, name: "三管猎魔炮 Lv.3", costGold: 32, costPower: 0, damage: 28, range: 5.3, fireInterval: 0.75 },
      { level: 4, name: "暴风加特林 Lv.4", costGold: 64, costPower: 15, damage: 62, range: 5.7, fireInterval: 0.65 },
      { level: 5, name: "赤焰火神炮 Lv.5", costGold: 128, costPower: 40, damage: 135, range: 6.1, fireInterval: 0.58 },
      { level: 6, name: "镇魂磁轨炮 Lv.6", costGold: 256, costPower: 90, damage: 290, range: 6.7, fireInterval: 0.52 },
      { level: 7, name: "破妄电磁主炮 Lv.7", costGold: 512, costPower: 200, damage: 620, range: 7.4, fireInterval: 0.46 },
    ],
  },
  talisman_thorn: {
    typeId: "talisman_thorn",
    category: "basic",
    name: "符文雷击贴",
    desc: "【列车特色】乘务长每次砸门必定遭受高额雷符反震伤害(限2座)",
    maxPerRoom: 2,
    levels: [
      { level: 1, name: "朱砂雷符贴 Lv.1", costGold: 22, costPower: 0, thornsDmg: 30 },
      { level: 2, name: "天师五雷阵 Lv.2", costGold: 68, costPower: 20, thornsDmg: 95 },
      { level: 3, name: "紫霄镇煞盘 Lv.3", costGold: 180, costPower: 65, thornsDmg: 260 },
    ],
  },
  steam_valve: {
    typeId: "steam_valve",
    category: "basic",
    name: "高压蒸汽阀",
    desc: "【列车特色】喷射高温列车蒸汽，强制震退门外乘务长打断攻势(限2座)",
    maxPerRoom: 2,
    levels: [
      { level: 1, name: "高压蒸汽阀 Lv.1", costGold: 36, costPower: 0, damage: 18, range: 4.6, fireInterval: 1.8, knockbackDist: 0.85 },
      { level: 2, name: "沸腾锅炉炮 Lv.2", costGold: 96, costPower: 30, damage: 55, range: 5.2, fireInterval: 1.45, knockbackDist: 1.25 },
    ],
  },
  fusion_gen: {
    typeId: "fusion_gen",
    category: "energy",
    name: "受电灵能箱",
    desc: "汲取列车电网产出灵能电力(✦)，解锁高阶守则黑科技",
    maxPerRoom: 0,
    levels: [
      { level: 1, name: "手摇受电箱 Lv.1", costGold: 110, costPower: 0, powerPerSec: 1 },
      { level: 2, name: "蒸汽发电炉 Lv.2", costGold: 250, costPower: 0, powerPerSec: 3 },
      { level: 3, name: "灵能反应釜 Lv.3", costGold: 500, costPower: 0, powerPerSec: 7 },
      { level: 4, name: "无限引擎核 Lv.4", costGold: 980, costPower: 0, powerPerSec: 16 },
    ],
  },
  ore_miner: {
    typeId: "ore_miner",
    category: "energy",
    name: "车票印钞机",
    desc: "利用富余灵能自动印制高面额列车币(限3座)",
    maxPerRoom: 3,
    levels: [
      { level: 1, name: "旧票复刻机 Lv.1", costGold: 0, costPower: 45, goldPerSec: 6 },
      { level: 2, name: "金票精炼炉 Lv.2", costGold: 0, costPower: 110, goldPerSec: 16 },
      { level: 3, name: "因果印钞机 Lv.3", costGold: 0, costPower: 240, goldPerSec: 40 },
    ],
  },
  repair_bench: {
    typeId: "repair_bench",
    category: "hitech",
    name: "自动封门台",
    desc: "每秒自动修复包厢门 2.5% 生命值(限4座)",
    maxPerRoom: 4,
    levels: [
      { level: 1, name: "机械焊门台 Lv.1", costGold: 0, costPower: 45, repairPctPerSec: 0.025 },
      { level: 2, name: "符文自愈站 Lv.2", costGold: 0, costPower: 110, repairPctPerSec: 0.045 },
    ],
  },
  emp_slow: {
    typeId: "emp_slow",
    category: "hitech",
    name: "镇魂减速灯",
    desc: "释放幽蓝力场，降低门外乘务长 35% 攻速与移速(限1座)",
    maxPerRoom: 1,
    levels: [
      { level: 1, name: "镇魂号志灯 Lv.1", costGold: 0, costPower: 60, range: 5.0, slowPct: 0.35 },
      { level: 2, name: "定身磁暴塔 Lv.2", costGold: 0, costPower: 150, range: 6.2, slowPct: 0.50 },
    ],
  },
  paper_decoy: {
    typeId: "paper_decoy",
    category: "hitech",
    name: "替身纸人桩",
    desc: "【保命神器】包厢门濒临破碎时自动替死爆裂，秒回60%门血并震飞乘务长(限1座)",
    maxPerRoom: 1,
    levels: [
      { level: 1, name: "替身纸人桩 Lv.1", costGold: 90, costPower: 45, reviveDoorPct: 0.60 },
      { level: 2, name: "金甲替身偶 Lv.2", costGold: 240, costPower: 100, reviveDoorPct: 0.90 },
    ],
  },
  overclock_core: {
    typeId: "overclock_core",
    category: "blacktech",
    name: "联防超载仪",
    desc: "【双人软卧神装】全包厢所有武器攻速 +35%(限1座)",
    maxPerRoom: 1,
    levels: [
      { level: 1, name: "乘务雷达台 Lv.1", costGold: 160, costPower: 80, speedAuraPct: 0.35 },
      { level: 2, name: "狂暴超载核 Lv.2", costGold: 420, costPower: 180, speedAuraPct: 0.65 },
    ],
  },
  eye_drone: {
    typeId: "eye_drone",
    category: "blacktech",
    name: "巡检机械眼",
    desc: "【穿墙远程+偷钱】8.8格超远激光灼烧乘务长，且每次命中偷取3列车币(限2座)",
    maxPerRoom: 2,
    levels: [
      { level: 1, name: "巡检机械眼 Lv.1", costGold: 140, costPower: 65, damage: 48, range: 8.8, fireInterval: 0.75 },
      { level: 2, name: "天眼歼灭者 Lv.2", costGold: 340, costPower: 150, damage: 145, range: 9.8, fireInterval: 0.60 },
    ],
  },
};

export interface TyrantLevelDef {
  level: number;
  title: string;
  maxHp: number;
  damage: number;
  attackInterval: number;
  moveSpeed: number;
}

export const TYRANT_LEVELS: TyrantLevelDef[] = [
  { level: 1, title: "无面检票员 Lv.1", maxHp: 1900, damage: 13, attackInterval: 0.95, moveSpeed: 3.55 },
  { level: 2, title: "诡笑乘务员 Lv.2", maxHp: 4000, damage: 28, attackInterval: 0.90, moveSpeed: 3.75 },
  { level: 3, title: "夺命乘务长 Lv.3", maxHp: 8500, damage: 60, attackInterval: 0.85, moveSpeed: 3.95 },
  { level: 4, title: "猩红列车长 Lv.4", maxHp: 18000, damage: 128, attackInterval: 0.80, moveSpeed: 4.15 },
  { level: 5, title: "千手检票魔 Lv.5", maxHp: 37000, damage: 265, attackInterval: 0.76, moveSpeed: 4.35 },
  { level: 6, title: "深渊司炉长 Lv.6", maxHp: 76000, damage: 540, attackInterval: 0.72, moveSpeed: 4.55 },
  { level: 7, title: "红雾支配者 Lv.7", maxHp: 155000, damage: 1100, attackInterval: 0.68, moveSpeed: 4.75 },
  { level: 8, title: "无限列车之主 Lv.8", maxHp: 310000, damage: 2200, attackInterval: 0.65, moveSpeed: 4.95 },
];

export interface QuestStepDef {
  stepIndex: number;
  desc: string;
  rewardGold: number;
  rewardPower: number;
}

export const QUEST_STEPS: QuestStepDef[] = [
  { stepIndex: 0, desc: "1. 专列即将驶入红雾！快进空包厢锁门并上铺装睡", rewardGold: 22, rewardPower: 0 },
  { stepIndex: 1, desc: "2. 升级 1 次因果卧铺（提升每秒列车币）", rewardGold: 28, rewardPower: 0 },
  { stepIndex: 2, desc: "3. 将包厢门加固至 Lv.2（铁皮插销门）", rewardGold: 32, rewardPower: 0 },
  { stepIndex: 3, desc: "4. 在地板【+】建造 2 座防御装置（哨戒枪/雷符贴）", rewardGold: 45, rewardPower: 15 },
  { stepIndex: 4, desc: "5. 靠站期可点【下铺探索】搜刮站台，或升铺至 Lv.3", rewardGold: 85, rewardPower: 25 },
  { stepIndex: 5, desc: "6. 建造 1 座受电灵能箱（或住受电包厢攒够电力）", rewardGold: 130, rewardPower: 45 },
  { stepIndex: 6, desc: "7. 击溃无面乘务长，或破译电箱冲入车头拉闸下车！", rewardGold: 320, rewardPower: 120 },
];

export const AI_SURVIVOR_NAMES = [
  "陈默",
  "林晓雪",
  "张铁柱",
  "苏晴",
  "陆远",
  "赵刚",
  "周小川",
  "叶知秋",
];
