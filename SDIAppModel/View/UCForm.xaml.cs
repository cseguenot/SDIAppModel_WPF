using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
	/// Logique d'interaction pour UCForm.xaml
	/// </summary>
	public partial class UCForm : UserControl, IViewCreateUpdateItem
	{
		public UCForm()
		{
			InitializeComponent();
			tbPrice.PreviewTextInput += TbPrice_PreviewTextInput;
		}

		private void TbPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			Regex regex = new Regex("[^0-9,]+");
			e.Handled = regex.IsMatch(e.Text);
		}
	}
}
