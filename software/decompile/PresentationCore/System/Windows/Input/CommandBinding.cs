using System;

namespace System.Windows.Input
{
	// Token: 0x020004E7 RID: 1255
	public class CommandBinding
	{
		// Token: 0x06003357 RID: 13143 RVA: 0x00084533 File Offset: 0x00082B33
		public CommandBinding()
		{
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x00135AF7 File Offset: 0x001340F7
		public CommandBinding(ICommand command) : this(command, null, null)
		{
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x00135B02 File Offset: 0x00134102
		public CommandBinding(ICommand command, ExecutedRoutedEventHandler executed) : this(command, executed, null)
		{
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x00135B0D File Offset: 0x0013410D
		public CommandBinding(ICommand command, ExecutedRoutedEventHandler executed, CanExecuteRoutedEventHandler canExecute)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this._command = command;
			if (executed != null)
			{
				this.Executed += executed;
			}
			if (canExecute != null)
			{
				this.CanExecute += canExecute;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x00135B3E File Offset: 0x0013413E
		// (set) Token: 0x0600335C RID: 13148 RVA: 0x00135B46 File Offset: 0x00134146
		[Localizability(LocalizationCategory.NeverLocalize)]
		public ICommand Command
		{
			get
			{
				return this._command;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._command = value;
			}
		}

		// Token: 0x1400018A RID: 394
		// (add) Token: 0x0600335D RID: 13149 RVA: 0x00135B60 File Offset: 0x00134160
		// (remove) Token: 0x0600335E RID: 13150 RVA: 0x00135B98 File Offset: 0x00134198
		public event ExecutedRoutedEventHandler PreviewExecuted;

		// Token: 0x1400018B RID: 395
		// (add) Token: 0x0600335F RID: 13151 RVA: 0x00135BD0 File Offset: 0x001341D0
		// (remove) Token: 0x06003360 RID: 13152 RVA: 0x00135C08 File Offset: 0x00134208
		public event ExecutedRoutedEventHandler Executed;

		// Token: 0x1400018C RID: 396
		// (add) Token: 0x06003361 RID: 13153 RVA: 0x00135C40 File Offset: 0x00134240
		// (remove) Token: 0x06003362 RID: 13154 RVA: 0x00135C78 File Offset: 0x00134278
		public event CanExecuteRoutedEventHandler PreviewCanExecute;

		// Token: 0x1400018D RID: 397
		// (add) Token: 0x06003363 RID: 13155 RVA: 0x00135CB0 File Offset: 0x001342B0
		// (remove) Token: 0x06003364 RID: 13156 RVA: 0x00135CE8 File Offset: 0x001342E8
		public event CanExecuteRoutedEventHandler CanExecute;

		// Token: 0x06003365 RID: 13157 RVA: 0x00135D20 File Offset: 0x00134320
		internal void OnCanExecute(object sender, CanExecuteRoutedEventArgs e)
		{
			if (!e.Handled)
			{
				if (e.RoutedEvent == CommandManager.CanExecuteEvent)
				{
					if (this.CanExecute != null)
					{
						this.CanExecute(sender, e);
						if (e.CanExecute)
						{
							e.Handled = true;
							return;
						}
					}
					else if (!e.CanExecute && this.Executed != null)
					{
						e.CanExecute = true;
						e.Handled = true;
						return;
					}
				}
				else if (this.PreviewCanExecute != null)
				{
					this.PreviewCanExecute(sender, e);
					if (e.CanExecute)
					{
						e.Handled = true;
					}
				}
			}
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x00135DAC File Offset: 0x001343AC
		private bool CheckCanExecute(object sender, ExecutedRoutedEventArgs e)
		{
			CanExecuteRoutedEventArgs canExecuteRoutedEventArgs = new CanExecuteRoutedEventArgs(e.Command, e.Parameter);
			canExecuteRoutedEventArgs.RoutedEvent = CommandManager.CanExecuteEvent;
			canExecuteRoutedEventArgs.Source = e.OriginalSource;
			canExecuteRoutedEventArgs.OverrideSource(e.Source);
			this.OnCanExecute(sender, canExecuteRoutedEventArgs);
			return canExecuteRoutedEventArgs.CanExecute;
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x00135DFC File Offset: 0x001343FC
		internal void OnExecuted(object sender, ExecutedRoutedEventArgs e)
		{
			if (!e.Handled)
			{
				if (e.RoutedEvent == CommandManager.ExecutedEvent)
				{
					if (this.Executed != null && this.CheckCanExecute(sender, e))
					{
						this.Executed(sender, e);
						e.Handled = true;
						return;
					}
				}
				else if (this.PreviewExecuted != null && this.CheckCanExecute(sender, e))
				{
					this.PreviewExecuted(sender, e);
					e.Handled = true;
				}
			}
		}

		// Token: 0x04002167 RID: 8551
		private ICommand _command;
	}
}
