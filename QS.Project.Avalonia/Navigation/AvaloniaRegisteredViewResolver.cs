using Avalonia.Controls;
using QS.ViewModels;
using System.Collections.Generic;

namespace QS.Navigation;

public class AvaloniaRegisteredViewResolver(AvaloniaViewFactory viewFactory, IAvaloniaViewResolver nextResolver) : IAvaloniaViewResolver {
	List<TypeMatchViewResolveRule> registeredViews = [];

	#region Fluent

	/// <summary>
	/// Регистрируем соответствие между ViewModel и View.
	/// </summary>
	/// <returns>The view.</returns>
	/// <typeparam name="TViewModel">Тип ViewModel, может быть интерфейсом или базовым классом, для регистрации одного View ко многим реализациям ViewModel</typeparam>
	/// <typeparam name="TView">Тип View</typeparam>
	public AvaloniaRegisteredViewResolver RegisterView<TViewModel, TView>() 
		where TViewModel : class 
		where TView : Control 
	{
		registeredViews.Add(new TypeMatchViewResolveRule(typeof(TViewModel), typeof(TView)));
		return this;
	}

	#endregion

	public Control? Resolve(object viewModel, string? viewSuffix = null) {
		if (string.IsNullOrEmpty(viewSuffix) || viewSuffix == "View") {
			foreach(var rule in registeredViews) {
				if(rule.IsMatch(viewModel))
					return viewFactory.Create(rule.ViewType, viewModel);
			}
		}

		return nextResolver.Resolve(viewModel, viewSuffix);
	}

	public Control? Build(object? param)
	{
		if (param == null) return null;
		
		foreach(var rule in registeredViews) {
			if(rule.IsMatch(param))
				return viewFactory.Create(rule.ViewType, (ViewModelBase)param);
		}
		
		return nextResolver.Build(param);
	}

	public bool Match(object? data)
	{
		if (data == null) return false;

		foreach(var rule in registeredViews) {
			if(rule.IsMatch(data))
				return true;
		}

		return nextResolver.Match(data);
	}
}
