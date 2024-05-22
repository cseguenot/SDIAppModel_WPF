using SDIAppModel2.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;

namespace SDIAppModel2.ViewModel
{
	internal class VMList : ViewModelBase, IVMListItems
	{
		public ObservableCollection<Item> Items { get; }
		public Item CurrentItem { get => (Item)CollectionViewSource.GetDefaultView(Items).CurrentItem; }

		// Commandes associées aux boutons d'ajout, modification et suppression
		public ICommand CmdCreateItem { get; }
		public ICommand CmdUpdateItem { get; }
		public ICommand CmdDeleteItem { get; }
		public ICommand CmdSettings { get; }
		public ICommand CmdWizard { get; }

		public VMList(IViewNavigationService navService) : base(navService)
		{
			Items = new ObservableCollection<Item>(DALItems.GetItems());

			CmdCreateItem = new RelayCommand<object>(_ => CreateUpdateItem(null));
			CmdUpdateItem = new RelayCommand<object>(_ => CreateUpdateItem(CurrentItem));
			CmdDeleteItem = new RelayCommand<object>(_ => DeleteItem());
			CmdSettings = new RelayCommand<object>(_ => OpenSettings());
			CmdWizard = new RelayCommand<object>(_ => StartWizard());
		}

		// Ouverture de la saisie d'article en création ou modification
		private void CreateUpdateItem(Item? item)
		{
			Navigate(new VMForm(NavigationService, this, item));
		}


		// Suppresion de l'article courant
		private void DeleteItem()
		{
			DALItems.DeleteItem(CurrentItem.Id);
			Items.Remove(CurrentItem);
		}

		// Rafraîchissement de la liste au retour sur la VM
		public override void Refresh(object? arg)
		{
			// Si on a reçu un article en paramètre on le met à jour ou on l'ajoute dans la collection
			if (arg is Item newItem)
				Items.UpdateOrAddItem<Item, int>(newItem);
		}

		// Ouverture de l'écran de paramètres
		private void OpenSettings()
		{
			Navigate(new VMSettings(NavigationService, this));
		}

		private void StartWizard()
		{
			Navigate(new VMStep1(NavigationService, this));
		}
	
	}
}
