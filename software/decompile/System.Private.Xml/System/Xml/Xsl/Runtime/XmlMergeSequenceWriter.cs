using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200051D RID: 1309
	internal class XmlMergeSequenceWriter : XmlSequenceWriter
	{
		// Token: 0x060033DD RID: 13277 RVA: 0x001744FA File Offset: 0x001730FA
		public XmlMergeSequenceWriter(XmlRawWriter xwrt)
		{
			this._xwrt = xwrt;
			this._lastItemWasAtomic = false;
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x00174510 File Offset: 0x00173110
		public override XmlRawWriter StartTree(XPathNodeType rootType, IXmlNamespaceResolver nsResolver, XmlNameTable nameTable)
		{
			if (rootType == XPathNodeType.Attribute || rootType == XPathNodeType.Namespace)
			{
				throw new XslTransformException(SR.XmlIl_TopLevelAttrNmsp, new string[]
				{
					string.Empty
				});
			}
			this._xwrt.NamespaceResolver = nsResolver;
			return this._xwrt;
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x00174545 File Offset: 0x00173145
		public override void EndTree()
		{
			this._lastItemWasAtomic = false;
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x00174550 File Offset: 0x00173150
		public override void WriteItem(XPathItem item)
		{
			if (!item.IsNode)
			{
				this.WriteString(item.Value);
				return;
			}
			XPathNavigator xpathNavigator = item as XPathNavigator;
			if (xpathNavigator.NodeType == XPathNodeType.Attribute || xpathNavigator.NodeType == XPathNodeType.Namespace)
			{
				throw new XslTransformException(SR.XmlIl_TopLevelAttrNmsp, new string[]
				{
					string.Empty
				});
			}
			this.CopyNode(xpathNavigator);
			this._lastItemWasAtomic = false;
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x001745B2 File Offset: 0x001731B2
		private void WriteString(string value)
		{
			if (this._lastItemWasAtomic)
			{
				this._xwrt.WriteWhitespace(" ");
			}
			else
			{
				this._lastItemWasAtomic = true;
			}
			this._xwrt.WriteString(value);
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x001745E4 File Offset: 0x001731E4
		private void CopyNode(XPathNavigator nav)
		{
			int num = 0;
			for (;;)
			{
				IL_02:
				if (this.CopyShallowNode(nav))
				{
					XPathNodeType nodeType = nav.NodeType;
					if (nodeType == XPathNodeType.Element)
					{
						if (nav.MoveToFirstAttribute())
						{
							do
							{
								this.CopyShallowNode(nav);
							}
							while (nav.MoveToNextAttribute());
							nav.MoveToParent();
						}
						XPathNamespaceScope xpathNamespaceScope = (num == 0) ? XPathNamespaceScope.ExcludeXml : XPathNamespaceScope.Local;
						if (nav.MoveToFirstNamespace(xpathNamespaceScope))
						{
							this.CopyNamespaces(nav, xpathNamespaceScope);
							nav.MoveToParent();
						}
						this._xwrt.StartElementContent();
					}
					if (nav.MoveToFirstChild())
					{
						num++;
						continue;
					}
					if (nav.NodeType == XPathNodeType.Element)
					{
						this._xwrt.WriteEndElement(nav.Prefix, nav.LocalName, nav.NamespaceURI);
					}
				}
				while (num != 0)
				{
					if (nav.MoveToNext())
					{
						goto IL_02;
					}
					num--;
					nav.MoveToParent();
					if (nav.NodeType == XPathNodeType.Element)
					{
						this._xwrt.WriteFullEndElement(nav.Prefix, nav.LocalName, nav.NamespaceURI);
					}
				}
				break;
			}
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x001746CC File Offset: 0x001732CC
		private bool CopyShallowNode(XPathNavigator nav)
		{
			bool result = false;
			switch (nav.NodeType)
			{
			case XPathNodeType.Root:
				result = true;
				break;
			case XPathNodeType.Element:
				this._xwrt.WriteStartElement(nav.Prefix, nav.LocalName, nav.NamespaceURI);
				result = true;
				break;
			case XPathNodeType.Attribute:
				this._xwrt.WriteStartAttribute(nav.Prefix, nav.LocalName, nav.NamespaceURI);
				this._xwrt.WriteString(nav.Value);
				this._xwrt.WriteEndAttribute();
				break;
			case XPathNodeType.Namespace:
				this._xwrt.WriteNamespaceDeclaration(nav.LocalName, nav.Value);
				break;
			case XPathNodeType.Text:
				this._xwrt.WriteString(nav.Value);
				break;
			case XPathNodeType.SignificantWhitespace:
			case XPathNodeType.Whitespace:
				this._xwrt.WriteWhitespace(nav.Value);
				break;
			case XPathNodeType.ProcessingInstruction:
				this._xwrt.WriteProcessingInstruction(nav.LocalName, nav.Value);
				break;
			case XPathNodeType.Comment:
				this._xwrt.WriteComment(nav.Value);
				break;
			}
			return result;
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x001747E0 File Offset: 0x001733E0
		private void CopyNamespaces(XPathNavigator nav, XPathNamespaceScope nsScope)
		{
			string localName = nav.LocalName;
			string value = nav.Value;
			if (nav.MoveToNextNamespace(nsScope))
			{
				this.CopyNamespaces(nav, nsScope);
			}
			this._xwrt.WriteNamespaceDeclaration(localName, value);
		}

		// Token: 0x04001D09 RID: 7433
		private readonly XmlRawWriter _xwrt;

		// Token: 0x04001D0A RID: 7434
		private bool _lastItemWasAtomic;
	}
}
