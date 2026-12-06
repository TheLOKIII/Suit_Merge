using System;
using System.IO;
using NUnit.Framework;

namespace SuitMerge.Tests
{
    /// <summary>
    /// Docs 122 (06/12, bạn báo "bấm ĐỔI không gõ được"): ĐỔI đợi sang khung hình sau mới bật + chọn + kích hoạt ô tên;
    /// sửa xong cũng tắt ô ở khung hình sau (không tắt ngay giữa cú bấm). Bạn chốt: vẫn chỉ sửa khi bấm ĐỔI.
    /// </summary>
    public class ProfileNameDocs122Tests
    {
        private static string Src(string rel)
        {
            string dir = Directory.Exists("Assets/_Game") ? "Assets/_Game/" : null;
            if (dir == null)
            {
                string env = Environment.GetEnvironmentVariable("SUITMERGE_PROJECT");
                if (string.IsNullOrEmpty(env)) Assert.Inconclusive("Không thấy Assets/_Game.");
                dir = env.TrimEnd('/', '\\') + "/Assets/_Game/";
            }
            return File.ReadAllText(dir + rel);
        }

        [Test]
        public void EditButton_ActivatesNextFrame()
        {
            string p = Src("Scripts/View/Home/ProfilePopup.cs");
            StringAssert.Contains("editButton.onClick.AddListener(BeginEdit)", p);
            StringAssert.Contains("nameInput.onEndEdit.AddListener(_ => EndEdit())", p);
            StringAssert.DoesNotContain("onEndEdit.AddListener(_ => nameInput.interactable = false)", p, "tắt ô ngay trong onEndEdit = lỗi cũ");

            int begin = p.IndexOf("private IEnumerator BeginNextFrame()", StringComparison.Ordinal);
            Assert.Greater(begin, 0);
            string body = p.Substring(begin, 500);
            Assert.Less(body.IndexOf("yield return null", StringComparison.Ordinal), body.IndexOf("nameInput.interactable = true", StringComparison.Ordinal),
                "đợi khung hình sau rồi mới bật ô");
            StringAssert.Contains("SetSelectedGameObject(nameInput.gameObject)", body);
            StringAssert.Contains("nameInput.ActivateInputField()", body);
        }

        [Test]
        public void EndEdit_KeepsFieldWhenReEditing()
        {
            string p = Src("Scripts/View/Home/ProfilePopup.cs");
            StringAssert.Contains("if (_begin == null && !nameInput.isFocused) nameInput.interactable = false;", p);
            StringAssert.Contains("StopEditing();", p, "mở lại popup → huỷ việc bật / tắt đang chờ");
        }

        [Test]
        public void Save_TrimsAndLimitsName()
        {
            string s = Src("Scripts/App/SaveData.cs");
            StringAssert.Contains("public const int MaxNameLength = 16;", s);
            StringAssert.Contains("(value ?? \"\").Trim()", s);
            StringAssert.Contains("playerName == Loc.Get(\"home.player\") ? \"\" : playerName", Src("Scripts/App/HomeController.cs"),
                "giữ chữ mặc định \"Người chơi\" theo ngôn ngữ");
        }
    }
}
