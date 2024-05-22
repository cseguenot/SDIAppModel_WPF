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

namespace SDIAppModel2.View
{
	/// <summary>
	/// Logique d'interaction pour UCSettings.xaml
	/// </summary>
	public partial class UCSettings : UserControl, IViewSettings
	{
		public UCSettings()
		{
			InitializeComponent();
			btnOpenFolderDialog.Click += BtnOpenFolderDialog_Click;
		}

		private void BtnOpenFolderDialog_Click(object sender, RoutedEventArgs e)
		{
			System.Windows.Forms.FolderBrowserDialog openFileDlg = new System.Windows.Forms.FolderBrowserDialog();
			var result = openFileDlg.ShowDialog();
			if (result == System.Windows.Forms.DialogResult.OK)
			{
				tbFolderPath.Text = openFileDlg.SelectedPath;
			}
		}
	}
}
