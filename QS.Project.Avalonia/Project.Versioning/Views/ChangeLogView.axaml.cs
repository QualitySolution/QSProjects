using Avalonia.Controls;
using QS.Project.Versioning.ViewModels;

namespace QS.Project.Versioning.Views
{
	public partial class ChangeLogView : UserControl
	{
		public ChangeLogView()
		{
			InitializeComponent();
		}

		public ChangeLogView(ChangeLogViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
		}
	}
}

