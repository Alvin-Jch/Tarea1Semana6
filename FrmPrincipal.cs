using Tarea1Semana6.Presentacion;

namespace Tarea1Semana6
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void btnCategorias_Click(object sender, EventArgs e)
        {
            using var frm = new FrmCategorias();
            frm.ShowDialog(this);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            using var frm = new FrmProductos();
            frm.ShowDialog(this);
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            using var frm = new FrmReporte();
            frm.ShowDialog(this);
        }
    }
}
