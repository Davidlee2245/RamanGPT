using System;

namespace System.Xaml
{
	// Token: 0x02000033 RID: 51
	internal class XamlSubreader : XamlReader, IXamlLineInfo
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0001FF41 File Offset: 0x0001ED41
		public XamlSubreader(XamlReader reader)
		{
			this._reader = reader;
			this._lineInfoReader = (reader as IXamlLineInfo);
			this._done = false;
			this._depth = 0;
			this._firstRead = true;
			this._rootIsStartMember = (reader.NodeType == XamlNodeType.StartMember);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001FF80 File Offset: 0x0001ED80
		public override bool Read()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlReader");
			}
			if (!this._firstRead)
			{
				return this.LimitedRead();
			}
			this._firstRead = false;
			return true;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0001FFAC File Offset: 0x0001EDAC
		private bool IsEmpty
		{
			get
			{
				return this._done || this._firstRead;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0001FFBE File Offset: 0x0001EDBE
		public override XamlNodeType NodeType
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this._reader.NodeType;
				}
				return XamlNodeType.None;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0001FFD5 File Offset: 0x0001EDD5
		public override bool IsEof
		{
			get
			{
				return this.IsEmpty || this._reader.IsEof;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0001FFEC File Offset: 0x0001EDEC
		public override NamespaceDeclaration Namespace
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this._reader.Namespace;
				}
				return null;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00020003 File Offset: 0x0001EE03
		public override XamlType Type
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this._reader.Type;
				}
				return null;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0002001A File Offset: 0x0001EE1A
		public override object Value
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this._reader.Value;
				}
				return null;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00020031 File Offset: 0x0001EE31
		public override XamlMember Member
		{
			get
			{
				if (!this.IsEmpty)
				{
					return this._reader.Member;
				}
				return null;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00020048 File Offset: 0x0001EE48
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._reader.SchemaContext;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00020055 File Offset: 0x0001EE55
		public bool HasLineInfo
		{
			get
			{
				return this._lineInfoReader != null && this._lineInfoReader.HasLineInfo;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0002006C File Offset: 0x0001EE6C
		public int LineNumber
		{
			get
			{
				if (this._lineInfoReader == null)
				{
					return 0;
				}
				return this._lineInfoReader.LineNumber;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00020083 File Offset: 0x0001EE83
		public int LinePosition
		{
			get
			{
				if (this._lineInfoReader == null)
				{
					return 0;
				}
				return this._lineInfoReader.LinePosition;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0002009C File Offset: 0x0001EE9C
		private bool LimitedRead()
		{
			if (this.IsEof)
			{
				return false;
			}
			XamlNodeType nodeType = this._reader.NodeType;
			if (this._rootIsStartMember)
			{
				if (nodeType == XamlNodeType.StartMember)
				{
					this._depth++;
				}
				else if (nodeType == XamlNodeType.EndMember)
				{
					this._depth--;
				}
			}
			else if (nodeType == XamlNodeType.StartObject || nodeType == XamlNodeType.GetObject)
			{
				this._depth++;
			}
			else if (nodeType == XamlNodeType.EndObject)
			{
				this._depth--;
			}
			if (this._depth == 0)
			{
				this._done = true;
			}
			this._reader.Read();
			return !this.IsEof;
		}

		// Token: 0x040001D7 RID: 471
		private XamlReader _reader;

		// Token: 0x040001D8 RID: 472
		private IXamlLineInfo _lineInfoReader;

		// Token: 0x040001D9 RID: 473
		private bool _done;

		// Token: 0x040001DA RID: 474
		private bool _firstRead;

		// Token: 0x040001DB RID: 475
		private bool _rootIsStartMember;

		// Token: 0x040001DC RID: 476
		private int _depth;
	}
}
