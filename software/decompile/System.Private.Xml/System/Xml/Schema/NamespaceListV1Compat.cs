using System;

namespace System.Xml.Schema
{
	// Token: 0x0200032F RID: 815
	internal class NamespaceListV1Compat : NamespaceList
	{
		// Token: 0x0600207C RID: 8316 RVA: 0x00112168 File Offset: 0x00110D68
		public NamespaceListV1Compat(string namespaces, string targetNamespace) : base(namespaces, targetNamespace)
		{
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x00112172 File Offset: 0x00110D72
		public override bool Allows(string ns)
		{
			if (base.Type == NamespaceList.ListType.Other)
			{
				return ns != base.Excluded;
			}
			return base.Allows(ns);
		}
	}
}
