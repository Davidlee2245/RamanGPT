using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x0200049D RID: 1181
	internal sealed class MyMenuItem : MenuItemBase
	{
		// Token: 0x06002793 RID: 10131 RVA: 0x000A5F77 File Offset: 0x000A4177
		public MyMenuItem(Action<IMenuItemContext> action, bool isChecked = false)
		{
			this.action = action;
			this.isChecked = isChecked;
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000A5F8D File Offset: 0x000A418D
		public override void Execute(IMenuItemContext context)
		{
			this.action(context);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000A5F9B File Offset: 0x000A419B
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.isChecked;
		}

		// Token: 0x04000F4C RID: 3916
		private readonly Action<IMenuItemContext> action;

		// Token: 0x04000F4D RID: 3917
		private readonly bool isChecked;
	}
}
