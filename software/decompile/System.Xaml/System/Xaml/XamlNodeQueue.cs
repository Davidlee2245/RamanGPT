using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000032 RID: 50
	public class XamlNodeQueue
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x0001FDC0 File Offset: 0x0001EBC0
		public XamlNodeQueue(XamlSchemaContext schemaContext)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this._nodeQueue = new Queue<XamlNode>();
			this._endOfStreamNode = new XamlNode(XamlNode.InternalNodeType.EndOfStream);
			this._writer = new WriterDelegate(new XamlNodeAddDelegate(this.Add), new XamlLineInfoAddDelegate(this.AddLineInfo), schemaContext);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0001FE1C File Offset: 0x0001EC1C
		public XamlReader Reader
		{
			get
			{
				if (this._reader == null)
				{
					this._reader = new ReaderDelegate(this._writer.SchemaContext, new XamlNodeNextDelegate(this.Next), this._hasLineInfo);
				}
				return this._reader;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0001FE54 File Offset: 0x0001EC54
		public XamlWriter Writer
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0001FE5C File Offset: 0x0001EC5C
		public bool IsEmpty
		{
			get
			{
				return this._nodeQueue.Count == 0;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0001FE6C File Offset: 0x0001EC6C
		public int Count
		{
			get
			{
				return this._nodeQueue.Count;
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001FE7C File Offset: 0x0001EC7C
		private void Add(XamlNodeType nodeType, object data)
		{
			if (nodeType != XamlNodeType.None)
			{
				XamlNode item = new XamlNode(nodeType, data);
				this._nodeQueue.Enqueue(item);
				return;
			}
			this._nodeQueue.Enqueue(this._endOfStreamNode);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0001FEB4 File Offset: 0x0001ECB4
		private void AddLineInfo(int lineNumber, int linePosition)
		{
			LineInfo lineInfo = new LineInfo(lineNumber, linePosition);
			XamlNode item = new XamlNode(lineInfo);
			this._nodeQueue.Enqueue(item);
			if (!this._hasLineInfo)
			{
				this._hasLineInfo = true;
			}
			if (this._reader != null && !this._reader.HasLineInfo)
			{
				this._reader.HasLineInfo = true;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001FF10 File Offset: 0x0001ED10
		private XamlNode Next()
		{
			XamlNode result;
			if (this._nodeQueue.Count > 0)
			{
				result = this._nodeQueue.Dequeue();
			}
			else
			{
				result = this._endOfStreamNode;
			}
			return result;
		}

		// Token: 0x040001D2 RID: 466
		private Queue<XamlNode> _nodeQueue;

		// Token: 0x040001D3 RID: 467
		private XamlNode _endOfStreamNode;

		// Token: 0x040001D4 RID: 468
		private ReaderDelegate _reader;

		// Token: 0x040001D5 RID: 469
		private XamlWriter _writer;

		// Token: 0x040001D6 RID: 470
		private bool _hasLineInfo;
	}
}
