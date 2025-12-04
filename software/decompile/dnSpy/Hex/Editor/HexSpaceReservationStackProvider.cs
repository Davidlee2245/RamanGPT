using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044D RID: 1101
	internal abstract class HexSpaceReservationStackProvider
	{
		// Token: 0x06002525 RID: 9509
		public abstract HexSpaceReservationStack Create(WpfHexView wpfHexView);
	}
}
