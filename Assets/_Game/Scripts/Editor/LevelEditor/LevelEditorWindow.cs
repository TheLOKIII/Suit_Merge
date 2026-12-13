using System;
using System.Collections.Generic;
using System.Linq;
using SuitMerge.Core.Level;
using UnityEditor;
using UnityEngine;

namespace SuitMerge.EditorTools.LevelEditor
{
    /// <summary>
    /// Level Editor (13/12) — menu Suit Merge › Level Editor.
    /// Cột trái: danh sách màn. Giữa: bảng công cụ + lưới vẽ ô. Phải: thuộc tính màn / mục tiêu / bộ bài.
    /// Chỉ ghi file khi bấm Lưu (Ctrl+S); trước khi ghi đè sao lưu vào LevelBackups/, màn 1–50 hỏi xác nhận.
    /// Hoàn tác / làm lại bằng Ctrl+Z / Ctrl+Y (hệ Undo của Unity).
    /// </summary>
    public sealed class LevelEditorWindow : EditorWindow
    {
        private static readonly int[] BoardSizes = { 4, 5, 6 };
        private const float ToolboxWidth = 170f;

        [SerializeField] private LevelEditorState _state;
        [SerializeField] private string _savedJson;
        [SerializeField] private LevelGridView _grid = new LevelGridView();
        [SerializeField] private string _status = "";

        private List<LevelFileEntry> _entries = new List<LevelFileEntry>();
        private LevelData _level;
        private string _parsedJson;
        private string _openError;
        private Vector2 _listScroll, _propScroll, _toolScroll;

        [MenuItem("Suit Merge/Level Editor", priority = 40)]
        public static void Open()
        {
            var window = GetWindow<LevelEditorWindow>("Level Editor");
            window.minSize = new Vector2(1040, 600);
            window.Show();
        }

        // ---------- Vòng đời ----------

        private void OnEnable()
        {
            if (_state == null)
            {
                _state = CreateInstance<LevelEditorState>();
                _state.hideFlags = HideFlags.HideAndDontSave;
            }
            if (_grid == null) _grid = new LevelGridView();
            saveChangesMessage = "Màn đang sửa có thay đổi chưa lưu. Lưu trước khi đóng?";
            Undo.undoRedoPerformed += OnUndoRedo;
            RefreshList();
            SyncFromState();
        }

        private void OnDisable() => Undo.undoRedoPerformed -= OnUndoRedo;

        private void OnDestroy()
        {
            if (_state != null)
            {
                Undo.ClearUndo(_state);
                DestroyImmediate(_state);
            }
        }

        private void OnFocus() => RefreshList();

        private void OnUndoRedo()
        {
            SyncFromState();
            Repaint();
        }

        /// <summary>Unity gọi khi đóng cửa sổ mà còn thay đổi (hasUnsavedChanges) và bạn chọn Lưu.</summary>
        public override void SaveChanges()
        {
            if (Save()) base.SaveChanges();
        }

        private bool IsDirty => _level != null && _state.json != _savedJson;

        private void RefreshList() => _entries = LevelFileStore.ListAll();

        /// <summary>Đọc lại màn từ chữ JSON trong state (sau hoàn tác hoặc sau khi nạp lại script).</summary>
        private void SyncFromState()
        {
            if (string.IsNullOrEmpty(_state.json))
            {
                _level = null;
                _parsedJson = null;
            }
            else if (_state.json != _parsedJson)
            {
                LevelLoadResult r = LevelLoader.Load(_state.json, System.IO.Path.GetFileNameWithoutExtension(_state.path));
                _level = r.Level;
                _parsedJson = _state.json;
            }
            hasUnsavedChanges = IsDirty;
        }

        // ---------- Mở / sửa / lưu ----------

        private void OpenEntry(LevelFileEntry entry)
        {
            if (entry.Path == _state.path) return;
            if (IsDirty)
            {
                int choice = EditorUtility.DisplayDialogComplex("Level Editor",
                    $"Màn {_level.Id} có thay đổi chưa lưu.", "Lưu", "Huỷ", "Bỏ thay đổi");
                if (choice == 1) return;
                if (choice == 0 && !Save()) return;
            }

            LevelLoadResult r = LevelFileStore.Read(entry.Path);
            Undo.ClearUndo(_state);
            _state.path = entry.Path;
            if (!r.Ok)
            {
                _openError = "File này đang lỗi, game không đọc được — sửa tay trong file JSON hoặc xem menu Kiểm tra file level:\n\n• " + string.Join("\n• ", r.Errors);
                _state.json = null;
                _savedJson = null;
            }
            else
            {
                _openError = null;
                _state.json = LevelWriter.Write(r.Level);
                _savedJson = _state.json;
            }
            _parsedJson = null;
            _status = "";
            SyncFromState();
            GUI.FocusControl(null);
        }

        /// <summary>Đổi màn đang sửa, ghi lại để hoàn tác được.</summary>
        private void Apply(string undoName, Action<LevelData> change)
        {
            if (_level == null) return;
            Undo.RecordObject(_state, "Level Editor: " + undoName);
            change(_level);
            _state.json = LevelWriter.Write(_level);
            _parsedJson = _state.json;
            hasUnsavedChanges = IsDirty;
            Repaint();
        }

        private bool Save()
        {
            if (_level == null) return false;
            if (!LevelFileStore.Save(_state.path, _level, out string message))
            {
                _status = message;
                return false;
            }
            _savedJson = _state.json;
            _status = message;
            hasUnsavedChanges = false;
            RefreshList();
            return true;
        }

        private void Revert()
        {
            if (!IsDirty || !EditorUtility.DisplayDialog("Level Editor", "Bỏ mọi thay đổi chưa lưu và đọc lại file?", "Bỏ thay đổi", "Huỷ")) return;
            Undo.RecordObject(_state, "Level Editor: Hoàn lại file");
            _state.json = _savedJson;
            SyncFromState();
            _status = "Đã đọc lại file.";
        }

        // ---------- Vẽ ----------

        private void OnGUI()
        {
            HandleShortcuts();
            SyncFromState();

            using (new EditorGUILayout.HorizontalScope(GUILayout.ExpandHeight(true)))
            {
                DrawList();
                if (_level == null)
                {
                    using (new EditorGUILayout.VerticalScope())
                    {
                        GUILayout.Space(20);
                        if (_openError != null) EditorGUILayout.HelpBox(_openError, MessageType.Error);
                        else EditorGUILayout.HelpBox("Chọn một màn ở cột trái để sửa.", MessageType.Info);
                    }
                }
                else
                {
                    using (var s = new EditorGUILayout.ScrollViewScope(_toolScroll, GUILayout.Width(ToolboxWidth)))
                    {
                        _toolScroll = s.scrollPosition;
                        _grid.DrawToolbox(ToolboxWidth);
                    }
                    DrawBoardArea();
                    using (var s = new EditorGUILayout.ScrollViewScope(_propScroll, GUILayout.Width(350)))
                    {
                        _propScroll = s.scrollPosition;
                        LevelPropertiesView.Draw(_level, Apply);
                    }
                }
            }
            DrawBottomBar();
        }

        private void HandleShortcuts()
        {
            Event e = Event.current;
            if (e.type == EventType.KeyDown && (e.control || e.command) && e.keyCode == KeyCode.S)
            {
                Save();
                e.Use();
            }
        }

        private void DrawList()
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(190)))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField($"Màn ({_entries.Count})", EditorStyles.boldLabel);
                    if (GUILayout.Button("↻", GUILayout.Width(24))) RefreshList();
                }
                using (var s = new EditorGUILayout.ScrollViewScope(_listScroll))
                {
                    _listScroll = s.scrollPosition;
                    foreach (LevelFileEntry entry in _entries)
                    {
                        bool selected = entry.Path == _state.path;
                        string label;
                        if (!entry.Load.Ok) label = $"L{entry.Id:00}  ⚠ file lỗi";
                        else
                        {
                            LevelData l = selected && _level != null ? _level : entry.Load.Level;
                            label = $"L{entry.Id:00}  {Short(l.Type)}  ★{l.Difficulty}";
                        }
                        if (selected && IsDirty) label += "  ●";
                        var style = new GUIStyle(selected ? EditorStyles.toolbarButton : EditorStyles.label) { alignment = TextAnchor.MiddleLeft };
                        if (!entry.Load.Ok) style.normal.textColor = new Color(0.9f, 0.3f, 0.3f);
                        if (GUILayout.Button(label, style)) OpenEntry(entry);
                    }
                }
            }
        }

        private static string Short(string type)
        {
            switch (type)
            {
                case "Onboarding": return "Onb";
                case "Relief": return "Rel";
                case "Buildup": return "Bld";
                case "Peak": return "Peak";
                default: return type ?? "?";
            }
        }

        private void DrawBoardArea()
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
            {
                string name = System.IO.Path.GetFileName(_state.path);
                EditorGUILayout.LabelField($"{name} — bàn {_level.Rows}×{_level.Cols}", EditorStyles.boldLabel);

                Rect area = GUILayoutUtility.GetRect(200, 10000, 200, 10000, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                if (Event.current.type == EventType.Repaint) EditorGUI.DrawRect(area, new Color(0.16f, 0.11f, 0.2f));
                _grid.DrawGrid(area, _level,
                    (r, c, token) => Apply("Vẽ ô", l => l.BoardTokens = LevelBoardOps.SetCell(l.BoardTokens, r, c, token)),
                    Undo.IncrementCurrentGroup);

                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label("Cỡ bàn", GUILayout.Width(50));
                    int rows = SizePopup(_level.Rows);
                    GUILayout.Label("×", GUILayout.Width(12));
                    int cols = SizePopup(_level.Cols);
                    if (rows != _level.Rows || cols != _level.Cols)
                        Apply("Đổi cỡ bàn", l => l.BoardTokens = LevelBoardOps.Resize(l.BoardTokens, rows, cols));
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Xoá trắng bàn", GUILayout.Width(110)) &&
                        EditorUtility.DisplayDialog("Level Editor", "Đặt mọi ô về ô trống? (Ctrl+Z để hoàn tác)", "Xoá trắng", "Huỷ"))
                        Apply("Xoá trắng bàn", l => l.BoardTokens = LevelBoardOps.CreateEmpty(l.Rows, l.Cols));
                }
            }
        }

        private static int SizePopup(int current)
        {
            int[] values = BoardSizes.Contains(current) ? BoardSizes : BoardSizes.Concat(new[] { current }).OrderBy(x => x).ToArray();
            return EditorGUILayout.IntPopup(current, values.Select(v => v.ToString()).ToArray(), values, GUILayout.Width(44));
        }

        private void DrawBottomBar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                using (new EditorGUI.DisabledScope(_level == null))
                {
                    if (GUILayout.Button(IsDirty ? "Lưu ● (Ctrl+S)" : "Lưu (Ctrl+S)", EditorStyles.toolbarButton, GUILayout.Width(110))) Save();
                }
                using (new EditorGUI.DisabledScope(!IsDirty))
                {
                    if (GUILayout.Button("Hoàn lại file", EditorStyles.toolbarButton, GUILayout.Width(90))) Revert();
                }
                GUILayout.Space(8);
                GUILayout.Label(_status, EditorStyles.miniLabel);
                GUILayout.FlexibleSpace();
                GUILayout.Label("Ctrl+Z / Ctrl+Y: hoàn tác / làm lại", EditorStyles.miniLabel);
            }
        }
    }
}
