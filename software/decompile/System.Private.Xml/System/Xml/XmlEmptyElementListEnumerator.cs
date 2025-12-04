using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200025A RID: 602
	internal class XmlEmptyElementListEnumerator : IEnumerator
	{
		// Token: 0x06001A43 RID: 6723 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public XmlEmptyElementListEnumerator(XmlElementList list)
		{
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x00070238 File Offset: 0x0006EE38
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00070D8A File Offset: 0x0006F98A
		public void Reset()
		{
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0007140A File Offset: 0x0007000A
		public object Current
		{
			get
			{
				return null;
			}
		}
	}
}
