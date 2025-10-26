using System.Diagnostics.Eventing.Reader;

namespace SequenciaFibonacci
{
    public partial class frmSequenciaFibonacci : Form
    {
        public frmSequenciaFibonacci()
        {
            InitializeComponent();
            txtValorSequencia.KeyPress += SomenteNumeros_KeyPress;
        }

        private void SomenteNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnVerSequencia_Click(object sender, EventArgs e)
        {
            try
            {
                listSequenciaFibonacci.Items.Clear();

                int PrimeiroNumero = 0;
                int SegundoNumero = 1;
                int Soma = 0;

                if (int.TryParse(txtValorSequencia.Text, out int contador) && contador > 0)
                {
                    listSequenciaFibonacci.Items.Add(PrimeiroNumero);
                    listSequenciaFibonacci.Items.Add(SegundoNumero);

                    for (int i = 2; i < contador; i++)
                    {
                        Soma = PrimeiroNumero + SegundoNumero;

                        PrimeiroNumero = SegundoNumero;

                        SegundoNumero = Soma;

                        listSequenciaFibonacci.Items.Add(Soma);
                    }

                }
                else
                {
                    MessageBox.Show("Digite Números de Sequência maior que '0'", "Erro de Valor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Digite apenas números válidos", "Erro De Digitação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimparTela_Click(object sender, EventArgs e)
        {
            txtValorSequencia.Clear();
            listSequenciaFibonacci.Items.Clear();
        }
    }
}
