using System.Data.SqlClient;
using System.Configuration;

namespace TaskFlow
{
    public partial class Login : Form
    {

        private string connectionString = ConfigurationManager.ConnectionStrings["TaskFlowDB"].ConnectionString;

        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = TxtUsuario.Content.Trim();
            string password = TxtContraseña.Content.Trim();




            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingresa usuario y contraseña.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT IdUsuario, PasswordHash FROM Usuarios WHERE Username = @u";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string hash = reader["PasswordHash"].ToString();
                            int idUsuario = (int)reader["IdUsuario"];

                            if (hash == password)
                            {
                                UserSession.IdUsuario = idUsuario;
                                UserSession.Username = username;

                                Manager formConfig = new Manager(idUsuario);
                                formConfig.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Contraseña incorrecta.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario no encontrado.");
                        }
                    }
                }
            }
        }

        private void TxtUsuario_ContentChanged(object sender, EventArgs e)
        {

        }

        private void TxtContraseña_ContentChanged(object sender, EventArgs e)
        {

        }
    }
}
