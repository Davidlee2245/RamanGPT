using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004DE RID: 1246
	internal abstract class HexCommandOperationsFactoryService
	{
		// Token: 0x0600285E RID: 10334
		public abstract HexCommandOperations GetCommandOperations(HexView hexView);
	}
}
