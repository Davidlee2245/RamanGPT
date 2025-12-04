using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000131 RID: 305
	internal sealed class NullRegisteredCommandElement : IRegisteredCommandElement, ICommandTargetCollectionProvider
	{
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0002DC9B File Offset: 0x0002BE9B
		public ICommandTargetCollection CommandTarget
		{
			get
			{
				return NullCommandTargetCollection.Instance;
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0002DCA2 File Offset: 0x0002BEA2
		public void Unregister()
		{
		}

		// Token: 0x04000350 RID: 848
		public static readonly NullRegisteredCommandElement Instance = new NullRegisteredCommandElement();
	}
}
