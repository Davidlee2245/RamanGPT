using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000132 RID: 306
	internal sealed class NullCommandTargetCollection : ICommandTargetCollection, ICommandTarget
	{
		// Token: 0x060009E2 RID: 2530 RVA: 0x0002DCB8 File Offset: 0x0002BEB8
		public void AddFilter(ICommandTargetFilter filter, double order)
		{
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002DCBA File Offset: 0x0002BEBA
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0002DCBD File Offset: 0x0002BEBD
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0002DCC0 File Offset: 0x0002BEC0
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0002DCC3 File Offset: 0x0002BEC3
		public void RemoveFilter(ICommandTargetFilter filter)
		{
		}

		// Token: 0x04000351 RID: 849
		public static readonly NullCommandTargetCollection Instance = new NullCommandTargetCollection();
	}
}
