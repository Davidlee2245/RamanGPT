using System;
using System.Diagnostics;
using System.Xaml;
using System.Xaml.MS.Impl;
using System.Xml;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000CC RID: 204
	[DebuggerDisplay("{Name.ScopedName}='{Value}'  {Kind}")]
	internal class XamlAttribute
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00038480 File Offset: 0x00037280
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x00038488 File Offset: 0x00037288
		public XamlPropertyName Name { get; private set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00038491 File Offset: 0x00037291
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00038499 File Offset: 0x00037299
		public string Value { get; private set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x000384A2 File Offset: 0x000372A2
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x000384AA File Offset: 0x000372AA
		public ScannerAttributeKind Kind { get; private set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x000384B3 File Offset: 0x000372B3
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x000384BB File Offset: 0x000372BB
		public XamlMember Property { get; private set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x000384C4 File Offset: 0x000372C4
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x000384CC File Offset: 0x000372CC
		public int LineNumber { get; private set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x000384D5 File Offset: 0x000372D5
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x000384DD File Offset: 0x000372DD
		public int LinePosition { get; private set; }

		// Token: 0x060008DF RID: 2271 RVA: 0x000384E8 File Offset: 0x000372E8
		public XamlAttribute(XamlPropertyName propName, string val, IXmlLineInfo lineInfo)
		{
			this.Name = propName;
			this.Value = val;
			this.Kind = ScannerAttributeKind.Property;
			if (lineInfo != null)
			{
				this.LineNumber = lineInfo.LineNumber;
				this.LinePosition = lineInfo.LinePosition;
			}
			if (this.CheckIsXmlNamespaceDefinition(out this._xmlnsDefinitionPrefix, out this._xmlnsDefinitionUri))
			{
				this.Kind = ScannerAttributeKind.Namespace;
			}
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00038548 File Offset: 0x00037348
		public void Initialize(XamlParserContext context, XamlType tagType, string ownerNamespace, bool tagIsRoot)
		{
			if (this.Kind == ScannerAttributeKind.Namespace)
			{
				return;
			}
			this.Property = this.GetXamlAttributeProperty(context, this.Name, tagType, ownerNamespace, tagIsRoot);
			if (this.Property.IsUnknown)
			{
				this.Kind = ScannerAttributeKind.Unknown;
				return;
			}
			if (this.Property.IsEvent)
			{
				this.Kind = ScannerAttributeKind.Event;
				return;
			}
			if (this.Property.IsDirective)
			{
				if (this.Property == XamlLanguage.Space)
				{
					this.Kind = ScannerAttributeKind.XmlSpace;
					return;
				}
				if (this.Property == XamlLanguage.FactoryMethod || this.Property == XamlLanguage.Arguments || this.Property == XamlLanguage.TypeArguments || this.Property == XamlLanguage.Base)
				{
					this.Kind = ScannerAttributeKind.CtorDirective;
					return;
				}
				this.Kind = ScannerAttributeKind.Directive;
				return;
			}
			else
			{
				if (this.Property.IsAttachable)
				{
					this.Kind = ScannerAttributeKind.AttachableProperty;
					return;
				}
				if (this.Property == tagType.GetAliasedProperty(XamlLanguage.Name))
				{
					this.Kind = ScannerAttributeKind.Name;
					return;
				}
				this.Kind = ScannerAttributeKind.Property;
				return;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0003865A File Offset: 0x0003745A
		public string XmlNsPrefixDefined
		{
			get
			{
				return this._xmlnsDefinitionPrefix;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00038662 File Offset: 0x00037462
		public string XmlNsUriDefined
		{
			get
			{
				return this._xmlnsDefinitionUri;
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0003866C File Offset: 0x0003746C
		internal bool CheckIsXmlNamespaceDefinition(out string definingPrefix, out string uri)
		{
			uri = string.Empty;
			definingPrefix = string.Empty;
			if (KS.Eq(this.Name.Prefix, "xmlns"))
			{
				uri = this.Value;
				definingPrefix = ((!this.Name.IsDotted) ? this.Name.Name : (this.Name.OwnerName + "." + this.Name.Name));
				return true;
			}
			if (string.IsNullOrEmpty(this.Name.Prefix) && KS.Eq(this.Name.Name, "xmlns"))
			{
				uri = this.Value;
				definingPrefix = string.Empty;
				return true;
			}
			return false;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00038720 File Offset: 0x00037520
		private XamlMember GetXamlAttributeProperty(XamlParserContext context, XamlPropertyName propName, XamlType tagType, string tagNamespace, bool tagIsRoot)
		{
			string attributeNamespace = context.GetAttributeNamespace(propName, tagNamespace);
			if (attributeNamespace == null)
			{
				XamlMember result;
				if (propName.IsDotted)
				{
					XamlType declaringType = new XamlType(string.Empty, propName.OwnerName, null, context.SchemaContext);
					result = new XamlMember(propName.Name, declaringType, true);
				}
				else
				{
					result = new XamlMember(propName.Name, tagType, false);
				}
				return result;
			}
			XamlMember result2;
			if (propName.IsDotted)
			{
				result2 = context.GetDottedProperty(tagType, tagNamespace, propName, tagIsRoot);
			}
			else
			{
				result2 = context.GetNoDotAttributeProperty(tagType, propName, tagNamespace, attributeNamespace, tagIsRoot);
			}
			return result2;
		}

		// Token: 0x04000453 RID: 1107
		private string _xmlnsDefinitionPrefix;

		// Token: 0x04000454 RID: 1108
		private string _xmlnsDefinitionUri;
	}
}
