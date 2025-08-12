using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temaki_s
{
    public partial class FrmCadastro : Form
    {
        public FrmCadastro()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = txbNome.Text;
            string raca = txbRaca.Text;
            string idade = txbIdade.Text;
            string dono = txbDono.Text;
            string data = txbData.Text;
            MessageBox.Show("Nome: " + nome + "\nRaça: " + raca + "\nIdade: " + idade + "\nDono: " + dono + "\nData: " + data);
            FrmCalendario frmCalendario = new FrmCalendario();
            this.Visible = false;
            frmCalendario.ShowDialog();
            this.Visible = true;
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }
    }
}
