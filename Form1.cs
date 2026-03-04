using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conversor_de_moedas
{
    public partial class frm2 : Form
    {
        float valorReal; 
        double resultado;
        public frm2()
        {
            InitializeComponent();
        }

        private void txtvalor1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtvalor2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pctimage1_Click(object sender, EventArgs e)
        {
            //Saber o valor em R$
            valorReal = float.Parse(txtvalor1.Text);
            //Saber o valor em Dólar = R$ 5,27 $1 = R$5,27 REGRA DE TRÊS

            //Converter de real para dólar
            resultado = valorReal / 5.27;
            //mostrar resultado na label resultado
            txtvalor2.Text = resultado.ToString("F2");
        }
    }
}
