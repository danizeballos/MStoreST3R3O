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
    /// Lógica de interacción para UserControl_InstrumentType.xaml
    /// </summary>
    public partial class UserControl_InstrumentType : UserControl
    {
        InstrumentTypeImpl implInstrumentType;
        InstrumentType instrumentType;
        byte op = 0;

        public UserControl_InstrumentType()
        {
            InitializeComponent();
        }
        void EnabledButtons()
        {
            btnInsert.IsEnabled = false;
            btnUpdate.IsEnabled = false;
            btnDelete.IsEnabled = false;

            btnSave.IsEnabled = true;
            btnCancel.IsEnabled = true;
            txtInstrumentTypeName.IsEnabled = true;
            txtInstrumentTypeDescription.IsEnabled = true;
            txtInstrumentTypeName.Focus();
        }

        void DisabledButtons()
        {
            btnInsert.IsEnabled = true;
            btnUpdate.IsEnabled = true;
            btnDelete.IsEnabled = true;

            btnSave.IsEnabled = false;
            btnCancel.IsEnabled = false;
            txtInstrumentTypeName.Clear();
            txtInstrumentTypeDescription.Clear();
            txtInstrumentTypeName.IsEnabled = false;
            txtInstrumentTypeDescription.IsEnabled = false;
        }
        private void btnInsert_Click(object sender, RoutedEventArgs e)
        {
            Select();
            EnabledButtons();
            this.op = 1;
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            EnabledButtons();
            this.op = 2;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (instrumentType != null)
            {
                if (MessageBox.Show("Esta realmente segur@ \n de eliminar el registro?", "Eliminar", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    implInstrumentType = new InstrumentTypeImpl();
                    try
                    {
                        int n = implInstrumentType.Delete(instrumentType);
                        if (n > 0)
                        {
                            lblInfo.Content = "Registro eliminado con exito - " + DateTime.Now;
                            DisabledButtons();
                            Select();
                        }
                        else
                        {
                            lblInfo.Content = "No se eliminaron registros - " + DateTime.Now;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un item a Eliminar");
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            switch (this.op)
            {
                case 1:
                    //Insert
                    instrumentType = new InstrumentType(txtInstrumentTypeName.Text, txtInstrumentTypeDescription.Text,1);
                    implInstrumentType = new InstrumentTypeImpl();
                    try
                    {
                        int n = implInstrumentType.Insert(instrumentType);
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
                    instrumentType.Name   = txtInstrumentTypeName.Text;
                    instrumentType.Description = txtInstrumentTypeDescription.Text;
                    implInstrumentType = new InstrumentTypeImpl();
                    try
                    {
                        int n = implInstrumentType.Update(instrumentType);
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

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DisabledButtons();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {

        }


        void Select()
        {
            implInstrumentType = new InstrumentTypeImpl();
            dgvData.ItemsSource = null;

            try
            {
                dgvData.ItemsSource = implInstrumentType.Select().DefaultView;
                dgvData.Columns[0].Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo completar la acción\nComuniquese con el Adm de Sistemas." + ex.Message);
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Select();
            lblInfo.Content = dgvData.Items.Count + " Registros Encontrados";
        }
        private void dgvData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvData.SelectedItem != null && dgvData.Items.Count > 0)
            {
                try
                {
                    DataRowView d = (DataRowView)dgvData.SelectedItem;
                    byte id = byte.Parse(d.Row.ItemArray[0].ToString());
                    implInstrumentType = new InstrumentTypeImpl();
                    instrumentType = implInstrumentType.Get(id);
                    
                    if (instrumentType != null)
                    {
                        txtInstrumentTypeName.Text = instrumentType.Name;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
