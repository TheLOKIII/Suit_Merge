using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using SuitMerge.View.Hud;
using SuitMerge.View.Localization;
using SuitMerge.View.Popups;
using TMPro;
using UnityEngine;

namespace SuitMerge.View.Home
{
    /// <summary>
    /// Bước K1 (Figma 04 Trước màn): 1 hàng mục tiêu 334×96 trong ô lõm.
    /// Kiểu icon: ô vật phẩm + icon mục tiêu · "Tạo lá 9" · dòng phụ "Ghép lên đến hạng 9" · "×1" vàng bên phải.
    /// Kiểu điểm: "Đạt 2.800 điểm" + thanh điểm 0 / 2.800 + ngôi sao mốc.
    /// </summary>
    public class PreLevelGoalRow : MonoBehaviour
    {
        [Header("Kiểu icon")]
        [SerializeField] private GameObject iconGroup;
        [SerializeField] private RectTransform iconHolder;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subText;
        [SerializeField] private TextMeshProUGUI countText;

        [Header("Kiểu điểm")]
        [SerializeField] private GameObject scoreGroup;
        [SerializeField] private TextMeshProUGUI scoreTitleText;
        [SerializeField] private TextMeshProUGUI scoreBarText;

        /// <summary>Icon lá 56 trong ô 72 (BuildIcon vẽ lá = size × 60/64).</summary>
        private const float IconSize = 56f * 64f / 60f;
        /// <summary>
        /// Bản sửa 01/12: icon chất / ấn / vật cản là hình tràn sát mép ảnh → vẽ 44 để nằm gọn trong khung vàng (≈ 43) của ô vật phẩm 72,
        /// không đè ra ngoài viền. Icon lá bài (Tạo lá / Ace) giữ cỡ cũ (lá có nền riêng).
        /// </summary>
        private const float SymbolIconSize = 44f;

        public void Show(UiTheme theme, GoalData goal)
        {
            gameObject.SetActive(true);
            bool score = goal.Type == GoalType.Score;
            iconGroup.SetActive(!score);
            scoreGroup.SetActive(score);
            if (score)
            {
                scoreTitleText.text = GoalItemView.RowName(goal);
                scoreBarText.text = "0 / " + Loc.Number(goal.Score);
                return;
            }

            for (int i = iconHolder.childCount - 1; i >= 0; i--) Destroy(iconHolder.GetChild(i).gameObject);
            bool cardIcon = goal.Type == GoalType.CreateRank || goal.Type == GoalType.Ace;
            if (theme != null) GoalItemView.BuildIcon(iconHolder, theme, goal, cardIcon ? IconSize : SymbolIconSize);
            titleText.text = GoalItemView.RowName(goal);
            subText.text = SubLine(goal);
            countText.text = "×" + goal.Target;
        }

        public void Hide() => gameObject.SetActive(false);

        private static string SubLine(GoalData goal)
        {
            switch (goal.Type)
            {
                case GoalType.CreateRank: return Loc.Format("goal.sub_rank", goal.Rank.ToLabel());
                case GoalType.Ace: return Loc.Get("goal.sub_ace");
                case GoalType.SuitTrigger: return Loc.Get("goal.sub_trigger");
                default: return "";
            }
        }
    }
}
