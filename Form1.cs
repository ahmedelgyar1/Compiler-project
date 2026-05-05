using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Compiler_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSource.Text = @"a = x;
b = y;
z = 0;

WHILE (b > 0)
{
    IF (b > 0) z = z + a;
    a = 2 * a;
    b = b / 2;
}

IF (n > 1)
{
    f = n * f;
    n = n - 1;
}";
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            string source = txtSource.Text;
            Scanner scanner = new Scanner(source);
            var tokens = scanner.Tokenize();

            // Bind to DataGridView
            dgvLexicalTable.DataSource = null;
            dgvLexicalTable.DataSource = scanner.LexTable;

            if (scanner.Errors.Count > 0)
            {
                txtOutput.ForeColor = Color.Red;
                txtOutput.Text = "Lexical Errors found:\r\n" + string.Join("\r\n", scanner.Errors);
            }
            else
            {
                txtOutput.ForeColor = Color.Black;
                txtOutput.Text = "Lexical analysis completed. 0 errors.";
            }
            
            tvParseTree.Nodes.Clear();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            string source = txtSource.Text;
            Scanner scanner = new Scanner(source);
            var tokens = scanner.Tokenize();

            // Update lexical table first
            dgvLexicalTable.DataSource = null;
            dgvLexicalTable.DataSource = scanner.LexTable;

            tvParseTree.Nodes.Clear();

            if (scanner.Errors.Count > 0)
            {
                txtOutput.ForeColor = Color.Red;
                txtOutput.Text = "Cannot parse due to lexical errors:\r\n" + string.Join("\r\n", scanner.Errors);
                return;
            }

            Parser parser = new Parser(tokens);
            ParseNode root = parser.Parse();

            if (parser.Success)
            {
                txtOutput.ForeColor = Color.Green;
                txtOutput.Text = "Parsing Successful!";
                if (root != null)
                {
                    PopulateTreeView(root, tvParseTree.Nodes);
                    tvParseTree.ExpandAll();
                }
            }
            else
            {
                txtOutput.ForeColor = Color.Red;
                txtOutput.Text = parser.ErrorMsg;
                if (root != null)
                {
                    PopulateTreeView(root, tvParseTree.Nodes);
                    tvParseTree.ExpandAll();
                }
            }
        }

        private void PopulateTreeView(ParseNode parseNode, TreeNodeCollection treeNodeCollection)
        {
            TreeNode treeNode = new TreeNode(parseNode.Label);
            treeNodeCollection.Add(treeNode);

            foreach (var child in parseNode.Children)
            {
                PopulateTreeView(child, treeNode.Nodes);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSource.Clear();
            txtOutput.Clear();
            dgvLexicalTable.DataSource = null;
            tvParseTree.Nodes.Clear();
        }
    }
}
