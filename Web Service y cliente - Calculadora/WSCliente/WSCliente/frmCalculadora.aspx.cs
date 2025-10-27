using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WSCliente.WSOperaciones;

namespace WSCliente
{
    public partial class frmCalculadora : System.Web.UI.Page
    {
        OperacionesSoapClient operaciones = new OperacionesSoapClient(); 
        int a, b, c;

        public void Conversion()
        {
            a = Convert.ToInt32(txtPrimerNumero.Text);
            b = Convert.ToInt32(txtSegundoNumero.Text);
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSumar_Click(object sender, EventArgs e)
        {
            Conversion();
            c = operaciones.Sumar(a, b);
            EtiquetaResultado.Text = c.ToString();
        }

        protected void btnRestar_Click(object sender, EventArgs e)
        {
            Conversion();
            c = operaciones.Restar(a, b);
            EtiquetaResultado.Text = c.ToString();
        }

        protected void btnMultiplicar_Click(object sender, EventArgs e)
        {
            Conversion();
            c = operaciones.Multiplicar(a, b);
            EtiquetaResultado.Text = c.ToString();
        }

        protected void btnDividir_Click(object sender, EventArgs e)
        {
            Conversion();
            c = operaciones.Dividir(a, b);
            EtiquetaResultado.Text = c.ToString();
        }
    }
}