using System;

namespace System.Xaml
{
	// Token: 0x0200002C RID: 44
	internal class ReaderDelegate : ReaderBaseDelegate
	{
		// Token: 0x06000176 RID: 374 RVA: 0x0001F30C File Offset: 0x0001E10C
		public ReaderDelegate(XamlSchemaContext schemaContext, XamlNodeNextDelegate next, bool hasLineInfo) : base(schemaContext)
		{
			this._nextDelegate = next;
			this._currentNode = new XamlNode(XamlNode.InternalNodeType.StartOfStream);
			this._currentLineInfo = null;
			this._hasLineInfo = hasLineInfo;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001F338 File Offset: 0x0001E138
		public override bool Read()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlReader");
			}
			for (;;)
			{
				this._currentNode = this._nextDelegate();
				if (this._currentNode.NodeType != XamlNodeType.None)
				{
					break;
				}
				if (this._currentNode.IsLineInfo)
				{
					this._currentLineInfo = this._currentNode.LineInfo;
				}
				else if (this._currentNode.IsEof)
				{
					goto IL_6D;
				}
				if (this._currentNode.NodeType != XamlNodeType.None)
				{
					goto IL_6D;
				}
			}
			return true;
			IL_6D:
			return !this.IsEof;
		}

		// Token: 0x040001B5 RID: 437
		private XamlNodeNextDelegate _nextDelegate;
	}
}
