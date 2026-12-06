using System;
using System.Collections.Generic;
using SuitMerge.Core.Config;
using UnityEngine;

namespace SuitMerge.View.Animation
{
    /// <summary>
    /// Phát âm thanh + nhạc nền (Animation phần 5; bước Âm thanh 29/11: nhạc nhỏ lại khi Thắng / Thua / Át). Tự tạo 1 GameObject "Audio" (giữ qua các scene) với 8 nguồn hiệu ứng
    /// xoay vòng + 1 nguồn nhạc lặp. Cài đặt ÂM THANH / NHẠC: BẬT / TẮT lưu bằng PlayerPrefs.
    /// <see cref="Theme"/> do EventPlayer gán lúc khởi động (scene Sandbox không có → chỉ âm 4 chất của FxTheme).
    /// </summary>
    public static class AudioService
    {
        private const string SfxKey = "sfx_on";
        private const string MusicKey = "music_on";
        private const int Voices = 8;
        /// <summary>Cùng 1 file không phát lại trong khoảng này (vd 6 lá rơi cùng lúc → 1 tiếng).</summary>
        private const float SameClipGap = 0.04f;
        private const float MusicFade = 0.6f;
        /// <summary>Thời gian nhạc nhỏ xuống / lên lại khi có âm Thắng / Thua / Át.</summary>
        private const float DuckDown = 0.15f, DuckUp = 0.9f;

        private static bool? _sfxOn, _musicOn;
        private static Host _host;

        /// <summary>Bảng âm thanh của game (null = chỉ phát được clip truyền thẳng).</summary>
        public static SfxTheme Theme { get; set; }

        /// <summary>Đổi BẬT / TẮT (popup Cài đặt nghe để đổi màu nút).</summary>
        public static event Action Changed;

        private static readonly HashSet<object> OpenPopups = new HashSet<object>();
        /// <summary>Popup đã bị huỷ (đổi scene) hoặc bị tắt thẳng (cha tắt, SetActive) mà không qua Hide → bỏ khỏi danh sách.</summary>
        private static readonly Predicate<object> Gone = o => o is Component c && (c == null || !c.gameObject.activeInHierarchy);

        /// <summary>Docs 112: true = đang trong màn chơi → nhạc dịu hơn Home (−3 dB, bớt chói). GameBootstrap bật, Home / Loading tắt.</summary>
        public static bool GameplayMusic { get; set; }

        /// <summary>Docs 112: số popup đang mở (≥ 1 → nhạc nhỏ + trầm).</summary>
        public static int OpenPopupCount => OpenPopups.Count;

        /// <summary>Popup <paramref name="popup"/> mở / đóng → nhạc trầm xuống / lên lại. Gọi lặp không sao (đếm theo từng popup).</summary>
        public static void SetPopupOpen(object popup, bool open)
        {
            if (popup == null) return;
            if (open) OpenPopups.Add(popup);
            else OpenPopups.Remove(popup);
        }

        /// <summary>Play mode không nạp lại domain → xoá trạng thái tĩnh mỗi lần vào Play.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OpenPopups.Clear();
            GameplayMusic = false;
        }

        public static bool SfxOn => _sfxOn ??= PlayerPrefs.GetInt(SfxKey, 1) == 1;
        public static bool MusicOn => _musicOn ??= PlayerPrefs.GetInt(MusicKey, 1) == 1;

        public static void SetSfxOn(bool on)
        {
            if (SfxOn == on) return;
            _sfxOn = on;
            PlayerPrefs.SetInt(SfxKey, on ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void SetMusicOn(bool on)
        {
            if (MusicOn == on) return;
            _musicOn = on;
            PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
            PlayerPrefs.Save();
            if (_host != null) _host.ApplyMusic();
            Changed?.Invoke();
        }

        /// <summary>
        /// Phát âm <paramref name="id"/> của bảng âm. <paramref name="pitch"/> 1 = gốc; <paramref name="vary"/> = lệch ±4% cho đỡ lặp.
        /// Bước Âm thanh: âm Thắng / Thua / Át làm nhạc nền nhỏ lại trong lúc phát (<see cref="SfxTheme.duckDb"/>).
        /// </summary>
        /// <param name="startAt">Bước S9: bắt đầu phát từ giây này của file (bỏ đoạn mở đầu, vd ♠ khi tua nhanh).</param>
        public static void Play(SfxId id, float pitch = 1f, bool vary = true, float volume = 1f, float startAt = 0f)
        {
            if (Theme == null) return;
            AudioClip clip = Theme.PickClip(id); // bước S6: âm có biến thể → chọn ngẫu nhiên, không trùng bản vừa phát
            // Bước A (cân độ to): âm lượng = gọi × mức SFX chung × độ lợi riêng của âm (bảng gains, menu Cân độ to tự động)
            float v = volume * Theme.sfxVolume * AudioMix.DbToLinear(Theme.GainDb(id));
            if (clip == null || v <= 0f || !SfxOn) return;
            EnsureHost().PlayOneShot(clip, v, vary ? pitch * UnityEngine.Random.Range(0.96f, 1.04f) : pitch, SfxTheme.IsPriority(id), startAt);
            float duck = Theme.DuckDbFor(id);
            if (duck < 0f) _host.Duck(clip.length / Mathf.Max(0.1f, pitch), duck);
        }

        /// <summary>Bảng âm có file cho <paramref name="id"/> không (để chọn âm dự phòng).</summary>
        /// <summary>Docs 132: nhạc nền nhỏ đi <paramref name="db"/> trong <paramref name="seconds"/> giây (gọi lặp để giữ — vd tích tắc bom).</summary>
        public static void DuckMusic(float seconds, float db)
        {
            if (_host != null && db < 0f) _host.Duck(seconds, db);
        }

        public static bool Has(SfxId id) => Theme != null && Theme.Get(id) != null;

        /// <summary>
        /// Bước E7: phát âm <paramref name="id"/>; bảng âm chưa có file thì phát âm dự phòng <paramref name="fallback"/>
        /// với cao độ / độ to riêng (âm tạm trước E7).
        /// </summary>
        public static void PlayOr(SfxId id, float pitch, float volume, bool vary, SfxId fallback, float fallbackPitch, float fallbackVolume)
        {
            if (Has(id)) Play(id, pitch, vary, volume);
            else Play(fallback, fallbackPitch, vary, fallbackVolume);
        }

        /// <summary>Phát thẳng 1 file (âm 4 chất trong FxTheme). Clip null / đang TẮT âm thanh = im lặng.</summary>
        public static void Play(AudioClip clip, float volume, float pitch = 1f, bool vary = false)
        {
            if (clip == null || volume <= 0f || !SfxOn) return;
            EnsureHost().PlayOneShot(clip, volume, vary ? pitch * UnityEngine.Random.Range(0.96f, 1.04f) : pitch, false);
        }

        /// <summary>Bắt đầu nhạc nền của bảng âm (lặp, mờ dần lên). Đang TẮT nhạc thì chỉ ghi nhớ.</summary>
        public static void PlayMusic()
        {
            if (Theme == null || Theme.music == null) return;
            EnsureHost().SetMusic(Theme.music, Theme.musicVolume);
        }

        private static Host EnsureHost()
        {
            if (_host != null) return _host;
            var go = new GameObject("Audio");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _host = go.AddComponent<Host>();
            // Scene chưa có Audio Listener ("tai nghe") → Unity không phát gì cả. Scene dựng bằng menu cũ thiếu cái này
            // trên Main Camera → tự thêm 1 cái để luôn có tiếng (menu Cập nhật scene Game sẽ gắn hẳn vào camera).
            if (UnityEngine.Object.FindAnyObjectByType<AudioListener>() == null)
            {
                go.AddComponent<AudioListener>();
                Debug.Log("[Suit Merge] Scene chưa có Audio Listener — đã tự thêm để phát âm thanh.");
            }
            return _host;
        }

        /// <summary>Nơi chứa các AudioSource (MonoBehaviour để mờ / giảm nhạc mỗi khung hình).</summary>
        private sealed class Host : MonoBehaviour
        {
            private readonly List<Voice> _voices = new List<Voice>();
            private readonly Dictionary<AudioClip, float> _lastPlayed = new Dictionary<AudioClip, float>();
            private AudioSource _music;
            private AudioLowPassFilter _musicFilter;
            private float _musicVolume;
            /// <summary>Docs 112: 0..1 đã làm mượt — đang trong màn chơi / đang có popup.</summary>
            private float _gameplayMix, _popupMix;
            /// <summary>Mờ theo Cài đặt NHẠC (0..1) và mức giảm khi có âm lớn (1 = không giảm).</summary>
            private float _level, _duck = 1f, _duckTo = 1f, _duckUntil;

            /// <summary>
            /// Phát 1 âm trên 1 trong <see cref="Voices"/> kênh. Bước A — chống chồng âm:
            /// · cùng 1 file trong <see cref="SameClipGap"/> giây → bỏ (6 lá rơi cùng lúc = 1 tiếng);
            /// · cùng 1 file phát chồng trong <see cref="AudioMix.StackWindow"/> → nhỏ dần 1/√n (ghép dây chuyền không "nổ");
            /// · đã có <see cref="AudioMix.MaxSameClip"/> bản đang kêu → thay bản cũ nhất của chính nó;
            /// · hết kênh → kênh rảnh, rồi kênh cũ nhất KHÔNG ưu tiên; âm ưu tiên (Thắng / Thua / Át / Mở khoá) không bị âm thường cắt.
            /// </summary>
            public void PlayOneShot(AudioClip clip, float volume, float pitch, bool priority, float startAt = 0f)
            {
                float now = Time.unscaledTime;
                if (_lastPlayed.TryGetValue(clip, out float last) && now - last < SameClipGap) return;
                _lastPlayed[clip] = now;

                int same = 0, recent = 0;
                Voice oldestSame = null;
                foreach (Voice v in _voices)
                {
                    if (!v.Source.isPlaying || v.Source.clip != clip) continue;
                    same++;
                    if (now - v.Started < AudioMix.StackWindow) recent++;
                    if (oldestSame == null || v.Started < oldestSame.Started) oldestSame = v;
                }
                Voice voice = same >= AudioMix.MaxSameClip ? oldestSame : PickVoice(priority);
                if (voice == null) return; // mọi kênh đang phát âm ưu tiên → âm thường nhường
                voice.Source.Stop();
                voice.Source.clip = clip;
                voice.Source.pitch = pitch;
                voice.Source.volume = volume * AudioMix.StackScale(recent + 1);
                voice.Started = now;
                voice.Priority = priority;
                voice.Source.time = startAt > 0f ? Mathf.Min(startAt, Mathf.Max(0f, clip.length - 0.01f)) : 0f;
                voice.Source.Play();
            }

            private Voice PickVoice(bool priority)
            {
                foreach (Voice v in _voices)
                    if (!v.Source.isPlaying) return v;
                if (_voices.Count < Voices)
                {
                    var s = gameObject.AddComponent<AudioSource>();
                    s.playOnAwake = false;
                    var nv = new Voice { Source = s };
                    _voices.Add(nv);
                    return nv;
                }
                Voice oldest = null, oldestAny = null;
                foreach (Voice v in _voices)
                {
                    if (oldestAny == null || v.Started < oldestAny.Started) oldestAny = v;
                    if (!v.Priority && (oldest == null || v.Started < oldest.Started)) oldest = v;
                }
                return oldest ?? (priority ? oldestAny : null);
            }

            private sealed class Voice
            {
                public AudioSource Source;
                public float Started;
                public bool Priority;
            }

            public void SetMusic(AudioClip clip, float volume)
            {
                if (_music == null)
                {
                    // Docs 112: nhạc ở GameObject con riêng — bộ lọc trầm gắn cùng GameObject sẽ lọc MỌI nguồn trên đó,
                    // để chung với 8 kênh hiệu ứng thì SFX cũng bị trầm theo.
                    var go = new GameObject("Music");
                    go.transform.SetParent(transform, false);
                    _music = go.AddComponent<AudioSource>();
                    _music.playOnAwake = false;
                    _music.loop = true;
                    _music.volume = 0f;
                    _musicFilter = go.AddComponent<AudioLowPassFilter>();
                    _musicFilter.cutoffFrequency = AudioMix.OpenCutoffHz;
                    _musicFilter.lowpassResonanceQ = 1f;
                    _gameplayMix = GameplayMusic ? 1f : 0f; // vào thẳng màn chơi → không trượt từ mức Home
                }
                _musicVolume = volume;
                if (_music.clip != clip)
                {
                    _music.Stop();
                    _music.clip = clip;
                    _level = 0f;
                }
                ApplyMusic();
            }

            /// <summary>Cài đặt NHẠC đổi → Update mờ dần lên / xuống.</summary>
            public void ApplyMusic()
            {
                if (_music == null || _music.clip == null) return;
                if (MusicOn && !_music.isPlaying) _music.Play();
            }

            /// <summary>Nhạc nhỏ đi <paramref name="db"/> trong <paramref name="seconds"/> giây rồi lên lại dần.</summary>
            public void Duck(float seconds, float db)
            {
                float to = Mathf.Min(1f, AudioMix.DbToLinear(db));
                // Đang nhỏ mạnh (Thắng) mà có âm vừa (Mua) → giữ mức nhỏ hơn, không bật nhạc to lên giữa chừng
                bool active = Time.unscaledTime < _duckUntil;
                _duckTo = active ? Mathf.Min(_duckTo, to) : to;
                _duckUntil = Mathf.Max(_duckUntil, Time.unscaledTime + seconds);
            }

            private void Update()
            {
                if (_music == null || _music.clip == null) return;
                float dt = Time.unscaledDeltaTime;
                _level = Mathf.MoveTowards(_level, MusicOn ? 1f : 0f, dt / MusicFade);
                bool ducking = Time.unscaledTime < _duckUntil;
                _duck = Mathf.MoveTowards(_duck, ducking ? _duckTo : 1f, dt / (ducking ? DuckDown : DuckUp));
                _gameplayMix = Mathf.MoveTowards(_gameplayMix, GameplayMusic ? 1f : 0f, dt / MusicFade);
                if (OpenPopups.Count > 0) OpenPopups.RemoveWhere(Gone);
                bool popup = OpenPopups.Count > 0;
                _popupMix = Mathf.MoveTowards(_popupMix, popup ? 1f : 0f, dt / (popup ? AudioMix.PopupFadeDown : AudioMix.PopupFadeUp));
                (float shape, float cutoff) = AudioMix.MusicShape(_gameplayMix, _popupMix);
                _music.volume = _musicVolume * _level * _duck * shape;
                if (_musicFilter != null)
                {
                    _musicFilter.enabled = cutoff < AudioMix.OpenCutoffHz - 1f; // không lọc thì tắt cho nhẹ máy
                    _musicFilter.cutoffFrequency = cutoff;
                }
                if (_level <= 0f && !MusicOn && _music.isPlaying) _music.Pause();
            }
        }
    }
}
