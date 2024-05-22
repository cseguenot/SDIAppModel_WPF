using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SDIAppModel2.ViewModel
{
	internal class VMSettings : ViewModelBase, IVMSettings
	{
		public ICommand CmdOK { get; }
		public ICommand CmdCancel { get; }

		public VMSettings(IViewNavigationService navService, IViewModel caller) : base(navService, caller)
		{
			CmdOK = new RelayCommand<object>(_ => ValidateForm());
			CmdCancel = new RelayCommand<object>(_ => CloseForm());
		}

		private void ValidateForm()
		{
			// Enregistre les modifs

			CloseForm();
		}

		private void CloseForm()
		{
			// On revient à la VM appelante
			GoBack();
		}
	}
}
