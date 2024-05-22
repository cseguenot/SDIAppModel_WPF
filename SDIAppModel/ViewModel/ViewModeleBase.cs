using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.ViewModel
{
	/// <summary>
	/// Classe de base pour les vues-modèles
	/// Implémente la notification des changements de valeurs de propriétés
	/// et utilise un service de navigation pour naviguer entre les VM
	/// http://danrigby.com/2012/04/01/inotifypropertychanged-the-net-4-5-way-revisited/
	/// </summary>
	public abstract class ViewModelBase : IViewModel, INotifyPropertyChanged
	{
		#region Interface INotifyPropertyChanged
		/// <summary>
		/// Evènement de notification de changement de valeur 
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;

		/// <summary>
		/// Vérifie si la nouvelle valeur de la propriété qu'on affecte est différente
		/// de sa valeur actuelle, et si c'est le cas, affecte la nouvelle valeur, puis
		/// déclenche l'évènement PropertyChange
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="field">référence à la propriété à modifier</param>
		/// <param name="value">valeur à affecter</param>
		/// <param name="propName">Nom de la propriété (optionnel, car déterminé automatiquement) </param>
		/// <returns>
		///     Vrai si la valeur a changé. Faux si la valeur à affecter est égale à la valeur actuelle
		/// </returns>
		protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propName = null)
		{
			if (Equals(field, value)) return false;

			field = value;
			var handler = PropertyChanged;
			if (handler != null)
			{
				handler(this, new PropertyChangedEventArgs(propName));
			}

			return true;
		}
		#endregion

		protected IViewModel? Caller { get; }
		protected IViewNavigationService NavigationService { get; }

		// Constructeurs
		public ViewModelBase(IViewNavigationService navService)
		{
			NavigationService = navService;
		}

		public ViewModelBase(IViewNavigationService navService, IViewModel caller) : this(navService)
		{
			Caller = caller;
		}

		// Navigue vers une autre VM en lui passant éventuellement un objet en paramètre
		public virtual void Navigate(IViewModel vm, object? arg = null)
		{
			NavigationService.NavigateTo(vm);
		}

		// Retourne à la VM appelante
		public virtual void GoBack(object? arg=null)
		{
			if (Caller != null)
			{
				// On rafraîchit la VM appelante
				if (Caller is ViewModelBase caller) caller.Refresh(arg);

				// ... et on navigue vers elle
				NavigationService.NavigateTo(Caller);
			}
			else throw new InvalidOperationException($"GoBack called without caller defined in {this.GetType}");
		}

		// Rafraichit la VM courante au retour de la navigation vers une autre VM
		// (typiquement pour mettre à jour une liste après une sasie fiche par exemple)
		public virtual void Refresh(object? arg = null)
		{

		}
	}
}
