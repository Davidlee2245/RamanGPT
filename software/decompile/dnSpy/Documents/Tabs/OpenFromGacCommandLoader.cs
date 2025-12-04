using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056E RID: 1390
	[ExportAutoLoaded]
	internal sealed class OpenFromGacCommandLoader : IAutoLoaded
	{
		// Token: 0x06002C4D RID: 11341 RVA: 0x000B490C File Offset: 0x000B2B0C
		[ImportingConstructor]
		private OpenFromGacCommandLoader(IOpenFromGAC openFromGAC, IWpfCommandService wpfCommandService)
		{
			this.openFromGAC = openFromGAC;
			wpfCommandService.GetCommands(ControlConstants.GUID_MAINWINDOW).Add(OpenFromGacCommandLoader.OpenFromGac, delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.Execute();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}, ModifierKeys.Control | ModifierKeys.Shift, Key.O, ModifierKeys.None, Key.None, ModifierKeys.None, Key.None);
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000B496D File Offset: 0x000B2B6D
		private void Execute()
		{
			this.openFromGAC.OpenAssemblies(true, null);
		}

		// Token: 0x04001106 RID: 4358
		public static readonly RoutedCommand OpenFromGac = new RoutedCommand("OpenFromGac", typeof(OpenFromGacCommandLoader));

		// Token: 0x04001107 RID: 4359
		private readonly IOpenFromGAC openFromGAC;
	}
}
