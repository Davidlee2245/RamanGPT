using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls
{
	// Token: 0x020006CF RID: 1743
	[Export(typeof(IWpfCommandService))]
	internal sealed class WpfCommandService : IWpfCommandService
	{
		// Token: 0x060034AA RID: 13482 RVA: 0x000D2EFA File Offset: 0x000D10FA
		private WpfCommandService()
		{
			this.toWpfCommands = new Dictionary<Guid, WpfCommands>();
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x000D2F0D File Offset: 0x000D110D
		public void Add(Guid guid, UIElement elem)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			this.GetCommands(guid).Add(elem);
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000D2F2A File Offset: 0x000D112A
		public void Remove(Guid guid, UIElement elem)
		{
			if (elem == null)
			{
				throw new ArgumentNullException("elem");
			}
			this.GetCommands(guid).Remove(elem);
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x000D2F47 File Offset: 0x000D1147
		IWpfCommands IWpfCommandService.GetCommands(Guid guid)
		{
			return this.GetCommands(guid);
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x000D2F50 File Offset: 0x000D1150
		private WpfCommands GetCommands(Guid guid)
		{
			WpfCommands c;
			if (!this.toWpfCommands.TryGetValue(guid, out c))
			{
				this.toWpfCommands.Add(guid, c = new WpfCommands(guid));
			}
			return c;
		}

		// Token: 0x0400147C RID: 5244
		private readonly Dictionary<Guid, WpfCommands> toWpfCommands;
	}
}
