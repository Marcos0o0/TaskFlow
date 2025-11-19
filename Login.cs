namespace TaskFlow
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Manager formConfig = new Manager(); // crea la nueva ventana
            formConfig.Show();  // muestra el nuevo formulario
            this.Hide();        // oculta el actual
        }
    }
}
