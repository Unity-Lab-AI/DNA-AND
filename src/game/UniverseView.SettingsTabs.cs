// DNA-AND · game · Settings in tabs: Screen (the panels, layouts, toolbar sets, stats, reset), Graphics, Controls (keys, edge pan,
// dragging) and Play (sound, milestone banners, online). Each row goes to the tab its label names; only the open tab's rows show,
// laid one under another from the top, and the panel is as tall as that tab needs.
using System;
using System.Collections.Generic;
using DnaAnd.Platform;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private static readonly string[] SettingsTabNames = { "Screen", "Graphics", "Controls", "Play", "Access" };
        private int _settingsTab;

        private static int TabOf(string label)
        {
            label = (label ?? "").TrimStart();
            if (label.StartsWith("Graphics")) return 1;
            if (label.StartsWith("Controls") || label.StartsWith("Edge pan") || label.StartsWith("Toolbar keys") || label.StartsWith("Press the key")) return 2;
            if (label.StartsWith("Accessibility")) return 4;
            if (label.StartsWith("Sound") || label.StartsWith("Milestone") || label.StartsWith("Online")) return 3;
            return 0;
        }

        private void SettingsTabs()
        {
            const float top = 34, row = 32, tabRow = 36;
            // the rows as they were laid: each base y (one row: a label and its - and + buttons) to its tab
            var rowsOf = new SortedDictionary<float, int>(); var lines = new List<KeyValuePair<GodLine, float>>();
            foreach (var w in _settings.Children)
            {
                var l = w as GodLine; if (l == null || l.Tag == "close") continue;
                lines.Add(new KeyValuePair<GodLine, float>(l, l.OffsetY));
                if (l.OffsetX < 20) { string t = ""; try { t = l.Source != null ? l.Source() : ""; } catch { } rowsOf[l.OffsetY] = TabOf(t); }
            }
            // each tab's rows in their first order, numbered down from under the tab bar
            var place = new Dictionary<float, float>(); var rows = new int[SettingsTabNames.Length];
            foreach (var kv in rowsOf) place[kv.Key] = top + tabRow + row * rows[kv.Value]++;
            var tabOfLine = new Dictionary<GodLine, int>();
            foreach (var kv in lines)
            {
                int tab; if (!rowsOf.TryGetValue(kv.Value, out tab)) tab = 0;
                tabOfLine[kv.Key] = tab; float y; if (place.TryGetValue(kv.Value, out y)) kv.Key.Rebase(y);
            }
            // the tab bar
            float tw = 424f / SettingsTabNames.Length;
            for (int t = 0; t < SettingsTabNames.Length; t++)
            {
                int tt = t;
                var b = _settings.Add(new GodLine { Id = "settings.tab." + SettingsTabNames[t].ToLowerInvariant(), Source = () => SettingsTabNames[tt], OffsetX = 8 + tt * tw, OffsetY = top, Width = tw - 4, SizePx = 17 });
                b.Clicked = w => _settingsTab = tt;
                var lit = b; Ui.Add(new GodTicker { Tick = () => lit.Lit = _settingsTab == tt });
            }
            int shown = -1;
            Ui.Add(new GodTicker { Tick = () =>
            {
                if (shown == _settingsTab) return; shown = _settingsTab;
                foreach (var kv in tabOfLine) kv.Key.Visible = kv.Value == _settingsTab;
                _settings.Height = _settings.BaseH = top + tabRow + row * Math.Max(1, rows[_settingsTab]) + 12;   // (its base height: the panel scales it)
            } });
        }
    }
}
