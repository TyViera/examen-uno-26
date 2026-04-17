
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        private ListaSatelites listaSatelites;

        public Form1()
        {
            listaSatelites = new ListaSatelites();
            InitializeComponent();
        }

        private void anadirBtn_Click(object sender, EventArgs e)
        {
            var nombre = nombreBox.Text;
            var velocidad = Double.Parse(velocidadBox.Text);
            Satelite satelite = new Satelite(nombre, velocidad, true);
            listaSatelites.AgregarSatelite(satelite);
        }

        private void btnMostar_Click(object sender, EventArgs e)
        {
            var posicion = int.Parse(posicionBox.Text);
            var satelite = listaSatelites.GetSatelite(posicion);
            if(satelite == null)
            {
                MessageBox.Show("No se encontró satelite");
            }
            else
            {
                //abrir segundo formulario
                var form2 = new Form2();
                form2.SetSatelite(satelite);
                form2.CambiarLabels();
                form2.ShowDialog(); // Modal
                // form2.Show(); No modal
            }
        }
    }
}
