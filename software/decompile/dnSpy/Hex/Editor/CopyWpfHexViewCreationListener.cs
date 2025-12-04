using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000417 RID: 1047
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Interactive")]
	internal sealed class CopyWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x060022CE RID: 8910 RVA: 0x0008F984 File Offset: 0x0008DB84
		public override void HexViewCreated(WpfHexView hexView)
		{
			hexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, delegate(object s, ExecutedRoutedEventArgs e)
			{
				hexView.CommandTarget.Execute(CommandConstants.StandardGroup, 2, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (hexView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 2) == CommandTargetStatus.Handled);
			}));
			hexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, delegate(object s, ExecutedRoutedEventArgs e)
			{
				hexView.CommandTarget.Execute(CommandConstants.StandardGroup, 1, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (hexView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 1) == CommandTargetStatus.Handled);
			}));
			hexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, delegate(object s, ExecutedRoutedEventArgs e)
			{
				hexView.CommandTarget.Execute(CommandConstants.StandardGroup, 3, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (hexView.CommandTarget.CanExecute(CommandConstants.StandardGroup, 3) == CommandTargetStatus.Handled);
			}));
			hexView.VisualElement.CommandBindings.Add(new CommandBinding(ApplicationCommands.SelectAll, delegate(object s, ExecutedRoutedEventArgs e)
			{
				hexView.CommandTarget.Execute(CommandConstants.HexEditorGroup, 39, null);
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = (hexView.CommandTarget.CanExecute(CommandConstants.HexEditorGroup, 39) == CommandTargetStatus.Handled);
			}));
		}
	}
}
