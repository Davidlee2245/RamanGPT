using System;

namespace System.Xml.XPath
{
	// Token: 0x02000584 RID: 1412
	internal class XmlEmptyNavigator : XPathNavigator
	{
		// Token: 0x06003A90 RID: 14992 RVA: 0x0016DFCC File Offset: 0x0016CBCC
		private XmlEmptyNavigator()
		{
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003A91 RID: 14993 RVA: 0x001923B8 File Offset: 0x00190FB8
		public static XmlEmptyNavigator Singleton
		{
			get
			{
				if (XmlEmptyNavigator.s_singleton == null)
				{
					XmlEmptyNavigator.s_singleton = new XmlEmptyNavigator();
				}
				return XmlEmptyNavigator.s_singleton;
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003A92 RID: 14994 RVA: 0x000E942A File Offset: 0x000E802A
		public override XPathNodeType NodeType
		{
			get
			{
				return XPathNodeType.All;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003A93 RID: 14995 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string LocalName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003A95 RID: 14997 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string Name
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string Prefix
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003A97 RID: 14999 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003A98 RID: 15000 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string Value
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003A99 RID: 15001 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06003A9B RID: 15003 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool HasAttributes
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool HasChildren
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x001923D6 File Offset: 0x00190FD6
		public override XmlNameTable NameTable
		{
			get
			{
				return new NameTable();
			}
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToFirstChild()
		{
			return false;
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void MoveToRoot()
		{
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToNext()
		{
			return false;
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToPrevious()
		{
			return false;
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToFirst()
		{
			return false;
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToFirstAttribute()
		{
			return false;
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToNextAttribute()
		{
			return false;
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToId(string id)
		{
			return false;
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x0007140A File Offset: 0x0007000A
		public override string GetAttribute(string localName, string namespaceName)
		{
			return null;
		}

		// Token: 0x06003AA7 RID: 15015 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToAttribute(string localName, string namespaceName)
		{
			return false;
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x0007140A File Offset: 0x0007000A
		public override string GetNamespace(string name)
		{
			return null;
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToNamespace(string prefix)
		{
			return false;
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveToParent()
		{
			return false;
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x0009AF13 File Offset: 0x00099B13
		public override bool MoveTo(XPathNavigator other)
		{
			return this == other;
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x001923DD File Offset: 0x00190FDD
		public override XmlNodeOrder ComparePosition(XPathNavigator other)
		{
			if (this != other)
			{
				return XmlNodeOrder.Unknown;
			}
			return XmlNodeOrder.Same;
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x0009AF13 File Offset: 0x00099B13
		public override bool IsSamePosition(XPathNavigator other)
		{
			return this == other;
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x0007140D File Offset: 0x0007000D
		public override XPathNavigator Clone()
		{
			return this;
		}

		// Token: 0x04002078 RID: 8312
		private static volatile XmlEmptyNavigator s_singleton;
	}
}
