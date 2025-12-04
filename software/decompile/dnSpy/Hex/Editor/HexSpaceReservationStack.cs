using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044B RID: 1099
	internal abstract class HexSpaceReservationStack
	{
		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600250D RID: 9485
		public abstract bool IsMouseOver { get; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x0600250E RID: 9486
		public abstract bool HasAggregateFocus { get; }

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x0600250F RID: 9487
		// (remove) Token: 0x06002510 RID: 9488
		public abstract event EventHandler GotAggregateFocus;

		// Token: 0x140000AB RID: 171
		// (add) Token: 0x06002511 RID: 9489
		// (remove) Token: 0x06002512 RID: 9490
		public abstract event EventHandler LostAggregateFocus;

		// Token: 0x06002513 RID: 9491
		public abstract void Refresh();

		// Token: 0x06002514 RID: 9492
		public abstract HexSpaceReservationManager GetSpaceReservationManager(string name);
	}
}
