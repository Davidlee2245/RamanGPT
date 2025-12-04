using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D8 RID: 1240
	internal static class HexCommandIdsExtensions
	{
		// Token: 0x06002834 RID: 10292 RVA: 0x000A761B File Offset: 0x000A581B
		public static CommandInfo ToCommandInfo(this HexCommandIds id)
		{
			return new CommandInfo(HexCommandConstants.HexCommandGroup, (int)id, null);
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x000A7629 File Offset: 0x000A5829
		public static CommandInfo ToCommandInfo(this HexCommandIds id, object arguments)
		{
			return new CommandInfo(HexCommandConstants.HexCommandGroup, (int)id, arguments);
		}
	}
}
