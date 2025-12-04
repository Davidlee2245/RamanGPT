using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004C6 RID: 1222
	internal sealed class EditFieldCommandContext
	{
		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x000A62D9 File Offset: 0x000A44D9
		public HexView HexView { get; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x000A62E1 File Offset: 0x000A44E1
		public ComplexData Structure { get; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x000A62E9 File Offset: 0x000A44E9
		public SimpleData Field { get; }

		// Token: 0x060027D7 RID: 10199 RVA: 0x000A62F4 File Offset: 0x000A44F4
		public EditFieldCommandContext(HexView hexView, ComplexData structure, SimpleData field)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			if (structure == null)
			{
				throw new ArgumentNullException("structure");
			}
			this.Structure = structure;
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.Field = field;
		}
	}
}
