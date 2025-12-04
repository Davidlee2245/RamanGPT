using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Controls;

namespace dnSpy.Output
{
	// Token: 0x02000248 RID: 584
	[Export(typeof(IOutputContent))]
	internal sealed class OutputContent : IOutputContent, IUIObjectProvider
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x00057D7F File Offset: 0x00055F7F
		public object UIObject
		{
			get
			{
				return this.OutputControl;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00057D87 File Offset: 0x00055F87
		public IInputElement FocusedElement
		{
			get
			{
				return this.OutputService.FocusedElement;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x00057D94 File Offset: 0x00055F94
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.OutputControl;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00057D9C File Offset: 0x00055F9C
		public double ZoomLevel
		{
			get
			{
				return this.OutputService.ZoomLevel;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x00057DA9 File Offset: 0x00055FA9
		private IOutputServiceInternal OutputService
		{
			get
			{
				return this.vmOutput.Value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x00057DB6 File Offset: 0x00055FB6
		private OutputControl OutputControl
		{
			get
			{
				if (this.outputControl.DataContext == null)
				{
					this.outputControl.DataContext = this.OutputService;
				}
				return this.outputControl;
			}
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00057DDC File Offset: 0x00055FDC
		[ImportingConstructor]
		private OutputContent(IWpfCommandService wpfCommandService, Lazy<IOutputServiceInternal> outputVM)
		{
			this.outputControl = new OutputControl();
			this.vmOutput = outputVM;
			wpfCommandService.Add(ControlConstants.GUID_OUTPUT_CONTROL, this.outputControl);
			IWpfCommands cmds = wpfCommandService.GetCommands(ControlConstants.GUID_OUTPUT_CONTROL);
			cmds.Add(ApplicationCommands.Save, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.SaveText();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.OutputService.CanSaveText;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			cmds.Add(OutputCommands.CopyCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.Copy();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.OutputService.CanCopy;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			cmds.Add(OutputCommands.CopyCommand, ModifierKeys.Control, Key.C);
			cmds.Add(OutputCommands.CopyCommand, ModifierKeys.Control, Key.Insert);
			cmds.Add(OutputCommands.ClearAllCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.ClearAll();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = this.OutputService.CanClearAll;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			cmds.Add(OutputCommands.ClearAllCommand, ModifierKeys.Control, Key.L);
			cmds.Add(OutputCommands.ToggleWordWrapCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.WordWrap = !this.OutputService.WordWrap;
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			cmds.Add(OutputCommands.ToggleShowLineNumbersCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.ShowLineNumbers = !this.OutputService.ShowLineNumbers;
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			cmds.Add(OutputCommands.ToggleShowTimestampsCommand, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.OutputService.ShowTimestamps = !this.OutputService.ShowTimestamps;
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			for (int i = 0; i < OutputCommands.SelectLogWindowCommands.Length; i++)
			{
				int tmpIndex = i;
				cmds.Add(OutputCommands.SelectLogWindowCommands[i], delegate(object s, ExecutedRoutedEventArgs e)
				{
					this.SelectLog(tmpIndex);
				}, delegate(object s, CanExecuteRoutedEventArgs e)
				{
					e.CanExecute = this.OutputService.CanSelectLog(tmpIndex);
				}, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
			}
			this.outputControl.PreviewKeyDown += this.OutputControl_PreviewKeyDown;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00057FE0 File Offset: 0x000561E0
		private void OutputControl_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (!this.waitingForSecondKey && e.KeyboardDevice.Modifiers == ModifierKeys.Control && e.Key == Key.E)
			{
				this.waitingForSecondKey = true;
				e.Handled = true;
				return;
			}
			if (this.waitingForSecondKey && (e.KeyboardDevice.Modifiers == ModifierKeys.Control || e.KeyboardDevice.Modifiers == ModifierKeys.None) && e.Key == Key.W)
			{
				this.waitingForSecondKey = false;
				e.Handled = true;
				OutputCommands.ToggleWordWrapCommand.Execute(null, this.outputControl);
				return;
			}
			this.waitingForSecondKey = false;
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x00058070 File Offset: 0x00056270
		private void SelectLog(int tmpIndex)
		{
			OutputBufferVM vm = this.OutputService.SelectLog(tmpIndex);
			if (vm == null)
			{
				return;
			}
			IInputElement focusedElement = vm.FocusedElement;
			if (focusedElement != null)
			{
				focusedElement.Focus();
			}
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate()
			{
				if (this.OutputService.SelectedOutputBufferVM == vm)
				{
					IInputElement focusedElement2 = vm.FocusedElement;
					if (focusedElement2 == null)
					{
						return;
					}
					focusedElement2.Focus();
				}
			}));
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x000580D4 File Offset: 0x000562D4
		public void OnShow()
		{
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000580D6 File Offset: 0x000562D6
		public void OnClose()
		{
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x000580D8 File Offset: 0x000562D8
		public void OnHidden()
		{
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x000580DA File Offset: 0x000562DA
		public void OnVisible()
		{
		}

		// Token: 0x0400081B RID: 2075
		private readonly OutputControl outputControl;

		// Token: 0x0400081C RID: 2076
		private readonly Lazy<IOutputServiceInternal> vmOutput;

		// Token: 0x0400081D RID: 2077
		private bool waitingForSecondKey;
	}
}
