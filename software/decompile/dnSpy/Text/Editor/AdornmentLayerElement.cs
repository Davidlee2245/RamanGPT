using System;
using System.Windows;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000BF RID: 191
	internal sealed class AdornmentLayerElement : IAdornmentLayerElement
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000203EC File Offset: 0x0001E5EC
		public UIElement Adornment { get; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x000203F4 File Offset: 0x0001E5F4
		public AdornmentPositioningBehavior Behavior { get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000203FC File Offset: 0x0001E5FC
		public AdornmentRemovedCallback RemovedCallback { get; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00020404 File Offset: 0x0001E604
		public object Tag { get; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0002040C File Offset: 0x0001E60C
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00020414 File Offset: 0x0001E614
		public SnapshotSpan? VisualSpan { get; private set; }

		// Token: 0x0600070C RID: 1804 RVA: 0x0002041D File Offset: 0x0001E61D
		public AdornmentLayerElement(AdornmentPositioningBehavior behavior, SnapshotSpan? visualSpan, object tag, UIElement adornment, AdornmentRemovedCallback removedCallback)
		{
			this.Adornment = adornment;
			this.Behavior = behavior;
			this.RemovedCallback = removedCallback;
			this.Tag = tag;
			this.VisualSpan = visualSpan;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002044C File Offset: 0x0001E64C
		public void OnLayoutChanged(ITextSnapshot textSnapshot)
		{
			if (this.VisualSpan == null)
			{
				return;
			}
			this.VisualSpan = new SnapshotSpan?(this.VisualSpan.Value.TranslateTo(textSnapshot, SpanTrackingMode.EdgeInclusive));
		}
	}
}
