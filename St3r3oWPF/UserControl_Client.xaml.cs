using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using St3r3oDAO.Model;
using St3r3oDAO.Implementation;
using System.Data;

namespace St3r3oWPF
{
    /// <summary>
    /// Lógica de interacción para UserControl_Client.xaml
    /// </summary>
    public partial class UserControl_Client : UserControl
    {
        ClientImpl implClient;
        Client client;
  
        byte op = 0;
        public UserControl_Client()
        {
            InitializeComponent();
        }
        void EnabledButtons()
        {
            btnInsert2.IsEnabled = false;
            btnUpdate2.IsEnabled = false;
            btnDelete2.IsEnabled = false;

            btnSave2.IsEnabled = true;
            btnCancel2.IsEnabled = true;
            txtClientName.IsEnabled = true;
            txtLastName.IsEnabled = true;
            txtDocumentNumber.IsEnabled = true;
            txtClientName.Focus();
        }

        void DisabledButtons()
        {
            btnInsert2.IsEnabled = true;
            btnUpdate2.IsEnabled = true;
            btnDelete2.IsEnabled = true;

            btnSave2.IsEnabled = false;
            btnCancel2.IsEnabled = false;
            txtClientName.Clear();
            txtLastName.Clear();
            txtDocumentNumber.Clear();
            txtClientName.IsEnabled = false;
            txtLastName.IsEnabled = false;
            txtDocumentNumber.IsEnabled = false;
        }
        void Select()
        {
            implClient = new ClientImpl();
            dgvData2.ItemsSource = null;

            try
            {
                dgvData2.ItemsSource = implClient.Select().DefaultView;
                dgvData2.Columns[0].Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo completar la acción\nComuniquese con el Adm de Sistemas." + ex.Message);
            }
        }
        private void btnInsert2_Click(object sender, RoutedEventArgs e)
        {
            Select();
            EnabledButtons();
            this.op = 1;
        }

        private void btnUpdate2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDelete2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSave2_Click(object sender, RoutedEventArgs e)
        {
            switch (this.op)
            {
                case 1:
                    //Insert
                    client = new Client(txtClientName.Text, txtLastName.Text,txtDocumentNumber.Text, 1);
                    implClient = new ClientImpl();
                    try
                    {
                        int n = implClient.Insert(client);
                        if (n > 0)
                        {
                            lblInfo.Content = "Registro insertado con exito - " + DateTime.Now;
                            DisabledButtons();
                            Select();
                        }
                        else
                        {
                            lblInfo.Content = "No se realizarion inserciones - " + DateTime.Now;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;
                case 2:
                    //Update
                    client.FirstName = txtClientName.Text;
                    client.LastName = txtLastName.Text;
                    implClient = new ClientImpl();
                    try
                    {
                        int n = implClient.Update(client);
                        if (n > 0)
                        {
                            lblInfo.Content = "Registro modificado con exito - " + DateTime.Now;
                            DisabledButtons();
                            Select();
                        }
                        else
                        {
                            lblInfo.Content = "No se realizarion actualizaciones - " + DateTime.Now;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;
            }
        }

        private void btnCancel2_Click(object sender, RoutedEventArgs e)
        {

        }

        private void dgvData2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
