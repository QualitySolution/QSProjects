using Avalonia.Controls;
using QS.ViewModels.Dialog;
using System;

namespace QS.Navigation;

public class AvaloniaPage<TViewModel> : PageBase, IPage<TViewModel>, IAvaloniaPage 
	where TViewModel : IDialogViewModel 
{
	public Control View { get; }

	public TViewModel ViewModel { get; private set; }
	IDialogViewModel IPage.ViewModel => ViewModel;

	public override string Title => ViewModel.Title;

	public AvaloniaPage(TViewModel viewModel, string hash, Control view) {
		ViewModel = viewModel;
		PageHash = hash;
		View = view ?? throw new ArgumentNullException(nameof(view));
	}
}
