using System;
using System.Collections;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000550 RID: 1360
	internal sealed class SubstitutionList
	{
		// Token: 0x06003755 RID: 14165 RVA: 0x0017B8D0 File Offset: 0x0017A4D0
		public SubstitutionList()
		{
			this._s = new ArrayList(4);
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x0017B8E4 File Offset: 0x0017A4E4
		public void AddSubstitutionPair(QilNode find, QilNode replace)
		{
			this._s.Add(find);
			this._s.Add(replace);
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x0017B900 File Offset: 0x0017A500
		public void RemoveLastSubstitutionPair()
		{
			this._s.RemoveRange(this._s.Count - 2, 2);
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x0017B91C File Offset: 0x0017A51C
		public QilNode FindReplacement(QilNode n)
		{
			for (int i = this._s.Count - 2; i >= 0; i -= 2)
			{
				if (this._s[i] == n)
				{
					return (QilNode)this._s[i + 1];
				}
			}
			return null;
		}

		// Token: 0x04001E0D RID: 7693
		private readonly ArrayList _s;
	}
}
