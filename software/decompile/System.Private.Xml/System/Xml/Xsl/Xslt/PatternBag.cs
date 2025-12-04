using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200041C RID: 1052
	internal class PatternBag
	{
		// Token: 0x06002AE7 RID: 10983 RVA: 0x001498A9 File Offset: 0x001484A9
		public void Clear()
		{
			this.FixedNamePatterns.Clear();
			this.FixedNamePatternsNames.Clear();
			this.NonFixedNamePatterns.Clear();
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x001498CC File Offset: 0x001484CC
		public void Add(Pattern pattern)
		{
			QilName qname = pattern.Match.QName;
			List<Pattern> list;
			if (qname == null)
			{
				list = this.NonFixedNamePatterns;
			}
			else if (!this.FixedNamePatterns.TryGetValue(qname, out list))
			{
				this.FixedNamePatternsNames.Add(qname);
				list = (this.FixedNamePatterns[qname] = new List<Pattern>());
			}
			list.Add(pattern);
		}

		// Token: 0x0400182E RID: 6190
		public Dictionary<QilName, List<Pattern>> FixedNamePatterns = new Dictionary<QilName, List<Pattern>>();

		// Token: 0x0400182F RID: 6191
		public List<QilName> FixedNamePatternsNames = new List<QilName>();

		// Token: 0x04001830 RID: 6192
		public List<Pattern> NonFixedNamePatterns = new List<Pattern>();
	}
}
