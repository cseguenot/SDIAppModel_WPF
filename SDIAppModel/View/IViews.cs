using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.View
{
	// Interface commune à toutes les vues
	public interface IView
	{
		[System.Windows.Localizability(System.Windows.LocalizationCategory.NeverLocalize)]
		object DataContext { get; set; }
	}

	public interface IViewSettings : IView { }

	// Vue pour l'affichage d'une liste d'articles
	public interface IViewListItems : IView {	}

	// Vue pour la création ou MAJ d'un article
	public interface IViewCreateUpdateItem : IView { }

	// Vue pour la navigation dans un assistant
	public interface IViewNavigationBar : IView { }

	// Vue pour l'étape 1 de l'assistant
	public interface IViewStep1 : IView { }

	// Vue pour l'étape 2 de l'assistant
	public interface IViewStep2 : IView { }
}
