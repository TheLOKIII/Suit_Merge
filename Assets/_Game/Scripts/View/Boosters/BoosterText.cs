using System;
using SuitMerge.Core.Level;
using SuitMerge.Core.Session;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.View.Boosters
{
    /// <summary>Bước D2: tên / mô tả / lý do booster theo bảng chữ (dùng chung cho 3 popup + bong bóng).</summary>
    public static class BoosterText
    {
        private static readonly string[] Keys = { "undo", "swap", "hammer", "joker" };

        public static string Key(BoosterType type) => Keys[(int)type];
        /// <summary>"HOÀN TÁC" (tiêu đề, chữ hoa).</summary>
        public static string Upper(BoosterType type) => Loc.Get("booster." + Key(type));
        /// <summary>"Hoàn tác" (trong câu).</summary>
        public static string Name(BoosterType type) => Loc.Get("booster.name." + Key(type));
        public static string Desc(BoosterType type) => Loc.Get("booster.desc." + Key(type));

        /// <summary>Khoá bảng chữ của lý do (dòng vàng + đoạn giải thích = "&lt;khoá&gt;" / "&lt;khoá&gt;_body").</summary>
        public static string DenyKey(BoosterDenyReason reason)
        {
            switch (reason)
            {
                case BoosterDenyReason.NothingToUndo: return "deny.nothing_to_undo";
                case BoosterDenyReason.NoNextPiece: return "deny.no_next";
                case BoosterDenyReason.TutorialPiece: return "deny.tutorial";
                case BoosterDenyReason.PairNoSpace: return "deny.pair_no_space";
                case BoosterDenyReason.PairPiece: return "deny.pair_piece";
                case BoosterDenyReason.AlreadyJoker: return "deny.already_joker";
                case BoosterDenyReason.NoCardOnBoard: return "deny.no_card";
                default: return "deny.generic";
            }
        }
    }
}
