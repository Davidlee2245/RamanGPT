using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000445 RID: 1093
	[Export(typeof(HexScrollMapFactoryService))]
	internal sealed class HexScrollMapFactoryServiceImpl : HexScrollMapFactoryService
	{
		// Token: 0x060024BD RID: 9405 RVA: 0x0009AF01 File Offset: 0x00099101
		public override HexScrollMap Create(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return new HexScrollMapImpl(hexView);
		}
	}
}
