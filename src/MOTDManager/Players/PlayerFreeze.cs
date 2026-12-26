// Included libraries
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;

// Declare namespace
namespace MOTDManager.Players
{
    // Define class
    public static class PlayerFreeze
    {
        // Define class properties
        // On a ladder or in noclip before the freeze, by pawn: put back as it was, where everyone else walks
        private static readonly Dictionary<uint, MoveType_t> HeldFrom = new();

        // Define class methods
        public static void Freeze(this CBasePlayerPawn pawn)
        {
            HeldFrom.Remove(pawn.Index);
            if (pawn.MoveType is MoveType_t.MOVETYPE_LADDER or MoveType_t.MOVETYPE_NOCLIP)
                HeldFrom[pawn.Index] = pawn.MoveType;
            Set(pawn, MoveType_t.MOVETYPE_OBSOLETE, 1);
        }

        public static void Unfreeze(this CBasePlayerPawn pawn)
        {
            MoveType_t from = HeldFrom.Remove(pawn.Index, out MoveType_t held) ? held : MoveType_t.MOVETYPE_WALK;
            Set(pawn, from, (int)from);
        }

        private static void Set(CBasePlayerPawn pawn, MoveType_t type, int actual)
        {
            pawn.MoveType = type;
            Schema.SetSchemaValue(pawn.Handle, "CBaseEntity", "m_nActualMoveType", actual);
            Utilities.SetStateChanged(pawn, "CBaseEntity", "m_MoveType");
        }
    }
}
