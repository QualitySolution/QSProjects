using Autofac;
using Avalonia.Threading;
using QS.ViewModels.Dialog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QS.Navigation;

public class AvaloniaPageTabFactory(ILifetimeScope container, IAvaloniaViewResolver viewResolver) : IViewModelsPageFactory {
	public IPage<TViewModel> CreateViewModelNamedArgs<TViewModel>(
		IDialogViewModel master,
		IDictionary<string, object> ctorArgs,
		string hash,
		Action<ContainerBuilder>? addingRegistrations,
		Action<TViewModel>? configureViewModel = null)
			where TViewModel : IDialogViewModel =>
		AvaloniaPageBuilder.Create(container,
			ctorArgs.Select(pair => new NamedParameter(pair.Key, pair.Value)),
			hash, addingRegistrations, configureViewModel,
			CreatePage<TViewModel>);

	public IPage<TViewModel> CreateViewModelTypedArgs<TViewModel>(
		IDialogViewModel master,
		Type[] ctorTypes,
		object?[] ctorValues,
		string hash,
		Action<ContainerBuilder>? addingRegistrations,
		Action<TViewModel>? configureViewModel = null)
			where TViewModel : IDialogViewModel =>
		AvaloniaPageBuilder.Create(container,
			ctorTypes.Zip(ctorValues, (type, val) => new TypedParameter(type, val)),
			hash, addingRegistrations, configureViewModel,
			CreatePage<TViewModel>);

	private AvaloniaPage<TViewModel> CreatePage<TViewModel>(TViewModel viewModel, string hash)
		where TViewModel : IDialogViewModel =>
		Dispatcher.UIThread.Invoke(() => {
			var view = viewResolver.Resolve(viewModel)
				?? throw new InvalidOperationException($"View для {viewModel.GetType()} не создано через {viewResolver.GetType()}.");
			return new AvaloniaPage<TViewModel>(viewModel, hash, PageView.Wrap(view));
		});
}
