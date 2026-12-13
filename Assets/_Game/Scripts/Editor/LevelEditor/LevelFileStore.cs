using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SuitMerge.Core.Level;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>1 file level trong danh sách của Level Editor.</summary>
    public sealed class LevelFileEntry
    {
        public string Path;
        public int Id;
        public LevelLoadResult Load;
        public string FileName => System.IO.Path.GetFileName(Path);
    }

    /// <summary>
    /// Level Editor (13/12): đọc / ghi file level. Trước khi ghi đè luôn sao lưu bản cũ vào
    /// <c>LevelBackups/</c> ở gốc project (ngoài Assets, đã có trong .gitignore). Màn 1–50 hỏi xác nhận trước khi ghi.
    /// </summary>
    public static class LevelFileStore
    {
        public const string Folder = "Assets/_Game/Data/Levels";
        public const int ProtectedLastId = 50;
        private static readonly Regex FilePattern = new Regex(@"^level_(\d{3,})\.json$");
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
        public static string BackupFolder => System.IO.Path.Combine(ProjectRoot, "LevelBackups");

        /// <summary>Mọi file level_NNN.json, theo số màn tăng dần.</summary>
        public static List<LevelFileEntry> ListAll()
        {
            var list = new List<LevelFileEntry>();
            if (!Directory.Exists(Folder)) return list;
            foreach (string path in Directory.GetFiles(Folder, "*.json"))
            {
                Match m = FilePattern.Match(System.IO.Path.GetFileName(path));
                if (!m.Success) continue;
                string unixPath = path.Replace('\\', '/');
                list.Add(new LevelFileEntry { Path = unixPath, Id = int.Parse(m.Groups[1].Value), Load = Read(unixPath) });
            }
            return list.OrderBy(e => e.Id).ToList();
        }

        public static LevelLoadResult Read(string path) =>
            LevelLoader.Load(File.ReadAllText(path, Encoding.UTF8), System.IO.Path.GetFileNameWithoutExtension(path));

        /// <summary>
        /// Ghi màn. Trả false nếu bạn huỷ, hoặc nội dung sinh ra không đọc lại được (thì không ghi gì).
        /// <paramref name="message"/> mô tả kết quả để hiện ở thanh trạng thái.
        /// </summary>
        public static bool Save(string path, LevelData level, out string message)
        {
            string json = LevelWriter.Write(level);
            LevelLoadResult check = LevelLoader.Load(json, System.IO.Path.GetFileNameWithoutExtension(path));
            if (!check.Ok)
            {
                message = "Không lưu: màn còn lỗi.";
                EditorUtility.DisplayDialog("Level Editor – Không lưu được",
                    "Màn còn lỗi, game sẽ không đọc được file:\n\n• " + string.Join("\n• ", check.Errors.Take(12)), "OK");
                return false;
            }

            LevelLintResult lint = LevelLint.Check(check.Level);
            if (lint.Errors.Count > 0 &&
                !EditorUtility.DisplayDialog("Level Editor – Lỗi thiết kế",
                    "Màn có lỗi thiết kế (mục tiêu có thể không hoàn thành được):\n\n• " + string.Join("\n• ", lint.Errors.Take(12)) +
                    "\n\nVẫn lưu?", "Vẫn lưu", "Huỷ"))
            {
                message = "Đã huỷ lưu.";
                return false;
            }

            bool exists = File.Exists(path);
            if (exists && level.Id >= 1 && level.Id <= ProtectedLastId &&
                !EditorUtility.DisplayDialog("Level Editor – Ghi đè màn có sẵn",
                    $"Màn {level.Id} là một trong 50 màn chính của game.\n\nBản cũ sẽ được sao lưu vào LevelBackups/ trước khi ghi đè.\nGhi đè {System.IO.Path.GetFileName(path)}?",
                    "Ghi đè", "Huỷ"))
            {
                message = "Đã huỷ lưu.";
                return false;
            }

            string backup = null;
            if (exists) backup = Backup(path);
            File.WriteAllText(path, json, Utf8NoBom);
            AssetDatabase.ImportAsset(path);
            message = backup == null
                ? $"Đã lưu {System.IO.Path.GetFileName(path)}."
                : $"Đã lưu {System.IO.Path.GetFileName(path)} (bản cũ: LevelBackups/{System.IO.Path.GetFileName(backup)}).";
            return true;
        }

        /// <summary>
        /// Level Editor Đợt 3: ghi màn MỚI <c>level_NNN.json</c> (số màn = <see cref="LevelData.Id"/>). Không ghi đè file có sẵn.
        /// </summary>
        public static bool Create(LevelData level, out string path, out string message)
        {
            path = Folder + "/" + LevelWriter.FileName(level.Id);
            if (File.Exists(path))
            {
                message = $"Đã có {System.IO.Path.GetFileName(path)} — không ghi đè.";
                return false;
            }
            string json = LevelWriter.Write(level);
            LevelLoadResult check = LevelLoader.Load(json, System.IO.Path.GetFileNameWithoutExtension(path));
            if (!check.Ok)
            {
                message = "Không tạo được màn: " + string.Join("; ", check.Errors.Take(3));
                return false;
            }
            File.WriteAllText(path, json, Utf8NoBom);
            AssetDatabase.ImportAsset(path);
            message = $"Đã tạo {System.IO.Path.GetFileName(path)}.";
            return true;
        }

        /// <summary>Chép file hiện tại sang LevelBackups/level_NNN_yyyyMMdd_HHmmss.json. Trả đường dẫn bản sao.</summary>
        public static string Backup(string path)
        {
            Directory.CreateDirectory(BackupFolder);
            string name = System.IO.Path.GetFileNameWithoutExtension(path) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
            string target = System.IO.Path.Combine(BackupFolder, name);
            int n = 1;
            while (File.Exists(target))
                target = System.IO.Path.Combine(BackupFolder, System.IO.Path.GetFileNameWithoutExtension(name) + "_" + n++ + ".json");
            File.Copy(path, target);
            return target;
        }
    }
}
