using KeePass.Plugins;
using KeePass.Util;
using KeePassLib;
using KeePassLib.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SimplePlugin
{
    public sealed class SimplePluginExt : Plugin
    {
        private IPluginHost m_host = null;

        public override bool Initialize(IPluginHost host)
        {
            if (host == null) return false;
            m_host = host;
            return true;
        }

        public override void Terminate() { }

        public override ToolStripMenuItem GetMenuItem(PluginMenuType t)
        {
            if (t == PluginMenuType.Entry)
            {
                ToolStripMenuItem tsmi = new ToolStripMenuItem();
                tsmi.Text = "BatchCopy";
                tsmi.Click += this.OnBatchCopyClick;
                return tsmi;
            }
            return null;
        }

        private void OnBatchCopyClick(object sender, EventArgs e)
        {
            var selectedEntries = m_host.MainWindow.GetSelectedEntries();
            if (selectedEntries == null || selectedEntries.Count() == 0) // 已修正
            {
                MessageService.ShowWarning("Please select at least one entry.");
                return;
            }

            var fieldHasValue = new Dictionary<string, bool>();
            foreach (var entry in selectedEntries)
            {
                foreach (var kv in entry.Strings)
                {
                    string key = kv.Key;
                    string value = entry.Strings.ReadSafe(key);
                    if (!string.IsNullOrEmpty(value))
                        fieldHasValue[key] = true;
                    else if (!fieldHasValue.ContainsKey(key))
                        fieldHasValue[key] = false;
                }
            }

            var fieldsToCopy = fieldHasValue
                .Where(kvp => kvp.Value)
                .Select(kvp => kvp.Key)
                .OrderBy(f => f)
                .ToArray();

            if (fieldsToCopy.Length == 0)
            {
                MessageService.ShowWarning("No non-empty fields found.");
                return;
            }

            List<string> resultLines = new List<string>();

            List<string> headerValues = new List<string>();
            foreach (string fieldName in fieldsToCopy)
            {
                headerValues.Add($"{fieldName}");
            }
            resultLines.Add(string.Join("\t", headerValues));
            // =====================================

            foreach (var entry in selectedEntries)
            {
                List<string> fieldValues = new List<string>();
                foreach (string fieldName in fieldsToCopy)
                {
                    string value = entry.Strings.ReadSafe(fieldName);

                    if (!string.IsNullOrEmpty(value))
                    {
                        value = value.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
                    }

                    fieldValues.Add($"{value}");
                }
                resultLines.Add(string.Join("\t", fieldValues));
            }

            string finalText = string.Join(Environment.NewLine, resultLines);
            ClipboardUtil.Copy(finalText, true, false, null, null, IntPtr.Zero);
            MessageService.ShowInfo($"Copied {selectedEntries.Count()} entries with {fieldsToCopy.Length} fields.");
        }
    }
}
