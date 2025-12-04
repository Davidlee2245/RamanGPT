using System;
using System.Collections;
using System.Globalization;

namespace System.Xml.Serialization
{
	// Token: 0x0200059A RID: 1434
	internal class CaseInsensitiveKeyComparer : CaseInsensitiveComparer, IEqualityComparer
	{
		// Token: 0x06003B7B RID: 15227 RVA: 0x00194F3A File Offset: 0x00193B3A
		public CaseInsensitiveKeyComparer() : base(CultureInfo.CurrentCulture)
		{
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x00194F47 File Offset: 0x00193B47
		bool IEqualityComparer.Equals(object x, object y)
		{
			return base.Compare(x, y) == 0;
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x00194F54 File Offset: 0x00193B54
		int IEqualityComparer.GetHashCode(object obj)
		{
			string text = obj as string;
			if (text == null)
			{
				throw new ArgumentException(null, "obj");
			}
			return CultureInfo.CurrentCulture.TextInfo.ToUpper(text).GetHashCode();
		}
	}
}
