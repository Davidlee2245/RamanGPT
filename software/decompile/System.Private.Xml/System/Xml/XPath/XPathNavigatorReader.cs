using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace System.Xml.XPath
{
	// Token: 0x02000581 RID: 1409
	internal class XPathNavigatorReader : XmlReader, IXmlNamespaceResolver
	{
		// Token: 0x06003A55 RID: 14933 RVA: 0x0019131A File Offset: 0x0018FF1A
		internal static XmlNodeType ToXmlNodeType(XPathNodeType typ)
		{
			return XPathNavigatorReader.convertFromXPathNodeType[(int)typ];
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x00191323 File Offset: 0x0018FF23
		internal object UnderlyingObject
		{
			get
			{
				return this._nav.UnderlyingObject;
			}
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x00191330 File Offset: 0x0018FF30
		public static XPathNavigatorReader Create(XPathNavigator navToRead)
		{
			XPathNavigator xpathNavigator = navToRead.Clone();
			IXmlLineInfo xli = xpathNavigator as IXmlLineInfo;
			IXmlSchemaInfo xmlSchemaInfo = xpathNavigator as IXmlSchemaInfo;
			if (xmlSchemaInfo == null)
			{
				return new XPathNavigatorReader(xpathNavigator, xli, xmlSchemaInfo);
			}
			return new XPathNavigatorReaderWithSI(xpathNavigator, xli, xmlSchemaInfo);
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x00191368 File Offset: 0x0018FF68
		protected XPathNavigatorReader(XPathNavigator navToRead, IXmlLineInfo xli, IXmlSchemaInfo xsi)
		{
			this._navToRead = navToRead;
			this.lineInfo = xli;
			this.schemaInfo = xsi;
			this._nav = XmlEmptyNavigator.Singleton;
			this._state = XPathNavigatorReader.State.Initial;
			this._depth = 0;
			this._nodeType = XPathNavigatorReader.ToXmlNodeType(this._nav.NodeType);
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003A59 RID: 14937 RVA: 0x001913BF File Offset: 0x0018FFBF
		protected bool IsReading
		{
			get
			{
				return this._state > XPathNavigatorReader.State.Initial && this._state < XPathNavigatorReader.State.EOF;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x001913D5 File Offset: 0x0018FFD5
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return XPathNavigator.GetNamespaces(this);
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003A5B RID: 14939 RVA: 0x001913DD File Offset: 0x0018FFDD
		public override XmlNameTable NameTable
		{
			get
			{
				return this._navToRead.NameTable;
			}
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x001913EA File Offset: 0x0018FFEA
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this._nav.GetNamespacesInScope(scope);
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x001913F8 File Offset: 0x0018FFF8
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this._nav.LookupNamespace(prefix);
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x00191406 File Offset: 0x00190006
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this._nav.LookupPrefix(namespaceName);
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003A5F RID: 14943 RVA: 0x00191414 File Offset: 0x00190014
		public override XmlReaderSettings Settings
		{
			get
			{
				return new XmlReaderSettings
				{
					NameTable = this.NameTable,
					ConformanceLevel = ConformanceLevel.Fragment,
					CheckCharacters = false,
					ReadOnly = true
				};
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x00191449 File Offset: 0x00190049
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				if (this._nodeType == XmlNodeType.Text)
				{
					return null;
				}
				return this._nav.SchemaInfo;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003A61 RID: 14945 RVA: 0x00191461 File Offset: 0x00190061
		public override Type ValueType
		{
			get
			{
				return this._nav.ValueType;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x0019146E File Offset: 0x0019006E
		public override XmlNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003A63 RID: 14947 RVA: 0x00191476 File Offset: 0x00190076
		public override string NamespaceURI
		{
			get
			{
				if (this._nav.NodeType == XPathNodeType.Namespace)
				{
					return this.NameTable.Add("http://www.w3.org/2000/xmlns/");
				}
				if (this.NodeType == XmlNodeType.Text)
				{
					return string.Empty;
				}
				return this._nav.NamespaceURI;
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x001914B4 File Offset: 0x001900B4
		public override string LocalName
		{
			get
			{
				if (this._nav.NodeType == XPathNodeType.Namespace && this._nav.LocalName.Length == 0)
				{
					return this.NameTable.Add("xmlns");
				}
				if (this.NodeType == XmlNodeType.Text)
				{
					return string.Empty;
				}
				return this._nav.LocalName;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003A65 RID: 14949 RVA: 0x0019150C File Offset: 0x0019010C
		public override string Prefix
		{
			get
			{
				if (this._nav.NodeType == XPathNodeType.Namespace && this._nav.LocalName.Length != 0)
				{
					return this.NameTable.Add("xmlns");
				}
				if (this.NodeType == XmlNodeType.Text)
				{
					return string.Empty;
				}
				return this._nav.Prefix;
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x00191564 File Offset: 0x00190164
		public override string BaseURI
		{
			get
			{
				if (this._state == XPathNavigatorReader.State.Initial)
				{
					return this._navToRead.BaseURI;
				}
				return this._nav.BaseURI;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003A67 RID: 14951 RVA: 0x00191585 File Offset: 0x00190185
		public override bool IsEmptyElement
		{
			get
			{
				return this._nav.IsEmptyElement;
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003A68 RID: 14952 RVA: 0x00191594 File Offset: 0x00190194
		public override XmlSpace XmlSpace
		{
			get
			{
				XPathNavigator xpathNavigator = this._nav.Clone();
				for (;;)
				{
					if (xpathNavigator.MoveToAttribute("space", "http://www.w3.org/XML/1998/namespace"))
					{
						string a = XmlConvert.TrimString(xpathNavigator.Value);
						if (a == "default")
						{
							break;
						}
						if (a == "preserve")
						{
							return XmlSpace.Preserve;
						}
						xpathNavigator.MoveToParent();
					}
					if (!xpathNavigator.MoveToParent())
					{
						return XmlSpace.None;
					}
				}
				return XmlSpace.Default;
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003A69 RID: 14953 RVA: 0x001915FB File Offset: 0x001901FB
		public override string XmlLang
		{
			get
			{
				return this._nav.XmlLang;
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003A6A RID: 14954 RVA: 0x00191608 File Offset: 0x00190208
		public override bool HasValue
		{
			get
			{
				return this._nodeType != XmlNodeType.Element && this._nodeType != XmlNodeType.Document && this._nodeType != XmlNodeType.EndElement && this._nodeType != XmlNodeType.None;
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003A6B RID: 14955 RVA: 0x00191632 File Offset: 0x00190232
		public override string Value
		{
			get
			{
				if (this._nodeType != XmlNodeType.Element && this._nodeType != XmlNodeType.Document && this._nodeType != XmlNodeType.EndElement && this._nodeType != XmlNodeType.None)
				{
					return this._nav.Value;
				}
				return string.Empty;
			}
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x0019166C File Offset: 0x0019026C
		private XPathNavigator GetElemNav()
		{
			switch (this._state)
			{
			case XPathNavigatorReader.State.Content:
				return this._nav.Clone();
			case XPathNavigatorReader.State.Attribute:
			case XPathNavigatorReader.State.AttrVal:
			{
				XPathNavigator xpathNavigator = this._nav.Clone();
				if (xpathNavigator.MoveToParent())
				{
					return xpathNavigator;
				}
				break;
			}
			case XPathNavigatorReader.State.InReadBinary:
			{
				this._state = this._savedState;
				XPathNavigator elemNav = this.GetElemNav();
				this._state = XPathNavigatorReader.State.InReadBinary;
				return elemNav;
			}
			}
			return null;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x001916E0 File Offset: 0x001902E0
		private XPathNavigator GetElemNav(out int depth)
		{
			XPathNavigator xpathNavigator = null;
			switch (this._state)
			{
			case XPathNavigatorReader.State.Content:
				if (this._nodeType == XmlNodeType.Element)
				{
					xpathNavigator = this._nav.Clone();
				}
				depth = this._depth;
				return xpathNavigator;
			case XPathNavigatorReader.State.Attribute:
				xpathNavigator = this._nav.Clone();
				xpathNavigator.MoveToParent();
				depth = this._depth - 1;
				return xpathNavigator;
			case XPathNavigatorReader.State.AttrVal:
				xpathNavigator = this._nav.Clone();
				xpathNavigator.MoveToParent();
				depth = this._depth - 2;
				return xpathNavigator;
			case XPathNavigatorReader.State.InReadBinary:
				this._state = this._savedState;
				xpathNavigator = this.GetElemNav(out depth);
				this._state = XPathNavigatorReader.State.InReadBinary;
				return xpathNavigator;
			}
			depth = this._depth;
			return xpathNavigator;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x00191797 File Offset: 0x00190397
		private void MoveToAttr(XPathNavigator nav, int depth)
		{
			this._nav.MoveTo(nav);
			this._depth = depth;
			this._nodeType = XmlNodeType.Attribute;
			this._state = XPathNavigatorReader.State.Attribute;
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003A6F RID: 14959 RVA: 0x001917BC File Offset: 0x001903BC
		public override int AttributeCount
		{
			get
			{
				if (this._attrCount < 0)
				{
					XPathNavigator elemNav = this.GetElemNav();
					int num = 0;
					if (elemNav != null)
					{
						if (elemNav.MoveToFirstNamespace(XPathNamespaceScope.Local))
						{
							do
							{
								num++;
							}
							while (elemNav.MoveToNextNamespace(XPathNamespaceScope.Local));
							elemNav.MoveToParent();
						}
						if (elemNav.MoveToFirstAttribute())
						{
							do
							{
								num++;
							}
							while (elemNav.MoveToNextAttribute());
						}
					}
					this._attrCount = num;
				}
				return this._attrCount;
			}
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x0019181C File Offset: 0x0019041C
		public override string GetAttribute(string name)
		{
			XPathNavigator xpathNavigator = this._nav;
			XPathNodeType nodeType = xpathNavigator.NodeType;
			if (nodeType != XPathNodeType.Element)
			{
				if (nodeType != XPathNodeType.Attribute)
				{
					return null;
				}
				xpathNavigator = xpathNavigator.Clone();
				if (!xpathNavigator.MoveToParent())
				{
					return null;
				}
			}
			string text;
			string text2;
			ValidateNames.SplitQName(name, out text, out text2);
			if (text.Length == 0)
			{
				if (text2 == "xmlns")
				{
					return xpathNavigator.GetNamespace(string.Empty);
				}
				if (xpathNavigator == this._nav)
				{
					xpathNavigator = xpathNavigator.Clone();
				}
				if (xpathNavigator.MoveToAttribute(text2, string.Empty))
				{
					return xpathNavigator.Value;
				}
			}
			else
			{
				if (text == "xmlns")
				{
					return xpathNavigator.GetNamespace(text2);
				}
				if (xpathNavigator == this._nav)
				{
					xpathNavigator = xpathNavigator.Clone();
				}
				if (xpathNavigator.MoveToFirstAttribute())
				{
					while (!(xpathNavigator.LocalName == text2) || !(xpathNavigator.Prefix == text))
					{
						if (!xpathNavigator.MoveToNextAttribute())
						{
							goto IL_D1;
						}
					}
					return xpathNavigator.Value;
				}
			}
			IL_D1:
			return null;
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x001918FC File Offset: 0x001904FC
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (localName == null)
			{
				throw new ArgumentNullException("localName");
			}
			XPathNavigator xpathNavigator = this._nav;
			XPathNodeType nodeType = xpathNavigator.NodeType;
			if (nodeType != XPathNodeType.Element)
			{
				if (nodeType != XPathNodeType.Attribute)
				{
					return null;
				}
				xpathNavigator = xpathNavigator.Clone();
				if (!xpathNavigator.MoveToParent())
				{
					return null;
				}
			}
			if (namespaceURI == "http://www.w3.org/2000/xmlns/")
			{
				if (localName == "xmlns")
				{
					localName = string.Empty;
				}
				return xpathNavigator.GetNamespace(localName);
			}
			if (namespaceURI == null)
			{
				namespaceURI = string.Empty;
			}
			if (xpathNavigator == this._nav)
			{
				xpathNavigator = xpathNavigator.Clone();
			}
			if (xpathNavigator.MoveToAttribute(localName, namespaceURI))
			{
				return xpathNavigator.Value;
			}
			return null;
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x00191998 File Offset: 0x00190598
		private static string GetNamespaceByIndex(XPathNavigator nav, int index, out int count)
		{
			string value = nav.Value;
			string result = null;
			if (nav.MoveToNextNamespace(XPathNamespaceScope.Local))
			{
				result = XPathNavigatorReader.GetNamespaceByIndex(nav, index, out count);
			}
			else
			{
				count = 0;
			}
			if (count == index)
			{
				result = value;
			}
			count++;
			return result;
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x001919D4 File Offset: 0x001905D4
		public override string GetAttribute(int index)
		{
			if (index >= 0)
			{
				XPathNavigator elemNav = this.GetElemNav();
				if (elemNav != null)
				{
					if (elemNav.MoveToFirstNamespace(XPathNamespaceScope.Local))
					{
						int num;
						string namespaceByIndex = XPathNavigatorReader.GetNamespaceByIndex(elemNav, index, out num);
						if (namespaceByIndex != null)
						{
							return namespaceByIndex;
						}
						index -= num;
						elemNav.MoveToParent();
					}
					if (elemNav.MoveToFirstAttribute())
					{
						while (index != 0)
						{
							index--;
							if (!elemNav.MoveToNextAttribute())
							{
								goto IL_51;
							}
						}
						return elemNav.Value;
					}
				}
			}
			IL_51:
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x00191A3C File Offset: 0x0019063C
		public override bool MoveToAttribute(string localName, string namespaceName)
		{
			if (localName == null)
			{
				throw new ArgumentNullException("localName");
			}
			int depth = this._depth;
			XPathNavigator elemNav = this.GetElemNav(out depth);
			if (elemNav != null)
			{
				if (namespaceName == "http://www.w3.org/2000/xmlns/")
				{
					if (localName == "xmlns")
					{
						localName = string.Empty;
					}
					if (!elemNav.MoveToFirstNamespace(XPathNamespaceScope.Local))
					{
						return false;
					}
					while (!(elemNav.LocalName == localName))
					{
						if (!elemNav.MoveToNextNamespace(XPathNamespaceScope.Local))
						{
							return false;
						}
					}
				}
				else
				{
					if (namespaceName == null)
					{
						namespaceName = string.Empty;
					}
					if (!elemNav.MoveToAttribute(localName, namespaceName))
					{
						return false;
					}
				}
				if (this._state == XPathNavigatorReader.State.InReadBinary)
				{
					this._readBinaryHelper.Finish();
					this._state = this._savedState;
				}
				this.MoveToAttr(elemNav, depth + 1);
				return true;
			}
			return false;
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x00191AF0 File Offset: 0x001906F0
		public override bool MoveToFirstAttribute()
		{
			int num;
			XPathNavigator elemNav = this.GetElemNav(out num);
			if (elemNav != null)
			{
				if (elemNav.MoveToFirstNamespace(XPathNamespaceScope.Local))
				{
					while (elemNav.MoveToNextNamespace(XPathNamespaceScope.Local))
					{
					}
				}
				else if (!elemNav.MoveToFirstAttribute())
				{
					return false;
				}
				if (this._state == XPathNavigatorReader.State.InReadBinary)
				{
					this._readBinaryHelper.Finish();
					this._state = this._savedState;
				}
				this.MoveToAttr(elemNav, num + 1);
				return true;
			}
			return false;
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x00191B54 File Offset: 0x00190754
		public override bool MoveToNextAttribute()
		{
			switch (this._state)
			{
			case XPathNavigatorReader.State.Content:
				return this.MoveToFirstAttribute();
			case XPathNavigatorReader.State.Attribute:
			{
				if (XPathNodeType.Attribute == this._nav.NodeType)
				{
					return this._nav.MoveToNextAttribute();
				}
				XPathNavigator xpathNavigator = this._nav.Clone();
				if (!xpathNavigator.MoveToParent())
				{
					return false;
				}
				if (!xpathNavigator.MoveToFirstNamespace(XPathNamespaceScope.Local))
				{
					return false;
				}
				if (!xpathNavigator.IsSamePosition(this._nav))
				{
					XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
					while (xpathNavigator.MoveToNextNamespace(XPathNamespaceScope.Local))
					{
						if (xpathNavigator.IsSamePosition(this._nav))
						{
							this._nav.MoveTo(xpathNavigator2);
							return true;
						}
						xpathNavigator2.MoveTo(xpathNavigator);
					}
					return false;
				}
				xpathNavigator.MoveToParent();
				if (!xpathNavigator.MoveToFirstAttribute())
				{
					return false;
				}
				this._nav.MoveTo(xpathNavigator);
				return true;
			}
			case XPathNavigatorReader.State.AttrVal:
				this._depth--;
				this._state = XPathNavigatorReader.State.Attribute;
				if (!this.MoveToNextAttribute())
				{
					this._depth++;
					this._state = XPathNavigatorReader.State.AttrVal;
					return false;
				}
				this._nodeType = XmlNodeType.Attribute;
				return true;
			case XPathNavigatorReader.State.InReadBinary:
				this._state = this._savedState;
				if (!this.MoveToNextAttribute())
				{
					this._state = XPathNavigatorReader.State.InReadBinary;
					return false;
				}
				this._readBinaryHelper.Finish();
				return true;
			}
			return false;
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x00191C9C File Offset: 0x0019089C
		public override bool MoveToAttribute(string name)
		{
			int num;
			XPathNavigator elemNav = this.GetElemNav(out num);
			if (elemNav == null)
			{
				return false;
			}
			string text;
			string empty;
			ValidateNames.SplitQName(name, out text, out empty);
			bool flag;
			if ((flag = (text.Length == 0 && empty == "xmlns")) || text == "xmlns")
			{
				if (flag)
				{
					empty = string.Empty;
				}
				if (elemNav.MoveToFirstNamespace(XPathNamespaceScope.Local))
				{
					while (!(elemNav.LocalName == empty))
					{
						if (!elemNav.MoveToNextNamespace(XPathNamespaceScope.Local))
						{
							return false;
						}
					}
					goto IL_B5;
				}
			}
			else if (text.Length == 0)
			{
				if (elemNav.MoveToAttribute(empty, string.Empty))
				{
					goto IL_B5;
				}
			}
			else if (elemNav.MoveToFirstAttribute())
			{
				while (!(elemNav.LocalName == empty) || !(elemNav.Prefix == text))
				{
					if (!elemNav.MoveToNextAttribute())
					{
						return false;
					}
				}
				goto IL_B5;
			}
			return false;
			IL_B5:
			if (this._state == XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper.Finish();
				this._state = this._savedState;
			}
			this.MoveToAttr(elemNav, num + 1);
			return true;
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00191D8C File Offset: 0x0019098C
		public override bool MoveToElement()
		{
			XPathNavigatorReader.State state = this._state;
			if (state - XPathNavigatorReader.State.Attribute > 1)
			{
				if (state == XPathNavigatorReader.State.InReadBinary)
				{
					this._state = this._savedState;
					if (!this.MoveToElement())
					{
						this._state = XPathNavigatorReader.State.InReadBinary;
						return false;
					}
					this._readBinaryHelper.Finish();
				}
				return false;
			}
			if (!this._nav.MoveToParent())
			{
				return false;
			}
			this._depth--;
			if (this._state == XPathNavigatorReader.State.AttrVal)
			{
				this._depth--;
			}
			this._state = XPathNavigatorReader.State.Content;
			this._nodeType = XmlNodeType.Element;
			return true;
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003A79 RID: 14969 RVA: 0x00191E19 File Offset: 0x00190A19
		public override bool EOF
		{
			get
			{
				return this._state == XPathNavigatorReader.State.EOF;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003A7A RID: 14970 RVA: 0x00191E24 File Offset: 0x00190A24
		public override ReadState ReadState
		{
			get
			{
				switch (this._state)
				{
				case XPathNavigatorReader.State.Initial:
					return ReadState.Initial;
				case XPathNavigatorReader.State.Content:
				case XPathNavigatorReader.State.EndElement:
				case XPathNavigatorReader.State.Attribute:
				case XPathNavigatorReader.State.AttrVal:
				case XPathNavigatorReader.State.InReadBinary:
					return ReadState.Interactive;
				case XPathNavigatorReader.State.EOF:
					return ReadState.EndOfFile;
				case XPathNavigatorReader.State.Closed:
					return ReadState.Closed;
				default:
					return ReadState.Error;
				}
			}
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x000877AA File Offset: 0x000863AA
		public override void ResolveEntity()
		{
			throw new InvalidOperationException(SR.Xml_InvalidOperation);
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x00191E6C File Offset: 0x00190A6C
		public override bool ReadAttributeValue()
		{
			if (this._state == XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper.Finish();
				this._state = this._savedState;
			}
			if (this._state == XPathNavigatorReader.State.Attribute)
			{
				this._state = XPathNavigatorReader.State.AttrVal;
				this._nodeType = XmlNodeType.Text;
				this._depth++;
				return true;
			}
			return false;
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06003A7D RID: 14973 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00191EC4 File Offset: 0x00190AC4
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._state;
			}
			this._state = this._savedState;
			int result = this._readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this._savedState = this._state;
			this._state = XPathNavigatorReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00191F34 File Offset: 0x00190B34
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._state;
			}
			this._state = this._savedState;
			int result = this._readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this._savedState = this._state;
			this._state = XPathNavigatorReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x00191FA4 File Offset: 0x00190BA4
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._state;
			}
			this._state = this._savedState;
			int result = this._readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this._savedState = this._state;
			this._state = XPathNavigatorReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x00192014 File Offset: 0x00190C14
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this._state != XPathNavigatorReader.State.InReadBinary)
			{
				this._readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this._readBinaryHelper, this);
				this._savedState = this._state;
			}
			this._state = this._savedState;
			int result = this._readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this._savedState = this._state;
			this._state = XPathNavigatorReader.State.InReadBinary;
			return result;
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x001913F8 File Offset: 0x0018FFF8
		public override string LookupNamespace(string prefix)
		{
			return this._nav.LookupNamespace(prefix);
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003A83 RID: 14979 RVA: 0x00192082 File Offset: 0x00190C82
		public override int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x0019208C File Offset: 0x00190C8C
		public override bool Read()
		{
			this._attrCount = -1;
			switch (this._state)
			{
			case XPathNavigatorReader.State.Initial:
				this._nav = this._navToRead;
				this._state = XPathNavigatorReader.State.Content;
				if (this._nav.NodeType == XPathNodeType.Root)
				{
					if (!this._nav.MoveToFirstChild())
					{
						this.SetEOF();
						return false;
					}
					this._readEntireDocument = true;
				}
				else if (XPathNodeType.Attribute == this._nav.NodeType)
				{
					this._state = XPathNavigatorReader.State.Attribute;
				}
				this._nodeType = XPathNavigatorReader.ToXmlNodeType(this._nav.NodeType);
				return true;
			case XPathNavigatorReader.State.Content:
				break;
			case XPathNavigatorReader.State.EndElement:
				goto IL_114;
			case XPathNavigatorReader.State.Attribute:
			case XPathNavigatorReader.State.AttrVal:
				if (!this._nav.MoveToParent())
				{
					this.SetEOF();
					return false;
				}
				this._nodeType = XPathNavigatorReader.ToXmlNodeType(this._nav.NodeType);
				this._depth--;
				if (this._state == XPathNavigatorReader.State.AttrVal)
				{
					this._depth--;
				}
				break;
			case XPathNavigatorReader.State.InReadBinary:
				this._state = this._savedState;
				this._readBinaryHelper.Finish();
				return this.Read();
			case XPathNavigatorReader.State.EOF:
			case XPathNavigatorReader.State.Closed:
			case XPathNavigatorReader.State.Error:
				return false;
			default:
				return true;
			}
			if (this._nav.MoveToFirstChild())
			{
				this._nodeType = XPathNavigatorReader.ToXmlNodeType(this._nav.NodeType);
				this._depth++;
				this._state = XPathNavigatorReader.State.Content;
				return true;
			}
			if (this._nodeType == XmlNodeType.Element && !this._nav.IsEmptyElement)
			{
				this._nodeType = XmlNodeType.EndElement;
				this._state = XPathNavigatorReader.State.EndElement;
				return true;
			}
			IL_114:
			if (this._depth == 0 && !this._readEntireDocument)
			{
				this.SetEOF();
				return false;
			}
			if (this._nav.MoveToNext())
			{
				this._nodeType = XPathNavigatorReader.ToXmlNodeType(this._nav.NodeType);
				this._state = XPathNavigatorReader.State.Content;
			}
			else
			{
				if (this._depth <= 0 || !this._nav.MoveToParent())
				{
					this.SetEOF();
					return false;
				}
				this._nodeType = XmlNodeType.EndElement;
				this._state = XPathNavigatorReader.State.EndElement;
				this._depth--;
			}
			return true;
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x001922A8 File Offset: 0x00190EA8
		public override void Close()
		{
			this._nav = XmlEmptyNavigator.Singleton;
			this._nodeType = XmlNodeType.None;
			this._state = XPathNavigatorReader.State.Closed;
			this._depth = 0;
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x001922CA File Offset: 0x00190ECA
		private void SetEOF()
		{
			this._nav = XmlEmptyNavigator.Singleton;
			this._nodeType = XmlNodeType.None;
			this._state = XPathNavigatorReader.State.EOF;
			this._depth = 0;
		}

		// Token: 0x04002062 RID: 8290
		private XPathNavigator _nav;

		// Token: 0x04002063 RID: 8291
		private readonly XPathNavigator _navToRead;

		// Token: 0x04002064 RID: 8292
		private int _depth;

		// Token: 0x04002065 RID: 8293
		private XPathNavigatorReader.State _state;

		// Token: 0x04002066 RID: 8294
		private XmlNodeType _nodeType;

		// Token: 0x04002067 RID: 8295
		private int _attrCount;

		// Token: 0x04002068 RID: 8296
		private bool _readEntireDocument;

		// Token: 0x04002069 RID: 8297
		protected IXmlLineInfo lineInfo;

		// Token: 0x0400206A RID: 8298
		protected IXmlSchemaInfo schemaInfo;

		// Token: 0x0400206B RID: 8299
		private ReadContentAsBinaryHelper _readBinaryHelper;

		// Token: 0x0400206C RID: 8300
		private XPathNavigatorReader.State _savedState;

		// Token: 0x0400206D RID: 8301
		internal static XmlNodeType[] convertFromXPathNodeType = new XmlNodeType[]
		{
			XmlNodeType.Document,
			XmlNodeType.Element,
			XmlNodeType.Attribute,
			XmlNodeType.Attribute,
			XmlNodeType.Text,
			XmlNodeType.SignificantWhitespace,
			XmlNodeType.Whitespace,
			XmlNodeType.ProcessingInstruction,
			XmlNodeType.Comment,
			XmlNodeType.None
		};

		// Token: 0x02000582 RID: 1410
		private enum State
		{
			// Token: 0x0400206F RID: 8303
			Initial,
			// Token: 0x04002070 RID: 8304
			Content,
			// Token: 0x04002071 RID: 8305
			EndElement,
			// Token: 0x04002072 RID: 8306
			Attribute,
			// Token: 0x04002073 RID: 8307
			AttrVal,
			// Token: 0x04002074 RID: 8308
			InReadBinary,
			// Token: 0x04002075 RID: 8309
			EOF,
			// Token: 0x04002076 RID: 8310
			Closed,
			// Token: 0x04002077 RID: 8311
			Error
		}
	}
}
