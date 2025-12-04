using System;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FD RID: 1533
	[ExportMenuItem(OwnerGuid = "BC6AE088-F941-4F4B-B976-42A09866C94A", Header = "res:FindCommand", Icon = "img:dnSpy.Images,Search", InputGestureText = "res:FindKey", Group = "1000,240D24B1-1A37-41B8-8A9A-94CD72C08145", Order = 0.0)]
	internal sealed class FindInCodeCommand : MenuItemBase
	{
		// Token: 0x06002F25 RID: 12069 RVA: 0x000BEC54 File Offset: 0x000BCE54
		public override void Execute(IMenuItemContext context)
		{
			IInputElement elem = this.GetInputElement();
			if (elem != null)
			{
				ApplicationCommands.Find.Execute(null, elem);
			}
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000BEC77 File Offset: 0x000BCE77
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.GetInputElement() != null;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000BEC84 File Offset: 0x000BCE84
		private IInputElement GetInputElement()
		{
			IInputElement elem = Keyboard.FocusedElement;
			if (elem == null || !ApplicationCommands.Find.CanExecute(null, elem))
			{
				return null;
			}
			return elem;
		}
	}
}
