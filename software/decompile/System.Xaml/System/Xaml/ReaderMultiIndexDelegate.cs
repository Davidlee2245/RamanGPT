using System;

namespace System.Xaml
{
	// Token: 0x0200002E RID: 46
	internal class ReaderMultiIndexDelegate : ReaderBaseDelegate, IXamlIndexingReader
	{
		// Token: 0x0600017B RID: 379 RVA: 0x0001F3BB File Offset: 0x0001E1BB
		public ReaderMultiIndexDelegate(XamlSchemaContext schemaContext, XamlNodeIndexDelegate indexDelegate, int count, bool hasLineInfo) : base(schemaContext)
		{
			this._indexDelegate = indexDelegate;
			this._count = count;
			this._idx = -1;
			this._currentNode = ReaderMultiIndexDelegate.s_StartOfStream;
			this._currentLineInfo = null;
			this._hasLineInfo = hasLineInfo;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001F3F4 File Offset: 0x0001E1F4
		public override bool Read()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlReader");
			}
			while (this._idx < this._count - 1)
			{
				XamlNodeIndexDelegate indexDelegate = this._indexDelegate;
				int idx = this._idx + 1;
				this._idx = idx;
				this._currentNode = indexDelegate(idx);
				if (this._currentNode.NodeType != XamlNodeType.None)
				{
					return true;
				}
				if (this._currentNode.LineInfo != null)
				{
					this._currentLineInfo = this._currentNode.LineInfo;
				}
				else if (this._currentNode.IsEof)
				{
					goto IL_B3;
				}
				if (this._currentNode.NodeType == XamlNodeType.None)
				{
					continue;
				}
				IL_B3:
				return !this.IsEof;
			}
			this._idx = this._count;
			this._currentNode = ReaderMultiIndexDelegate.s_EndOfStream;
			this._currentLineInfo = null;
			goto IL_B3;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0001F4BD File Offset: 0x0001E2BD
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0001F4C5 File Offset: 0x0001E2C5
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0001F4D0 File Offset: 0x0001E2D0
		public int CurrentIndex
		{
			get
			{
				return this._idx;
			}
			set
			{
				if (value < -1 || value > this._count)
				{
					throw new IndexOutOfRangeException();
				}
				if (value == -1)
				{
					this._idx = -1;
					this._currentNode = ReaderMultiIndexDelegate.s_StartOfStream;
					this._currentLineInfo = null;
					return;
				}
				this._idx = value - 1;
				this.Read();
			}
		}

		// Token: 0x040001B6 RID: 438
		private static XamlNode s_StartOfStream = new XamlNode(XamlNode.InternalNodeType.StartOfStream);

		// Token: 0x040001B7 RID: 439
		private static XamlNode s_EndOfStream = new XamlNode(XamlNode.InternalNodeType.EndOfStream);

		// Token: 0x040001B8 RID: 440
		private XamlNodeIndexDelegate _indexDelegate;

		// Token: 0x040001B9 RID: 441
		private int _count;

		// Token: 0x040001BA RID: 442
		private int _idx;
	}
}
