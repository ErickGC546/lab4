using System;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;

namespace NeptunoApp
{
    public partial class MainWindow : Window
    {
        // Cambia esta cadena por la tuya
        private readonly string connectionString =
            "Data Source=LAB1502-021\\SQLEXPRESS;" +
            "Initial Catalog=Neptuno;" +
            "User Id=usererick;Pwd=123456;" +
            "TrustServerCertificate=true;";

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void BtnCargarProductos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("ListarProductos", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgProductos.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }


        private void BtnBuscarProveedores_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombreContacto.Text.Trim();
            string ciudad = txtCiudad.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("ListarProveedoresPorContactoYCiudad", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NombreContacto", nombre);
                    cmd.Parameters.AddWithValue("@Ciudad", ciudad);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var lista = new ObservableCollection<Proveedor>();

                        while (reader.Read())
                        {
                            var p = new Proveedor
                            {
                                IdProveedor = reader["idProveedor"] != DBNull.Value ? Convert.ToInt32(reader["idProveedor"]) : 0,
                                NombreCompañia = reader["nombreCompañia"]?.ToString(),
                                NombreContacto = reader["NombreContacto"]?.ToString(),
                                Ciudad = reader["Ciudad"]?.ToString(),
                                Pais = reader["Pais"]?.ToString()
                            };
                            lista.Add(p);
                        }

                        dgProveedores.ItemsSource = lista;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proveedores: " + ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtNombreContacto.Text = "";
            txtCiudad.Text = "";
            dgProveedores.ItemsSource = null;
        }
    }

    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
    }

}
