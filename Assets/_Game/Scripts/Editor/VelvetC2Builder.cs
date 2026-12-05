using System;
using System.Text;
using SuitMerge.App;
using SuitMerge.View.Hand;
using SuitMerge.View.Tutorial;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static SuitMerge.EditorTools.VelvetPopupKit;
using Object = UnityEngine.Object;

namespace SuitMerge.EditorTools
{
    /// <summary>
    /// Bước C2 (30/11): lớp hướng dẫn lần đầu (Figma 65–67) trên scene Game — dựng trong Canvas/DesignFrame (khung 500×1080)
    /// ngay DƯỚI bàn tay gợi ý ("Tutorial"), trên bàn / khay tay / HUD; popup vẫn nằm trên. Bàn tay đổi sang ảnh Velvet
    /// <c>CommonUIHandPointer</c> 86×107 như Figma. Chạy lại = dựng lại; nối GameBootstrap.tutorialOverlay.
    /// Chạy SAU K1 (K1 dọn scene Game); "Dựng lại tất cả" đã gồm bước này.
    /// </summary>
    public static class VelvetC2Builder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string RootName = "Hướng dẫn (Velvet)";

        private static readonly Color TextBubble = new Color32(0x3A, 0x1A, 0x48, 0xFF); // Figma chữ bong bóng
        private static readonly Color DimColor = new Color32(0x0B, 0x04, 0x14, 158);

        private static StringBuilder _log;

        [MenuItem("Suit Merge/Velvet/C2 · Hướng dẫn lần đầu (scene Game)", priority = 45)]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Velvet C2", "Hãy thoát Play mode trước.", "OK");
                return;
            }
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            _log = new StringBuilder("[Velvet C2] Hướng dẫn lần đầu:\n");
            try
            {
                var bootstrap = Object.FindAnyObjectByType<GameBootstrap>(FindObjectsInactive.Include);
                var pointer = Object.FindAnyObjectByType<HintPointerView>(FindObjectsInactive.Include);
                if (bootstrap == null || pointer == null) throw new Exception("Không tìm thấy GameBootstrap / HintPointerView trong scene.");
                var frame = pointer.transform.parent as RectTransform;
                if (frame == null) throw new Exception("HintPointerView không nằm trong khung DesignFrame.");

                TutorialOverlay overlay = Build(frame, pointer.transform);
                SetRef(bootstrap, "tutorialOverlay", overlay);
                SkinHand(pointer);
                overlay.gameObject.SetActive(false);
                _log.AppendLine("  · Nối GameBootstrap.tutorialOverlay: L1 lần đầu 3 bước (lớp tối + vùng sáng), L3 bong bóng gợi ý Rô");

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                _log.AppendLine("  = Đã lưu " + ScenePath);
                Debug.Log(_log.ToString());
                if (!Batch) EditorUtility.DisplayDialog("Velvet C2", "Đã dựng lớp hướng dẫn (Figma 65 / 66 / 67).\nXem lại: Play → menu Suit Merge › Hướng dẫn (thử) › Xem lại hướng dẫn L1. Chi tiết xem Console.", "OK");
            }
            catch (Exception e)
            {
                Debug.LogError(_log.ToString());
                Debug.LogException(e);
                LastFailed = true;
                if (!Batch) EditorUtility.DisplayDialog("Velvet C2", "Có lỗi — xem Console.\n\n" + e.Message, "OK");
            }
        }

        private static TutorialOverlay Build(RectTransform frame, Transform pointerRoot)
        {
            Transform old = frame.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = NewUI(RootName, frame);
            Stretch(root);
            root.SetSiblingIndex(pointerRoot.GetSiblingIndex()); // ngay dưới bàn tay gợi ý

            // Lớp tối có lỗ (texture tạo lúc chạy) + 4 dải tối phủ phần ngoài khung 500×1080
            var dimRt = NewUI("Lớp tối", root);
            Stretch(dimRt);
            var dim = dimRt.gameObject.AddComponent<RawImage>();
            dim.color = Color.white;
            dim.raycastTarget = true;
            var outside = new[]
            {
                Outside(root, "Ngoài · trên", new Vector2(0, 1), new Vector2(1, 1), new Vector2(-3000, 0), new Vector2(3000, 3000)),
                Outside(root, "Ngoài · dưới", new Vector2(0, 0), new Vector2(1, 0), new Vector2(-3000, -3000), new Vector2(3000, 0)),
                Outside(root, "Ngoài · trái", new Vector2(0, 0), new Vector2(0, 1), new Vector2(-3000, 0), new Vector2(0, 0)),
                Outside(root, "Ngoài · phải", new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 0), new Vector2(3000, 0)),
            };

            // Vùng sáng cố định (Figma 65 khay tay, 67 ô MỤC TIÊU)
            var handArea = Place(NewUI("Vùng khay tay", root), 22, 705, 340, 145);
            var goalArea = Place(NewUI("Vùng MỤC TIÊU", root), 340, 30, 148, 98);

            var path = NewUI("Đường kéo", root);
            Stretch(path);

            // Bong bóng 360×140, tâm xoay ở giữa (nảy nhẹ khi hiện); chữ 19 tối trong thân 316×60
            var bubbleImg = NewImage("Bong bóng", root, S("Velvet/UI/UITutorialBubble_Down"), 70, 72, 360, 140);
            bubbleImg.preserveAspect = false;
            CenterPivot(bubbleImg.rectTransform);
            var text = NewText("Chữ", bubbleImg.transform, "Ghép 3 lá giống nhau! Kéo lá trên tay vào ô sáng.", 22, 16, 316, 60, 19, TextBubble);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.alignment = TextAlignmentOptions.Center;
            text.lineSpacing = 0f;

            var tap = NewText("Chạm để chơi tiếp", root, "Chạm để chơi tiếp", 0, 600, 500, 35, 22, Color.white);
            Localize(tap, "tutorial.tap_continue");
            TextShadow(tap, "Tutorial Tap", new Color32(0x2A, 0x0B, 0x44, 0xE6));
            var counter = NewText("Bước", root, "1 / 3", 0, 1040, 500, 26, 16, Color.white);

            var overlay = root.gameObject.AddComponent<TutorialOverlay>();
            SetRef(overlay, "dim", dim);
            SetRefs(overlay, "outside", Array.ConvertAll(outside, o => (Object)o));
            SetRef(overlay, "bubble", bubbleImg.rectTransform);
            SetRef(overlay, "bubbleImage", bubbleImg);
            SetRef(overlay, "bubbleText", text);
            SetRef(overlay, "bubbleDown", S("Velvet/UI/UITutorialBubble_Down"));
            // Bản sửa UI (01/12): bong bóng chỉ lên dùng ảnh đuôi lệch phải → đỉnh đuôi ngay dưới tâm ô MỤC TIÊU của HUD (x 401, đáy ô y 106)
            SetRef(overlay, "bubbleUp", S("Velvet/UI/UITutorialBubble_UpRight"));
            SetRef(overlay, "counterText", counter);
            SetRef(overlay, "tapText", tap);
            SetRef(overlay, "pathRoot", path);
            SetRef(overlay, "handArea", handArea);
            SetRef(overlay, "goalArea", goalArea);
            SetFloat(overlay, "bubbleDownY", 72f + 70f);
            SetFloat(overlay, "bubbleUpY", 102f + 70f);   // đỉnh bong bóng y 102 → đỉnh đuôi y ~111
            SetFloat(overlay, "bubbleDownX", 70f + 180f);
            SetFloat(overlay, "bubbleUpX", 101f + 180f);  // đuôi ở 300/360 bề rộng → x 401
            _log.AppendLine("  + " + RootName + " (lớp tối #0B0414 62 %, lỗ bo góc; bong bóng chỉ xuống / lên; nét đứt vàng; \"1 / 3\"; \"Chạm để chơi tiếp\")");
            return overlay;
        }

        /// <summary>
        /// Bàn tay gợi ý 86,4×107,28. Docs 104 (04/12): ảnh Codex Đợt 31 <c>CommonUIHandPointerV2</c> vẽ sai (ngón cái mọc trong nắm tay,
        /// nhìn như giơ ngón cái) → BỎ. Có ảnh Codex Đợt 35 <c>CommonUIHandPointerV3</c> thì dùng; chưa có thì dùng tay trắng Figma cũ.
        /// </summary>
        private static void SkinHand(HintPointerView pointer)
        {
            var so = new SerializedObject(pointer);
            var hand = so.FindProperty("hand").objectReferenceValue as RectTransform;
            if (hand == null) throw new Exception("HintPointerView chưa có bàn tay (hand).");
            (Sprite sprite, Vector2 tip, string label) = HandArt();
            so.FindProperty("fingerTip").vector2Value = tip;
            so.ApplyModifiedPropertiesWithoutUndo();
            // Docs 108: khung theo đúng tỉ lệ ảnh (preserveAspect không chừa lề) → pivot đầu ngón khớp hình
            Rect sr = sprite.rect;
            hand.sizeDelta = new Vector2(107.28f * sr.width / sr.height, 107.28f);
            var img = hand.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = sprite;
                img.preserveAspect = true;
            }
            _log.AppendLine("  · Bàn tay gợi ý: " + label);
        }

        /// <summary>Ảnh Codex Đợt 35: 480×596, đầu ngón trỏ ở (240, 36) — xem SuitMerge_KhoArt/ArtV4/CODEX_PROMPT_DOT35_BAN_TAY.md.</summary>
        public const string HandV3Path = "Assets/_Game/ArtV4/Images/Common/UI/CommonUIHandPointerV3.png";
        public const string HandV4Path = "Assets/_Game/ArtV4/Images/Common/UI/CommonUIHandPointerV4.png";
        /// <summary>Đầu ngón tay V4 (pivot, gốc dưới-trái) — in ra bởi Tools/art/gen_hand_pointer.py.</summary>
        public static readonly Vector2 HandV4Tip = new Vector2(100.3f / 520f, 1f - 30.5f / 600f);

        /// <summary>Docs 104: ảnh bàn tay hướng dẫn dùng chung (gợi ý, lớp hướng dẫn, popup vật cản) + điểm đầu ngón (pivot).</summary>
        public static (Sprite sprite, Vector2 tip, string label) HandArt()
        {
            // Docs 108 (05/12): ảnh Codex Đợt 35 chỉ ngang (PoseReference/HandPointer_Right) xoay lên + nghiêng 20° trái
            // (Tools/art/gen_hand_pointer.py) — sprite nguyên ảnh 520×600, đầu ngón (100,3; 30,5)
            Sprite v4 = AssetDatabase.LoadAssetAtPath<Sprite>(HandV4Path);
            if (v4 != null) return (v4, HandV4Tip, "ảnh mới CommonUIHandPointerV4 (Codex Đợt 35 chỉ ngang, xoay lên nghiêng 20°)");
            Sprite v3 = AssetDatabase.LoadAssetAtPath<Sprite>(HandV3Path);
            if (v3 != null) return (v3, new Vector2(240f / 480f, 1f - 36f / 596f), "ảnh mới CommonUIHandPointerV3 (Codex Đợt 35)");
            Sprite old = AssetDatabase.LoadAssetAtPath<Sprite>(TempHandPath);
            if (old == null) throw new Exception("Thiếu ảnh bàn tay " + TempHandPath);
            return (old, new Vector2(102f / 240f, 1f - 14f / 298f), "TẠM tay trắng Figma hand-pointer (chờ Codex Đợt 35 CommonUIHandPointerV3)");
        }

        private const string TempHandPath = "Assets/_Game/Images/UI/hand-pointer.png";

        private static Image Outside(RectTransform root, string name, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            var rt = NewUI(name, root);
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
            var img = rt.gameObject.AddComponent<Image>();
            img.color = DimColor;
            img.raycastTarget = true;
            return img;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
