using System;
using System.Collections;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066C RID: 1644
	internal sealed class DocumentListVM_Comparer : IComparer
	{
		// Token: 0x060031CD RID: 12749 RVA: 0x000C86DC File Offset: 0x000C68DC
		public int Compare(object x, object y)
		{
			DocumentListVM a = x as DocumentListVM;
			DocumentListVM b = y as DocumentListVM;
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
		}
	}
}
