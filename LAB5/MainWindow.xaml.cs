using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private ClienteRepository repo = new ClienteRepository();

        public MainWindow()
        {
            InitializeComponent();
            dgClientes.SelectionChanged += DgClientes_SelectionChanged;
            Listar(); // Cargar lista al inicio
        }

        private void BtnInsertar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string id = txtIdCliente.Text.Trim();
                string nombreComp = txtNombreCompañia.Text.Trim();   // ✅
                string nombreCont = txtNombreContacto.Text.Trim();
                string cargo = string.IsNullOrWhiteSpace(txtCargoContacto.Text) ? null : txtCargoContacto.Text.Trim();
                string direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();
                string ciudad = string.IsNullOrWhiteSpace(txtCiudad.Text) ? null : txtCiudad.Text.Trim();
                string region = string.IsNullOrWhiteSpace(txtRegion.Text) ? null : txtRegion.Text.Trim();
                string codPostal = string.IsNullOrWhiteSpace(txtCodPostal.Text) ? null : txtCodPostal.Text.Trim();
                string pais = string.IsNullOrWhiteSpace(txtPais.Text) ? null : txtPais.Text.Trim();
                string telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
                string fax = string.IsNullOrWhiteSpace(txtFax.Text) ? null : txtFax.Text.Trim();

                repo.InsertarCliente(id, nombreComp, nombreCont, cargo, direccion, ciudad, region, codPostal, pais, telefono, fax);

                MessageBox.Show("✅ Cliente insertado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string id = txtIdCliente.Text.Trim();
                string nombreComp = txtNombreCompañia.Text.Trim();   // ✅
                string nombreCont = txtNombreContacto.Text.Trim();
                string cargo = string.IsNullOrWhiteSpace(txtCargoContacto.Text) ? null : txtCargoContacto.Text.Trim();
                string direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();
                string ciudad = string.IsNullOrWhiteSpace(txtCiudad.Text) ? null : txtCiudad.Text.Trim();
                string region = string.IsNullOrWhiteSpace(txtRegion.Text) ? null : txtRegion.Text.Trim();
                string codPostal = string.IsNullOrWhiteSpace(txtCodPostal.Text) ? null : txtCodPostal.Text.Trim();
                string pais = string.IsNullOrWhiteSpace(txtPais.Text) ? null : txtPais.Text.Trim();
                string telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
                string fax = string.IsNullOrWhiteSpace(txtFax.Text) ? null : txtFax.Text.Trim();

                repo.ActualizarCliente(id, nombreComp, nombreCont, cargo, direccion, ciudad, region, codPostal, pais, telefono, fax);

                MessageBox.Show("✅ Cliente actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string id = txtIdCliente.Text.Trim();
                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Ingresa el ID del cliente a eliminar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                repo.EliminarCliente(id);
                MessageBox.Show("✅ Cliente eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnListar_Click(object sender, RoutedEventArgs e)
        {
            Listar();
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string nombre = txtBuscarNombre.Text.Trim();
                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("Ingresa un nombre de compañía para buscar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                List<Cliente> lista = repo.BuscarClientesPorNombre(nombre);
                dgClientes.ItemsSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Listar()
        {
            try
            {
                List<Cliente> lista = repo.ListarClientes();
                dgClientes.ItemsSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar clientes: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cliente = dgClientes.SelectedItem as Cliente;
            if (cliente == null) return;

            txtIdCliente.Text = cliente.IdCliente;
            txtNombreCompañia.Text = cliente.NombreCompañia;   // ✅
            txtNombreContacto.Text = cliente.NombreContacto;
            txtCargoContacto.Text = cliente.CargoContacto;
            txtDireccion.Text = cliente.Direccion;
            txtCiudad.Text = cliente.Ciudad;
            txtRegion.Text = cliente.Region;
            txtCodPostal.Text = cliente.CodPostal;
            txtPais.Text = cliente.Pais;
            txtTelefono.Text = cliente.Telefono;
            txtFax.Text = cliente.Fax;
        }
    }
}
