using Forms_Novo.Data_Set;
using Forms_Novo.Data_Set.DataSet_AgendaTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms_Novo.Formulários
{
    public partial class form_Cons_Pessoas : Form
    {
        public form_Cons_Pessoas()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pessoaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.pessoaBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet_Agenda);

        }

        private void form_Cons_Pessoas_Load(object sender, EventArgs e)
        {
            // TODO: esta linha de código carrega dados na tabela 'dataSet_Agenda.Pessoa'. Você pode movê-la ou removê-la conforme necessário.
            this.pessoaTableAdapter.Fill(this.dataSet_Agenda.Pessoa);

        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Filtrar()
        {
            string campo = comboBox2.Text;
            string filtro = comboBox1.Text;
            string valor = textBoxValor.Text;

            string sql = "SELECT * FROM Pessoa";

            SqlCommand cmd = new SqlCommand();

            if(filtro != "Todos")
            {
                sql += " WHERE ";
            }

            if (filtro == "Igual")
            {
                sql += campo + " = @valor";
                cmd.Parameters.AddWithValue("@valor", valor);
            }
            else if (filtro == "Que começa com")
            {
                sql += campo + " LIKE @valor";
                cmd.Parameters.AddWithValue("@valor", valor + "%");
            }
            else if (filtro == "Que termina com")
            {
                sql += campo + " LIKE @valor";
                cmd.Parameters.AddWithValue("@valor", "%" + valor);
            }
            else if (filtro == "Que contém")
            {
                sql += campo + " LIKE @valor";
                cmd.Parameters.AddWithValue("@valor", "%" + valor + "%");
            }

            cmd.CommandText = sql;
            cmd.Connection = pessoaTableAdapter.Connection;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            dataSet_Agenda.Pessoa.Clear();

            da.Fill(dataSet_Agenda.Pessoa);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
