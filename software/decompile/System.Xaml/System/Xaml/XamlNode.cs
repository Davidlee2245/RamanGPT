using System;
using System.Diagnostics;

namespace System.Xaml
{
	// Token: 0x02000019 RID: 25
	[DebuggerDisplay("{ToString()}")]
	internal struct XamlNode
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0001AB0C File Offset: 0x0001990C
		public XamlNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0001AB14 File Offset: 0x00019914
		public XamlNode(XamlNodeType nodeType)
		{
			this._nodeType = nodeType;
			this._internalNodeType = XamlNode.InternalNodeType.None;
			this._data = null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0001AB2B File Offset: 0x0001992B
		public XamlNode(XamlNodeType nodeType, object data)
		{
			this._nodeType = nodeType;
			this._internalNodeType = XamlNode.InternalNodeType.None;
			this._data = data;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0001AB42 File Offset: 0x00019942
		public XamlNode(XamlNode.InternalNodeType internalNodeType)
		{
			this._nodeType = XamlNodeType.None;
			this._internalNodeType = internalNodeType;
			this._data = null;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0001AB59 File Offset: 0x00019959
		public XamlNode(LineInfo lineInfo)
		{
			this._nodeType = XamlNodeType.None;
			this._internalNodeType = XamlNode.InternalNodeType.LineInfo;
			this._data = lineInfo;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0001AB70 File Offset: 0x00019970
		public override string ToString()
		{
			string text = string.Format(TypeConverterHelper.InvariantEnglishUS, "{0}: ", this.NodeType);
			switch (this.NodeType)
			{
			case XamlNodeType.None:
				switch (this._internalNodeType)
				{
				case XamlNode.InternalNodeType.StartOfStream:
					text += "Start Of Stream";
					break;
				case XamlNode.InternalNodeType.EndOfStream:
					text += "End Of Stream";
					break;
				case XamlNode.InternalNodeType.EndOfAttributes:
					text += "End Of Attributes";
					break;
				case XamlNode.InternalNodeType.LineInfo:
					text = text + "LineInfo: " + this.LineInfo.ToString();
					break;
				}
				break;
			case XamlNodeType.StartObject:
				text += this.XamlType.Name;
				break;
			case XamlNodeType.StartMember:
				text += this.Member.Name;
				break;
			case XamlNodeType.Value:
				text += this.Value.ToString();
				break;
			case XamlNodeType.NamespaceDeclaration:
				text += this.NamespaceDeclaration.ToString();
				break;
			}
			return text;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0001AC83 File Offset: 0x00019A83
		public NamespaceDeclaration NamespaceDeclaration
		{
			get
			{
				if (this.NodeType == XamlNodeType.NamespaceDeclaration)
				{
					return (NamespaceDeclaration)this._data;
				}
				return null;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0001AC9B File Offset: 0x00019A9B
		public XamlType XamlType
		{
			get
			{
				if (this.NodeType == XamlNodeType.StartObject)
				{
					return (XamlType)this._data;
				}
				return null;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0001ACB3 File Offset: 0x00019AB3
		public object Value
		{
			get
			{
				if (this.NodeType == XamlNodeType.Value)
				{
					return this._data;
				}
				return null;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0001ACC6 File Offset: 0x00019AC6
		public XamlMember Member
		{
			get
			{
				if (this.NodeType == XamlNodeType.StartMember)
				{
					return (XamlMember)this._data;
				}
				return null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0001ACDE File Offset: 0x00019ADE
		public LineInfo LineInfo
		{
			get
			{
				if (this.NodeType == XamlNodeType.None)
				{
					return this._data as LineInfo;
				}
				return null;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000085 RID: 133 RVA: 0x0001ACF5 File Offset: 0x00019AF5
		internal bool IsEof
		{
			get
			{
				return this.NodeType == XamlNodeType.None && this._internalNodeType == XamlNode.InternalNodeType.EndOfStream;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0001AD0B File Offset: 0x00019B0B
		internal bool IsEndOfAttributes
		{
			get
			{
				return this.NodeType == XamlNodeType.None && this._internalNodeType == XamlNode.InternalNodeType.EndOfAttributes;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0001AD21 File Offset: 0x00019B21
		internal bool IsLineInfo
		{
			get
			{
				return this.NodeType == XamlNodeType.None && this._internalNodeType == XamlNode.InternalNodeType.LineInfo;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0001AD37 File Offset: 0x00019B37
		internal static bool IsEof_Helper(XamlNodeType nodeType, object data)
		{
			return nodeType == XamlNodeType.None && (data is XamlNode.InternalNodeType && (XamlNode.InternalNodeType)data == XamlNode.InternalNodeType.EndOfStream);
		}

		// Token: 0x04000176 RID: 374
		private XamlNodeType _nodeType;

		// Token: 0x04000177 RID: 375
		private XamlNode.InternalNodeType _internalNodeType;

		// Token: 0x04000178 RID: 376
		private object _data;

		// Token: 0x020000EC RID: 236
		internal enum InternalNodeType : byte
		{
			// Token: 0x040004FC RID: 1276
			None,
			// Token: 0x040004FD RID: 1277
			StartOfStream,
			// Token: 0x040004FE RID: 1278
			EndOfStream,
			// Token: 0x040004FF RID: 1279
			EndOfAttributes,
			// Token: 0x04000500 RID: 1280
			LineInfo
		}
	}
}
