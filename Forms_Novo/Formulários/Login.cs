using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms_Novo.Formulários
{
    public partial class Login : Form
    {
        private int erros = 0;
        public Login()
        {
            InitializeComponent();
        }

      
        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void textBoxUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (textBoxUsuario.Text == "") //se estiver vazio o programa para --> 'DIGITE USUARIO!'
            {
                MessageBox.Show("Digite o usuário!");
                textBoxUsuario.Focus();
                // usado para tentar dar foco de entrada (input focus) a um controle, ou seja,
                // fazer com que ele seja o elemento ativo que recebe a digitação do teclado ou interações diretas.
                return;
            }

            if (textBoxSenha.Text == "")
            {
                MessageBox.Show("Digite a senha!");
                textBoxSenha.Focus();
                return;
            }

            bool autenticado = true;

            if (autenticado == true)
            {
                form_Menu menu = new form_Menu();
                menu.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorreto!");

                erros++;

                if (erros == 3)
                {
                    MessageBox.Show("Número de tentativas esgotado!");
                    this.Close();
                }
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }
    }
}
