using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D9 RID: 1241
	internal abstract class HexCommandOperations
	{
		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002836 RID: 10294
		public abstract HexView HexView { get; }

		// Token: 0x06002837 RID: 10295
		public abstract void GoToPosition(PositionKind positionKind);

		// Token: 0x06002838 RID: 10296
		public abstract void GoToMetadata(GoToMetadataKind mdKind);

		// Token: 0x06002839 RID: 10297
		public abstract void Select();

		// Token: 0x0600283A RID: 10298
		public abstract void SaveSelection();

		// Token: 0x0600283B RID: 10299
		public abstract void FillSelection();

		// Token: 0x0600283C RID: 10300
		public abstract void EditLocalSettings();

		// Token: 0x0600283D RID: 10301
		public abstract void ResetLocalSettings();

		// Token: 0x0600283E RID: 10302
		public abstract void ToggleUseRelativePositions();
	}
}
