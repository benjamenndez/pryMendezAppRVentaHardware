namespace pryMendezAppRVentaHardware
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }
        // DDECLARAR VARIABLES GLOBALES
        DateTime vFecha = DateTime.Now;
        string vProducto = "";
        int vCantidad = 0;
        int vPrecio = 0;



        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cmbProducto.Text;
            vCantidad = Convert.ToInt32(nudCantidad.Value);
            vPrecio = Convert.ToInt32(mtbPrecioUnitario.Text);


            //mostrar en resulktados


        }

        private void cmbProducto_TextChanged(object sender, EventArgs e)
        {
            if (cmbProducto.Text != "")
            {
                nudCantidad.Enabled = true;
            }
            else
            {
                nudCantidad.Enabled = false;
            }
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad.Value > 0)
            {
                mtbPrecioUnitario.Enabled = true;
            }
            else
            {
                mtbPrecioUnitario.Enabled = false;
            }
            //nudCantidad.Value > 0 //mtbPrecioUnitario.Enabled = true;
        } //mtbPrecioUnitario.Enabled = false;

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
            vFecha = DateTime.Now;
            vProducto = "";
            vCantidad = 0;
            vPrecio = 0;

            // messageBox.Show("aparezco")
            // cargar dcombo producto
            cmbProducto.Items.Add("gabinete");
            cmbProducto.Items.Add("CPU");
            cmbProducto.Items.Add("RAM");

        }

        private void nudCantidad_KeyUp(object sender, KeyEventArgs e)
        {
            if (nudCantidad.Text != "")
            {
                nudCantidad.Enabled = true;
            }
            else
            {
                nudCantidad.Enabled = false;
            }
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }
    }
}