using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Primeiro_projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void clique_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Acesso Negado!!!", "Erro!", MessageBoxButtons.OKCancel, MessageBoxIcon.Stop);
        }
    }
}
