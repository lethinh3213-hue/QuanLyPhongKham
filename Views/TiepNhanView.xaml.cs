using System.Windows;
using QUANLYPHONGKHAM.ViewModels;

namespace QUANLYPHONGKHAM.Views
{
    public partial class TiepNhanView : Window
    {
        public TiepNhanView()
        {
            InitializeComponent();
            DataContext = new TiepNhanViewModel();
        }
    }
}