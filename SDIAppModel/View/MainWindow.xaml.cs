using SDIAppModel2.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace SDIAppModel2.View
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			Language = System.Windows.Markup.XmlLanguage.GetLanguage(System.Threading.Thread.CurrentThread.CurrentCulture.Name);
		}

		protected override void OnClosing(CancelEventArgs e)
		{
			if (MainArea.Content is IView v && v.DataContext is IInputViewModel vm)
			{
				var resp = MessageBox.Show("Voulez-vous enregistrer le travail en cours ?", "",
						MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
				if (resp== MessageBoxResult.Cancel || resp == MessageBoxResult.Yes && !vm.ValidateInput())
				{					
					e.Cancel = true;
				}
			}			
		}
	}
}
