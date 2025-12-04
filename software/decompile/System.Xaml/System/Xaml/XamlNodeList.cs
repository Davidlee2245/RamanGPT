using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000031 RID: 49
	public class XamlNodeList
	{
		// Token: 0x060001AA RID: 426 RVA: 0x0001FBDC File Offset: 0x0001E9DC
		public XamlNodeList(XamlSchemaContext schemaContext)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(schemaContext, 0);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001FBFA File Offset: 0x0001E9FA
		public XamlNodeList(XamlSchemaContext schemaContext, int size)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(schemaContext, size);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001FC18 File Offset: 0x0001EA18
		private void Initialize(XamlSchemaContext schemaContext, int size)
		{
			if (size == 0)
			{
				this._nodeList = new List<XamlNode>();
			}
			else
			{
				this._nodeList = new List<XamlNode>(size);
			}
			this._writer = new WriterDelegate(new XamlNodeAddDelegate(this.Add), new XamlLineInfoAddDelegate(this.AddLineInfo), schemaContext);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0001FC65 File Offset: 0x0001EA65
		public XamlWriter Writer
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001FC70 File Offset: 0x0001EA70
		public XamlReader GetReader()
		{
			if (!this._readMode)
			{
				throw new XamlException(SR.Get("CloseXamlWriterBeforeReading"));
			}
			if (this._writer.SchemaContext == null)
			{
				throw new XamlException(SR.Get("SchemaContextNotInitialized"));
			}
			return new ReaderMultiIndexDelegate(this._writer.SchemaContext, new XamlNodeIndexDelegate(this.Index), this._nodeList.Count, this._hasLineInfo);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001FCE0 File Offset: 0x0001EAE0
		private void Add(XamlNodeType nodeType, object data)
		{
			if (this._readMode)
			{
				throw new XamlException(SR.Get("CannotWriteClosedWriter"));
			}
			if (nodeType != XamlNodeType.None)
			{
				XamlNode item = new XamlNode(nodeType, data);
				this._nodeList.Add(item);
				return;
			}
			this._readMode = true;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001FD28 File Offset: 0x0001EB28
		private void AddLineInfo(int lineNumber, int linePosition)
		{
			if (this._readMode)
			{
				throw new XamlException(SR.Get("CannotWriteClosedWriter"));
			}
			XamlNode item = new XamlNode(new LineInfo(lineNumber, linePosition));
			this._nodeList.Add(item);
			if (!this._hasLineInfo)
			{
				this._hasLineInfo = true;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001FD76 File Offset: 0x0001EB76
		private XamlNode Index(int idx)
		{
			if (!this._readMode)
			{
				throw new XamlException(SR.Get("CloseXamlWriterBeforeReading"));
			}
			return this._nodeList[idx];
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001FD9C File Offset: 0x0001EB9C
		public void Clear()
		{
			this._nodeList.Clear();
			this._readMode = false;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0001FDB0 File Offset: 0x0001EBB0
		public int Count
		{
			get
			{
				return this._nodeList.Count;
			}
		}

		// Token: 0x040001CE RID: 462
		private List<XamlNode> _nodeList;

		// Token: 0x040001CF RID: 463
		private bool _readMode;

		// Token: 0x040001D0 RID: 464
		private XamlWriter _writer;

		// Token: 0x040001D1 RID: 465
		private bool _hasLineInfo;
	}
}
