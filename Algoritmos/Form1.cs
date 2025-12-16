using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos
{
    public partial class Form1 : Form
    {
        private Button btnRun;
        private TextBox txtOutput;

        public Form1()
        {
            InitializeComponent(); // si usas diseñador
            Text = "Sorting Algorithms - WinForms";
            Width = 900;
            Height = 600;

            btnRun = new Button
            {
                Text = "Run All Sorts",
                Dock = DockStyle.Top,
                Height = 40
            };

            txtOutput = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical
            };

            btnRun.Click += (s, e) => RunAll();

            Controls.Add(txtOutput);
            Controls.Add(btnRun);
        }

        private void RunAll()
        {
            int[] data = { 29, 10, 14, 37, 13, 5, 22, 1 };
            txtOutput.Clear();
            SortingCaller.CallAll(data, txtOutput);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
