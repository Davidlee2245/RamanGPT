using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000657 RID: 1623
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlNodeEventArgs : EventArgs
	{
		// Token: 0x060043CE RID: 17358 RVA: 0x001D8724 File Offset: 0x001D7324
		internal XmlNodeEventArgs(XmlNode xmlNode, int lineNumber, int linePosition, object o)
		{
			this._o = o;
			this._xmlNode = xmlNode;
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060043CF RID: 17359 RVA: 0x001D8749 File Offset: 0x001D7349
		[Nullable(2)]
		public object ObjectBeingDeserialized
		{
			[NullableContext(2)]
			get
			{
				return this._o;
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x001D8751 File Offset: 0x001D7351
		public XmlNodeType NodeType
		{
			get
			{
				return this._xmlNode.NodeType;
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x001D875E File Offset: 0x001D735E
		public string Name
		{
			get
			{
				return this._xmlNode.Name;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x001D876B File Offset: 0x001D736B
		public string LocalName
		{
			get
			{
				return this._xmlNode.LocalName;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x001D8778 File Offset: 0x001D7378
		public string NamespaceURI
		{
			get
			{
				return this._xmlNode.NamespaceURI;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060043D4 RID: 17364 RVA: 0x001D8785 File Offset: 0x001D7385
		[Nullable(2)]
		public string Text
		{
			[NullableContext(2)]
			get
			{
				return this._xmlNode.Value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060043D5 RID: 17365 RVA: 0x001D8792 File Offset: 0x001D7392
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060043D6 RID: 17366 RVA: 0x001D879A File Offset: 0x001D739A
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x040023AF RID: 9135
		private readonly object _o;

		// Token: 0x040023B0 RID: 9136
		private readonly XmlNode _xmlNode;

		// Token: 0x040023B1 RID: 9137
		private readonly int _lineNumber;

		// Token: 0x040023B2 RID: 9138
		private readonly int _linePosition;
	}
}
