using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using XstitchXcelLib;
using XstitchXcelLib.DataClasses;
using XstitchXcelLib.Tools;

namespace XstitchXcelWinFormsLib.Panels
{
    public partial class StatsPanel : _ToolControlsBase
    {
        private const string SUBMIT_BUTTON_TEXT = "Generate Stats";
        private const string INSTRUCTIONS = null;

        private Pattern statsPattern;
        private string contextMenuHex;

        public StatsPanel() : base(new(INSTRUCTIONS, SUBMIT_BUTTON_TEXT))
        {
            InitializeComponent();

            statsCountNum.Value = 14;
            statsUnitCb.SelectedIndex = 0;

            var replaceColorMenuItem = new ToolStripMenuItem("Replace Color: Old color");
            replaceColorMenuItem.Click += replaceColorMenuItem_Click;

            var statsContextMenu = new ContextMenuStrip();
            statsContextMenu.Items.Add(replaceColorMenuItem);
            statsContextMenu.Opening += statsContextMenu_Opening;
            statsDgv.ContextMenuStrip = statsContextMenu;
            statsDgv.CellMouseDown += statsDgv_CellMouseDown;

            updateStatsOut();
        }

        public override bool ShowSuccessDialog => false;

        public override void Run(CancellationToken cancellationToken) => statsPattern = MasterForm.GetPattern();
        public override void OnSuccess()
        {
            var reporter = new StatsReporter(statsPattern);
            var results = reporter.StitchStatsReport();

            statsDgv.Rows.Clear();
            foreach (var x in results)
            {
                var row = new DataGridViewRow();
                row.Cells.Add(new DataGridViewTextBoxCell { Value = $"{x.Count}" });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = $"{x.MinSkeins:F1}" });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = $"{x.MaxSkeins:F1}" });

                row.Cells.Add(new DataGridViewTextBoxCell
                {
                    Value = $"{x.Hex}",
                    Style = new DataGridViewCellStyle
                    {
                        BackColor = x.Color,
                        ForeColor = x.Color.GetContrastColor()
                    }
                });

                row.Cells.Add(new DataGridViewTextBoxCell { Value = $"{x.DmcNumber}" });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = $"{x.DmcName}" });
                statsDgv.Rows.Add(row);
            }

            updateStatsOut();
        }
        public override void OnFailure() => statsPattern = null;

        private void statsDgv_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
            {
                contextMenuHex = null;
                return;
            }

            statsDgv.CurrentCell = statsDgv.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
            contextMenuHex = statsDgv.Rows[e.RowIndex].Cells[hex.Index].Value?.ToString();
        }

        private void statsContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
            => e.Cancel = string.IsNullOrWhiteSpace(contextMenuHex);

        private void replaceColorMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(contextMenuHex))
                MasterForm.SelectReplaceOldColor(contextMenuHex);
        }

        private void updateStatsOut(object sender = null, EventArgs e = null)
        {
            var hasData = statsPattern is not null && statsDgv.RowCount > 0;

            var ct = Convert.ToDouble(statsCountNum.Value);

            var isValid = hasData && ct > 0;

            statsOutTb.Visible = isValid;

            if (!isValid)
                return;

            var sprite = statsPattern.Sprite;
            var heightInInches = sprite.Size.Height / ct;
            var widthInInches = sprite.Size.Width / ct;
            var unit = ((string)statsUnitCb.SelectedItem).ToLower().Trim();

            var tuple = unit switch
            {
                "inches" => (1, "inches"),
                "cm" => (2.54, "cm"),
                _ => throw new Exception()
            };
            (var multiplier, var abbrev) = tuple;

            statsOutTb.Text = $"{sprite.Pixels.Count:n0} stitches  {heightInInches * multiplier:F2}h x {widthInInches * multiplier:F2}w {abbrev}";
        }
    }
}
