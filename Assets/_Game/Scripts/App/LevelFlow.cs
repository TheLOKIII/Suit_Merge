using System.Collections.Generic;
using System.Linq;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;
using UnityEngine;

namespace SuitMerge.App
{
    /// <summary>
    /// Danh sách level chơi được (bước 4.5): đọc các file Data/Levels/*.json gán sẵn cho GameBootstrap.
    /// File lỗi bị bỏ qua (ghi Console — chạy menu Kiểm tra file level để xem chi tiết).
    /// </summary>
    public sealed class LevelFlow
    {
        private readonly List<LevelData> _levels = new List<LevelData>();

        public LevelFlow(IEnumerable<TextAsset> files)
        {
            if (files == null) return;
            foreach (TextAsset file in files)
            {
                if (file == null) continue;
                LevelLoadResult r = LevelLoader.Load(file.text, file.name);
                if (r.Ok) _levels.Add(r.Level);
                else Debug.LogError($"[Suit Merge] {file.name} lỗi — bỏ qua:\n  • " + string.Join("\n  • ", r.Errors));
            }
            _levels.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public int Count => _levels.Count;
        public LevelData this[int index] => _levels[index];
        public IReadOnlyList<int> Ids => _levels.Select(l => l.Id).ToList();
        public bool HasNext(int index) => index + 1 < _levels.Count;

        /// <summary>Bước E: thêm 1 level thử (chưa có trong danh sách chính) vào CUỐI danh sách; trả vị trí. Đã có id đó → vị trí cũ.</summary>
        public int AddExtra(LevelData level)
        {
            int i = IndexOf(level.Id);
            if (i >= 0) return i;
            _levels.Add(level);
            return _levels.Count - 1;
        }

        /// <summary>Bước K1: vị trí của level có id <paramref name="id"/>; -1 nếu không có.</summary>
        public int IndexOf(int id) => _levels.FindIndex(l => l.Id == id);

        /// <summary>Bước K1: level có id <paramref name="id"/>; null nếu không có.</summary>
        public LevelData ById(int id)
        {
            int i = IndexOf(id);
            return i >= 0 ? _levels[i] : null;
        }

        /// <summary>Bước C3: level này là level đầu tiên có Khối đôi (→ popup MỞ KHÓA! Khối đôi).</summary>
        public bool NewPairs(int index) => _levels[index].HasPairs && (index == 0 || !_levels[index - 1].HasPairs);

        /// <summary>Chất mở hiệu ứng ở level này mà level liền trước chưa mở (→ popup MỞ KHÓA!).</summary>
        public IReadOnlyList<Suit> NewSuits(int index)
        {
            IReadOnlyList<Suit> now = _levels[index].EnabledSuitEffects;
            IReadOnlyList<Suit> before = index > 0 ? _levels[index - 1].EnabledSuitEffects : new List<Suit>();
            return now.Where(s => !before.Contains(s)).ToList();
        }
    }
}
