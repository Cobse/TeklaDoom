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
using System.Windows.Shapes;
using Tekla.Structures.Dialog;

namespace TeklaDoomUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : PluginWindowBase
    {
        private MainViewModel dataModel;

        public MainWindow(MainViewModel DataModel)
        {
            InitializeComponent();
            dataModel = DataModel;
        }

        private void Doom_Click(object sender, RoutedEventArgs e)
        {
            var doomWindow = new DoomWindow();
            doomWindow.Show();


        }
    }
}
