namespace XstitchXcelWinFormsLib.Panels
{
    partial class SearchPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.searchDgv = new System.Windows.Forms.DataGridView();
            this.hex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dmcNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dmcName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.searchLbl = new System.Windows.Forms.Label();
            this.searchTb = new System.Windows.Forms.TextBox();
            this.hexCb = new System.Windows.Forms.CheckBox();
            this.dmcNumberCb = new System.Windows.Forms.CheckBox();
            this.dmcNameCb = new System.Windows.Forms.CheckBox();
            this.resultLimitLbl = new System.Windows.Forms.Label();
            this.resultLimitNud = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.searchDgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.resultLimitNud)).BeginInit();
            this.SuspendLayout();
            // 
            // searchDgv
            // 
            this.searchDgv.AllowUserToAddRows = false;
            this.searchDgv.AllowUserToDeleteRows = false;
            this.searchDgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.searchDgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.hex,
            this.dmcNumber,
            this.dmcName});
            this.searchDgv.EnableHeadersVisualStyles = false;
            this.searchDgv.Location = new System.Drawing.Point(3, 3);
            this.searchDgv.Name = "searchDgv";
            this.searchDgv.ReadOnly = true;
            this.searchDgv.RowHeadersVisible = false;
            this.searchDgv.RowTemplate.Height = 25;
            this.searchDgv.Size = new System.Drawing.Size(748, 265);
            this.searchDgv.TabIndex = 5;
            // 
            // hex
            // 
            this.hex.HeaderText = "Hex #";
            this.hex.Name = "hex";
            this.hex.ReadOnly = true;
            this.hex.Width = 100;
            // 
            // dmcNumber
            // 
            this.dmcNumber.HeaderText = "DMC #";
            this.dmcNumber.Name = "dmcNumber";
            this.dmcNumber.ReadOnly = true;
            this.dmcNumber.Width = 100;
            // 
            // dmcName
            // 
            this.dmcName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dmcName.HeaderText = "DMC name";
            this.dmcName.Name = "dmcName";
            this.dmcName.ReadOnly = true;
            // 
            // searchLbl
            // 
            this.searchLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.searchLbl.AutoSize = true;
            this.searchLbl.Location = new System.Drawing.Point(3, 278);
            this.searchLbl.Name = "searchLbl";
            this.searchLbl.Size = new System.Drawing.Size(45, 15);
            this.searchLbl.TabIndex = 6;
            this.searchLbl.Text = "Search:";
            // 
            // searchTb
            // 
            this.searchTb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTb.Location = new System.Drawing.Point(54, 275);
            this.searchTb.Name = "searchTb";
            this.searchTb.Size = new System.Drawing.Size(697, 23);
            this.searchTb.TabIndex = 7;
            // 
            // hexCb
            // 
            this.hexCb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.hexCb.AutoSize = true;
            this.hexCb.Checked = true;
            this.hexCb.CheckState = System.Windows.Forms.CheckState.Checked;
            this.hexCb.Location = new System.Drawing.Point(3, 304);
            this.hexCb.Name = "hexCb";
            this.hexCb.Size = new System.Drawing.Size(60, 19);
            this.hexCb.TabIndex = 8;
            this.hexCb.Text = "Hex #";
            this.hexCb.UseVisualStyleBackColor = true;
            // 
            // dmcNumberCb
            // 
            this.dmcNumberCb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dmcNumberCb.AutoSize = true;
            this.dmcNumberCb.Checked = true;
            this.dmcNumberCb.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dmcNumberCb.Location = new System.Drawing.Point(69, 304);
            this.dmcNumberCb.Name = "dmcNumberCb";
            this.dmcNumberCb.Size = new System.Drawing.Size(65, 19);
            this.dmcNumberCb.TabIndex = 9;
            this.dmcNumberCb.Text = "DMC #";
            this.dmcNumberCb.UseVisualStyleBackColor = true;
            // 
            // dmcNameCb
            // 
            this.dmcNameCb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dmcNameCb.AutoSize = true;
            this.dmcNameCb.Checked = true;
            this.dmcNameCb.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dmcNameCb.Location = new System.Drawing.Point(140, 304);
            this.dmcNameCb.Name = "dmcNameCb";
            this.dmcNameCb.Size = new System.Drawing.Size(87, 19);
            this.dmcNameCb.TabIndex = 10;
            this.dmcNameCb.Text = "DMC name";
            this.dmcNameCb.UseVisualStyleBackColor = true;
            // 
            // resultLimitLbl
            // 
            this.resultLimitLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.resultLimitLbl.AutoSize = true;
            this.resultLimitLbl.Location = new System.Drawing.Point(233, 305);
            this.resultLimitLbl.Name = "resultLimitLbl";
            this.resultLimitLbl.Size = new System.Drawing.Size(72, 15);
            this.resultLimitLbl.TabIndex = 11;
            this.resultLimitLbl.Text = "Result limit:";
            // 
            // resultLimitNud
            // 
            this.resultLimitNud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.resultLimitNud.Location = new System.Drawing.Point(311, 303);
            this.resultLimitNud.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.resultLimitNud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.resultLimitNud.Name = "resultLimitNud";
            this.resultLimitNud.Size = new System.Drawing.Size(60, 23);
            this.resultLimitNud.TabIndex = 12;
            this.resultLimitNud.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // SearchPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.resultLimitNud);
            this.Controls.Add(this.resultLimitLbl);
            this.Controls.Add(this.dmcNameCb);
            this.Controls.Add(this.dmcNumberCb);
            this.Controls.Add(this.hexCb);
            this.Controls.Add(this.searchTb);
            this.Controls.Add(this.searchLbl);
            this.Controls.Add(this.searchDgv);
            this.Name = "SearchPanel";
            this.Controls.SetChildIndex(this.searchDgv, 0);
            this.Controls.SetChildIndex(this.searchLbl, 0);
            this.Controls.SetChildIndex(this.searchTb, 0);
            this.Controls.SetChildIndex(this.hexCb, 0);
            this.Controls.SetChildIndex(this.dmcNumberCb, 0);
            this.Controls.SetChildIndex(this.dmcNameCb, 0);
            this.Controls.SetChildIndex(this.resultLimitLbl, 0);
            this.Controls.SetChildIndex(this.resultLimitNud, 0);
            ((System.ComponentModel.ISupportInitialize)(this.searchDgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.resultLimitNud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView searchDgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn hex;
        private System.Windows.Forms.DataGridViewTextBoxColumn dmcNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn dmcName;
        private System.Windows.Forms.Label searchLbl;
        private System.Windows.Forms.TextBox searchTb;
        private System.Windows.Forms.CheckBox hexCb;
        private System.Windows.Forms.CheckBox dmcNumberCb;
        private System.Windows.Forms.CheckBox dmcNameCb;
        private System.Windows.Forms.Label resultLimitLbl;
        private System.Windows.Forms.NumericUpDown resultLimitNud;
    }
}
