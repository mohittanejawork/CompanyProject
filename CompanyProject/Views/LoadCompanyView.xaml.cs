using System.Windows.Controls;
using System.Windows.Input;
using Presentation.ViewModels;
using Domain.DTOs;

namespace Presentation.Views
{
    public partial class LoadCompanyView : UserControl
    {
        public LoadCompanyView()
        {
            InitializeComponent();
        }

        private void ListBoxItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBoxItem item && item.DataContext is CompanyDto companyDto)
            {
                if (DataContext is LoadCompanyViewModel viewModel)
                {
                    viewModel.LoadCompanyCommand.Execute(companyDto);
                }
            }
        }
    }
}
