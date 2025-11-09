using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculatorapplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Link button click events programmatically
            btnAdd.Click += btnAdd_Click;
            btnSubtract.Click += btnSubtract_Click;
            btnMultiply.Click += btnMultiply_Click;
            btnDivide.Click += btnDivide_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Safe number parsing
        private bool TryGetNumbers(out double n1, out double n2)
        {
            n1 = n2 = 0;

            bool isValidN1 = double.TryParse(efn1.Text, out n1);
            bool isValidN2 = double.TryParse(esn2.Text, out n2);

            if (!isValidN1 || !isValidN2)
            {
                txtNumresult.Text = "Please enter valid numbers";
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double n1, out double n2))
                txtNumresult.Text = (n1 + n2).ToString(); ;
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double n1, out double n2))
                txtNumresult.Text = (n1 - n2).ToString(); ;
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double n1, out double n2))
                txtNumresult.Text = (n1 * n2).ToString(); ;
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double n1, out double n2))
            {
                if (n2 == 0)
                    txtNumresult.Text = "Cannot divide by zero";
                else
                    txtNumresult.Text = (n1 / n2).ToString();
            }
        }
    }
}