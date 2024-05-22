using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SDIAppModel2.ViewModel
{
	public abstract class VMWizardStep : ViewModelBase
	{
		// Commandes associées aux boutons Précédent, Suivant et Annuler / Terminer
		public ICommand CmdPrevious { get; }
		public ICommand CmdNext { get; }
		public ICommand CmdCancel { get; }

		// Indiquent s'il s'agit de la première ou la dernière étape du processus
		public bool IsFirstStep { get; protected set; }
		public bool IsLastStep { get; protected set; }

		public VMWizardStep(IViewNavigationService navService, IViewModel caller) : base(navService, caller)
		{
			CmdPrevious = new RelayCommand<object>( _ => PreviousStep(), _ => !IsFirstStep);
			CmdNext = new RelayCommand<object>(_ => NextStep(), _ => !IsLastStep);
			CmdCancel = new RelayCommand<object>(_ => CancelProcess());
		}

		protected virtual void PreviousStep()
		{
			GoBack();
		}

		protected virtual void NextStep()
		{
		}

		protected virtual void CancelProcess()
		{
		}
	}

	internal class VMStep1 : VMWizardStep
	{
		public VMStep1(IViewNavigationService navService, IViewModel caller) : base(navService, caller)
		{
			IsFirstStep = true;
		}

		protected override void NextStep()
		{
			Navigate(new VMStep2(NavigationService, this));
		}

		protected override void CancelProcess()
		{
			Navigate(new VMList(NavigationService));
		}
	}

	internal class VMStep2 : VMWizardStep
	{

		public VMStep2(IViewNavigationService navService, IViewModel caller) : base(navService, caller)
		{
			IsLastStep = true;
		}

		protected override void CancelProcess()
		{
			Navigate(new VMList(NavigationService));
		}
	}
}
