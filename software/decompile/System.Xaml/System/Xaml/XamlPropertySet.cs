using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000051 RID: 81
	internal class XamlPropertySet
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x000281B4 File Offset: 0x00026FB4
		public bool Contains(XamlMember member)
		{
			return this.dictionary.ContainsKey(member);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000281C2 File Offset: 0x00026FC2
		public void Add(XamlMember member)
		{
			this.dictionary.Add(member, true);
		}

		// Token: 0x0400029C RID: 668
		private Dictionary<XamlMember, bool> dictionary = new Dictionary<XamlMember, bool>();
	}
}
