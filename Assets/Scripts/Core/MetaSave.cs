using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuarantineTp.Core
{
    public class MarketItemSpec
    {
        public string id;
        public string name;
        public string rarity; // 精良, 稀有, 史诗, 传说
        public Color rarityColor;
        public Color discColor;
        public bool active;
        public int price;
        public int weight;
        public string iconKey;
        public string shortTag;
        public string desc;
        public string buildsTypeId; // 非空代表：带入局内即解锁对应今日限定建筑（可建造并升级至 Lv.3）
    }

    public class BlueprintUnlockSpec
    {
        public string id;
        public bool isRole;
        public string name;
        public string spriteKey;
        public int price;
        public string categoryLabel;
        public string desc;
    }

    [Serializable]
    public class ItemStockEntry
    {
        public string id;
        public int count;
    }

    [Serializable]
    public class MetaSaveData
    {
        public int ver = 1;
        public int tickets = 80; // 局外核心货币：荣誉票
        public int rankTier = 0;
        public int rankStars = 1;
        public int battles = 0;
        public int wins = 0;

        // 永久解锁（蜜罐商店：建筑图纸 & 乘客职业）
        public List<string> unlockedBuildings = new List<string>();
        public List<string> unlockedRoles = new List<string>();
        public string preferredRole = "mechanic";

        // 每日补给站商店与九宫格状态（北京时间 yyyyMMdd）
        public string shopDay = "";
        public int shopBattle = -1;
        public List<string> shopOffer = new List<string>();
        public List<string> shopSold = new List<string>();
        public List<string> shopFree = new List<string>();

        public string lottoDay = "";
        public int lottoUsed = 0;

        public string dailyClaimDay = "";
        public string firstWinDay = "";

        // 当日补给道具库存 & 上场携行配置
        public List<ItemStockEntry> bagStocks = new List<ItemStockEntry>();
        public List<string> activeOn = new List<string>();
        public List<string> passiveOn = new List<string>();
        public string heirloomId = ""; // 「留」字压车底牌（跨零点保留的1件被动）

        // 跨零点护航结算提示（弹一次即清）
        public int carryRefundTickets = 0;
        public string carryKeptNotice = "";
    }

    /// <summary>
    /// 局外存档、荣誉票经济、蜜罐式永久图纸/职业解锁、以及借鉴 code_3 的日抛补给站与跨零点护航系统。
    /// </summary>
    public static class MetaSave
    {
        private const string PrefsKey = "qtp_meta_save_v1";
        public const int OfferCount = 3;
        public const int LottoPerDay = 3;
        public const int MaxActiveField = 2;
        public const int MaxActiveBagKinds = 4;
        public const int MaxPassiveField = 4;
        public const int MaxPassiveBagKinds = 7;

        public static readonly string[] DefaultStarterBuildings = { "sentry_gun", "fusion_gen", "repair_bench" };
        public static readonly string[] DefaultStarterRoles = { "mechanic" };

        public static readonly string[] RankNames =
        {
            "见习乘客", "硬座常客", "软卧熟客", "午夜听风者",
            "守则识破者", "红雾行者", "专列守夜人", "无限列车长"
        };

        public static readonly BlueprintUnlockSpec[] BlueprintCatalog =
        {
            // 建筑图纸（按成长曲线分阶解锁）
            new BlueprintUnlockSpec { id = "talisman_thorn", isRole = false, name = "符文雷击贴", spriteKey = "bld_talisman_1", price = 45, categoryLabel = "入门防卫", desc = "乘务长每次砸门必遭雷符真实反伤，前期稳守神器" },
            new BlueprintUnlockSpec { id = "steam_valve", isRole = false, name = "高压蒸汽阀", spriteKey = "bld_steam_1", price = 65, categoryLabel = "入门控场", desc = "喷射沸腾蒸汽震退乘务长并打断攻势，打断连击必带" },
            new BlueprintUnlockSpec { id = "ore_miner", isRole = false, name = "车票制币机", spriteKey = "miner_lv1", price = 95, categoryLabel = "进阶经济", desc = "消耗灵能电力自动印制高额列车币，中期滚雪球核心" },
            new BlueprintUnlockSpec { id = "emp_slow", isRole = false, name = "磁暴减速灯", spriteKey = "emp_lv1", price = 115, categoryLabel = "进阶控场", desc = "幽蓝光场大幅降低门外乘务长攻速与移速" },
            new BlueprintUnlockSpec { id = "paper_decoy", isRole = false, name = "替身纸人桩", spriteKey = "bld_decoy_1", price = 160, categoryLabel = "保命神装", desc = "包厢门濒死瞬间自动替身爆裂，秒回60%-90%门血" },
            new BlueprintUnlockSpec { id = "overclock_core", isRole = false, name = "联防超载仪", spriteKey = "overclock_lv1", price = 220, categoryLabel = "专列黑科技", desc = "全包厢武器攻速暴涨+35%~65%，双人软卧联防核弹" },
            new BlueprintUnlockSpec { id = "eye_drone", isRole = false, name = "巡检机械眼", spriteKey = "bld_drone_1", price = 280, categoryLabel = "终极黑科技", desc = "8.8格超远穿墙激光灼烧，每次命中还能偷取列车币" },

            // 乘客职业（告别开局全发完）
            new BlueprintUnlockSpec { id = "guard", isRole = true, name = "退役押车员", spriteKey = "male_idle", price = 100, categoryLabel = "火力职业", desc = "所有武器伤害+20% · 封门技能同步触发全塔狂暴" },
            new BlueprintUnlockSpec { id = "medium", isRole = true, name = "符文机械师", spriteKey = "female_idle", price = 160, categoryLabel = "黑科技职业", desc = "自带+1电力/s · 符文与黑科技装置造价降低15%" },
            new BlueprintUnlockSpec { id = "scavenger", isRole = true, name = "列车探险家", spriteKey = "male_walk_1", price = 220, categoryLabel = "高风险职业", desc = "移速+25% · 搜刮提速+40% · 宝箱爆金章概率翻倍" },
        };

        public static readonly MarketItemSpec[] MarketItems =
        {
            // 6 件主动道具（当日每局带入2件，局内快捷键施放）
            new MarketItemSpec
            {
                id = "act_fake_pass", name = "特许通行证", rarity = "史诗",
                rarityColor = new Color(0.76f, 0.44f, 0.96f), discColor = new Color(0.32f, 0.18f, 0.42f),
                active = true, price = 160, weight = 14, iconKey = "drop_pass_gold", shortTag = "亮证反薅",
                desc = "开局自带1张免检金章，红雾隧道可发动【亮证反薅】暴赚+200币+45电并重创乘务长！"
            },
            new MarketItemSpec
            {
                id = "act_brake_ring", name = "紧急制动拉环", rarity = "稀有",
                rarityColor = new Color(0.30f, 0.76f, 0.98f), discColor = new Color(0.14f, 0.30f, 0.42f),
                active = true, price = 110, weight = 22, iconKey = "item_brake_ring", shortTag = "震退定身",
                desc = "主动拉响紧急制动，立刻将乘务长震退4格并强减速3.5秒，下铺遇险绝佳保命技！"
            },
            new MarketItemSpec
            {
                id = "act_cinnabar", name = "朱砂护盾包", rarity = "稀有",
                rarityColor = new Color(0.30f, 0.76f, 0.98f), discColor = new Color(0.38f, 0.14f, 0.16f),
                active = true, price = 120, weight = 20, iconKey = "item_cinnabar_pouch", shortTag = "护盾回门",
                desc = "主动撒出朱砂符灰，立刻恢复当前包厢门45%血量并附加5秒无敌护盾！"
            },
            new MarketItemSpec
            {
                id = "act_decoy_lamp", name = "星蓝诱饵灯", rarity = "史诗",
                rarityColor = new Color(0.76f, 0.44f, 0.96f), discColor = new Color(0.12f, 0.32f, 0.36f),
                active = true, price = 180, weight = 12, iconKey = "item_decoy_lantern", shortTag = "调虎离山",
                desc = "抛出星蓝诱饵灯，强制引诱乘务长调头撤回尾车9秒，掩护全队下铺抢电箱/拉闸！"
            },
            new MarketItemSpec
            {
                id = "act_lockpick", name = "机械开箱器", rarity = "精良",
                rarityColor = new Color(0.36f, 0.88f, 0.56f), discColor = new Color(0.16f, 0.32f, 0.22f),
                active = true, price = 85, weight = 26, iconKey = "item_lockpick", shortTag = "瞬开搜刮",
                desc = "18秒内搜刮宝箱与破译风挡速度翻倍，激活同时直接顺走 +35 列车币！"
            },
            new MarketItemSpec
            {
                id = "act_gate_key", name = "备用风挡密钥", rarity = "精良",
                rarityColor = new Color(0.36f, 0.88f, 0.56f), discColor = new Color(0.24f, 0.28f, 0.34f),
                active = true, price = 95, weight = 24, iconKey = "prop_gate_switch", shortTag = "远程落闸",
                desc = "无视距离一键远程落下最近一道车厢风挡气密闸门，强行封路阻挡乘务长10秒！"
            },

            // 7 件补给站携行神装（2 件随身即显效 + 5 件解锁今日限定可建造奇观建筑，支持贴「留」字跨零点保留）
            new MarketItemSpec
            {
                id = "pas_watch", name = "旧怀表", rarity = "精良",
                rarityColor = new Color(0.36f, 0.88f, 0.56f), discColor = new Color(0.26f, 0.28f, 0.20f),
                active = false, price = 95, weight = 26, iconKey = "item_pocket_watch", shortTag = "移速+18%",
                desc = "【随身神装】发车抢房与靠站下铺搜刮时移速永久 +18%，局内左上常驻神装徽章显效。"
            },
            new MarketItemSpec
            {
                id = "pas_double_ticket", name = "双倍餐车票", rarity = "稀有",
                rarityColor = new Color(0.30f, 0.76f, 0.98f), discColor = new Color(0.34f, 0.26f, 0.12f),
                active = false, price = 135, weight = 22, iconKey = "drop_gold_bag", shortTag = "开局+50币",
                desc = "【随身神装】开局立刻暴涨 +50 列车币启动资金（开局头顶飘字显效），秒升卧铺与钢门！"
            },
            new MarketItemSpec
            {
                id = "pas_rivet_box", name = "铜皮铆钉箱", rarity = "稀有",
                rarityColor = new Color(0.30f, 0.76f, 0.98f), discColor = new Color(0.18f, 0.30f, 0.28f),
                active = false, price = 145, weight = 20, iconKey = "bm_rivet_wall", shortTag = "可造·铆钉台",
                buildsTypeId = "bm_rivet_wall",
                desc = "【限定建造·Lv.3】解锁包厢建造【铜皮铆钉强化台】，门血+22%~65%并永久减免15%~35%砸门伤！"
            },
            new MarketItemSpec
            {
                id = "pas_gold_watch", name = "老站长怀表", rarity = "史诗",
                rarityColor = new Color(0.76f, 0.44f, 0.96f), discColor = new Color(0.36f, 0.24f, 0.14f),
                active = false, price = 210, weight = 14, iconKey = "bm_gold_clock", shortTag = "可造·镀金钟",
                buildsTypeId = "bm_gold_clock",
                desc = "【限定建造·Lv.3】解锁包厢建造【老站长镀金钟】，独立产币8~58/s并增幅卧铺产币+15%~40%！"
            },
            new MarketItemSpec
            {
                id = "pas_spirit_bell", name = "聚能铜铃", rarity = "史诗",
                rarityColor = new Color(0.76f, 0.44f, 0.96f), discColor = new Color(0.14f, 0.26f, 0.42f),
                active = false, price = 195, weight = 15, iconKey = "bm_spirit_bell", shortTag = "可造·引电铃",
                buildsTypeId = "bm_spirit_bell",
                desc = "【限定建造·Lv.3】开局+12电并解锁建造【聚能引电铃】，独立产电3~18/s且增幅全厢发电！"
            },
            new MarketItemSpec
            {
                id = "pas_flare_gun", name = "蓝焰信号枪", rarity = "传说",
                rarityColor = new Color(0.98f, 0.76f, 0.24f), discColor = new Color(0.42f, 0.20f, 0.10f),
                active = false, price = 260, weight = 9, iconKey = "bm_flare_cannon", shortTag = "可造·信号炮",
                buildsTypeId = "bm_flare_cannon",
                desc = "【限定建造·Lv.3】解锁包厢建造【蓝焰信号炮】，青橙蓝焰远射，半血以下触发+50%~85%斩杀暴击！"
            },
            new MarketItemSpec
            {
                id = "pas_paper_bag", name = "替身符纸袋", rarity = "传说",
                rarityColor = new Color(0.98f, 0.76f, 0.24f), discColor = new Color(0.38f, 0.28f, 0.12f),
                active = false, price = 290, weight = 8, iconKey = "bm_paper_altar", shortTag = "可造·替身坛",
                buildsTypeId = "bm_paper_altar",
                desc = "【限定建造·Lv.3】解锁建造可充能【千纸替身台】，破门瞬间免死回血65%~95%并震退乘务长！"
            },
        };

        private static MetaSaveData _data;
        public static MetaSaveData D
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static string Today => DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).ToString("yyyyMMdd");

        public static string RankName => RankNames[Mathf.Clamp(D.rankTier, 0, RankNames.Length - 1)];

        public static int DailyStipendTickets => 25 + D.rankTier * 10 + D.rankStars * 3;
        public static bool CanClaimDailyStipend => D.dailyClaimDay != Today;
        public static int LottoLeft => D.lottoDay == Today ? Mathf.Max(0, LottoPerDay - D.lottoUsed) : LottoPerDay;

        public static void Load()
        {
            string raw = PlayerPrefs.GetString(PrefsKey, "");
            if (!string.IsNullOrEmpty(raw))
            {
                try { _data = JsonUtility.FromJson<MetaSaveData>(raw); }
                catch { _data = null; }
            }
            if (_data == null) _data = new MetaSaveData();
            Normalize();
            RefreshShopDay();
        }

        public static void Write()
        {
            if (_data == null) return;
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
        }

        private static void Normalize()
        {
            if (_data.unlockedBuildings == null) _data.unlockedBuildings = new List<string>();
            if (_data.unlockedRoles == null) _data.unlockedRoles = new List<string>();
            if (_data.shopOffer == null) _data.shopOffer = new List<string>();
            if (_data.shopSold == null) _data.shopSold = new List<string>();
            if (_data.shopFree == null) _data.shopFree = new List<string>();
            if (_data.bagStocks == null) _data.bagStocks = new List<ItemStockEntry>();
            if (_data.activeOn == null) _data.activeOn = new List<string>();
            if (_data.passiveOn == null) _data.passiveOn = new List<string>();

            foreach (var b in DefaultStarterBuildings)
                if (!_data.unlockedBuildings.Contains(b)) _data.unlockedBuildings.Add(b);
            foreach (var r in DefaultStarterRoles)
                if (!_data.unlockedRoles.Contains(r)) _data.unlockedRoles.Add(r);

            if (string.IsNullOrEmpty(_data.preferredRole) || !_data.unlockedRoles.Contains(_data.preferredRole))
                _data.preferredRole = DefaultStarterRoles[0];

            _data.rankTier = Mathf.Clamp(_data.rankTier, 0, RankNames.Length - 1);
            _data.rankStars = Mathf.Clamp(_data.rankStars, 0, 3);
            TidyLoadoutLists();
        }

        public static MarketItemSpec GetItem(string id)
        {
            for (int i = 0; i < MarketItems.Length; i++)
                if (MarketItems[i].id == id) return MarketItems[i];
            return null;
        }

        public static BlueprintUnlockSpec GetBlueprint(string id)
        {
            for (int i = 0; i < BlueprintCatalog.Length; i++)
                if (BlueprintCatalog[i].id == id) return BlueprintCatalog[i];
            return null;
        }

        public static bool IsBuildingUnlocked(string typeId) => D.unlockedBuildings.Contains(typeId);
        public static bool IsRoleUnlocked(string roleId) => D.unlockedRoles.Contains(roleId);

        public static bool TryUnlockBlueprint(string id, out string msg)
        {
            var bp = GetBlueprint(id);
            if (bp == null) { msg = "图纸不存在"; return false; }
            if (bp.isRole ? IsRoleUnlocked(id) : IsBuildingUnlocked(id)) { msg = "已经解锁过了"; return false; }
            if (D.tickets < bp.price) { msg = $"荣誉票不足（需 {bp.price} 票）"; return false; }

            D.tickets -= bp.price;
            if (bp.isRole)
            {
                D.unlockedRoles.Add(id);
                D.preferredRole = id;
            }
            else
            {
                D.unlockedBuildings.Add(id);
            }
            Write();
            msg = $"已永久解锁【{bp.name}】！";
            return true;
        }

        public static int ClaimDailyStipend()
        {
            if (!CanClaimDailyStipend) return 0;
            int amt = DailyStipendTickets;
            D.dailyClaimDay = Today;
            D.tickets += amt;
            Write();
            return amt;
        }

        public static int GetItemCount(string id)
        {
            for (int i = 0; i < D.bagStocks.Count; i++)
                if (D.bagStocks[i].id == id) return D.bagStocks[i].count;
            return 0;
        }

        public static int ActiveKindsOwned()
        {
            int n = 0;
            for (int i = 0; i < MarketItems.Length; i++)
                if (MarketItems[i].active && GetItemCount(MarketItems[i].id) > 0) n++;
            return n;
        }

        public static int PassiveKindsOwned()
        {
            int n = 0;
            for (int i = 0; i < MarketItems.Length; i++)
                if (!MarketItems[i].active && GetItemCount(MarketItems[i].id) > 0) n++;
            return n;
        }

        public static bool IsActiveFielded(string id) => D.activeOn.Contains(id) && GetItemCount(id) > 0;
        public static bool IsPassiveFielded(string id) => D.passiveOn.Contains(id) && GetItemCount(id) > 0;

        public static void GiveMarketItem(string id, int amount = 1)
        {
            var spec = GetItem(id);
            if (spec == null || amount <= 0) return;

            ItemStockEntry found = null;
            for (int i = 0; i < D.bagStocks.Count; i++)
                if (D.bagStocks[i].id == id) { found = D.bagStocks[i]; break; }

            if (found == null)
            {
                found = new ItemStockEntry { id = id, count = 0 };
                D.bagStocks.Add(found);
            }
            found.count = spec.active ? Mathf.Min(9, found.count + amount) : 1;

            if (spec.active)
            {
                if (!D.activeOn.Contains(id) && D.activeOn.Count < MaxActiveField)
                    D.activeOn.Add(id);
            }
            else
            {
                if (!D.passiveOn.Contains(id) && D.passiveOn.Count < MaxPassiveField)
                    D.passiveOn.Add(id);
                EnsureHeirloom();
            }
            Write();
        }

        public static bool TakeOneMarketItem(string id)
        {
            for (int i = 0; i < D.bagStocks.Count; i++)
            {
                if (D.bagStocks[i].id == id && D.bagStocks[i].count > 0)
                {
                    D.bagStocks[i].count--;
                    if (D.bagStocks[i].count <= 0) D.bagStocks.RemoveAt(i);
                    TidyLoadoutLists();
                    EnsureHeirloom();
                    Write();
                    return true;
                }
            }
            return false;
        }

        public static bool ToggleFieldItem(string id, out string err)
        {
            err = "";
            var spec = GetItem(id);
            if (spec == null || GetItemCount(id) <= 0) { err = "背包里没有该道具"; return false; }
            var list = spec.active ? D.activeOn : D.passiveOn;
            int max = spec.active ? MaxActiveField : MaxPassiveField;
            if (list.Contains(id))
            {
                list.Remove(id);
                Write();
                return true;
            }
            if (list.Count >= max)
            {
                err = spec.active ? $"每局最多携带 {MaxActiveField} 件主动道具" : $"每局最多携带 {MaxPassiveField} 件被动道具";
                return false;
            }
            list.Add(id);
            Write();
            return true;
        }

        public static bool SetHeirloom(string id)
        {
            var spec = GetItem(id);
            if (spec == null || spec.active || GetItemCount(id) <= 0) return false;
            D.heirloomId = id;
            Write();
            return true;
        }

        private static void TidyLoadoutLists()
        {
            D.activeOn.RemoveAll(id => GetItemCount(id) <= 0);
            D.passiveOn.RemoveAll(id => GetItemCount(id) <= 0);
            while (D.activeOn.Count > MaxActiveField) D.activeOn.RemoveAt(D.activeOn.Count - 1);
            while (D.passiveOn.Count > MaxPassiveField) D.passiveOn.RemoveAt(D.passiveOn.Count - 1);
        }

        public static int RarityRank(string r)
        {
            if (r == "传说") return 4;
            if (r == "史诗") return 3;
            if (r == "稀有") return 2;
            return 1;
        }

        public static void EnsureHeirloom()
        {
            var cur = GetItem(D.heirloomId);
            if (cur != null && !cur.active && GetItemCount(cur.id) > 0) return;
            D.heirloomId = "";
            int bestRank = -1, bestPrice = -1;
            foreach (var it in MarketItems)
            {
                if (it.active || GetItemCount(it.id) <= 0) continue;
                int rr = RarityRank(it.rarity);
                if (rr > bestRank || (rr == bestRank && it.price > bestPrice))
                {
                    bestRank = rr;
                    bestPrice = it.price;
                    D.heirloomId = it.id;
                }
            }
        }

        /// <summary>
        /// 刷新今日每日货架与跨零点护航结算（保留「留」字底牌被动 + 1件最强主动，其余昨日旧货折算启动荣誉票）。
        /// </summary>
        public static void RefreshShopDay()
        {
            if (D.lottoDay != Today)
            {
                D.lottoDay = Today;
                D.lottoUsed = 0;
            }

            bool newDay = D.shopDay != Today;
            bool newMatch = D.shopBattle != D.battles || D.shopOffer.Count != OfferCount;

            if (newDay && !string.IsNullOrEmpty(D.shopDay))
            {
                RolloverItemsForNewDay();
            }

            EnsureHeirloom();
            if (!newDay && !newMatch) return;

            D.shopDay = Today;
            D.shopBattle = D.battles;
            D.shopSold.Clear();
            D.shopFree.Clear();
            D.shopOffer.Clear();

            int seed = (int.TryParse(Today, out int dNum) ? dNum : 20261201) * 397 + D.battles * 17 + 13;
            var rng = new System.Random(seed);

            void Pick(bool active, int n)
            {
                var pool = new List<string>();
                foreach (var it in MarketItems)
                {
                    if (it.active == active && (active || GetItemCount(it.id) <= 0))
                        pool.Add(it.id);
                }
                for (int i = 0; i < n && pool.Count > 0; i++)
                {
                    int k = rng.Next(pool.Count);
                    D.shopOffer.Add(pool[k]);
                    pool.RemoveAt(k);
                }
            }

            // 每次刷新 2 件主动 + 1 件被动（若被动全买齐则补主动）
            Pick(true, 2);
            int before = D.shopOffer.Count;
            Pick(false, OfferCount - 2);
            if (D.shopOffer.Count == before) Pick(true, OfferCount - D.shopOffer.Count);
            Write();
        }

        public static void RolloverItemsForNewDay()
        {
            EnsureHeirloom();
            string keptPassive = (!string.IsNullOrEmpty(D.heirloomId) && GetItemCount(D.heirloomId) > 0) ? D.heirloomId : "";
            string keptActive = "";
            int bestActRank = -1, bestActPrice = -1;
            int totalPieces = 0;

            foreach (var it in MarketItems)
            {
                int cnt = GetItemCount(it.id);
                if (cnt <= 0) continue;
                totalPieces += it.active ? cnt : 1;
                if (it.active)
                {
                    int rr = RarityRank(it.rarity);
                    if (rr > bestActRank || (rr == bestActRank && it.price > bestActPrice))
                    {
                        bestActRank = rr;
                        bestActPrice = it.price;
                        keptActive = it.id;
                    }
                }
            }

            int keptCount = (!string.IsNullOrEmpty(keptPassive) ? 1 : 0) + (!string.IsNullOrEmpty(keptActive) ? 1 : 0);
            int expiredPieces = Mathf.Max(0, totalPieces - keptCount);
            int refund = Mathf.Min(60, expiredPieces * 15);

            D.bagStocks.Clear();
            D.activeOn.Clear();
            D.passiveOn.Clear();
            D.heirloomId = "";

            var keptNames = new List<string>();
            if (!string.IsNullOrEmpty(keptPassive))
            {
                GiveMarketItem(keptPassive, 1);
                D.heirloomId = keptPassive;
                var sp = GetItem(keptPassive);
                if (sp != null) keptNames.Add(sp.name);
            }
            if (!string.IsNullOrEmpty(keptActive))
            {
                GiveMarketItem(keptActive, 1);
                var sp = GetItem(keptActive);
                if (sp != null) keptNames.Add(sp.name);
            }
            if (refund > 0) D.tickets += refund;

            D.carryRefundTickets = refund;
            D.carryKeptNotice = string.Join("、", keptNames);
            Write();
        }

        public static bool ConsumeCarryNotice(out string keptItems, out int refundTickets)
        {
            keptItems = D.carryKeptNotice ?? "";
            refundTickets = D.carryRefundTickets;
            if (string.IsNullOrEmpty(keptItems) && refundTickets <= 0) return false;
            D.carryKeptNotice = "";
            D.carryRefundTickets = 0;
            Write();
            return true;
        }

        public static string GetFreeOfferId()
        {
            string best = "";
            int bestPrice = -1;
            foreach (var id in D.shopOffer)
            {
                var it = GetItem(id);
                if (it != null && it.price > bestPrice)
                {
                    bestPrice = it.price;
                    best = it.id;
                }
            }
            return best;
        }

        public static List<string> GetDailyLottoPool()
        {
            var ids = new List<string>();
            foreach (var it in MarketItems) ids.Add(it.id);
            int seed = (int.TryParse(Today, out int dNum) ? dNum : 20261201) * 7 + 3;
            var rng = new System.Random(seed);
            for (int i = ids.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                string tmp = ids[i];
                ids[i] = ids[j];
                ids[j] = tmp;
            }
            return ids.GetRange(0, Mathf.Min(8, ids.Count));
        }

        public static string GiveLottoReward(MarketItemSpec it)
        {
            bool actFull = it.active && GetItemCount(it.id) == 0 && ActiveKindsOwned() >= MaxActiveBagKinds;
            bool pasDup = !it.active && GetItemCount(it.id) > 0;
            bool pasFull = !it.active && !pasDup && PassiveKindsOwned() >= MaxPassiveBagKinds;
            if (actFull || pasDup || pasFull)
            {
                int refund = Mathf.Max(15, it.price / 5);
                D.tickets += refund;
                Write();
                string reason = actFull ? "主动栏已满" : (pasDup ? "已拥有" : "被动栏已满");
                return $"抽中【{it.name}】，{reason}，折返 {refund} 荣誉票！";
            }
            GiveMarketItem(it.id, 1);
            return $"恭喜抽中【{it.rarity} · {it.name}】！当日全天生效！";
        }

        public static void RecordMatchSettlement(bool iWon, int elapsedSec, bool brakeWin, out int earnedTickets, out bool isFirstWin, out bool promoted)
        {
            D.battles++;
            isFirstWin = false;
            promoted = false;

            int survivalTickets = 15 + Mathf.Min(25, Mathf.Max(0, elapsedSec) / 10);
            int winBonus = iWon ? (55 + (brakeWin ? 30 : 0)) : 0;
            if (iWon)
            {
                D.wins++;
                if (D.firstWinDay != Today)
                {
                    D.firstWinDay = Today;
                    isFirstWin = true;
                    winBonus += 40;
                }
                D.rankStars++;
                if (D.rankStars >= 3 && D.rankTier < RankNames.Length - 1)
                {
                    D.rankTier++;
                    D.rankStars = 0;
                    promoted = true;
                }
            }
            else
            {
                if (D.rankStars > 0) D.rankStars--;
            }

            earnedTickets = survivalTickets + winBonus;
            D.tickets += earnedTickets;
            RefreshShopDay();
            Write();
        }

        /// <summary>构建发送给权威服务端的携行装备与永久解锁 JSON 片段。</summary>
        public static string BuildLoadoutJsonField()
        {
            RefreshShopDay();
            TidyLoadoutLists();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("\"loadout\":{");
            sb.Append("\"roleId\":\"").Append(D.preferredRole).Append("\",");
            sb.Append("\"unlockedBuildings\":[");
            for (int i = 0; i < D.unlockedBuildings.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(D.unlockedBuildings[i]).Append("\"");
            }
            sb.Append("],\"unlockedRoles\":[");
            for (int i = 0; i < D.unlockedRoles.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(D.unlockedRoles[i]).Append("\"");
            }
            sb.Append("],\"activeItems\":[");
            for (int i = 0; i < D.activeOn.Count; i++)
            {
                if (i > 0) sb.Append(",");
                string id = D.activeOn[i];
                sb.Append("{\"id\":\"").Append(id).Append("\",\"charges\":").Append(Mathf.Max(1, GetItemCount(id))).Append("}");
            }
            sb.Append("],\"passiveItems\":[");
            for (int i = 0; i < D.passiveOn.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(D.passiveOn[i]).Append("\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }
    }

    /// <summary>微信激励视频广告位占位桩：测试期点击直接回调成功，正式提审时填入微信广告位 adUnitId 即可无缝切换。</summary>
    public static class WxAdStub
    {
        public const string RewardedAdUnitId = ""; // 上线前填入微信公众平台申请的激励视频 adUnitId

        public static void ShowRewardedAd(string sceneLabel, Action onRewarded)
        {
            // 测试阶段直接模拟看完激励视频发放奖励，方便在编辑器/开发者工具/真机快速验收全流程
            Debug.Log($"[WxAdStub] Mock rewarded ad completed for: {sceneLabel}");
            onRewarded?.Invoke();
        }
    }
}
