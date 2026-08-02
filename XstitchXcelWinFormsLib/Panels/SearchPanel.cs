using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using XstitchXcelLib;

namespace XstitchXcelWinFormsLib.Panels
{
    public partial class SearchPanel : _ToolControlsBase
    {
        private const string SUBMIT_BUTTON_TEXT = "Search";
        private const string INSTRUCTIONS = null;

        private readonly DmcColorProcessor dmcColorProcessor = new();
        private readonly DataTable resultsTable = new();
        private string contextMenuHex;

        public SearchPanel() : base(new(INSTRUCTIONS, SUBMIT_BUTTON_TEXT))
        {
            InitializeComponent();

            resultsTable.Columns.Add("Hex", typeof(string));
            resultsTable.Columns.Add("DmcNumber", typeof(string));
            resultsTable.Columns.Add("DmcName", typeof(string));

            searchDgv.AutoGenerateColumns = false;
            hex.DataPropertyName = "Hex";
            dmcNumber.DataPropertyName = "DmcNumber";
            dmcName.DataPropertyName = "DmcName";
            searchDgv.DataSource = resultsTable;

            searchDgv.CellFormatting += searchDgv_CellFormatting;

            var replaceColorMenuItem = new ToolStripMenuItem("Replace Color: New color");
            replaceColorMenuItem.Click += replaceColorMenuItem_Click;

            var searchContextMenu = new ContextMenuStrip();
            searchContextMenu.Items.Add(replaceColorMenuItem);
            searchContextMenu.Opening += searchContextMenu_Opening;
            searchDgv.ContextMenuStrip = searchContextMenu;
            searchDgv.CellMouseDown += searchDgv_CellMouseDown;

            searchTb.TextChanged += (_, _) => PerformSearch();
            hexCb.CheckedChanged += (_, _) => PerformSearch();
            dmcNumberCb.CheckedChanged += (_, _) => PerformSearch();
            dmcNameCb.CheckedChanged += (_, _) => PerformSearch();
            resultLimitNud.ValueChanged += (_, _) => PerformSearch();

            PerformSearch();
        }

        public override bool UseGlobalExcelFile => false;

        protected override Task OnSubmitAsync()
        {
            PerformSearch();
            return Task.CompletedTask;
        }

        private void PerformSearch()
        {
            var anyField = hexCb.Checked || dmcNumberCb.Checked || dmcNameCb.Checked;
            button1.Enabled = anyField;

            resultsTable.DefaultView.Sort = string.Empty;
            resultsTable.Rows.Clear();

            if (!anyField)
                return;

            var results = dmcColorProcessor.Search(
                searchTb.Text,
                hexCb.Checked,
                dmcNumberCb.Checked,
                dmcNameCb.Checked,
                (int)resultLimitNud.Value);

            foreach (var c in results)
                resultsTable.Rows.Add(c.Color.ToHex(), c.DmcNumber, c.Name);
        }

        private void searchDgv_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
            {
                contextMenuHex = null;
                return;
            }

            searchDgv.CurrentCell = searchDgv.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
            contextMenuHex = searchDgv.Rows[e.RowIndex].Cells[hex.Index].Value?.ToString();
        }

        private void searchContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
            => e.Cancel = string.IsNullOrWhiteSpace(contextMenuHex);

        private void replaceColorMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(contextMenuHex))
                MasterForm.SelectReplaceNewColor(contextMenuHex);
        }

        private void searchDgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != hex.Index || e.Value is not string hexValue || string.IsNullOrEmpty(hexValue))
                return;

            if (hexValue.Length != 6
                || !int.TryParse(hexValue[..2], System.Globalization.NumberStyles.HexNumber, null, out var r)
                || !int.TryParse(hexValue[2..4], System.Globalization.NumberStyles.HexNumber, null, out var g)
                || !int.TryParse(hexValue[4..6], System.Globalization.NumberStyles.HexNumber, null, out var b))
                return;

            var color = Color.FromArgb(r, g, b);
            e.CellStyle.BackColor = color;
            e.CellStyle.ForeColor = color.GetContrastColor();
            e.CellStyle.SelectionBackColor = color;
            e.CellStyle.SelectionForeColor = color.GetContrastColor();
        }
    }
}
