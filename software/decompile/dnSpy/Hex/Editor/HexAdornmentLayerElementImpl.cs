using System;
using System.Windows;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000428 RID: 1064
	internal sealed class HexAdornmentLayerElementImpl : HexAdornmentLayerElement
	{
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x000924B8 File Offset: 0x000906B8
		public override UIElement Adornment { get; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000924C0 File Offset: 0x000906C0
		public override AdornmentPositioningBehavior Behavior { get; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x000924C8 File Offset: 0x000906C8
		public override AdornmentRemovedCallback RemovedCallback { get; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x000924D0 File Offset: 0x000906D0
		public override object Tag { get; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x000924D8 File Offset: 0x000906D8
		public override HexBufferSpan? VisualSpan { get; }

		// Token: 0x06002356 RID: 9046 RVA: 0x000924E0 File Offset: 0x000906E0
		public HexAdornmentLayerElementImpl(AdornmentPositioningBehavior behavior, HexBufferSpan? visualSpan, object tag, UIElement adornment, AdornmentRemovedCallback removedCallback)
		{
			this.Adornment = adornment;
			this.Behavior = behavior;
			this.RemovedCallback = removedCallback;
			this.Tag = tag;
			this.VisualSpan = visualSpan;
		}
	}
}
