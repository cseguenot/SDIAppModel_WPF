using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.ViewModel
{
	public delegate void ViewModelFinishedEventHandler();
	
	// Interface commune à toutes les VM
	public interface IViewModel
	{
	}

	// Interface pour les Vm de saisie
	public interface IInputViewModel : IViewModel
	{
		// Validation de la saisie en cours
		bool ValidateInput();
	}

	// VM de paramètres
	public interface IVMSettings : IViewModel
	{
	}

	// VM de liste d'items
	public interface IVMListItems : IViewModel
	{
	}
	// VM de création ou MAJ d'un article
	public interface IVMCreateUpdateItem : IInputViewModel
	{
	}


	public enum VMMode { Create, Update }
}
