using Microsoft.Extensions.DependencyInjection;
using SDIAppModel2.View;
using SDIAppModel2.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2
{
	// Délégué pour les gestionnaires d'evt de navigation vers d'autres vues
	public delegate void ViewNavigatingEventHandler<TMain, TFooter>(TMain mainView, TFooter? footerView)
		where TMain : IView where TFooter : IView;

	/// <summary>
	/// Interface de service de navigation
	/// </summary>
	public interface IViewNavigationService
	{
		// Navigation vers une vue-modèle
		void NavigateTo(IViewModel vm);

		// Notification de navigation (pour la fenêtre quii exploite ce service)
		event ViewNavigatingEventHandler<IView, IView>? ViewNavigating;
	}
	
	/// <summary>
	/// Service de navigation qui fait le lien entre les vues-modèles et les vues
	/// en exploitant un fournisseur de services IoC, et notifie de la navigation vers une nouvelle vue
	/// </summary>
	public class ViewNavigationService : IViewNavigationService
	{
		private IServiceProvider _serviceProvider;

		public ViewNavigationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;			
		}

		// Implémentation de l'interface de service de navigation

		public void NavigateTo(IViewModel vm)
		{
			IView? mainView, footerView=null;

			// Récupère la vue principale adaptée à la VM
			if (vm is IVMSettings)
				mainView = _serviceProvider.GetService<IViewSettings>();
			else if (vm is IVMCreateUpdateItem)
				mainView = _serviceProvider.GetService<IViewCreateUpdateItem>();
			else if (vm is IVMListItems)
				mainView = _serviceProvider.GetService<IViewListItems>();
			else if (vm is VMStep1)
				mainView = _serviceProvider.GetService<IViewStep1>();
			else if (vm is VMStep2)
				mainView = _serviceProvider.GetService<IViewStep2>();
			else
				throw new NotImplementedException($"Unknown ViewModel of type {vm.GetType()}");

			if (mainView == null)
				throw new NotImplementedException($"No view for ViewModel of type {vm.GetType()}");

			// Affecte la VM comme DataContext de la vue principale
			mainView.DataContext = vm;

			// Récupère la vue de pied de page si la VM en a besoin
			if (vm is VMStep1 || vm is VMStep2)
			{
				footerView = _serviceProvider.GetService<IViewNavigationBar>();
				if (footerView != null) footerView.DataContext = vm;
			}

			// Notifie la navigation vers ces vues
			if (ViewNavigating != null) ViewNavigating(mainView, footerView);
		}

		public event ViewNavigatingEventHandler<IView, IView>? ViewNavigating;
	}
}
