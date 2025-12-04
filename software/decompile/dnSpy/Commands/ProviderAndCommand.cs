using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Commands
{
	// Token: 0x020006D5 RID: 1749
	internal readonly struct ProviderAndCommand
	{
		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x060034C1 RID: 13505 RVA: 0x000D3381 File Offset: 0x000D1581
		public bool IsDefault
		{
			get
			{
				return this.Provider == null;
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x060034C2 RID: 13506 RVA: 0x000D338C File Offset: 0x000D158C
		public ICommandInfoProvider Provider { get; }

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x060034C3 RID: 13507 RVA: 0x000D3394 File Offset: 0x000D1594
		public CommandInfo Command { get; }

		// Token: 0x060034C4 RID: 13508 RVA: 0x000D339C File Offset: 0x000D159C
		public ProviderAndCommand(ICommandInfoProvider provider, CommandInfo cmd)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			this.Provider = provider;
			this.Command = cmd;
		}
	}
}
