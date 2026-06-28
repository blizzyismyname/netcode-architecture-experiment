#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace CNL
{
    // ─────────────────────────────────────────────────────────────────────────
    //  CallerColorProvider  (unchanged)
    // ─────────────────────────────────────────────────────────────────────────
    internal class CallerColorProvider
    {
        private readonly Dictionary<string, Color> _callerColors = new Dictionary<string, Color>();
        private int _nextIndex;

        public Color GetColor(string caller)
        {
            if (string.IsNullOrEmpty(caller)) return Color.white;
            if (_callerColors.TryGetValue(caller, out Color existing)) return existing;

            float hue = (_nextIndex * 0.618033988749895f) % 1.0f;
            Color color = Color.HSVToRGB(hue, 0.85f, 0.95f);
            _callerColors[caller] = color;
            _nextIndex++;
            return color;
        }

        public void Clear()
        {
            _callerColors.Clear();
            _nextIndex = 0;
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  CallerFilterSettings  (NEW)
    //  Whitelist = "Show Only these callers"  (empty → show all)
    //  Blacklist = "Always hide these callers"
    // ─────────────────────────────────────────────────────────────────────────
    internal class CallerFilterSettings
    {
        public readonly HashSet<string> Whitelist = new HashSet<string>(StringComparer.Ordinal);
        public readonly HashSet<string> Blacklist = new HashSet<string>(StringComparer.Ordinal);

        public bool HasActiveFilter => Whitelist.Count > 0 || Blacklist.Count > 0;

        public bool PassesCaller(string caller)
        {
            string key = caller ?? string.Empty;
            if (Blacklist.Contains(key)) return false;
            if (Whitelist.Count > 0 && !Whitelist.Contains(key)) return false;
            return true;
        }

        // XOR-based so insertion order doesn't affect the hash value
        public int GetHash()
        {
            unchecked
            {
                int hw = 0, hb = 0;
                foreach (var s in Whitelist) hw ^= s?.GetHashCode() ?? 0;
                foreach (var s in Blacklist) hb ^= s?.GetHashCode() ?? 0;
                return 17 + hw * 31 + hb * 37 + Whitelist.Count * 1009 + Blacklist.Count * 2003;
            }
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleFilterState  (+ CallerFilterSettings integration)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleFilterState
    {
        public bool ShowLog       = true;
        public bool ShowWarning   = true;
        public bool ShowError     = true;
        public bool ShowException = true;
        public bool ShowTrace     = false;
        public bool Collapse      = false;
        public string SearchString = "";

        public int LogCount, WarningCount, ErrorCount, ExceptionCount, TraceCount;

        public readonly CallerFilterSettings CallerFilter = new CallerFilterSettings();

        public void ApplyFilters(LogEntry[] source, List<LogEntry> output)
        {
            output.Clear();
            LogCount = WarningCount = ErrorCount = ExceptionCount = TraceCount = 0;
            if (source == null) return;

            bool hasSearch = !string.IsNullOrEmpty(SearchString);

            for (int i = 0; i < source.Length; i++)
            {
                var log = source[i];

                if (hasSearch && !MatchesSearch(log)) continue;
                if (!CallerFilter.PassesCaller(log.Caller)) continue;

                CountByType(log.LogType);

                if (!IsTypeVisible(log.LogType)) continue;
                output.Add(log);
            }
        }

        public int GetStateHash()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + ShowLog.GetHashCode();
                hash = hash * 31 + ShowWarning.GetHashCode();
                hash = hash * 31 + ShowError.GetHashCode();
                hash = hash * 31 + ShowException.GetHashCode();
                hash = hash * 31 + ShowTrace.GetHashCode();
                hash = hash * 31 + Collapse.GetHashCode();
                hash = hash * 31 + (SearchString?.GetHashCode() ?? 0);
                hash = hash * 31 + CallerFilter.GetHash();
                return hash;
            }
        }

        private bool MatchesSearch(LogEntry log) =>
            (log.Message?.Contains(SearchString, StringComparison.OrdinalIgnoreCase) == true) ||
            (log.Caller?.Contains(SearchString, StringComparison.OrdinalIgnoreCase) == true);

        private void CountByType(LogType type)
        {
            switch (type)
            {
                case LogType.Log:       LogCount++;       break;
                case LogType.Warning:   WarningCount++;   break;
                case LogType.Error:     ErrorCount++;     break;
                case LogType.Exception: ExceptionCount++; break;
                case LogType.Trace:     TraceCount++;     break;
            }
        }

        private bool IsTypeVisible(LogType type) => type switch
        {
            LogType.Log       => ShowLog,
            LogType.Warning   => ShowWarning,
            LogType.Error     => ShowError,
            LogType.Exception => ShowException,
            LogType.Trace     => ShowTrace,
            _                 => true
        };
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleStyles  (unchanged)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleStyles
    {
        public GUIStyle Log;
        public GUIStyle Warning;
        public GUIStyle Error;
        public GUIStyle Exception;
        public GUIStyle ExceptionBg;
        public GUIStyle Trace;
        public GUIStyle Selected;
        public GUIStyle SelectedException;
        public GUIStyle CallerLabel;

        public Texture2D LogIcon;
        public Texture2D WarningIcon;
        public Texture2D ErrorIcon;

        public void Initialize()
        {
            if (Log != null) return;

            Log           = CreateBaseStyle();
            Warning       = CreateColoredStyle(new Color(1f, 0.8f, 0.2f));
            Error         = CreateColoredStyle(Color.red, FontStyle.Bold);
            Exception     = CreateColoredStyle(Color.red, FontStyle.Bold);
            Trace         = CreateColoredStyle(new Color(0.6f, 0.6f, 0.6f));
            ExceptionBg   = CreateExceptionBgStyle();
            CallerLabel   = CreateBaseStyle();
            CallerLabel.normal.textColor = Color.white;
            Selected          = CreateSelectedStyle(new Color(0.24f, 0.4f, 0.7f, 0.5f));
            SelectedException = CreateSelectedStyle(new Color(0.5f, 0.12f, 0.12f, 1f));

            LogIcon     = EditorGUIUtility.Load("Console.infoicon")  as Texture2D;
            WarningIcon = EditorGUIUtility.Load("Console.warnicon")  as Texture2D;
            ErrorIcon   = EditorGUIUtility.Load("Console.erroricon") as Texture2D;
        }

        public void Dispose()
        {
            DestroyBackground(Selected);
            DestroyBackground(SelectedException);
            DestroyBackground(ExceptionBg);
            Log = Warning = Error = Exception = ExceptionBg = Trace =
                Selected = SelectedException = CallerLabel = null;
        }

        private static void DestroyBackground(GUIStyle style)
        {
            if (style?.normal?.background != null)
                UnityEngine.Object.DestroyImmediate(style.normal.background);
        }

        private GUIStyle CreateBaseStyle() =>
            new GUIStyle(EditorStyles.label)
            {
                padding  = new RectOffset(4, 4, 2, 2),
                richText = true,
                fontSize = 12
            };

        private GUIStyle CreateColoredStyle(Color color, FontStyle fontStyle = FontStyle.Normal)
        {
            var style = CreateBaseStyle();
            style.normal.textColor = color;
            style.fontStyle        = fontStyle;
            return style;
        }

        private GUIStyle CreateSelectedStyle(Color bgColor)
        {
            var style = CreateBaseStyle();
            var bg    = MakeSolidTexture(bgColor);
            style.normal.background  = bg;
            style.normal.textColor   = Color.white;
            return style;
        }

        private GUIStyle CreateExceptionBgStyle()
        {
            var style = CreateBaseStyle();
            style.normal.textColor = Color.white;
            style.fontStyle        = FontStyle.Bold;
            style.normal.background = MakeSolidTexture(new Color(0.35f, 0.05f, 0.05f, 1f));
            return style;
        }

        private static Texture2D MakeSolidTexture(Color c)
        {
            var pix = new Color[4];
            for (int i = 0; i < 4; i++) pix[i] = c;
            var tex = new Texture2D(2, 2);
            tex.SetPixels(pix);
            tex.Apply();
            return tex;
        }

        public GUIStyle GetStyle(LogType type, bool isSelected)
        {
            if (isSelected)
                return type == LogType.Exception
                    ? (SelectedException ?? Exception)
                    : (Selected ?? Log);

            return type switch
            {
                LogType.Warning   => Warning   ?? Log,
                LogType.Error     => Error     ?? Log,
                LogType.Exception => ExceptionBg ?? Exception,
                LogType.Trace     => Trace     ?? Log,
                _                 => Log       ?? EditorStyles.label
            };
        }

        public Texture2D GetIcon(LogType type)
        {
            if (type == LogType.Trace || type == LogType.Exception) return null;
            return type switch
            {
                LogType.Warning => WarningIcon,
                LogType.Error   => ErrorIcon,
                _               => LogIcon
            };
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleToolbarView  (+ "Callers" toggle button)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleToolbarView
    {
        public void Draw(
            ConsoleFilterState state,
            Action onClear,
            Action onCallerFilterToggle,
            bool callerFilterOpen)
        {
            GUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(60)))
                onClear?.Invoke();

            state.Collapse = GUILayout.Toggle(
                state.Collapse, "Collapse", EditorStyles.toolbarButton, GUILayout.Width(80));
            GUILayout.Space(10);

            state.ShowLog = GUILayout.Toggle(
                state.ShowLog, $"Log ({state.LogCount})", EditorStyles.toolbarButton, GUILayout.Width(70));
            state.ShowWarning = GUILayout.Toggle(
                state.ShowWarning, $"Warning ({state.WarningCount})", EditorStyles.toolbarButton, GUILayout.Width(100));
            state.ShowError = GUILayout.Toggle(
                state.ShowError, $"Error ({state.ErrorCount})", EditorStyles.toolbarButton, GUILayout.Width(80));
            state.ShowException = GUILayout.Toggle(
                state.ShowException, $"Exception ({state.ExceptionCount})", EditorStyles.toolbarButton, GUILayout.Width(110));
            state.ShowTrace = GUILayout.Toggle(
                state.ShowTrace, $"Trace ({state.TraceCount})", EditorStyles.toolbarButton, GUILayout.Width(80));

            GUILayout.Space(10);

            // "Callers" panel toggle – green-tinted when any caller filter is active
            bool hasActive = state.CallerFilter.HasActiveFilter;
            var prevColor  = GUI.color;
            GUI.color = hasActive      ? new Color(0.45f, 1f, 0.45f) :
                        callerFilterOpen ? new Color(0.8f, 0.9f, 1f) : Color.white;

            bool newOpen = GUILayout.Toggle(
                callerFilterOpen,
                hasActive ? "Callers ●" : "Callers ▾",
                EditorStyles.toolbarButton,
                GUILayout.Width(80));

            GUI.color = prevColor;

            if (newOpen != callerFilterOpen)
                onCallerFilterToggle?.Invoke();

            GUILayout.FlexibleSpace();

            state.SearchString = EditorGUILayout.TextField(
                state.SearchString, EditorStyles.toolbarSearchField, GUILayout.Width(200));

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(state.SearchString)))
            {
                if (GUILayout.Button("x", EditorStyles.toolbarButton, GUILayout.Width(20)))
                {
                    state.SearchString = "";
                    GUI.FocusControl(null);
                }
            }

            GUILayout.EndHorizontal();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleCallerFilterView  (NEW)
    //  Two-column panel:  "Show Only" (whitelist) | "Hide" (blacklist)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleCallerFilterView
    {
        public const float PanelHeight = 175f;

        private bool    _isOpen;
        private Vector2 _wlScroll;   // whitelist scroll position
        private Vector2 _blScroll;   // blacklist scroll position

        public bool  IsOpen => _isOpen;
        public float Height  => _isOpen ? PanelHeight : 0f;

        public void ToggleOpen() => _isOpen = !_isOpen;

        public void Draw(Rect area, CallerFilterSettings settings, List<string> callers)
        {
            // Panel background
            EditorGUI.DrawRect(area, new Color(0.17f, 0.17f, 0.17f, 1f));
            // Bottom separator line
            EditorGUI.DrawRect(new Rect(area.x, area.yMax - 1, area.width, 1),
                               new Color(0.3f, 0.3f, 0.3f, 1f));

            float halfW  = (area.width - 8f) * 0.5f;
            float leftX  = area.x + 4f;
            float rightX = leftX + halfW + 4f;
            float innerY = area.y  + 4f;
            float innerH = area.height - 8f;

            // Centre divider
            EditorGUI.DrawRect(new Rect(rightX - 2f, innerY, 1f, innerH),
                               new Color(0.32f, 0.32f, 0.32f, 1f));

            DrawCallerList(
                new Rect(leftX, innerY, halfW, innerH),
                "Show Only",
                "Empty = show all callers",
                settings.Whitelist,
                settings.Blacklist,
                callers,
                ref _wlScroll,
                new Color(0.35f, 1f, 0.35f)
            );

            DrawCallerList(
                new Rect(rightX, innerY, halfW, innerH),
                "Hide",
                "Always excluded from view",
                settings.Blacklist,
                settings.Whitelist,
                callers,
                ref _blScroll,
                new Color(1f, 0.38f, 0.38f)
            );
        }

        private static void DrawCallerList(
            Rect area, string title, string hint,
            HashSet<string> targetSet, HashSet<string> otherSet,
            List<string> callers, ref Vector2 scroll, Color titleColor)
        {
            GUILayout.BeginArea(area);

            // Title
            var titleStyle = new GUIStyle(EditorStyles.boldLabel);
            titleStyle.normal.textColor = titleColor;
            GUILayout.Label(title, titleStyle);

            // Subtitle / hint
            var hintStyle = new GUIStyle(EditorStyles.miniLabel);
            hintStyle.normal.textColor = new Color(0.55f, 0.55f, 0.55f);
            GUILayout.Label(hint, hintStyle);

            const float headerH = 42f;
            const float clearH  = 22f;
            float scrollH = Mathf.Max(10f, area.height - headerH - clearH);

            scroll = GUILayout.BeginScrollView(scroll, false, false, GUILayout.Height(scrollH));

            if (callers.Count == 0)
            {
                var empty = new GUIStyle(EditorStyles.miniLabel);
                empty.normal.textColor = new Color(0.45f, 0.45f, 0.45f);
                GUILayout.Label("(no callers in buffer yet)", empty);
            }
            else
            {
                foreach (var caller in callers)
                {
                    bool inTarget = targetSet.Contains(caller);
                    bool inOther  = otherSet.Contains(caller);

                    // Disable the toggle if the caller is locked in the other set
                    EditorGUI.BeginDisabledGroup(inOther);
                    bool newVal = GUILayout.Toggle(inTarget, caller);
                    EditorGUI.EndDisabledGroup();

                    if (!inOther && newVal != inTarget)
                    {
                        if (newVal) targetSet.Add(caller);
                        else        targetSet.Remove(caller);
                    }
                }
            }

            GUILayout.EndScrollView();

            EditorGUI.BeginDisabledGroup(targetSet.Count == 0);
            if (GUILayout.Button("Clear All", EditorStyles.miniButton))
                targetSet.Clear();
            EditorGUI.EndDisabledGroup();

            GUILayout.EndArea();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  StackFrameLinkParser  (NEW)
    //  Parses a single stack-trace line into a clickable "open in IDE" target.
    //
    //  Supported formats:
    //    • Unity / custom Trace format:  "Foo.Bar () (at Assets/Scripts/Foo.cs:42)"
    //    • Mono runtime exceptions:       "Foo.Bar () [0x0001a] in /path/Foo.cs:42"
    //    • CoreCLR / .NET exceptions:     "at Foo.Bar() in C:\path\Foo.cs:line 42"
    // ─────────────────────────────────────────────────────────────────────────
    internal static class StackFrameLinkParser
    {
        // Branch 1 matches the Unity-style "(at <path>:<line>)" suffix — this is
        // exactly what the user's own Trace format produces, and what Unity's
        // StackTraceUtility emits for normal Debug.Log calls.
        //
        // Branch 2 matches real CLR exception traces: "...) in <path>:<line>" or
        // "...) [0x0001a] in <path>:<line>" (Mono), optionally with the literal
        // word "line" before the number (CoreCLR/.NET). The closing ")" of the
        // method's parameter list is required right before it so a stray "in"
        // inside a namespace/identifier can't be mistaken for the real separator.
        //
        // Both branches re-use the same group names ("path"/"line"); .NET allows
        // that across alternation branches since only one branch can match at a
        // given position.
        private static readonly Regex LineRegex = new Regex(
            @"\(at (?<path>.+?):(?<line>\d+)\)" +
            @"|\)\s*(?:\[0x[0-9a-fA-F]+\]\s*)?in\s+(?<path>.+?):(?:line\s+)?(?<line>\d+)",
            RegexOptions.Compiled);

        // Finds the FIRST recognizable file:line reference anywhere in `text`
        // (text may be a single line or a full multi-line stack trace — "."
        // doesn't cross line breaks by default, so this naturally stays within
        // whichever line the match starts on).
        public static bool TryParse(string text, out string path, out int line)
        {
            path = null;
            line = 0;
            if (string.IsNullOrEmpty(text)) return false;

            Match match = LineRegex.Match(text);
            if (!match.Success) return false;

            string capturedPath = match.Groups["path"].Value.Trim();
            if (string.IsNullOrEmpty(capturedPath)) return false;
            if (!int.TryParse(match.Groups["line"].Value, out line)) return false;

            path = capturedPath;
            return true;
        }

        // Opens `path` at `line` in the configured external script editor.
        // Never throws: a malformed or stale entry (e.g. an empty path, or a
        // file that has since moved/been deleted) is reported as a console
        // warning instead of letting the exception bubble up out of OnGUI —
        // which previously could re-trigger the very console window that was
        // being clicked on.
        public static bool TryOpen(string path, int line)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;

            try
            {
                string resolved = ResolveProjectRelativePath(path);
                if (resolved != null && !File.Exists(resolved))
                {
                    Debug.LogWarning($"[Custom Console] Can't open '{path}' — file not found.");
                    return false;
                }

                InternalEditorUtility.OpenFileAtLineExternal(path, Mathf.Max(line, 1));
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Custom Console] Failed to open '{path}' at line {line}: {ex.Message}");
                return false;
            }
        }

        // "Assets/..." style paths are relative to the project root. Absolute
        // paths (Windows "C:\..." or Unix "/...") are returned as-is so the
        // caller can check them directly.
        private static string ResolveProjectRelativePath(string path)
        {
            try
            {
                if (Path.IsPathRooted(path)) return path;

                string projectRoot = Path.GetDirectoryName(Application.dataPath);
                return projectRoot != null ? Path.Combine(projectRoot, path) : null;
            }
            catch
            {
                // Invalid path characters, etc. — let TryOpen's outer try/catch
                // handle it; treat as "couldn't resolve" so File.Exists is skipped.
                return null;
            }
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleLogListView  (unchanged)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleLogListView
    {
        private struct DisplayRow
        {
            public LogEntry Entry;
            public int Count;
        }

        private readonly struct LogKey
        {
            public readonly long    TimeStamp;
            public readonly LogType LogType;
            public readonly string  Caller;
            public readonly string  Message;

            public LogKey(LogEntry log)
            {
                TimeStamp = log.TimeStamp;
                LogType   = log.LogType;
                Caller    = log.Caller;
                Message   = log.Message;
            }

            public bool Equals(LogKey other) =>
                TimeStamp == other.TimeStamp &&
                LogType   == other.LogType   &&
                Caller    == other.Caller    &&
                Message   == other.Message;
        }

        private readonly List<DisplayRow>                       _displayRows      = new List<DisplayRow>();
        private readonly Dictionary<(LogType, string), int>    _groupLookup      = new Dictionary<(LogType, string), int>();
        private readonly CallerColorProvider                    _callerColorProvider = new CallerColorProvider();

        private Vector2  _scrollPosition;
        private float    _lastContentHeight;
        private bool     _dirty = true;

        private int      _selectedRowIndex = -1;
        private LogKey?  _selectedKey;

        private float iconWidth   = 28f;
        private float timeWidth   = 90f;
        private float callerWidth = 140f;

        private const float MinColumnWidth  = 50f;
        private const float MinMessageWidth = 100f;
        private const float SeparatorHitArea = 6f;
        private const float RowHeight        = 22f;

        private enum DragTarget { None, Time, Caller }
        private DragTarget _currentDrag = DragTarget.None;
        private float      _dragStartX;
        private float      _dragStartWidth;

        public LogEntry? SelectedEntry { get; private set; }

        public void MarkDirty()       => _dirty = true;
        public void ClearCallerColors() => _callerColorProvider.Clear();

        public void ClearSelection()
        {
            _selectedRowIndex = -1;
            _selectedKey      = null;
            SelectedEntry     = null;
        }

        public void Draw(Rect area, List<LogEntry> logs, ConsoleFilterState state, ConsoleStyles styles)
        {
            if (_dirty)
            {
                BuildDisplayRows(logs, state.Collapse);
                ResolveSelectedRow(state.Collapse);
                _dirty = false;
            }

            HandleColumnResizing(area);
            HandleKeyboardNavigation(area);

            if (_displayRows.Count == 0) return;

            float contentWidth  = Mathf.Max(area.width - 20f, iconWidth + timeWidth + callerWidth + MinMessageWidth);
            float contentHeight = _displayRows.Count * RowHeight;
            Rect  viewRect      = new Rect(0, 0, contentWidth, contentHeight);

            float previousMaxScroll = Mathf.Max(0, _lastContentHeight - area.height);
            bool  wasPinnedToBottom = _scrollPosition.y >= previousMaxScroll - 1f;
            _lastContentHeight = contentHeight;

            if (wasPinnedToBottom)
                _scrollPosition.y = Mathf.Max(0, contentHeight - area.height);

            _scrollPosition = GUI.BeginScrollView(area, _scrollPosition, viewRect);

            int firstVisible = Mathf.Max(0, Mathf.FloorToInt(_scrollPosition.y / RowHeight) - 2);
            int lastVisible  = Mathf.Min(_displayRows.Count - 1,
                                   Mathf.CeilToInt((_scrollPosition.y + area.height) / RowHeight) + 2);

            Color rowLineColor = new Color(0.35f, 0.35f, 0.35f, 0.6f);
            for (int i = firstVisible; i <= lastVisible; i++)
                DrawRow(i, viewRect.width, rowLineColor, styles);

            DrawColumnSeparators(0, viewRect.height);
            GUI.EndScrollView();
        }

        private void DrawRow(int rowIndex, float rowWidth, Color rowLineColor, ConsoleStyles styles)
        {
            var      row        = _displayRows[rowIndex];
            var      log        = row.Entry;
            bool     isSelected = rowIndex == _selectedRowIndex;
            bool     isTrace    = log.LogType == LogType.Trace;
            GUIStyle style      = styles.GetStyle(log.LogType, isSelected);
            Texture2D icon      = styles.GetIcon(log.LogType);

            Rect rowRect = new Rect(0, rowIndex * RowHeight, rowWidth, RowHeight);

            if (style.normal.background != null)
                GUI.DrawTexture(rowRect, style.normal.background);

            EditorGUI.DrawRect(new Rect(rowRect.x, rowRect.y + RowHeight - 1, rowRect.width, 1), rowLineColor);

            if (GUI.Button(rowRect, GUIContent.none, GUIStyle.none))
            {
                _selectedRowIndex = rowIndex;
                _selectedKey      = new LogKey(log);
                SelectedEntry     = log;
                GUI.FocusControl(null);

                if (Event.current.clickCount == 2 &&
                    StackFrameLinkParser.TryParse(log.StackTrace, out var path, out var line))
                {
                    StackFrameLinkParser.TryOpen(path, line);
                }
            }

            float x = rowRect.x;

            if (icon != null)
                GUI.DrawTexture(new Rect(x + 6, rowRect.y + 3, 16, 16), icon);
            x += iconWidth;

            string time = DateTimeOffset.FromUnixTimeMilliseconds(log.TimeStamp)
                              .ToLocalTime().ToString("HH:mm:ss:fff");
            EditorGUI.LabelField(new Rect(x, rowRect.y, timeWidth, RowHeight), time, style);
            x += timeWidth;

            Rect callerRect = new Rect(x, rowRect.y, callerWidth, RowHeight);
            if (isTrace)
            {
                EditorGUI.LabelField(callerRect, $"[{log.Caller}]", style);
            }
            else
            {
                var prev = GUI.contentColor;
                GUI.contentColor = _callerColorProvider.GetColor(log.Caller);
                EditorGUI.LabelField(callerRect, $"[{log.Caller}]", styles.CallerLabel);
                GUI.contentColor = prev;
            }
            x += callerWidth;

            float badgeW    = row.Count > 1 ? 30f : 0f;
            Rect  msgRect   = new Rect(x, rowRect.y, rowRect.width - x + rowRect.x - badgeW, RowHeight);
            EditorGUI.LabelField(msgRect, log.Message, style);

            if (row.Count > 1)
            {
                Rect badgeRect = new Rect(msgRect.xMax + 2, rowRect.y + 3, badgeW - 4, RowHeight - 6);
                GUI.Label(badgeRect, row.Count.ToString(), EditorStyles.miniButtonMid);
            }
        }

        private void BuildDisplayRows(List<LogEntry> logs, bool collapse)
        {
            _displayRows.Clear();
            if (logs == null) return;

            if (!collapse)
            {
                for (int i = 0; i < logs.Count; i++)
                    _displayRows.Add(new DisplayRow { Entry = logs[i], Count = 1 });
                return;
            }

            _groupLookup.Clear();
            for (int i = 0; i < logs.Count; i++)
            {
                var log = logs[i];
                var key = (log.LogType, log.Message);

                if (_groupLookup.TryGetValue(key, out int idx))
                {
                    var row = _displayRows[idx];
                    row.Count++;
                    row.Entry = log;
                    _displayRows[idx] = row;
                }
                else
                {
                    _groupLookup[key] = _displayRows.Count;
                    _displayRows.Add(new DisplayRow { Entry = log, Count = 1 });
                }
            }
        }

        private void ResolveSelectedRow(bool collapse)
        {
            SelectedEntry     = null;
            _selectedRowIndex = -1;
            if (!_selectedKey.HasValue) return;

            var target = _selectedKey.Value;
            for (int i = 0; i < _displayRows.Count; i++)
            {
                var candidate = new LogKey(_displayRows[i].Entry);
                bool matches  = collapse
                    ? candidate.LogType == target.LogType && candidate.Message == target.Message
                    : candidate.Equals(target);

                if (matches)
                {
                    _selectedRowIndex = i;
                    SelectedEntry     = _displayRows[i].Entry;
                    return;
                }
            }
            _selectedKey = null;
        }

        private void HandleKeyboardNavigation(Rect area)
        {
            Event e = Event.current;
            if (e.type != EventType.KeyDown) return;
            if (EditorGUIUtility.editingTextField) return;
            if (_displayRows.Count == 0) return;
            if (e.keyCode != KeyCode.UpArrow && e.keyCode != KeyCode.DownArrow) return;

            int delta    = e.keyCode == KeyCode.DownArrow ? 1 : -1;
            int newIndex = Mathf.Clamp(
                _selectedRowIndex < 0 ? 0 : _selectedRowIndex + delta,
                0, _displayRows.Count - 1);

            if (newIndex != _selectedRowIndex || !_selectedKey.HasValue)
            {
                _selectedRowIndex = newIndex;
                var entry         = _displayRows[newIndex].Entry;
                _selectedKey      = new LogKey(entry);
                SelectedEntry     = entry;
                ScrollToRow(newIndex, area.height);
                e.Use();
            }
        }

        private void ScrollToRow(int rowIndex, float viewportHeight)
        {
            float rowY = rowIndex * RowHeight;
            if (rowY < _scrollPosition.y)
                _scrollPosition.y = rowY;
            else if (rowY + RowHeight > _scrollPosition.y + viewportHeight)
                _scrollPosition.y = rowY + RowHeight - viewportHeight;
        }

        private void HandleColumnResizing(Rect listArea)
        {
            Event e         = Event.current;
            float baseX     = listArea.x;
            float timeEdge  = baseX + iconWidth + timeWidth;
            float callEdge  = timeEdge + callerWidth;

            Rect timeCursor  = new Rect(timeEdge - SeparatorHitArea / 2, listArea.y, SeparatorHitArea, listArea.height);
            Rect callCursor  = new Rect(callEdge - SeparatorHitArea / 2, listArea.y, SeparatorHitArea, listArea.height);

            EditorGUIUtility.AddCursorRect(timeCursor, MouseCursor.ResizeHorizontal);
            EditorGUIUtility.AddCursorRect(callCursor, MouseCursor.ResizeHorizontal);

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (timeCursor.Contains(e.mousePosition))
                {
                    _currentDrag   = DragTarget.Time;
                    _dragStartX    = e.mousePosition.x;
                    _dragStartWidth = timeWidth;
                    e.Use();
                }
                else if (callCursor.Contains(e.mousePosition))
                {
                    _currentDrag   = DragTarget.Caller;
                    _dragStartX    = e.mousePosition.x;
                    _dragStartWidth = callerWidth;
                    e.Use();
                }
            }

            if (e.type == EventType.MouseDrag && _currentDrag != DragTarget.None)
            {
                float delta = e.mousePosition.x - _dragStartX;
                if (_currentDrag == DragTarget.Time)
                {
                    float max  = Mathf.Max(MinColumnWidth, listArea.width - iconWidth - callerWidth - MinMessageWidth);
                    timeWidth  = Mathf.Clamp(_dragStartWidth + delta, MinColumnWidth, max);
                }
                else
                {
                    float max  = Mathf.Max(MinColumnWidth, listArea.width - iconWidth - timeWidth - MinMessageWidth);
                    callerWidth = Mathf.Clamp(_dragStartWidth + delta, MinColumnWidth, max);
                }
                e.Use();
                GUI.changed = true;
            }

            if (e.type == EventType.MouseUp)
                _currentDrag = DragTarget.None;
        }

        private void DrawColumnSeparators(float startY, float totalHeight)
        {
            Color c = new Color(0.3f, 0.3f, 0.3f, 1f);
            float x = iconWidth;
            EditorGUI.DrawRect(new Rect(x, startY, 1, totalHeight), c); x += timeWidth;
            EditorGUI.DrawRect(new Rect(x, startY, 1, totalHeight), c); x += callerWidth;
            EditorGUI.DrawRect(new Rect(x, startY, 1, totalHeight), c);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleDetailView  (+ clickable stack-trace lines → open in IDE)
    // ─────────────────────────────────────────────────────────────────────────
    internal class ConsoleDetailView
    {
        private Vector2  _scrollPosition;
        private GUIStyle _linkStyle;

        // Lazy-initialised so EditorStyles is ready when first accessed
        private GUIStyle LinkStyle
        {
            get
            {
                if (_linkStyle != null) return _linkStyle;
                _linkStyle = new GUIStyle(EditorStyles.label);
                _linkStyle.normal.textColor = new Color(0.35f, 0.65f, 1f);
                _linkStyle.richText         = true;
                return _linkStyle;
            }
        }

        public void Draw(Rect area, LogEntry selectedLog)
        {
            // Top border line
            EditorGUI.DrawRect(new Rect(area.x, area.y, area.width, 1),
                               new Color(0.25f, 0.25f, 0.25f, 1f));

            GUILayout.BeginArea(area);

            float iw     = area.width - 20f;
            string msg   = selectedLog.Message    ?? string.Empty;
            string trace = selectedLog.StackTrace ?? string.Empty;

            string[] traceLines = string.IsNullOrEmpty(trace)
                ? Array.Empty<string>()
                : trace.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            float msgH      = EditorStyles.wordWrappedLabel.CalcHeight(new GUIContent(msg), iw);
            const float lh  = 18f;
            float spacing   = traceLines.Length > 0 ? 8f : 0f;
            float contentH  = 4f + msgH + spacing + traceLines.Length * lh + 4f;

            _scrollPosition = GUI.BeginScrollView(
                new Rect(0, 0, area.width, area.height),
                _scrollPosition,
                new Rect(0, 0, iw, contentH)
            );

            // Full message (selectable for copy-paste)
            EditorGUI.SelectableLabel(
                new Rect(4, 4, iw - 8, msgH),
                msg,
                EditorStyles.wordWrappedLabel);

            // ── Stack-trace lines ──────────────────────────────────────────
            // Lines matching a recognized "file:line" reference (Unity's
            // "(at path:line)" or a real CLR exception's "in path:line") are
            // rendered as blue clickable links that open the file in the IDE.
            float y = 4f + msgH + spacing;
            foreach (var raw in traceLines)
            {
                string line = raw.TrimEnd('\r');
                var    lr   = new Rect(4, y, iw - 8, lh);

                if (StackFrameLinkParser.TryParse(line, out var path, out var lineNum))
                {
                    // Draw blue label
                    EditorGUI.LabelField(lr, line, LinkStyle);
                    // Hand cursor on hover
                    EditorGUIUtility.AddCursorRect(lr, MouseCursor.Link);

                    // Transparent button on top for click handling
                    if (GUI.Button(lr, GUIContent.none, GUIStyle.none))
                        StackFrameLinkParser.TryOpen(path, lineNum);
                }
                else
                {
                    EditorGUI.LabelField(lr, line);
                }

                y += lh;
            }

            GUI.EndScrollView();
            GUILayout.EndArea();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  ConsoleWindow  (+ caller-filter panel + resizable splitter)
    // ─────────────────────────────────────────────────────────────────────────
    public class ConsoleWindow : EditorWindow
    {
        [MenuItem("Window/Custom Console")]
        public static void ShowWindow()
        {
            var w = GetWindow<ConsoleWindow>("Custom Console");
            w.minSize = new Vector2(500, 300);
        }

        // ── Views ──────────────────────────────────────────────────────────
        private ConsoleStyles           _styles;
        private ConsoleFilterState      _filterState;
        private ConsoleToolbarView      _toolbarView;
        private ConsoleCallerFilterView _callerFilterView;
        private ConsoleLogListView      _logListView;
        private ConsoleDetailView       _detailView;

        // ── Data ───────────────────────────────────────────────────────────
        private readonly List<LogEntry> _filteredLogs = new List<LogEntry>();
        private readonly List<string>   _knownCallers = new List<string>();
        private LogEntry[]              _rawLogs;

        // ── Change tracking ────────────────────────────────────────────────
        private int _lastBufferVersion             = -1;
        private int _lastFilterHash;
        private int _lastObservedVersionForRepaint = -1;

        // ── Resizable splitter between log list and detail panel ───────────
        // _splitY < 0 means "not yet initialised"; set on first selection.
        private float _splitY          = -1f;
        private bool  _splitterDragging;

        private const float ToolbarHeight = 23f;
        private const float SplitterH     = 5f;
        private const float MinDetailH    = 50f;
        private const float MinListH      = 80f;

        // ──────────────────────────────────────────────────────────────────
        private void OnEnable()
        {
            _styles           = new ConsoleStyles();
            _filterState      = new ConsoleFilterState();
            _toolbarView      = new ConsoleToolbarView();
            _callerFilterView = new ConsoleCallerFilterView();
            _logListView      = new ConsoleLogListView();
            _detailView       = new ConsoleDetailView();

            _lastBufferVersion             = -1;
            _lastObservedVersionForRepaint = -1;

            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
            _styles?.Dispose();
            _logListView?.ClearCallerColors();
        }

        private void OnEditorUpdate()
        {
            var buf = Console.Logger?.LogBuffer;
            if (buf == null) return;
            if (buf.Version != _lastObservedVersionForRepaint)
            {
                _lastObservedVersionForRepaint = buf.Version;
                Repaint();
            }
        }

        // ──────────────────────────────────────────────────────────────────
        private void OnGUI()
        {
            if (_styles.Log == null) _styles.Initialize();

            FetchAndFilterLogsIfNeeded();

            float cfH        = _callerFilterView.Height;
            float listStartY = ToolbarHeight + cfH;
            bool  hasSel     = _logListView.SelectedEntry.HasValue;

            // ── Toolbar ──────────────────────────────────────────────────
            _toolbarView.Draw(_filterState, OnClearClicked,
                              _callerFilterView.ToggleOpen, _callerFilterView.IsOpen);

            // ── Caller-filter panel (optional) ───────────────────────────
            if (cfH > 0f)
            {
                _callerFilterView.Draw(
                    new Rect(0, ToolbarHeight, position.width, cfH),
                    _filterState.CallerFilter,
                    _knownCallers);
            }

            // ── Log list + optional splitter + detail panel ───────────────
            if (!hasSel)
            {
                _logListView.Draw(
                    new Rect(0, listStartY, position.width, position.height - listStartY),
                    _filteredLogs, _filterState, _styles);
            }
            else
            {
                float minSplit = listStartY + MinListH;
                float maxSplit = Mathf.Max(minSplit, position.height - MinDetailH - SplitterH);

                // Initialise on first display or after window resize pushes out of range
                if (_splitY < minSplit || _splitY > maxSplit)
                    _splitY = Mathf.Lerp(minSplit, maxSplit, 0.6f);

                _logListView.Draw(
                    new Rect(0, listStartY, position.width, _splitY - listStartY),
                    _filteredLogs, _filterState, _styles);

                DrawSplitter(new Rect(0, _splitY, position.width, SplitterH));

                _detailView.Draw(
                    new Rect(0, _splitY + SplitterH, position.width,
                             position.height - _splitY - SplitterH),
                    _logListView.SelectedEntry.Value);
            }
        }

        // ─── Splitter rendering + drag handling ───────────────────────────
        private void DrawSplitter(Rect r)
        {
            // Background
            EditorGUI.DrawRect(r, new Color(0.22f, 0.22f, 0.22f, 1f));

            // Three grip lines centred in the bar
            float cx = r.center.x;
            float cy = r.center.y - 0.5f;
            var   gc = new Color(0.50f, 0.50f, 0.50f, 1f);
            EditorGUI.DrawRect(new Rect(cx - 16f, cy, 8f, 1f), gc);
            EditorGUI.DrawRect(new Rect(cx -  4f, cy, 8f, 1f), gc);
            EditorGUI.DrawRect(new Rect(cx +  8f, cy, 8f, 1f), gc);

            EditorGUIUtility.AddCursorRect(r, MouseCursor.ResizeVertical);

            Event e = Event.current;

            if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                _splitterDragging = true;
                e.Use();
            }

            if (_splitterDragging)
            {
                if (e.type == EventType.MouseDrag)
                {
                    float lsY = ToolbarHeight + _callerFilterView.Height;
                    _splitY = Mathf.Clamp(
                        e.mousePosition.y,
                        lsY + MinListH,
                        position.height - MinDetailH - SplitterH);
                    e.Use();
                    Repaint();
                }
                if (e.type == EventType.MouseUp)
                {
                    _splitterDragging = false;
                    e.Use();
                }
            }
        }

        // ──────────────────────────────────────────────────────────────────
        private void OnClearClicked()
        {
            Console.Logger?.LogBuffer?.Clear();
            _logListView.ClearSelection();
        }

        private void FetchAndFilterLogsIfNeeded()
        {
            var buf = Console.Logger?.LogBuffer;
            if (buf == null) return;

            int ver   = buf.Version;
            int fhash = _filterState.GetStateHash();

            if (ver == _lastBufferVersion && fhash == _lastFilterHash) return;

            if (ver != _lastBufferVersion)
            {
                _rawLogs = buf.GetAllEntries();
                RebuildKnownCallers();
            }

            _filterState.ApplyFilters(_rawLogs, _filteredLogs);
            _lastBufferVersion = ver;
            _lastFilterHash    = fhash;
            _logListView.MarkDirty();
        }

        private void RebuildKnownCallers()
        {
            if (_rawLogs == null) return;
            
            var seen = new HashSet<string>(_knownCallers, StringComparer.Ordinal);
            bool changed = false;

            foreach (var log in _rawLogs)
            {
                if (!string.IsNullOrEmpty(log.Caller) && seen.Add(log.Caller))
                {
                    _knownCallers.Add(log.Caller);
                    changed = true;
                }
            }

            if (changed)
                _knownCallers.Sort(StringComparer.OrdinalIgnoreCase);
        }
    }
}

#endif