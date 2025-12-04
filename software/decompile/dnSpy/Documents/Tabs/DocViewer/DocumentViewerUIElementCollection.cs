using System;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000620 RID: 1568
	internal sealed class DocumentViewerUIElementCollection
	{
		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x000C2F47 File Offset: 0x000C1147
		public int Count
		{
			get
			{
				return this.elements.Length;
			}
		}

		// Token: 0x17000D06 RID: 3334
		public DocumentViewerUIElement this[int index]
		{
			get
			{
				return ref this.elements[index];
			}
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x000C2F5F File Offset: 0x000C115F
		public DocumentViewerUIElementCollection(DocumentViewerUIElement[] elements)
		{
			if (elements == null)
			{
				throw new ArgumentNullException("elements");
			}
			this.elements = elements;
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x000C2F80 File Offset: 0x000C1180
		public int GetStartIndex(int position)
		{
			DocumentViewerUIElement[] array = this.elements;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				DocumentViewerUIElement spanData = array[index];
				if (position < spanData.Position)
				{
					hi = index - 1;
				}
				else
				{
					if (position <= spanData.Position)
					{
						return index;
					}
					lo = index + 1;
				}
			}
			if (lo >= array.Length)
			{
				return -1;
			}
			return lo;
		}

		// Token: 0x0400126E RID: 4718
		public static readonly DocumentViewerUIElementCollection Empty = new DocumentViewerUIElementCollection(Array.Empty<DocumentViewerUIElement>());

		// Token: 0x0400126F RID: 4719
		private readonly DocumentViewerUIElement[] elements;
	}
}
