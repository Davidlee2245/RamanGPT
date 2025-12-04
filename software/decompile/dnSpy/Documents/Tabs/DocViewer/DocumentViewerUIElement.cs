using System;
using System.Windows;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200061F RID: 1567
	internal readonly struct DocumentViewerUIElement
	{
		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x000C2F09 File Offset: 0x000C1109
		public int Position { get; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x000C2F11 File Offset: 0x000C1111
		public Func<UIElement> CreateElement { get; }

		// Token: 0x0600302E RID: 12334 RVA: 0x000C2F19 File Offset: 0x000C1119
		public DocumentViewerUIElement(int position, Func<UIElement> createElement)
		{
			if (position < 0)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			this.Position = position;
			if (createElement == null)
			{
				throw new ArgumentNullException("createElement");
			}
			this.CreateElement = createElement;
		}
	}
}
