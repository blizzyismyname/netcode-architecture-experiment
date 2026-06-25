#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace CNL
{
    internal class CallerColorProvider
    {
        private readonly Dictionary<string, Color> _callerColors = new Dictionary<string, Color>();
        private int _nextIndex;

        public Color GetColor(string caller)
        {
            if (string.IsNullOrEmpty(caller)) return Color.white;

            if (_callerColors.TryGetValue(caller, out Color existing))
                return existing;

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

    internal class ConsoleFilterState
    {
        public bool ShowLog = true;
        public bool ShowWarning = true;
        public bool ShowError = true;
        public bool ShowException = true;
        public bool ShowTrace = false;

        public bool Collapse = false;
        public string SearchString = "";

        public int LogCount;
        public int WarningCount;
        public int ErrorCount;
        public int ExceptionCount;
        public int TraceCount;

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
                return hash;
            }
        }

        private bool MatchesSearch(LogEntry log)
        {
            return (log.Message?.Contains(SearchString, StringComparison.OrdinalIgnoreCase) == true) ||
                   (log.Caller?.Contains(SearchString, StringComparison.OrdinalIgnoreCase) == true);
        }

        private void CountByType(LogType type)
        {
            switch (type)
            {
                case LogType.Log: LogCount++; break;
                case LogType.Warning: WarningCount++; break;
                case LogType.Error: ErrorCount++; break;
                case LogType.Exception: ExceptionCount++; break;
                case LogType.Trace: TraceCount++; break;
            }
        }

        private bool IsTypeVisible(LogType type)
        {
            return type switch
            {
                LogType.Log => ShowLog,
                LogType.Warning => ShowWarning,
                LogType.Error => ShowError,
                LogType.Exception => ShowException,
                LogType.Trace => ShowTrace,
                _ => true
            };
        }
    }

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

            Log = CreateBaseStyle();
            Warning = CreateColoredStyle(new Color(1f, 0.8f, 0.2f));
            Error = CreateColoredStyle(Color.red, FontStyle.Bold);
            Exception = CreateColoredStyle(Color.red, FontStyle.Bold);
            Trace = CreateColoredStyle(new Color(0.6f, 0.6f, 0.6f));
            ExceptionBg = CreateExceptionBgStyle();
            CallerLabel = CreateBaseStyle();
            CallerLabel.normal.textColor = Color.white;
            Selected = CreateSelectedStyle(new Color(0.24f, 0.4f, 0.7f, 0.5f));
            SelectedException = CreateSelectedStyle(new Color(0.5f, 0.12f, 0.12f, 1f));

            LogIcon = EditorGUIUtility.Load("Console.infoicon") as Texture2D;
            WarningIcon = EditorGUIUtility.Load("Console.warnicon") as Texture2D;
            ErrorIcon = EditorGUIUtility.Load("Console.erroricon") as Texture2D;
        }

        public void Dispose()
        {
            DestroyBackground(Selected);
            DestroyBackground(SelectedException);
            DestroyBackground(ExceptionBg);

            Log = Warning = Error = Exception = ExceptionBg = Trace = Selected = SelectedException = CallerLabel = null;
        }

        private static void DestroyBackground(GUIStyle style)
        {
            if (style?.normal?.background != null)
            {
                UnityEngine.Object.DestroyImmediate(style.normal.background);
            }
        }

        private GUIStyle CreateBaseStyle()
        {
            return new GUIStyle(EditorStyles.label)
            {
                padding = new RectOffset(4, 4, 2, 2),
                richText = true,
                fontSize = 12
            };
        }

        private GUIStyle CreateColoredStyle(Color color, FontStyle fontStyle = FontStyle.Normal)
        {
            var style = CreateBaseStyle();
            style.normal.textColor = color;
            style.fontStyle = fontStyle;
            return style;
        }

        private GUIStyle CreateSelectedStyle(Color bgColor)
        {
            var style = CreateBaseStyle();
            Color[] pix = new Color[2 * 2];
            for (int i = 0; i < pix.Length; i++) pix[i] = bgColor;
            Texture2D bg = new Texture2D(2, 2);
            bg.SetPixels(pix);
            bg.Apply();
            style.normal.background = bg;
            style.normal.textColor = Color.white;
            return style;
        }

        private GUIStyle CreateExceptionBgStyle()
        {
            var style = CreateBaseStyle();
            style.normal.textColor = Color.white;
            style.fontStyle = FontStyle.Bold;

            Color darkRed = new Color(0.35f, 0.05f, 0.05f, 1f);
            Color[] pix = new Color[2 * 2];
            for (int i = 0; i < pix.Length; i++) pix[i] = darkRed;
            Texture2D bg = new Texture2D(2, 2);
            bg.SetPixels(pix);
            bg.Apply();
            style.normal.background = bg;

            return style;
        }

        public GUIStyle GetStyle(LogType type, bool isSelected)
        {
            if (isSelected)
            {
                return type == LogType.Exception ? (SelectedException ?? Exception) : (Selected ?? Log);
            }

            return type switch
            {
                LogType.Warning => Warning ?? Log,
                LogType.Error => Error ?? Log,
                LogType.Exception => ExceptionBg ?? Exception,
                LogType.Trace => Trace ?? Log,
                _ => Log ?? EditorStyles.label
            };
        }

        public Texture2D GetIcon(LogType type)
        {
            if (type == LogType.Trace) return null;
            if (type == LogType.Exception) return null;

            return type switch
            {
                LogType.Warning => WarningIcon,
                LogType.Error => ErrorIcon,
                _ => LogIcon
            };
        }
    }

    internal class ConsoleToolbarView
    {
        public void Draw(ConsoleFilterState state, Action onClear)
        {
            GUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                onClear?.Invoke();
            }

            state.Collapse = GUILayout.Toggle(state.Collapse, "Collapse", EditorStyles.toolbarButton, GUILayout.Width(80));
            GUILayout.Space(10);

            state.ShowLog = GUILayout.Toggle(state.ShowLog, $"Log ({state.LogCount})", EditorStyles.toolbarButton, GUILayout.Width(70));
            state.ShowWarning = GUILayout.Toggle(state.ShowWarning, $"Warning ({state.WarningCount})", EditorStyles.toolbarButton, GUILayout.Width(100));
            state.ShowError = GUILayout.Toggle(state.ShowError, $"Error ({state.ErrorCount})", EditorStyles.toolbarButton, GUILayout.Width(80));
            state.ShowException = GUILayout.Toggle(state.ShowException, $"Exception ({state.ExceptionCount})", EditorStyles.toolbarButton, GUILayout.Width(110));
            state.ShowTrace = GUILayout.Toggle(state.ShowTrace, $"Trace ({state.TraceCount})", EditorStyles.toolbarButton, GUILayout.Width(80));

            GUILayout.FlexibleSpace();

            state.SearchString = EditorGUILayout.TextField(state.SearchString, EditorStyles.toolbarSearchField, GUILayout.Width(200));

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

    internal class ConsoleLogListView
    {
        private struct DisplayRow
        {
            public LogEntry Entry;
            public int Count;
        }

        private readonly struct LogKey
        {
            public readonly long TimeStamp;
            public readonly LogType LogType;
            public readonly string Caller;
            public readonly string Message;

            public LogKey(LogEntry log)
            {
                TimeStamp = log.TimeStamp;
                LogType = log.LogType;
                Caller = log.Caller;
                Message = log.Message;
            }

            public bool Equals(LogKey other) =>
                TimeStamp == other.TimeStamp &&
                LogType == other.LogType &&
                Caller == other.Caller &&
                Message == other.Message;
        }

        private static readonly Regex StackLineRegex =
            new Regex(@"\(at (.+):(\d+)\)", RegexOptions.Compiled);

        private readonly List<DisplayRow> _displayRows = new List<DisplayRow>();
        private readonly Dictionary<(LogType, string), int> _groupLookup = new Dictionary<(LogType, string), int>();
        private readonly CallerColorProvider _callerColorProvider = new CallerColorProvider();

        private Vector2 _scrollPosition;
        private float _lastContentHeight;
        private bool _dirty = true;

        private int _selectedRowIndex = -1;
        private LogKey? _selectedKey;

        private float iconWidth = 28f;
        private float timeWidth = 90f;
        private float callerWidth = 140f;

        private const float MinColumnWidth = 50f;
        private const float MinMessageWidth = 100f;
        private const float SeparatorHitArea = 6f;
        private const float RowHeight = 22f;

        private enum DragTarget { None, Time, Caller }
        private DragTarget currentDrag = DragTarget.None;
        private float dragStartX;
        private float dragStartWidth;

        public LogEntry? SelectedEntry { get; private set; }

        public void MarkDirty() => _dirty = true;

        public void ClearSelection()
        {
            _selectedRowIndex = -1;
            _selectedKey = null;
            SelectedEntry = null;
        }

        public void ClearCallerColors()
        {
            _callerColorProvider.Clear();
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

            float contentWidth = Mathf.Max(area.width - 20f, iconWidth + timeWidth + callerWidth + MinMessageWidth);
            float contentHeight = _displayRows.Count * RowHeight;
            Rect viewRect = new Rect(0, 0, contentWidth, contentHeight);

            float previousMaxScroll = Mathf.Max(0, _lastContentHeight - area.height);
            bool wasPinnedToBottom = _scrollPosition.y >= previousMaxScroll - 1f;
            _lastContentHeight = contentHeight;

            if (wasPinnedToBottom)
            {
                _scrollPosition.y = Mathf.Max(0, contentHeight - area.height);
            }

            _scrollPosition = GUI.BeginScrollView(area, _scrollPosition, viewRect);

            int firstVisible = Mathf.Max(0, Mathf.FloorToInt(_scrollPosition.y / RowHeight) - 2);
            int lastVisible = Mathf.Min(_displayRows.Count - 1, Mathf.CeilToInt((_scrollPosition.y + area.height) / RowHeight) + 2);

            Color rowLineColor = new Color(0.35f, 0.35f, 0.35f, 0.6f);

            for (int i = firstVisible; i <= lastVisible; i++)
            {
                DrawRow(i, viewRect.width, rowLineColor, styles);
            }

            DrawColumnSeparators(0, viewRect.height);

            GUI.EndScrollView();
        }

        private void DrawRow(int rowIndex, float rowWidth, Color rowLineColor, ConsoleStyles styles)
        {
            var row = _displayRows[rowIndex];
            var log = row.Entry;
            bool isSelected = rowIndex == _selectedRowIndex;
            bool isTrace = log.LogType == LogType.Trace;

            GUIStyle style = styles.GetStyle(log.LogType, isSelected);
            Texture2D icon = styles.GetIcon(log.LogType);

            Rect rowRect = new Rect(0, rowIndex * RowHeight, rowWidth, RowHeight);

            if (style.normal.background != null)
            {
                GUI.DrawTexture(rowRect, style.normal.background);
            }

            EditorGUI.DrawRect(new Rect(rowRect.x, rowRect.y + RowHeight - 1, rowRect.width, 1), rowLineColor);

            if (GUI.Button(rowRect, GUIContent.none, GUIStyle.none))
            {
                _selectedRowIndex = rowIndex;
                _selectedKey = new LogKey(log);
                SelectedEntry = log;
                GUI.FocusControl(null);

                if (Event.current.clickCount == 2 && TryGetSourceLocation(log.StackTrace, out var path, out var line))
                {
                    InternalEditorUtility.OpenFileAtLineExternal(path, line);
                }
            }

            float currentX = rowRect.x;

            if (icon != null)
            {
                Rect iconRect = new Rect(currentX + 6, rowRect.y + 3, 16, 16);
                GUI.DrawTexture(iconRect, icon);
            }
            currentX += iconWidth;

            string time = DateTimeOffset.FromUnixTimeMilliseconds(log.TimeStamp).ToLocalTime().ToString("HH:mm:ss:fff");
            Rect timeRect = new Rect(currentX, rowRect.y, timeWidth, RowHeight);
            EditorGUI.LabelField(timeRect, time, style);
            currentX += timeWidth;

            Rect callerRect = new Rect(currentX, rowRect.y, callerWidth, RowHeight);
            if (isTrace)
            {
                EditorGUI.LabelField(callerRect, $"[{log.Caller}]", style);
            }
            else
            {
                Color prevContentColor = GUI.contentColor;
                GUI.contentColor = _callerColorProvider.GetColor(log.Caller);
                EditorGUI.LabelField(callerRect, $"[{log.Caller}]", styles.CallerLabel);
                GUI.contentColor = prevContentColor;
            }
            currentX += callerWidth;

            float badgeWidth = row.Count > 1 ? 30f : 0f;
            Rect messageRect = new Rect(currentX, rowRect.y, rowRect.width - currentX + rowRect.x - badgeWidth, RowHeight);
            EditorGUI.LabelField(messageRect, log.Message, style);

            if (row.Count > 1)
            {
                Rect badgeRect = new Rect(messageRect.xMax + 2, rowRect.y + 3, badgeWidth - 4, RowHeight - 6);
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
                {
                    _displayRows.Add(new DisplayRow { Entry = logs[i], Count = 1 });
                }
                return;
            }

            _groupLookup.Clear();

            for (int i = 0; i < logs.Count; i++)
            {
                var log = logs[i];
                var key = (log.LogType, log.Message);

                if (_groupLookup.TryGetValue(key, out int existingIndex))
                {
                    var row = _displayRows[existingIndex];
                    row.Count++;
                    row.Entry = log;
                    _displayRows[existingIndex] = row;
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
            SelectedEntry = null;
            _selectedRowIndex = -1;

            if (!_selectedKey.HasValue) return;
            var target = _selectedKey.Value;

            for (int i = 0; i < _displayRows.Count; i++)
            {
                var candidate = new LogKey(_displayRows[i].Entry);
                bool matches = collapse
                    ? candidate.LogType == target.LogType && candidate.Message == target.Message
                    : candidate.Equals(target);

                if (matches)
                {
                    _selectedRowIndex = i;
                    SelectedEntry = _displayRows[i].Entry;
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

            int delta = e.keyCode == KeyCode.DownArrow ? 1 : -1;
            int newIndex = Mathf.Clamp(_selectedRowIndex < 0 ? 0 : _selectedRowIndex + delta, 0, _displayRows.Count - 1);

            if (newIndex != _selectedRowIndex || !_selectedKey.HasValue)
            {
                _selectedRowIndex = newIndex;
                var entry = _displayRows[newIndex].Entry;
                _selectedKey = new LogKey(entry);
                SelectedEntry = entry;
                ScrollToRow(newIndex, area.height);
                e.Use();
            }
        }

        private void ScrollToRow(int rowIndex, float viewportHeight)
        {
            float rowY = rowIndex * RowHeight;
            if (rowY < _scrollPosition.y)
            {
                _scrollPosition.y = rowY;
            }
            else if (rowY + RowHeight > _scrollPosition.y + viewportHeight)
            {
                _scrollPosition.y = rowY + RowHeight - viewportHeight;
            }
        }

        private static bool TryGetSourceLocation(string stackTrace, out string path, out int line)
        {
            path = null;
            line = 0;

            if (string.IsNullOrEmpty(stackTrace)) return false;

            var match = StackLineRegex.Match(stackTrace);
            if (!match.Success) return false;

            path = match.Groups[1].Value;
            return int.TryParse(match.Groups[2].Value, out line);
        }

        private void HandleColumnResizing(Rect listArea)
        {
            Event e = Event.current;

            float baseScreenX = listArea.x;
            float timeRightEdgeX = baseScreenX + iconWidth + timeWidth;
            float callerRightEdgeX = timeRightEdgeX + callerWidth;

            Rect timeCursorRect = new Rect(timeRightEdgeX - SeparatorHitArea / 2, listArea.y, SeparatorHitArea, listArea.height);
            Rect callerCursorRect = new Rect(callerRightEdgeX - SeparatorHitArea / 2, listArea.y, SeparatorHitArea, listArea.height);

            EditorGUIUtility.AddCursorRect(timeCursorRect, MouseCursor.ResizeHorizontal);
            EditorGUIUtility.AddCursorRect(callerCursorRect, MouseCursor.ResizeHorizontal);

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (timeCursorRect.Contains(e.mousePosition))
                {
                    currentDrag = DragTarget.Time;
                    dragStartX = e.mousePosition.x;
                    dragStartWidth = timeWidth;
                    e.Use();
                }
                else if (callerCursorRect.Contains(e.mousePosition))
                {
                    currentDrag = DragTarget.Caller;
                    dragStartX = e.mousePosition.x;
                    dragStartWidth = callerWidth;
                    e.Use();
                }
            }

            if (e.type == EventType.MouseDrag && currentDrag != DragTarget.None)
            {
                float delta = e.mousePosition.x - dragStartX;

                if (currentDrag == DragTarget.Time)
                {
                    float maxWidth = Mathf.Max(MinColumnWidth, listArea.width - iconWidth - callerWidth - MinMessageWidth);
                    timeWidth = Mathf.Clamp(dragStartWidth + delta, MinColumnWidth, maxWidth);
                }
                else if (currentDrag == DragTarget.Caller)
                {
                    float maxWidth = Mathf.Max(MinColumnWidth, listArea.width - iconWidth - timeWidth - MinMessageWidth);
                    callerWidth = Mathf.Clamp(dragStartWidth + delta, MinColumnWidth, maxWidth);
                }

                e.Use();
                GUI.changed = true;
            }

            if (e.type == EventType.MouseUp)
            {
                currentDrag = DragTarget.None;
            }
        }

        private void DrawColumnSeparators(float startY, float totalHeight)
        {
            Color lineColor = new Color(0.3f, 0.3f, 0.3f, 1f);

            float currentX = iconWidth;
            EditorGUI.DrawRect(new Rect(currentX, startY, 1, totalHeight), lineColor);
            currentX += timeWidth;

            EditorGUI.DrawRect(new Rect(currentX, startY, 1, totalHeight), lineColor);
            currentX += callerWidth;

            EditorGUI.DrawRect(new Rect(currentX, startY, 1, totalHeight), lineColor);
        }
    }

    internal class ConsoleDetailView
    {
        private Vector2 _scrollPosition;

        public void Draw(Rect area, LogEntry selectedLog)
        {
            EditorGUI.DrawRect(new Rect(area.x, area.y - 1, area.width, 1), Color.gray);

            GUILayout.BeginArea(area);

            float innerWidth = area.width - 20f;
            string message = selectedLog.Message ?? string.Empty;
            string trace = selectedLog.StackTrace ?? string.Empty;

            float messageHeight = EditorStyles.wordWrappedLabel.CalcHeight(new GUIContent(message), innerWidth);
            float traceHeight = string.IsNullOrEmpty(trace)
                ? 0f
                : EditorStyles.wordWrappedLabel.CalcHeight(new GUIContent(trace), innerWidth);

            float spacing = traceHeight > 0 ? 10f : 0f;
            float contentHeight = messageHeight + spacing + traceHeight;

            Rect scrollRect = new Rect(0, 0, area.width, area.height);
            Rect contentRect = new Rect(0, 0, innerWidth, contentHeight);

            _scrollPosition = GUI.BeginScrollView(scrollRect, _scrollPosition, contentRect);

            var messageRect = new Rect(0, 0, innerWidth, messageHeight);
            EditorGUI.SelectableLabel(messageRect, message, EditorStyles.wordWrappedLabel);

            if (traceHeight > 0)
            {
                var traceRect = new Rect(0, messageHeight + spacing, innerWidth, traceHeight);
                EditorGUI.SelectableLabel(traceRect, trace, EditorStyles.wordWrappedLabel);
            }

            GUI.EndScrollView();
            GUILayout.EndArea();
        }
    }

    public class ConsoleWindow : EditorWindow
    {
        [MenuItem("Window/Custom Console")]
        public static void ShowWindow()
        {
            var window = GetWindow<ConsoleWindow>("Custom Console");
            window.minSize = new Vector2(500, 300);
        }

        private ConsoleStyles _styles;
        private ConsoleFilterState _filterState;
        private ConsoleToolbarView _toolbarView;
        private ConsoleLogListView _logListView;
        private ConsoleDetailView _detailView;

        private readonly List<LogEntry> _filteredLogs = new List<LogEntry>();
        private LogEntry[] _rawLogs;

        private int _lastBufferVersion = -1;
        private int _lastFilterHash;

        private int _lastObservedVersionForRepaint = -1;

        private void OnEnable()
        {
            _styles = new ConsoleStyles();
            _filterState = new ConsoleFilterState();
            _toolbarView = new ConsoleToolbarView();
            _logListView = new ConsoleLogListView();
            _detailView = new ConsoleDetailView();

            _lastBufferVersion = -1;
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
            var buffer = Console.Logger?.LogBuffer;
            if (buffer == null) return;

            if (buffer.Version != _lastObservedVersionForRepaint)
            {
                _lastObservedVersionForRepaint = buffer.Version;
                Repaint();
            }
        }

        private void OnGUI()
        {
            if (_styles.Log == null) _styles.Initialize();

            FetchAndFilterLogsIfNeeded();

            float toolbarHeight = 23f;
            bool hasSelection = _logListView.SelectedEntry.HasValue;
            float detailHeight = hasSelection ? (position.height - toolbarHeight) * 0.4f : 0f;
            float logListHeight = position.height - toolbarHeight - detailHeight;

            Rect toolbarRect = new Rect(0, 0, position.width, toolbarHeight);
            Rect logListRect = new Rect(0, toolbarHeight, position.width, logListHeight);
            Rect detailRect = new Rect(0, toolbarHeight + logListHeight, position.width, detailHeight);

            _toolbarView.Draw(_filterState, OnClearClicked);
            _logListView.Draw(logListRect, _filteredLogs, _filterState, _styles);

            if (_logListView.SelectedEntry.HasValue)
            {
                _detailView.Draw(detailRect, _logListView.SelectedEntry.Value);
            }
        }

        private void OnClearClicked()
        {
            Console.Logger?.LogBuffer?.Clear();
            _logListView.ClearSelection();
        }

        private void FetchAndFilterLogsIfNeeded()
        {
            var buffer = Console.Logger?.LogBuffer;
            if (buffer == null) return;

            int bufferVersion = buffer.Version;
            int filterHash = _filterState.GetStateHash();

            if (bufferVersion == _lastBufferVersion && filterHash == _lastFilterHash)
                return;

            _rawLogs = buffer.GetAllEntries();
            _filterState.ApplyFilters(_rawLogs, _filteredLogs);

            _lastBufferVersion = bufferVersion;
            _lastFilterHash = filterHash;

            _logListView.MarkDirty();
        }
    }
}

#endif