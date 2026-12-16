using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace QS.Navigation;

public interface IAvaloniaViewResolver : IDataTemplate {
	Control? Resolve(object viewModel, string? viewSuffix = null);
}

