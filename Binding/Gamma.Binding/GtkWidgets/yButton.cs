using System;
using System.ComponentModel;
using System.Windows.Input;
using Gamma.Binding.Core;
using Gtk;

namespace Gamma.GtkWidgets
{
	[System.ComponentModel.ToolboxItem(true)]
	[System.ComponentModel.Category("Gamma Gtk")]
	public class yButton : Button
	{
		private ICommand _command;
		private Func<object> _commandArgumentFunc;

		public BindingControler<yButton> Binding { get; private set; }

		public yButton()
		{
			Binding = new BindingControler<yButton>(this);
			Clicked += (sender, args) => GrabFocus();
		}

		public void BindCommand(ICommand command, Func<object> commandArgumentFunc = null)
		{
			if(_command != null) {
				throw new InvalidOperationException("Биндинг можно настроить только для одной команды");
			}

			_command = command;
			_commandArgumentFunc = commandArgumentFunc;
			command.CanExecuteChanged += CommandCanExecuteChanged;
			Sensitive = command.CanExecute(commandArgumentFunc?.Invoke());

			if(command is BusyCommand busyCommand) {
				Label = busyCommand.Text;
				busyCommand.PropertyChanged += BusyCommandPropertyChanged;
			}
		}

		private void BusyCommandPropertyChanged(object sender, PropertyChangedEventArgs e) 
		{
			if(e.PropertyName == nameof(BusyCommand.Text)) {
				Label = (sender as BusyCommand).Text;
				while(Application.EventsPending()) {
					Gtk.Main.Iteration();
				}
			}
		}

		protected override void OnClicked() 
		{
			base.OnClicked();
			_command?.Execute(_commandArgumentFunc?.Invoke());
		}

		private void CommandCanExecuteChanged(object sender, EventArgs e) 
		{
			Sensitive = _command.CanExecute(_commandArgumentFunc?.Invoke());
		}

		protected override void OnDestroyed() {
			if(_command != null) {
				_command.CanExecuteChanged -= CommandCanExecuteChanged;
				if(_command is BusyCommand busyCommand) {
					busyCommand.PropertyChanged -= BusyCommandPropertyChanged;
				}
			}
			Binding.CleanSources();
			base.OnDestroyed();
		}
	}
}
