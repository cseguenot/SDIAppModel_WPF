using SDIAppModel2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SDIAppModel2.ViewModel
{
	internal class VMForm : ViewModelBase, IVMCreateUpdateItem
	{
		public Item CurItem { get; }
		public VMMode InputMode { get; }
		public ICommand CmdOK { get; }
		public ICommand CmdCancel { get; }

		public VMForm(IViewNavigationService navigationService, IViewModel caller, Item? item=null)
			:base(navigationService, caller)
		{
			if (item != null)
			{
				InputMode = VMMode.Update;
				// On clone l'article à modifier pour pouvoir annuler les modifs si besoin
				// Sinon, les modifications faites par l'utilisateur seraient directement visibles sur la liste
				CurItem = item.GetCopy();
			}
			else
			{
				InputMode = VMMode.Create;
				CurItem = new Item();
			}

			CmdOK = new RelayCommand<object>(_ => ValidateInput());
			CmdCancel = new RelayCommand<object>(_ => GoBack());
		}

		public bool ValidateInput()
		{
			CurItem.ValidateAll();
			if (!CurItem.IsValid) return false;

			// Enregistre les modifs
			if (InputMode == VMMode.Create)
				DALItems.CreateItem(CurItem);
			else
				DALItems.UpdateItem(CurItem);

			GoBack(CurItem);  // Retourne l'article modifié à la VM appelante pour qu'elle mette sa liste à jour
			return true;
		}
	}
}
