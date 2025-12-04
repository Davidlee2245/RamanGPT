using System;

namespace System.Windows.Input
{
	// Token: 0x020003E0 RID: 992
	public sealed class ExecutedRoutedEventArgs : RoutedEventArgs
	{
		// Token: 0x06002980 RID: 10624 RVA: 0x001164FD File Offset: 0x00114AFD
		internal ExecutedRoutedEventArgs(ICommand command, object parameter)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this._command = command;
			this._parameter = parameter;
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x00116521 File Offset: 0x00114B21
		public ICommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002982 RID: 10626 RVA: 0x00116529 File Offset: 0x00114B29
		public object Parameter
		{
			get
			{
				return this._parameter;
			}
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x00116531 File Offset: 0x00114B31
		protected override void InvokeEventHandler(Delegate genericHandler, object target)
		{
			((ExecutedRoutedEventHandler)genericHandler)(target as DependencyObject, this);
		}

		// Token: 0x04001D26 RID: 7462
		private ICommand _command;

		// Token: 0x04001D27 RID: 7463
		private object _parameter;
	}
}
