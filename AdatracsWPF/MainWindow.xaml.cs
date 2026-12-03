using AdatracsWPF.models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace AdatracsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string fullPath = @".\Datafiles\";
        string fName = @"Adatok1.txt";
        List<Befizetes> befizetesek = new List<Befizetes>();
        public MainWindow()
        {
            InitializeComponent();
            tbxAllomanynev.Text = fName;
        }

        private void btnBeolvasas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                fName = tbxAllomanynev.Text;
                LoadFromFile(fName);
                dgrAdatok.ItemsSource = befizetesek;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadFromFile(string fileName)
        {
            try
            {
                string[] sorok = File.ReadAllLines(fullPath + fileName);
                for (int i = 1; i < sorok.Length; i++)
                {
                    befizetesek.Add(new Befizetes(sorok[i]));
                }
            }
            catch (FileNotFoundException fnEx)
            {
                throw new Exception(fnEx.Message + "\nTalán rossz az állománynév?",fnEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Nem beazonosított hiba a beolvasás közben: \n" + ex.Message,ex);
            }
        }

        private void btnTallozas_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog() {
                FileName = "Adatok1.txt",
                Filter = "txt|*.txt",
            };
            if (ofd.ShowDialog() == true)
            {
                tbxAllomanynev.Text = ofd.SafeFileName;
                fullPath = ofd.FileName.Remove(ofd.FileName.Length - ofd.SafeFileName.Length);
            }
            else
            {
                MessageBox.Show("Nincs kiválasztott állomány!");
            }
        }

        private void cbxTallozas_Checked(object sender, RoutedEventArgs e)
        {
            btnTallozas.IsEnabled = true;
            tbxAllomanynev.IsEnabled = false;
        }

        private void cbxTallozas_Unchecked(object sender, RoutedEventArgs e)
        {
            btnTallozas.IsEnabled = false;
            btnTallozas.IsEnabled = true;
        }
    }
}
