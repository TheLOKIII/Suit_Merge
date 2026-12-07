using System.Collections.Generic;
using System.Text;
using SuitMerge.View.Animation;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.UiBuildKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước Cheat (02/12, Docs 88) — dựng trong scene Home (K1 gọi, nên có trong "Dựng lại tất cả"):
    /// · nút nhỏ "ActiveCheat" (ô vuông ShopItemSlot + icon Joker + chữ) ngay dưới thẻ người chơi — ẩn tới khi nhập đúng mật mã;
    /// · popup MẬT MÃ (ô nhập ẩn ký tự, XÁC NHẬN, dòng "Sai mật mã");
    /// · popup CHEAT (Level · Màn có cái mới · Tài nguyên · Xem lại hướng dẫn · Khoá cheat).
    /// Thay nút "CHỌN LEVEL (THỬ)" cũ (bạn chốt bỏ). Ảnh Velvet → tự đổi theo theme qua AppSkin (bước H).
    /// </summary>
    public static class CheatPanelBuilder
    {
        internal const string ButtonName = "Nút ActiveCheat";
        private static readonly Color Cream = new Color32(0xFF, 0xF2, 0xDE, 0xFF);
        private static readonly Color Section = new Color32(0xFF, 0xD4, 0x5A, 0xFF);
        private static readonly Color ErrorRed = new Color32(0xFF, 0x6B, 0x6B, 0xFF);
        private static readonly Color ShadowPurple = new Color32(0x3B, 0x0F, 0x5C, 0xE6);
        private static readonly string[] BoosterKeys = { "booster.undo", "booster.swap", "booster.hammer", "booster.joker" };
        private static readonly string[] BoosterVi = { "HOÀN TÁC", "ĐỔI LÁ", "BÚA", "JOKER" };
        private static readonly string[] BoosterIcons = { "Undo", "Swap", "Hammer", "Joker" };

        public static (Button button, GameObject buttonRoot, CheatCodePopup code, CheatPopup cheat) BuildInto(RectTransform frame, RectTransform canvas, StringBuilder log)
        {
            Button button = BuildButton(frame);
            GameObject buttonRoot = button.transform.parent.gameObject;
            CheatCodePopup code = BuildCodePopup(canvas);
            CheatPopup cheat = BuildCheatPopup(canvas);
            log?.AppendLine("  + Cheat (Docs 88): nút ActiveCheat dưới thẻ người chơi (ẩn tới khi nhập mật mã) · popup MẬT MÃ · popup CHEAT");
            return (button, buttonRoot, code, cheat);
        }

        // ------------------------------------------------------------------ nút ActiveCheat

        /// <summary>Thẻ người chơi ở (14, 30, 226×68) → nút NHỎ 42×42 + chữ 10 ngay dưới (bản sửa 02/12: thu nhỏ theo bạn).</summary>
        private static Button BuildButton(RectTransform frame)
        {
            var root = Place(NewUI(ButtonName, frame), 16, 102, 58, 58);
            var slot = NewImage("Ô", root, S("Velvet/Shop/ShopItemSlot"), 8, 0, 42, 42);
            slot.raycastTarget = true;
            NewImage("Icon", slot.transform, S("Velvet/Booster/BoosterIcon_Joker"), 6, 6, 30, 30);
            var label = NewText("Chữ", root, "ActiveCheat", 0, 42, 58, 16, 10, Color.white);
            TextShadow(label, "Shadow Purple", ShadowPurple);
            Localize(label, "cheat.button");
            var btn = slot.gameObject.AddComponent<Button>();
            btn.targetGraphic = slot;
            btn.transition = Selectable.Transition.None;
            slot.gameObject.AddComponent<ButtonPress>();
            CenterPivot(slot.rectTransform);
            root.gameObject.SetActive(false); // HomeController bật khi SaveData.CheatUnlocked
            return btn;
        }

        // ------------------------------------------------------------------ popup MẬT MÃ

        private static CheatCodePopup BuildCodePopup(RectTransform canvas)
        {
            var root = Root(canvas, "CheatCodePopup (Velvet)");
            var panel = Panel(root, 330f, 470f, Mood.Neutral, "cheat.code.title", "MẬT MÃ");
            var close = SettingsPopupBuilder.CloseButton(panel, 386, -10);
            Localize(NewText("Gợi ý", panel, "Nhập mật mã để bật cheat", 30, 84, 370, 28, 19, Cream), "cheat.code.hint");
            Inset(panel, 45, 122, 340, 58);
            TMP_InputField input = Input(panel, "Ô mật mã", 60, 128, 310, 46, 24, password: true, "cheat.code.placeholder", "Mật mã…");
            var error = NewText("Báo sai", panel, "Sai mật mã", 30, 186, 370, 24, 18, ErrorRed);
            error.gameObject.SetActive(false);
            var confirm = Btn(panel, ButtonKind.Primary, 65, 228, 300, 64, "cheat.code.confirm", "XÁC NHẬN");

            var popup = root.gameObject.AddComponent<CheatCodePopup>();
            SetRef(popup, "input", input);
            SetRef(popup, "confirmButton", confirm);
            SetRef(popup, "closeButton", close);
            SetRef(popup, "errorText", error);
            root.gameObject.SetActive(false);
            return popup;
        }

        // ------------------------------------------------------------------ popup CHEAT

        private static CheatPopup BuildCheatPopup(RectTransform canvas)
        {
            const float w = 452f, x0 = 40f, inner = 372f;
            var root = Root(canvas, "CheatPopup (Velvet)");
            var panel = Panel(root, 936f, 540f, Mood.Neutral, "cheat.title", "CHEAT");
            SettingsPopupBuilder.Widen(panel, w, new Rect(8, -14, 410, 97), new Rect(58, -4, 310, 51));
            var close = SettingsPopupBuilder.CloseButton(panel, 406, -10);

            // Level
            SectionLabel(panel, "Level", "cheat.sec.level", x0, 82);
            Inset(panel, x0, 108, 104, 52);
            TMP_InputField level = Input(panel, "Ô số level", x0 + 8, 112, 88, 44, 24, password: false, null, "1–50");
            level.contentType = TMP_InputField.ContentType.IntegerNumber;
            level.characterLimit = 3;
            var set = Btn(panel, ButtonKind.Secondary, x0 + 114, 110, 124, 48, "cheat.level.set", "ĐẶT LEVEL");
            SmallButtonLabel(set.GetComponentInChildren<TextMeshProUGUI>(), 17f);
            var play = Btn(panel, ButtonKind.Primary, x0 + 248, 110, 124, 48, "cheat.level.play", "CHƠI NGAY");
            SmallButtonLabel(play.GetComponentInChildren<TextMeshProUGUI>(), 17f);

            // Màn có cái mới (lưới 3 cột, nút sinh lúc chạy)
            SectionLabel(panel, "Màn có cái mới", "cheat.sec.quick", x0, 172);
            var grid = Place(NewUI("Lưới chọn nhanh", panel), x0, 198, inner, 250);
            var layout = grid.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(118f, 36f);
            layout.spacing = new Vector2(9f, 6f);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 3;
            layout.childAlignment = TextAnchor.UpperLeft;
            var template = Btn(grid, ButtonKind.Secondary, 0, 0, 118, 36, null, "Đá · L16");
            template.name = "Nút chọn nhanh (mẫu)";
            var tl = template.GetComponentInChildren<TextMeshProUGUI>();
            SmallButtonLabel(tl, 13f);
            tl.enableAutoSizing = true;
            tl.fontSizeMin = 9f;
            tl.fontSizeMax = 13f;

            // Tài nguyên
            SectionLabel(panel, "Tài nguyên", "cheat.sec.res", x0, 458);
            var coins = Btn(panel, ButtonKind.Primary, x0, 484, inner, 46, "cheat.coins", "+10.000 VÀNG");
            SmallButtonLabel(coins.GetComponentInChildren<TextMeshProUGUI>(), 19f);
            var counts = new List<Object>();
            var buttons = new List<Object>();
            string[] deltaVi = { "−1", "+1", "+10" };
            float[] dx = { 206, 258, 310 };
            float[] dw = { 46, 46, 56 };
            for (int i = 0; i < 4; i++)
            {
                float y = 540 + i * 52;
                var row = Place(NewUI("Hàng " + BoosterVi[i], panel), x0, y, inner, 48);
                Inset(row, 0, 0, inner, 48);
                NewImage("Icon", row, S("Velvet/Booster/BoosterIcon_" + BoosterIcons[i]), 6, 6, 36, 36);
                var name = NewText("Tên", row, BoosterVi[i], 48, 0, 100, 48, 16, Cream);
                name.alignment = TextAlignmentOptions.MidlineLeft;
                name.enableAutoSizing = true; name.fontSizeMin = 11f; name.fontSizeMax = 16f;
                Localize(name, BoosterKeys[i]);
                var count = NewText("Số", row, "0", 150, 0, 50, 48, 22, Color.white);
                TextShadow(count, "Shadow Purple", ShadowPurple);
                counts.Add(count);
                for (int k = 0; k < 3; k++)
                {
                    var b = Btn(row, k == 0 ? ButtonKind.Danger : ButtonKind.Secondary, dx[k], 5, dw[k], 38, null, deltaVi[k]);
                    SmallButtonLabel(b.GetComponentInChildren<TextMeshProUGUI>(), 16f);
                    buttons.Add(b);
                }
            }

            // Khác (Q15-A 06/12: thêm nút bật/tắt quảng cáo xen kẽ)
            var adsBtn = Btn(panel, ButtonKind.Secondary, x0, 756, inner, 46, null, "QUẢNG CÁO: ĐANG BẬT");
            adsBtn.name = "Nút Bật Tắt Quảng Cáo";
            var adsLabel = adsBtn.GetComponentInChildren<TextMeshProUGUI>();
            SmallButtonLabel(adsLabel, 17f);
            var reset = Btn(panel, ButtonKind.Secondary, x0, 812, 182, 46, "cheat.flags", "XEM LẠI HƯỚNG DẪN");
            SmallButtonLabel(reset.GetComponentInChildren<TextMeshProUGUI>(), 14f);
            var lockBtn = Btn(panel, ButtonKind.Danger, x0 + 190, 812, 182, 46, "cheat.lock", "KHOÁ CHEAT");
            SmallButtonLabel(lockBtn.GetComponentInChildren<TextMeshProUGUI>(), 16f);
            var status = NewText("Trạng thái", panel, "", x0, 868, inner, 30, 17, Section);
            status.enableAutoSizing = true; status.fontSizeMin = 12f; status.fontSizeMax = 17f;

            var popup = root.gameObject.AddComponent<CheatPopup>();
            SetRef(popup, "levelInput", level);
            SetRef(popup, "setLevelButton", set);
            SetRef(popup, "playLevelButton", play);
            SetRef(popup, "quickGrid", grid);
            SetRef(popup, "quickTemplate", template);
            SetRef(popup, "coinsButton", coins);
            SetRefs(popup, "boosterCounts", counts);
            SetRefs(popup, "boosterButtons", buttons);
            SetRef(popup, "adsToggleButton", adsBtn);
            SetRef(popup, "adsToggleLabel", adsLabel);
            SetRef(popup, "resetFlagsButton", reset);
            SetRef(popup, "lockButton", lockBtn);
            SetRef(popup, "closeButton", close);
            SetRef(popup, "statusText", status);
            root.gameObject.SetActive(false);
            return popup;
        }

        private static void SectionLabel(RectTransform panel, string vi, string key, float x, float y)
        {
            var t = NewText("Mục " + vi, panel, vi, x, y, 372, 24, 18, Section);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            TextShadow(t, "Shadow Purple", ShadowPurple);
            Localize(t, key);
        }

        /// <summary>Ô nhập TMP trong suốt (nằm trên ô lõm PopupFieldClean), chữ trắng.</summary>
        private static TMP_InputField Input(RectTransform parent, string name, float x, float y, float w, float h, float size,
            bool password, string placeholderKey, string placeholderVi)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = parent.gameObject.layer;
            Place(go.transform, x, y, w, h);
            go.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
            var input = go.GetComponent<TMP_InputField>();
            input.fontAsset = UiBuildKit.Font;
            input.pointSize = size;
            input.caretColor = Color.white;
            input.customCaretColor = true;
            input.selectionColor = new Color32(0xB0, 0x7C, 0xE6, 0x80);
            input.lineType = TMP_InputField.LineType.SingleLine;
            if (password)
            {
                input.contentType = TMP_InputField.ContentType.Password;
                input.asteriskChar = '•';
            }
            if (input.textComponent is TextMeshProUGUI txt)
            {
                txt.color = Color.white;
                txt.alignment = TextAlignmentOptions.Center;
            }
            if (input.placeholder is TextMeshProUGUI ph)
            {
                ph.text = placeholderVi;
                ph.font = UiBuildKit.Font;
                ph.fontSize = size * 0.8f;
                ph.color = new Color(1f, 1f, 1f, 0.45f);
                ph.alignment = TextAlignmentOptions.Center;
                Localize(ph, placeholderKey);
            }
            return input;
        }
    }
}
