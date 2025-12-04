using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000479 RID: 1145
	internal class NamespaceEvent : Event
	{
		// Token: 0x06002E9C RID: 11932 RVA: 0x001606B2 File Offset: 0x0015F2B2
		public NamespaceEvent(NavigatorInput input)
		{
			this._namespaceUri = input.Value;
			this._name = input.LocalName;
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x001606D4 File Offset: 0x0015F2D4
		public override void ReplaceNamespaceAlias(Compiler compiler)
		{
			if (this._namespaceUri.Length != 0)
			{
				NamespaceInfo namespaceInfo = compiler.FindNamespaceAlias(this._namespaceUri);
				if (namespaceInfo != null)
				{
					this._namespaceUri = namespaceInfo.nameSpace;
					if (namespaceInfo.prefix != null)
					{
						this._name = namespaceInfo.prefix;
					}
				}
			}
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x00160720 File Offset: 0x0015F320
		public override bool Output(Processor processor, ActionFrame frame)
		{
			bool flag = processor.BeginEvent(XPathNodeType.Namespace, null, this._name, this._namespaceUri, false);
			flag = processor.EndEvent(XPathNodeType.Namespace);
			return true;
		}

		// Token: 0x040019ED RID: 6637
		private string _namespaceUri;

		// Token: 0x040019EE RID: 6638
		private string _name;
	}
}
