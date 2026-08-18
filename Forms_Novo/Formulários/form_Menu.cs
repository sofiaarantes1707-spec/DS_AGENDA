using Forms_Novo.Formulários;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms_Novo
{
    public partial class form_Menu : Form
    {
        public form_Menu()
        {
            InitializeComponent();
        }

        private void cadastrosdePessoasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            form_Cad_Pessoas objCadPessoas = new form_Cad_Pessoas();
            objCadPessoas.MdiParent = this;
            objCadPessoas.Show();
        }

        private void cadastrosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            form_Cons_Pessoas objConsPessoas = new form_Cons_Pessoas();
            objConsPessoas.MdiParent = this;
            objConsPessoas.Show();
        }
    }
}
