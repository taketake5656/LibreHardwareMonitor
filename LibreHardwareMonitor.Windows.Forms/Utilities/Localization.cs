// This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
// If a copy of the MPL was not distributed with this file, You can obtain one at http://mozilla.org/MPL/2.0/.
// Copyright (C) LibreHardwareMonitor and Contributors.
// All Rights Reserved.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;

namespace LibreHardwareMonitor.Windows.Forms.Utilities;

/// <summary>
/// UI language selected in Options > Language.
/// </summary>
public enum UILanguage
{
    Auto = 0,
    English = 1,
    Japanese = 2
}

/// <summary>
/// Minimal UI localization. The English UI text is used as the key, and translations are read from
/// an embedded JSON file (Resources/Languages/&lt;Language&gt;.json). Texts without a translation are
/// shown in English, so new upstream strings never break the UI.
/// </summary>
public static class Localization
{
    public const string SettingName = "language";

    private static readonly Dictionary<string, string> _translations = new();
    private static readonly Dictionary<string, string> _originals = new();

    public static UILanguage Selected { get; private set; } = UILanguage.Auto;

    public static bool IsTranslated => _translations.Count > 0;

    /// <summary>
    /// Loads the language selected in the settings. Must be called before any UI text is translated.
    /// The language is not switched at runtime; a change takes effect after restarting.
    /// </summary>
    public static void Initialize(PersistentSettings settings)
    {
        int value = settings.GetValue(SettingName, (int)UILanguage.Auto);
        Selected = Enum.IsDefined(typeof(UILanguage), value) ? (UILanguage)value : UILanguage.Auto;

        UILanguage effective = Selected;
        if (effective == UILanguage.Auto)
            effective = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja" ? UILanguage.Japanese : UILanguage.English;

        _translations.Clear();
        _originals.Clear();

        if (effective == UILanguage.English)
            return;

        try
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string suffix = $".Resources.Languages.{effective}.json";
            string resourceName = Array.Find(assembly.GetManifestResourceNames(), name => name.EndsWith(suffix, StringComparison.Ordinal));
            if (resourceName == null)
                return;

            using Stream stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                return;

            using StreamReader reader = new(stream);
            Dictionary<string, string> table = JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd());
            if (table == null)
                return;

            foreach (KeyValuePair<string, string> entry in table)
            {
                if (string.IsNullOrEmpty(entry.Value))
                    continue;

                string key = Normalize(entry.Key);
                _translations[key] = entry.Value;
                _originals[entry.Value] = entry.Key;
            }
        }
        catch (Exception)
        {
            // A broken translation file must never prevent the application from starting.
            _translations.Clear();
            _originals.Clear();
        }
    }

    /// <summary>
    /// Returns the translation of an English UI text, or the text itself if there is none.
    /// </summary>
    public static string T(string text)
    {
        if (string.IsNullOrEmpty(text) || _translations.Count == 0)
            return text;

        return _translations.TryGetValue(Normalize(text), out string translated) ? translated : text;
    }

    /// <summary>
    /// Returns the translated composite format string (for <see cref="string.Format(string, object[])" />).
    /// </summary>
    public static string F(string format, params object[] args)
    {
        return string.Format(T(format), args);
    }

    /// <summary>
    /// Returns the original English text of a translated text (e.g. to keep settings keys stable).
    /// </summary>
    public static string ToEnglish(string text)
    {
        return text != null && _originals.TryGetValue(text, out string original) ? original : text;
    }

    /// <summary>
    /// Translates the text and tool tips of menu items, recursively.
    /// </summary>
    public static void Apply(ToolStripItemCollection items)
    {
        if (items == null || _translations.Count == 0)
            return;

        foreach (ToolStripItem item in items)
        {
            item.Text = T(item.Text);
            item.ToolTipText = T(item.ToolTipText);

            if (item is ToolStripDropDownItem dropDownItem && dropDownItem.HasDropDownItems)
                Apply(dropDownItem.DropDownItems);
        }
    }

    /// <summary>
    /// Translates a control, its children, menus and context menus, recursively.
    /// </summary>
    public static void Apply(Control control)
    {
        if (control == null || _translations.Count == 0)
            return;

        // Text boxes and similar controls contain user data, not UI text.
        if (control is not TextBoxBase and not ComboBox and not NumericUpDown)
            control.Text = T(control.Text);

        if (control is ToolStrip toolStrip)
            Apply(toolStrip.Items);

        if (control is DataGridView dataGridView)
        {
            foreach (DataGridViewColumn column in dataGridView.Columns)
                column.HeaderText = T(column.HeaderText);
        }

        if (control.ContextMenuStrip != null)
            Apply(control.ContextMenuStrip.Items);

        foreach (Control child in control.Controls)
            Apply(child);
    }

    private static string Normalize(string text)
    {
        return text.Replace("\r\n", "\n");
    }
}
