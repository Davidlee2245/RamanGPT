using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000438 RID: 1080
	internal class Keys : KeyedCollection<QilName, List<Key>>
	{
		// Token: 0x06002BDD RID: 11229 RVA: 0x00151A20 File Offset: 0x00150620
		protected override QilName GetKeyForItem(List<Key> list)
		{
			return list[0].Name;
		}
	}
}
