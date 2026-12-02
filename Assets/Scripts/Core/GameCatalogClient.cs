using System.Collections.Generic;
using UnityEngine;

namespace QuarantineTp.Core
{
    public class LevelInfo
    {
        public int level;
        public string name;
        public int costGold;
        public int costPower;
        public int reqDoorLevel;
        public string statSummary;
    }

    public class BuildingSpec
    {
        public string typeId;
        public string category; // basic, energy, hitech, blacktech, blackmarket
        public string name;
        public string desc;
        public string spriteKey;
        public int maxPerRoom;
        public string requiresPassiveItem;
        public LevelInfo[] levels;
    }

    public class PassengerRoleSpec
    {
        public string roleId;
        public string name;
        public string badge;
        public string desc;
    }

    public class TicketChipSpec
    {
        public string chipId;
        public string name;
        public string rarity; // blue, purple, gold
        public string elemTag;
        public Color elemColor;
        public string desc;
    }

    public static class GameCatalogClient
    {
        public const string GameTitle = "无限列车守则";

        public const int TILE_VOID = 0;
        public const int TILE_WALL = 1;
        public const int TILE_CORRIDOR = 2;
        public const int TILE_ROOM_FLOOR = 3;
        public const int TILE_ROOM_WALKWAY = 4;
        public const int TILE_DOOR = 5;
        public const int TILE_BED = 6;
        public const int TILE_CAGE_FLOOR = 7;
        public const int TILE_TRACK = 8;
        public const int TILE_PLATFORM = 9;
        public const int TILE_BULKHEAD = 10;
        public const int TILE_HEAD_CAB = 11;

        public static readonly PassengerRoleSpec[] Roles = new[]
        {
            new PassengerRoleSpec { roleId = "mechanic", name = "铁道机械师", badge = "机械", desc = "【初始职业】包厢门血量+25% · 封门冷却缩短30%且附带护盾" },
            new PassengerRoleSpec { roleId = "guard", name = "退役押车员", badge = "押车", desc = "所有武器伤害+20% · 封门技能同步触发全塔狂暴" },
            new PassengerRoleSpec { roleId = "medium", name = "民俗通灵师", badge = "通灵", desc = "自带+1电力/s · 符文与黑科技装置造价降低15%" },
            new PassengerRoleSpec { roleId = "scavenger", name = "资深逃票客", badge = "逃票", desc = "移速+25% · 搜刮提速+40% · 宝箱爆【假乘务证】概率翻倍" },
        };

        public static readonly TicketChipSpec[] TicketChips = new[]
        {
            new TicketChipSpec { chipId = "chip_bed_boost", name = "软卧金票", rarity = "blue", elemTag = "金", elemColor = new Color(0.86f, 0.62f, 0.14f), desc = "因果卧铺每秒产出的\n列车币永久 +35%" },
            new TicketChipSpec { chipId = "chip_turret_spd", name = "发条齿轮", rarity = "blue", elemTag = "速", elemColor = new Color(0.20f, 0.58f, 0.86f), desc = "名下所有炮台与蒸汽阀\n攻击速度 +25%" },
            new TicketChipSpec { chipId = "chip_door_fort", name = "铆钉封条", rarity = "blue", elemTag = "固", elemColor = new Color(0.32f, 0.64f, 0.44f), desc = "立即回满包厢门血量\n门最大血量永久 +35%" },
            new TicketChipSpec { chipId = "chip_runner", name = "逃票滑板", rarity = "purple", elemTag = "风", elemColor = new Color(0.18f, 0.68f, 0.66f), desc = "过道移速 +30%\n搜刮必爆【免检金章】" },
            new TicketChipSpec { chipId = "chip_thunder", name = "五雷符印", rarity = "purple", elemTag = "雷", elemColor = new Color(0.84f, 0.56f, 0.12f), desc = "包厢武器每次命中\n额外附带 22 点雷电真伤" },
            new TicketChipSpec { chipId = "chip_vamp_door", name = "噬魂门环", rarity = "purple", elemTag = "煞", elemColor = new Color(0.82f, 0.24f, 0.20f), desc = "乘务长每次砸门都会受\n门等级×35 点反震伤害" },
            new TicketChipSpec { chipId = "chip_power_surge", name = "永动电枢", rarity = "purple", elemTag = "电", elemColor = new Color(0.22f, 0.56f, 0.92f), desc = "立刻获得 +80 灵能电力\n所有受电箱产量 +45%" },
            new TicketChipSpec { chipId = "chip_vip_pass", name = "列车长金章", rarity = "gold", elemTag = "皇", elemColor = new Color(0.88f, 0.62f, 0.12f), desc = "即获 260 币与 2 张假证\n全包厢武器伤害 +35%" },
            new TicketChipSpec { chipId = "chip_dual_soul", name = "同车共命契", rarity = "gold", elemTag = "契", elemColor = new Color(0.76f, 0.28f, 0.72f), desc = "全包厢武器射程 +1.5 格\n每秒修复门 2.5% 血量" },
        };

        public static readonly LevelInfo[] BedLevels = new[]
        {
            new LevelInfo { level = 1, name = "绿皮硬卧铺 Lv.1", costGold = 0, costPower = 0, reqDoorLevel = 0, statSummary = "生产: 2列车币/s" },
            new LevelInfo { level = 2, name = "绒布软卧铺 Lv.2", costGold = 25, costPower = 0, reqDoorLevel = 0, statSummary = "生产: 4列车币/s" },
            new LevelInfo { level = 3, name = "安神檀香铺 Lv.3", costGold = 50, costPower = 0, reqDoorLevel = 2, statSummary = "生产: 8列车币/s (送车票刻印)" },
            new LevelInfo { level = 4, name = "镇魂符文铺 Lv.4", costGold = 100, costPower = 0, reqDoorLevel = 3, statSummary = "生产: 16列车币/s" },
            new LevelInfo { level = 5, name = "灵能锚定舱 Lv.5", costGold = 200, costPower = 30, reqDoorLevel = 4, statSummary = "生产: 32列车币/s (送车票刻印)" },
            new LevelInfo { level = 6, name = "因果免检舱 Lv.6", costGold = 400, costPower = 80, reqDoorLevel = 5, statSummary = "生产: 64列车币/s" },
            new LevelInfo { level = 7, name = "头等专列王座 Lv.7", costGold = 800, costPower = 200, reqDoorLevel = 6, statSummary = "生产: 128列车币/s" },
            new LevelInfo { level = 8, name = "无限列车主宰舱 Lv.8", costGold = 1600, costPower = 450, reqDoorLevel = 7, statSummary = "生产: 256列车币/s" },
        };

        public static readonly LevelInfo[] DoorLevels = new[]
        {
            new LevelInfo { level = 1, name = "木制包厢推拉门 Lv.1", costGold = 0, costPower = 0, statSummary = "血量: 95 HP" },
            new LevelInfo { level = 2, name = "铁皮插销门 Lv.2", costGold = 16, costPower = 0, statSummary = "血量: 210 HP" },
            new LevelInfo { level = 3, name = "铆钉车厢门 Lv.3", costGold = 36, costPower = 0, statSummary = "血量: 460 HP" },
            new LevelInfo { level = 4, name = "气密转轮钢门 Lv.4", costGold = 80, costPower = 0, statSummary = "血量: 1000 HP" },
            new LevelInfo { level = 5, name = "镇邪防爆闸门 Lv.5", costGold = 180, costPower = 25, statSummary = "血量: 2200 HP" },
            new LevelInfo { level = 6, name = "液压装甲隔断 Lv.6", costGold = 400, costPower = 70, statSummary = "血量: 4800 HP" },
            new LevelInfo { level = 7, name = "雷符电磁屏障 Lv.7", costGold = 850, costPower = 180, statSummary = "血量: 10500 HP" },
            new LevelInfo { level = 8, name = "因果律绝对车门 Lv.8", costGold = 1800, costPower = 400, statSummary = "血量: 23000 HP" },
        };

        public static readonly List<BuildingSpec> Buildings = new List<BuildingSpec>
        {
            new BuildingSpec
            {
                typeId = "sentry_gun",
                category = "basic",
                name = "发条哨戒枪",
                desc = "360°自动转向扫射过道内的无面乘务长",
                spriteKey = "gun_lv1",
                maxPerRoom = 0,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "发条哨戒枪 Lv.1", costGold = 8, costPower = 0, statSummary = "攻击力: 6   射程: 4.6" },
                    new LevelInfo { level = 2, name = "双联钉枪 Lv.2", costGold = 16, costPower = 0, statSummary = "攻击力: 13  射程: 4.9" },
                    new LevelInfo { level = 3, name = "三管猎魔炮 Lv.3", costGold = 32, costPower = 0, statSummary = "攻击力: 28  射程: 5.3" },
                    new LevelInfo { level = 4, name = "暴风加特林 Lv.4", costGold = 64, costPower = 15, statSummary = "攻击力: 62  射程: 5.7" },
                    new LevelInfo { level = 5, name = "赤焰火神炮 Lv.5", costGold = 128, costPower = 40, statSummary = "攻击力: 135 射程: 6.1" },
                    new LevelInfo { level = 6, name = "镇魂磁轨炮 Lv.6", costGold = 256, costPower = 90, statSummary = "攻击力: 290 射程: 6.7" },
                    new LevelInfo { level = 7, name = "破妄电磁主炮 Lv.7", costGold = 512, costPower = 200, statSummary = "攻击力: 620 射程: 7.4" },
                }
            },
            new BuildingSpec
            {
                typeId = "talisman_thorn",
                category = "basic",
                name = "符文雷击贴",
                desc = "【专列特色】乘务长每次砸门必遭雷符真实反伤(限2座)",
                spriteKey = "bld_talisman_1",
                maxPerRoom = 2,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "朱砂雷符贴 Lv.1", costGold = 22, costPower = 0, statSummary = "反伤: 30点/次砸门" },
                    new LevelInfo { level = 2, name = "天师五雷阵 Lv.2", costGold = 68, costPower = 20, statSummary = "反伤: 95点/次砸门" },
                    new LevelInfo { level = 3, name = "紫霄镇煞盘 Lv.3", costGold = 180, costPower = 65, statSummary = "反伤: 260点/次砸门" },
                }
            },
            new BuildingSpec
            {
                typeId = "steam_valve",
                category = "basic",
                name = "高压蒸汽阀",
                desc = "【专列特色】喷射沸腾蒸汽震退乘务长并打断攻势(限2座)",
                spriteKey = "bld_steam_1",
                maxPerRoom = 2,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "高压蒸汽阀 Lv.1", costGold = 36, costPower = 0, statSummary = "攻击: 18  击退: 0.85格" },
                    new LevelInfo { level = 2, name = "沸腾锅炉炮 Lv.2", costGold = 96, costPower = 30, statSummary = "攻击: 55  击退: 1.25格" },
                }
            },
            new BuildingSpec
            {
                typeId = "fusion_gen",
                category = "energy",
                name = "受电灵能箱",
                desc = "汲取列车电网产出灵能电力，研发高阶装置必备",
                spriteKey = "gen_lv1",
                maxPerRoom = 0,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "手摇受电箱 Lv.1", costGold = 110, costPower = 0, statSummary = "生产: 1 电力/s" },
                    new LevelInfo { level = 2, name = "蒸汽发电炉 Lv.2", costGold = 250, costPower = 0, statSummary = "生产: 3 电力/s" },
                    new LevelInfo { level = 3, name = "灵能反应釜 Lv.3", costGold = 500, costPower = 0, statSummary = "生产: 7 电力/s" },
                    new LevelInfo { level = 4, name = "无限引擎核 Lv.4", costGold = 980, costPower = 0, statSummary = "生产: 16 电力/s" },
                }
            },
            new BuildingSpec
            {
                typeId = "ore_miner",
                category = "energy",
                name = "车票印钞机",
                desc = "消耗富余灵能自动印制高面额列车币(限3座)",
                spriteKey = "miner_lv1",
                maxPerRoom = 3,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "旧票复刻机 Lv.1", costGold = 0, costPower = 45, statSummary = "生产: 6 列车币/s" },
                    new LevelInfo { level = 2, name = "金票精炼炉 Lv.2", costGold = 0, costPower = 110, statSummary = "生产: 16 列车币/s" },
                    new LevelInfo { level = 3, name = "因果印钞机 Lv.3", costGold = 0, costPower = 240, statSummary = "生产: 40 列车币/s" },
                }
            },
            new BuildingSpec
            {
                typeId = "repair_bench",
                category = "hitech",
                name = "自动封门台",
                desc = "每秒自动修复包厢门2.5%血量，无距离限制(限4座)",
                spriteKey = "repair_lv1",
                maxPerRoom = 4,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "机械焊门台 Lv.1", costGold = 0, costPower = 45, statSummary = "修复: 2.5% 门血量/s" },
                    new LevelInfo { level = 2, name = "符文自愈站 Lv.2", costGold = 0, costPower = 110, statSummary = "修复: 4.5% 门血量/s" },
                }
            },
            new BuildingSpec
            {
                typeId = "emp_slow",
                category = "hitech",
                name = "镇魂减速灯",
                desc = "幽蓝光场降低门外乘务长35%攻速与移速(限1座)",
                spriteKey = "emp_lv1",
                maxPerRoom = 1,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "镇魂号志灯 Lv.1", costGold = 0, costPower = 60, statSummary = "减速: 35%  范围: 5格" },
                    new LevelInfo { level = 2, name = "定身磁暴塔 Lv.2", costGold = 0, costPower = 150, statSummary = "减速: 50%  范围: 6.2格" },
                }
            },
            new BuildingSpec
            {
                typeId = "paper_decoy",
                category = "hitech",
                name = "替身纸人桩",
                desc = "【挡死神器】门破瞬间自动替死爆裂，秒回60%门血(限1座)",
                spriteKey = "bld_decoy_1",
                maxPerRoom = 1,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "替身纸人桩 Lv.1", costGold = 90, costPower = 45, statSummary = "濒死秒回 60% 门血并震退" },
                    new LevelInfo { level = 2, name = "金甲替身偶 Lv.2", costGold = 240, costPower = 100, statSummary = "濒死秒回 90% 门血并震退" },
                }
            },
            new BuildingSpec
            {
                typeId = "overclock_core",
                category = "blacktech",
                name = "联防超载仪",
                desc = "【双人软卧神装】全包厢所有武器攻速 +35%(限1座)",
                spriteKey = "overclock_lv1",
                maxPerRoom = 1,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "乘务雷达台 Lv.1", costGold = 160, costPower = 80, statSummary = "全包厢武器攻速 +35%" },
                    new LevelInfo { level = 2, name = "狂暴超载核 Lv.2", costGold = 420, costPower = 180, statSummary = "全包厢武器攻速 +65%" },
                }
            },
            new BuildingSpec
            {
                typeId = "eye_drone",
                category = "blacktech",
                name = "巡检机械眼",
                desc = "【超远穿墙+偷币】8.8格激光灼烧，每次命中偷3列车币(限2座)",
                spriteKey = "bld_drone_1",
                maxPerRoom = 2,
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "巡检机械眼 Lv.1", costGold = 140, costPower = 65, statSummary = "攻击: 48  射程: 8.8 (+偷币)" },
                    new LevelInfo { level = 2, name = "天眼歼灭者 Lv.2", costGold = 340, costPower = 150, statSummary = "攻击: 145 射程: 9.8 (+偷币)" },
                }
            },
            // 今日黑市限定可建造奇观建筑（携带对应黑市神装入局即解锁，可升至 Lv.3）
            new BuildingSpec
            {
                typeId = "bm_gold_clock",
                category = "blackmarket",
                name = "老站长镀金钟",
                desc = "独立产币并大幅增幅同包厢卧铺产币(限1座)",
                spriteKey = "bm_gold_clock",
                maxPerRoom = 1,
                requiresPassiveItem = "pas_gold_watch",
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "老站长镀金钟 Lv.1", costGold = 24, costPower = 0, statSummary = "产币 +8/s  卧铺产币 +15%" },
                    new LevelInfo { level = 2, name = "黄金怀表塔 Lv.2", costGold = 75, costPower = 0, statSummary = "产币 +22/s  卧铺产币 +25%" },
                    new LevelInfo { level = 3, name = "永恒金库钟 Lv.3", costGold = 200, costPower = 35, statSummary = "产币 +58/s  卧铺产币 +40%" },
                }
            },
            new BuildingSpec
            {
                typeId = "bm_spirit_bell",
                category = "blackmarket",
                name = "聚灵招魂铃",
                desc = "独立产灵能电力并增幅全厢所有发电设备(限1座)",
                spriteKey = "bm_spirit_bell",
                maxPerRoom = 1,
                requiresPassiveItem = "pas_spirit_bell",
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "聚灵招魂铃 Lv.1", costGold = 30, costPower = 0, statSummary = "产电 +3/s  全厢发电 +15%" },
                    new LevelInfo { level = 2, name = "幽魂引电钟 Lv.2", costGold = 90, costPower = 0, statSummary = "产电 +8/s  全厢发电 +25%" },
                    new LevelInfo { level = 3, name = "通灵镇魂铃 Lv.3", costGold = 220, costPower = 0, statSummary = "产电 +18/s 全厢发电 +45%" },
                }
            },
            new BuildingSpec
            {
                typeId = "bm_flare_cannon",
                category = "blackmarket",
                name = "鬼火信号炮",
                desc = "青橙双色鬼火远射，Boss半血以下触发斩杀暴击(限2座)",
                spriteKey = "bm_flare_cannon",
                maxPerRoom = 2,
                requiresPassiveItem = "pas_flare_gun",
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "鬼火信号炮 Lv.1", costGold = 28, costPower = 0, statSummary = "攻击: 16  射程: 5.8 (斩杀+50%)" },
                    new LevelInfo { level = 2, name = "焚煞信号臼 Lv.2", costGold = 88, costPower = 15, statSummary = "攻击: 48  射程: 6.5 (斩杀+65%)" },
                    new LevelInfo { level = 3, name = "诛邪红雾炮 Lv.3", costGold = 210, costPower = 55, statSummary = "攻击: 135 射程: 7.4 (斩杀+85%)" },
                }
            },
            new BuildingSpec
            {
                typeId = "bm_rivet_wall",
                category = "blackmarket",
                name = "铜皮铆钉强化台",
                desc = "大幅拔高包厢门血量上限并永久减免砸门伤害(限1座)",
                spriteKey = "bm_rivet_wall",
                maxPerRoom = 1,
                requiresPassiveItem = "pas_rivet_box",
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "铜皮铆钉台 Lv.1", costGold = 20, costPower = 0, statSummary = "门血 +22%  砸门减伤 15%" },
                    new LevelInfo { level = 2, name = "铁甲加固台 Lv.2", costGold = 65, costPower = 15, statSummary = "门血 +40%  砸门减伤 25%" },
                    new LevelInfo { level = 3, name = "秘银壁垒台 Lv.3", costGold = 165, costPower = 45, statSummary = "门血 +65%  砸门减伤 35%" },
                }
            },
            new BuildingSpec
            {
                typeId = "bm_paper_altar",
                category = "blackmarket",
                name = "千纸替身祭坛",
                desc = "可充能免死神坛！破门瞬间回血并震退乘务长(限1座)",
                spriteKey = "bm_paper_altar",
                maxPerRoom = 1,
                requiresPassiveItem = "pas_paper_bag",
                levels = new[]
                {
                    new LevelInfo { level = 1, name = "千纸替身坛 Lv.1", costGold = 35, costPower = 0, statSummary = "破门回血 65% (充能45s)" },
                    new LevelInfo { level = 2, name = "朱印替死坛 Lv.2", costGold = 110, costPower = 25, statSummary = "破门回血 80% (充能32s)" },
                    new LevelInfo { level = 3, name = "镇魂不灭坛 Lv.3", costGold = 260, costPower = 70, statSummary = "回血95%+震退 (充能22s)" },
                }
            }
        };

        public static BuildingSpec GetSpec(string typeId)
        {
            for (int i = 0; i < Buildings.Count; i++)
            {
                if (Buildings[i].typeId == typeId) return Buildings[i];
            }
            return Buildings[0];
        }

        public static PassengerRoleSpec GetRole(string roleId)
        {
            for (int i = 0; i < Roles.Length; i++)
            {
                if (Roles[i].roleId == roleId) return Roles[i];
            }
            return Roles[0];
        }

        public static TicketChipSpec GetChip(string chipId)
        {
            for (int i = 0; i < TicketChips.Length; i++)
            {
                if (TicketChips[i].chipId == chipId) return TicketChips[i];
            }
            return null;
        }

        public static string GetDoorSpriteKey(int level, bool isVerticalWall = false)
        {
            if (isVerticalWall)
            {
                if (level <= 2) return "door_side_1";
                if (level <= 4) return "door_side_3";
                return "door_side_5";
            }
            if (level <= 2) return "door_lv1";
            if (level <= 4) return "door_lv3";
            return "door_lv5";
        }

        public static string GetBedSpriteKey(int level)
        {
            return level <= 2 ? "bed_lv1" : "bed_lv3";
        }

        public static string GetStructureSpriteKey(string typeId, int level)
        {
            switch (typeId)
            {
                case "sentry_gun":
                    if (level <= 2) return "gun_lv1";
                    if (level <= 4) return "gun_lv3";
                    if (level <= 6) return "gun_lv5";
                    return "gun_lv7";
                case "talisman_thorn":
                    return "bld_talisman_1";
                case "steam_valve":
                    return "bld_steam_1";
                case "fusion_gen":
                    return level <= 2 ? "gen_lv1" : "gen_lv3";
                case "ore_miner":
                    return "miner_lv1";
                case "repair_bench":
                    return "repair_lv1";
                case "emp_slow":
                    return "emp_lv1";
                case "paper_decoy":
                    return "bld_decoy_1";
                case "overclock_core":
                    return "overclock_lv1";
                case "eye_drone":
                    return "bld_drone_1";
                case "bm_gold_clock":
                    return "bm_gold_clock";
                case "bm_spirit_bell":
                    return "bm_spirit_bell";
                case "bm_flare_cannon":
                    return "bm_flare_cannon";
                case "bm_rivet_wall":
                    return "bm_rivet_wall";
                case "bm_paper_altar":
                    return "bm_paper_altar";
                default:
                    return "gun_lv1";
            }
        }
    }
}
