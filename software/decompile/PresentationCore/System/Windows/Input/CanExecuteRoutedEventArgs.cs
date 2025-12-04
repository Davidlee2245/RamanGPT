using System;

namespace System.Windows.Input
{
	// Token: 0x020003E2 RID: 994
	public sealed class CanExecuteRoutedEventArgs : RoutedEventArgs
	{
		// Token: 0x06002988 RID: 10632 RVA: 0x00116545 File Offset: 0x00114B45
		internal CanExecuteRoutedEventArgs(ICommand command, object parameter)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this._command = command;
			this._parameter = parameter;
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x00116569 File Offset: 0x00114B69
		public ICommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600298A RID: 10634 RVA: 0x00116571 File Offset: 0x00114B71
		public object Parameter
		{
			get
			{
				return this._parameter;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x00116579 File Offset: 0x00114B79
		// (set) Token: 0x0600298C RID: 10636 RVA: 0x00116581 File Offset: 0x00114B81
		public bool CanExecute
		{
			get
			{
				return this._canExecute;
			}
			set
			{
				this._canExecute = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600298D RID: 10637 RVA: 0x0011658A File Offset: 0x00114B8A
		// (set) Token: 0x0600298E RID: 10638 RVA: 0x00116592 File Offset: 0x00114B92
		public bool ContinueRouting
		{
			get
			{
				return this._continueRouting;
			}
			set
			{
				this._continueRouting = value;
			}
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x0011659B File Offset: 0x00114B9B
		protected override void InvokeEventHandler(Delegate genericHandler, object target)
		{
			((CanExecuteRoutedEventHandler)genericHandler)(target as DependencyObject, this);
		}

		// Token: 0x04001D28 RID: 7464
		private ICommand _command;

		// Token: 0x04001D29 RID: 7465
		private object _parameter;

		// Token: 0x04001D2A RID: 7466
		private bool _canExecute;

		// Token: 0x04001D2B RID: 7467
		private bool _continueRouting;
	}
}
