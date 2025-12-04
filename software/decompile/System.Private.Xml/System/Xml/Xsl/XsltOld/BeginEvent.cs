using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000459 RID: 1113
	internal class BeginEvent : Event
	{
		// Token: 0x06002D75 RID: 11637 RVA: 0x0015BA6C File Offset: 0x0015A66C
		public BeginEvent(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			this._nodeType = input.NodeType;
			this._namespaceUri = input.NamespaceURI;
			this._name = input.LocalName;
			this._prefix = input.Prefix;
			this._empty = input.IsEmptyTag;
			if (this._nodeType == XPathNodeType.Element)
			{
				this._htmlProps = HtmlElementProps.GetProps(this._name);
				return;
			}
			if (this._nodeType == XPathNodeType.Attribute)
			{
				this._htmlProps = HtmlAttributeProps.GetProps(this._name);
			}
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x0015BAF8 File Offset: 0x0015A6F8
		public override void ReplaceNamespaceAlias(Compiler compiler)
		{
			if (this._nodeType == XPathNodeType.Attribute && this._namespaceUri.Length == 0)
			{
				return;
			}
			NamespaceInfo namespaceInfo = compiler.FindNamespaceAlias(this._namespaceUri);
			if (namespaceInfo != null)
			{
				this._namespaceUri = namespaceInfo.nameSpace;
				if (namespaceInfo.prefix != null)
				{
					this._prefix = namespaceInfo.prefix;
				}
			}
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x0015BB4C File Offset: 0x0015A74C
		public override bool Output(Processor processor, ActionFrame frame)
		{
			return processor.BeginEvent(this._nodeType, this._prefix, this._name, this._namespaceUri, this._empty, this._htmlProps, false);
		}

		// Token: 0x04001982 RID: 6530
		private readonly XPathNodeType _nodeType;

		// Token: 0x04001983 RID: 6531
		private string _namespaceUri;

		// Token: 0x04001984 RID: 6532
		private readonly string _name;

		// Token: 0x04001985 RID: 6533
		private string _prefix;

		// Token: 0x04001986 RID: 6534
		private readonly bool _empty;

		// Token: 0x04001987 RID: 6535
		private readonly object _htmlProps;
	}
}
