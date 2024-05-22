using Microsoft.Extensions.DependencyInjection;
using SDIAppModel2.View;
using SDIAppModel2.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace SDIAppModel2
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : Application
	{
		private readonly ServiceProvider _serviceProvider;

		public App()
		{
			// Crée une collection et un fournisseur de services pour implémenter l'IoC
			var serviceCollection = new ServiceCollection();
			ConfigureServices(serviceCollection);
			_serviceProvider = serviceCollection.BuildServiceProvider();
		}

		// Enregistrement des services dans le conteneur IoC
		private void ConfigureServices(IServiceCollection coll)
		{
			// On enregistre les vues
			coll.AddSingleton<MainWindow>();
			coll.AddSingleton<IViewSettings, UCSettings>();
			coll.AddSingleton<IViewCreateUpdateItem, UCForm>();
			coll.AddSingleton<IViewListItems, UCList>();
			coll.AddSingleton<IViewNavigationBar, UCNavigationBar>();
			coll.AddSingleton<IViewStep1, UCStep1>();
			coll.AddSingleton<IViewStep2, UCStep2>();

			// On enregistre la vue-modèle de départ
			coll.AddSingleton<IVMListItems, VMList>();

			// On enregistre le service de navigation lui-même
			coll.AddSingleton<IViewNavigationService, ViewNavigationService>();
		}

		// A l'ouverture de l'application
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			// Instancie et affiche la fenêtre principale
			MainWindow mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
			mainWindow.Show();

			// On s'abonne aux notifications de navigation entre VM
			var navService = _serviceProvider.GetRequiredService<IViewNavigationService>();
			navService.ViewNavigating += (IView mainView, IView? footerView) =>
			{
				mainWindow.MainArea.Content = mainView;
				mainWindow.Footer.Content = footerView;
			};

			// Affiche la liste des articles comme écran de démarrage
			navService.NavigateTo(_serviceProvider.GetRequiredService<IVMListItems>());
		}
	}
}
