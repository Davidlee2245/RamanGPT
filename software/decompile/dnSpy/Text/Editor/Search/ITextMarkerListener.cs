using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x0200018D RID: 397
	internal interface ITextMarkerListener
	{
		// Token: 0x06000D5A RID: 3418
		void RaiseTagsChanged(SnapshotSpan span);
	}
}
