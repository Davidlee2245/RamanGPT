using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x02000490 RID: 1168
	internal sealed class HexViewContext
	{
		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002775 RID: 10101 RVA: 0x000A5D86 File Offset: 0x000A3F86
		public HexView HexView { get; }

		// Token: 0x06002776 RID: 10102 RVA: 0x000A5D8E File Offset: 0x000A3F8E
		public HexViewContext(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
		}
	}
}
