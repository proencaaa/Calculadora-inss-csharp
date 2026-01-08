namespace inss
{
    public partial class Form1 : Form
    {
        double inss;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // INSS
            decimal Sb = Convert.ToDecimal(txtValor.Text) * Convert.ToDecimal(txtHora.Text);
            lblSB.Text = Sb.ToString("C");

            decimal inssCalculado = 0;
            if (Sb <= 1518.00m)
                inssCalculado = Sb * 0.075m;
            else if (Sb > 1518.00m && Sb <= 2793.88m)
                inssCalculado = (Sb * 0.09m) - 22.77m;
            else if (Sb > 2793.88m && Sb <= 4190.83m)
                inssCalculado = (Sb * 0.12m) - 106.60m;
            else if (Sb > 4190.83m && Sb <= 8157.41m)
                inssCalculado = (Sb * 0.14m) - 190.42m;
            else
                inssCalculado = 951.63m;

            lblRI.Text = inssCalculado.ToString("C");

            // IRRF
            decimal Dp = Convert.ToDecimal(txtDepe.Text); 
            decimal baseCalculoIRRF = Sb - inssCalculado - (189.59m * Dp);
            decimal irrf = 0;

            if (baseCalculoIRRF <= 2259.20m)
                irrf = 0;
            else if (baseCalculoIRRF > 2259.20m && baseCalculoIRRF <= 2828.65m)
                irrf = (baseCalculoIRRF * 0.075m) - 169.44m;
            else if (baseCalculoIRRF > 2828.65m && baseCalculoIRRF <= 3751.05m)
                irrf = (baseCalculoIRRF * 0.15m) - 381.44m;
            else if (baseCalculoIRRF > 3751.05m && baseCalculoIRRF <= 4664.68m)
                irrf = (baseCalculoIRRF * 0.225m) - 662.77m;
            else
                irrf = (baseCalculoIRRF * 0.275m) - 896.00m;

            lblRR.Text = irrf.ToString("C");


            decimal salarioLiquido = Sb - inssCalculado - irrf;
            lblRliq.Text = salarioLiquido.ToString("C");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblSB.Text = null;
            lblRI.Text = null;
            lblRR.Text = null;
            txtDepe.Clear();
            txtHora.Clear();
            txtNome.Clear();
            txtValor.Clear();
        }
    }
}
