namespace Compiler_project
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtSource = new System.Windows.Forms.TextBox();
            this.btnScan = new System.Windows.Forms.Button();
            this.btnParse = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvLexicalTable = new System.Windows.Forms.DataGridView();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.tvParseTree = new System.Windows.Forms.TreeView();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.splitContainerRight = new System.Windows.Forms.SplitContainer();
            this.panelTopLeft = new System.Windows.Forms.Panel();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.labelSource = new System.Windows.Forms.Label();
            this.labelTokens = new System.Windows.Forms.Label();
            this.labelParse = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvLexicalTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRight)).BeginInit();
            this.splitContainerRight.Panel1.SuspendLayout();
            this.splitContainerRight.Panel2.SuspendLayout();
            this.splitContainerRight.SuspendLayout();
            this.panelTopLeft.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();

            // splitContainerMain
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 0);
            this.splitContainerMain.Name = "splitContainerMain";
            // Panel1
            this.splitContainerMain.Panel1.Controls.Add(this.panelTopLeft);
            this.splitContainerMain.Panel1.Controls.Add(this.panelButtons);
            this.splitContainerMain.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // Panel2
            this.splitContainerMain.Panel2.Controls.Add(this.splitContainerRight);
            this.splitContainerMain.Size = new System.Drawing.Size(1200, 700);
            this.splitContainerMain.SplitterDistance = 400;
            this.splitContainerMain.TabIndex = 0;

            // panelTopLeft
            this.panelTopLeft.Controls.Add(this.txtSource);
            this.panelTopLeft.Controls.Add(this.labelSource);
            this.panelTopLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTopLeft.Location = new System.Drawing.Point(10, 10);
            this.panelTopLeft.Name = "panelTopLeft";
            this.panelTopLeft.Size = new System.Drawing.Size(380, 630);
            this.panelTopLeft.TabIndex = 1;

            // labelSource
            this.labelSource.AutoSize = true;
            this.labelSource.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelSource.Location = new System.Drawing.Point(0, 0);
            this.labelSource.Name = "labelSource";
            this.labelSource.Size = new System.Drawing.Size(92, 19);
            this.labelSource.TabIndex = 1;
            this.labelSource.Text = "Source Code";

            // txtSource
            this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSource.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSource.Location = new System.Drawing.Point(0, 25);
            this.txtSource.Multiline = true;
            this.txtSource.Name = "txtSource";
            this.txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSource.Size = new System.Drawing.Size(380, 605);
            this.txtSource.TabIndex = 0;

            // panelButtons
            this.panelButtons.Controls.Add(this.btnScan);
            this.panelButtons.Controls.Add(this.btnParse);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(10, 640);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(380, 50);
            this.panelButtons.TabIndex = 0;

            // btnScan
            this.btnScan.Location = new System.Drawing.Point(0, 10);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(100, 40);
            this.btnScan.TabIndex = 0;
            this.btnScan.Text = "Scan";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);

            // btnParse
            this.btnParse.Location = new System.Drawing.Point(110, 10);
            this.btnParse.Name = "btnParse";
            this.btnParse.Size = new System.Drawing.Size(100, 40);
            this.btnParse.TabIndex = 1;
            this.btnParse.Text = "Parse";
            this.btnParse.UseVisualStyleBackColor = true;
            this.btnParse.Click += new System.EventHandler(this.btnParse_Click);

            // btnClear
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.Location = new System.Drawing.Point(280, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // splitContainerRight
            this.splitContainerRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerRight.Location = new System.Drawing.Point(0, 0);
            this.splitContainerRight.Name = "splitContainerRight";
            // Panel1
            this.splitContainerRight.Panel1.Controls.Add(this.dgvLexicalTable);
            this.splitContainerRight.Panel1.Controls.Add(this.labelTokens);
            this.splitContainerRight.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // Panel2
            this.splitContainerRight.Panel2.Controls.Add(this.tvParseTree);
            this.splitContainerRight.Panel2.Controls.Add(this.txtOutput);
            this.splitContainerRight.Panel2.Controls.Add(this.labelParse);
            this.splitContainerRight.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitContainerRight.Size = new System.Drawing.Size(796, 700);
            this.splitContainerRight.SplitterDistance = 400;
            this.splitContainerRight.TabIndex = 0;

            // labelTokens
            this.labelTokens.AutoSize = true;
            this.labelTokens.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTokens.Location = new System.Drawing.Point(10, 10);
            this.labelTokens.Name = "labelTokens";
            this.labelTokens.Size = new System.Drawing.Size(91, 19);
            this.labelTokens.TabIndex = 2;
            this.labelTokens.Text = "Lexical Table";

            // dgvLexicalTable
            this.dgvLexicalTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLexicalTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLexicalTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLexicalTable.Location = new System.Drawing.Point(10, 35);
            this.dgvLexicalTable.Name = "dgvLexicalTable";
            this.dgvLexicalTable.ReadOnly = true;
            this.dgvLexicalTable.RowHeadersVisible = false;
            this.dgvLexicalTable.RowTemplate.Height = 25;
            this.dgvLexicalTable.Size = new System.Drawing.Size(380, 655);
            this.dgvLexicalTable.TabIndex = 0;

            // labelParse
            this.labelParse.AutoSize = true;
            this.labelParse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelParse.Location = new System.Drawing.Point(10, 10);
            this.labelParse.Name = "labelParse";
            this.labelParse.Size = new System.Drawing.Size(125, 19);
            this.labelParse.TabIndex = 3;
            this.labelParse.Text = "Parse Tree Output";

            // txtOutput
            this.txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtOutput.Location = new System.Drawing.Point(10, 35);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(372, 80);
            this.txtOutput.TabIndex = 0;

            // tvParseTree
            this.tvParseTree.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tvParseTree.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tvParseTree.Location = new System.Drawing.Point(10, 125);
            this.tvParseTree.Name = "tvParseTree";
            this.tvParseTree.Size = new System.Drawing.Size(372, 565);
            this.tvParseTree.TabIndex = 1;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.splitContainerMain);
            this.Name = "Form1";
            this.Text = "Compiler Project 2026 - Scanner and Parser";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLexicalTable)).EndInit();
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.splitContainerRight.Panel1.ResumeLayout(false);
            this.splitContainerRight.Panel1.PerformLayout();
            this.splitContainerRight.Panel2.ResumeLayout(false);
            this.splitContainerRight.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerRight)).EndInit();
            this.splitContainerRight.ResumeLayout(false);
            this.panelTopLeft.ResumeLayout(false);
            this.panelTopLeft.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.Button btnParse;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvLexicalTable;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.TreeView tvParseTree;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.SplitContainer splitContainerRight;
        private System.Windows.Forms.Panel panelTopLeft;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Label labelSource;
        private System.Windows.Forms.Label labelTokens;
        private System.Windows.Forms.Label labelParse;
    }
}
