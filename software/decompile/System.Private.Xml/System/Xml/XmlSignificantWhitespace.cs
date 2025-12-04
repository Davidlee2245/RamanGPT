using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200026E RID: 622
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSignificantWhitespace : XmlCharacterData
	{
		// Token: 0x06001BA5 RID: 7077 RVA: 0x000F2572 File Offset: 0x000F1172
		protected internal XmlSignificantWhitespace([Nullable(2)] string strData, XmlDocument doc) : base(strData, doc)
		{
			if (!doc.IsLoading && !base.CheckOnData(strData))
			{
				throw new ArgumentException(SR.Xdom_WS_Char);
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x000F2598 File Offset: 0x000F1198
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strSignificantWhitespaceName;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x000F2598 File Offset: 0x000F1198
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strSignificantWhitespaceName;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x000F25A5 File Offset: 0x000F11A5
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.SignificantWhitespace;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x000F25AC File Offset: 0x000F11AC
		[Nullable(2)]
		public override XmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return base.ParentNode;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode parentNode = this.parentNode.parentNode;
				while (parentNode.IsText)
				{
					parentNode = parentNode.parentNode;
				}
				return parentNode;
			}
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000F2605 File Offset: 0x000F1205
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateSignificantWhitespace(this.Data);
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001BAB RID: 7083 RVA: 0x000E84C8 File Offset: 0x000E70C8
		// (set) Token: 0x06001BAC RID: 7084 RVA: 0x000F2618 File Offset: 0x000F1218
		[Nullable(2)]
		public override string Value
		{
			[NullableContext(2)]
			get
			{
				return this.Data;
			}
			[NullableContext(2)]
			set
			{
				if (base.CheckOnData(value))
				{
					this.Data = value;
					return;
				}
				throw new ArgumentException(SR.Xdom_WS_Char);
			}
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000F2635 File Offset: 0x000F1235
		public override void WriteTo(XmlWriter w)
		{
			w.WriteString(this.Data);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x000F2644 File Offset: 0x000F1244
		internal override XPathNodeType XPNodeType
		{
			get
			{
				XPathNodeType result = XPathNodeType.SignificantWhitespace;
				base.DecideXPNodeTypeForTextNodes(this, ref result);
				return result;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x000E8499 File Offset: 0x000E7099
		[Nullable(2)]
		public override XmlNode PreviousText
		{
			[NullableContext(2)]
			get
			{
				if (this.parentNode != null && this.parentNode.IsText)
				{
					return this.parentNode;
				}
				return null;
			}
		}
	}
}
