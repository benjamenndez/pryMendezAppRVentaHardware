namespace pryMendezAppRVentaHardware
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto Registrado");
        }

       
        

        private void cmbProducto_TextChanged(object sender, EventArgs e)
        {
            if (cmbProducto.Text != "")
            {
                nudCantidad1.Enabled = true;
            }
            else
            {
                nudCantidad1.Enabled = false;
            }

        }

        private void mtbPrecioUnitario_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mtbPrecioUnitario_TextChanged(object sender, EventArgs e)
        {
            if (mtbPrecioUnitario.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cmbProducto.Text = "";
            nudCantidad.Value = 0;
            mtbPrecioUnitario.Text = "";

            cmbProducto.SelectedIndex = -1;
        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {

        }

        private void nudCantidad1_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad1.Value > 0)
            {
                mtbPrecioUnitario.Enabled = true;
            }
            else
            {
                mtbPrecioUnitario.Enabled = false;
            }
        }
    }
}
