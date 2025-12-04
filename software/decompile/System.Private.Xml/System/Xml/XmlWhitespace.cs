using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000271 RID: 625
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlWhitespace : XmlCharacterData
	{
		// Token: 0x06001BCC RID: 7116 RVA: 0x000F2572 File Offset: 0x000F1172
		protected internal XmlWhitespace([Nullable(2)] string strData, XmlDocument doc) : base(strData, doc)
		{
			if (!doc.IsLoading && !base.CheckOnData(strData))
			{
				throw new ArgumentException(SR.Xdom_WS_Char);
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000F284F File Offset: 0x000F144F
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x000F284F File Offset: 0x000F144F
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x000F285C File Offset: 0x000F145C
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Whitespace;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000F25AC File Offset: 0x000F11AC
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

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x000E84C8 File Offset: 0x000E70C8
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x000F2618 File Offset: 0x000F1218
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

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000F2860 File Offset: 0x000F1460
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateWhitespace(this.Data);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000F2873 File Offset: 0x000F1473
		public override void WriteTo(XmlWriter w)
		{
			w.WriteWhitespace(this.Data);
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x000F2884 File Offset: 0x000F1484
		internal override XPathNodeType XPNodeType
		{
			get
			{
				XPathNodeType result = XPathNodeType.Whitespace;
				base.DecideXPNodeTypeForTextNodes(this, ref result);
				return result;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x000E8499 File Offset: 0x000E7099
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
