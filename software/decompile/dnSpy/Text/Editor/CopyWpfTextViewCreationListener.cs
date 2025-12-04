using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CA RID: 202
	[Export(typeof(IWpfTextViewCreationListener))]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class CopyWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x0002180C File Offset: 0x0001FA0C
		public void TextViewCreated(IWpfTextView textView)
		{
			IDsWpfTextView dsTextView = textView as IDsWpfTextView;
			if (dsTextView == null)
			{
				return;
			}
			textView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, delegate(object s, ExecutedRoutedEventArgs e)
			{
				dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, 2, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 2) == CommandTargetStatus.Handled);
			}));
			textView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, delegate(object s, ExecutedRoutedEventArgs e)
			{
				dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, 1, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 1) == CommandTargetStatus.Handled);
			}));
			textView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, delegate(object s, ExecutedRoutedEventArgs e)
			{
				dsTextView.CommandTarget.Execute(CommandConstants.StandardGroup, 3, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (dsTextView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 3) == CommandTargetStatus.Handled);
			}));
			textView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.SelectAll, delegate(object s, ExecutedRoutedEventArgs e)
			{
				dsTextView.CommandTarget.Execute(CommandConstants.TextEditorGroup, 43, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (dsTextView.CommandTarget.CanExecute(CommandConstants.TextEditorGroup, 43) == CommandTargetStatus.Handled);
			}));
		}
	}
}
