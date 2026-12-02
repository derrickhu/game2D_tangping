using System;

namespace QuarantineTp.Network
{
    [Serializable]
    public class MsgEnvelope
    {
        public string type;
        public string text;
    }

    [Serializable]
    public class BedSlotDefDto
    {
        public int bedIndex;
        public int col;
        public int row;
    }

    [Serializable]
    public class InteriorTileDto
    {
        public int col;
        public int row;
        public bool buildable;
    }

    [Serializable]
    public class RoomBlueprintDto
    {
        public int roomId;
        public string name;
        public string traitId;
        public string traitLabel;
        public bool isDualSuite;
        public int doorCol;
        public int doorRow;
        public int outsideCol;
        public int outsideRow;
        public int insideCol;
        public int insideRow;
        public BedSlotDefDto[] beds;
        public InteriorTileDto[] interiorTiles;
    }

    [Serializable]
    public class MapInitMsg
    {
        public string type;
        public string selfId;
        public string inviteCode;
        public bool isPrivate;
        public int cols;
        public int rows;
        public int[] tiles;
        public RoomBlueprintDto[] rooms;
        public float headBrakeX;
        public float headBrakeY;
    }

    [Serializable]
    public class TyrantStateDto
    {
        public int level;
        public string title;
        public int hp;
        public int maxHp;
        public float x;
        public float y;
        public string state;
        public int targetRoomId;
        public bool berserk;
        public int skill1Cd;
        public int skill2Cd;
        public int skill3Cd;
    }

    [Serializable]
    public class ActiveItemChargeDto
    {
        public string id;
        public int charges;
    }

    [Serializable]
    public class PlayerStateDto
    {
        public string id;
        public int slotIndex;
        public string name;
        public int avatarIdx;
        public string roleId;
        public bool isConductorPlayer;
        public bool isBot;
        public bool ready;
        public bool alive;
        public bool isGhost;
        public bool inBed;
        public int roomId;
        public int bedIndex;
        public float x;
        public float y;
        public int gold;
        public int power;
        public int hasPass;
        public bool usedRuleThisWave;
        public string[] chips;
        public string[] pendingChips;
        public int chipRerolls;
        public int repairSkillCd;
        public string questText;
        public bool questClaimable;
        public ActiveItemChargeDto[] activeItems;
        public string[] passiveItems;
        public int damageDealt;
        public int cratesOpened;
        public string deathReason;
    }

    [Serializable]
    public class BedStateDto
    {
        public int bedIndex;
        public int col;
        public int row;
        public string occupantId;
        public int level;
    }

    [Serializable]
    public class StructureStateDto
    {
        public int col;
        public int row;
        public string typeId;
        public int level;
        public string ownerId;
        public bool stunned;
        public int altarCd;
    }

    [Serializable]
    public class RoomStateDto
    {
        public int roomId;
        public bool doorClosed;
        public bool doorBroken;
        public int doorLevel;
        public int doorHp;
        public int doorMaxHp;
        public bool repairing;
        public int shieldSec;
        public BedStateDto[] beds;
        public StructureStateDto[] structures;
    }

    [Serializable]
    public class LootCrateDto
    {
        public string id;
        public float x;
        public float y;
        public string kind;
        public bool searched;
        public int searchPct;
    }

    [Serializable]
    public class GroundDropDto
    {
        public string id;
        public float x;
        public float y;
        public float originX;
        public float originY;
        public string kind;
        public int val;
    }

    [Serializable]
    public class BulkheadStateDto
    {
        public int gateId;
        public int row;
        public float switchX;
        public float switchY;
        public bool closed;
        public int closedSec;
        public bool decrypted;
        public int searchPct;
    }

    [Serializable]
    public class StateSyncMsg
    {
        public string type;
        public string phase;
        public string trainCycle;
        public int cycleSec;
        public string stationName;
        public bool stationOpen;
        public string activeRuleId;
        public string activeRuleText;
        public bool headCabOpen;
        public int brakeDecryptPct;
        public int brakePct;
        public string conductorPlayerId;
        public string inviteCode;
        public int countdownSec;
        public int elapsedSec;
        public int remainSec;
        public string winner;
        public string endKind;
        public string endTitle;
        public string endReason;
        public TyrantStateDto tyrant;
        public PlayerStateDto[] players;
        public RoomStateDto[] rooms;
        public LootCrateDto[] lootCrates;
        public GroundDropDto[] groundDrops;
        public BulkheadStateDto[] bulkheads;
        public float decoyX;
        public float decoyY;
        public int decoySec;
    }

    [Serializable]
    public class FxMsg
    {
        public string type;
        public string fxType;
        public float x;
        public float y;
        public int val;
        public string extra;
    }
}
