using System;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000492 RID: 1170
	internal abstract class HexViewCommandTargetMenuItemBase2 : HexViewCommandTargetMenuItemBase
	{
		// Token: 0x06002780 RID: 10112 RVA: 0x000A5E46 File Offset: 0x000A4046
		protected HexViewCommandTargetMenuItemBase2() : base(HexViewCommandTargetMenuItemBase2.dummyGroupGuid, 0)
		{
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000A5E54 File Offset: 0x000A4054
		public override bool IsEnabled(HexViewContext context)
		{
			return true;
		}

		// Token: 0x04000F41 RID: 3905
		private static readonly Guid dummyGroupGuid = Guid.NewGuid();
	}
}
