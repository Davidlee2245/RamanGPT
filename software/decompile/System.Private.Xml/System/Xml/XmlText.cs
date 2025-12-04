using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200026F RID: 623
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlText : XmlCharacterData
	{
		// Token: 0x06001BB2 RID: 7090 RVA: 0x000F265E File Offset: 0x000F125E
		internal XmlText(string strData) : this(strData, null)
		{
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x000E840A File Offset: 0x000E700A
		protected internal XmlText([Nullable(2)] string strData, XmlDocument doc) : base(strData, doc)
		{
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x000F2668 File Offset: 0x000F1268
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x000F2668 File Offset: 0x000F1268
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Text;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000E8424 File Offset: 0x000E7024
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
						return null;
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

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000F2675 File Offset: 0x000F1275
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateTextNode(this.Data);
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x000E84C8 File Offset: 0x000E70C8
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000F2688 File Offset: 0x000F1288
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
				this.Data = value;
				XmlNode parentNode = this.parentNode;
				if (parentNode != null && parentNode.NodeType == XmlNodeType.Attribute)
				{
					XmlUnspecifiedAttribute xmlUnspecifiedAttribute = parentNode as XmlUnspecifiedAttribute;
					if (xmlUnspecifiedAttribute != null && !xmlUnspecifiedAttribute.Specified)
					{
						xmlUnspecifiedAttribute.SetSpecified(true);
					}
				}
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000F26C8 File Offset: 0x000F12C8
		public virtual XmlText SplitText(int offset)
		{
			XmlNode parentNode = this.ParentNode;
			int length = this.Length;
			if (offset > length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (parentNode == null)
			{
				throw new InvalidOperationException(SR.Xdom_TextNode_SplitText);
			}
			int count = length - offset;
			string text = this.Substring(offset, count);
			this.DeleteData(offset, count);
			XmlText xmlText = this.OwnerDocument.CreateTextNode(text);
			parentNode.InsertAfter(xmlText, this);
			return xmlText;
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000F2635 File Offset: 0x000F1235
		public override void WriteTo(XmlWriter w)
		{
			w.WriteString(this.Data);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x00072107 File Offset: 0x00070D07
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Text;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000E8499 File Offset: 0x000E7099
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
