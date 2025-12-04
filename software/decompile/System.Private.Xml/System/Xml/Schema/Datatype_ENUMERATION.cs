using System;

namespace System.Xml.Schema
{
	// Token: 0x02000319 RID: 793
	internal class Datatype_ENUMERATION : Datatype_NMTOKEN
	{
		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x000E942A File Offset: 0x000E802A
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ENUMERATION;
			}
		}
	}
}
