using System;
using System.Threading;

namespace System.Xaml
{
	// Token: 0x02000030 RID: 48
	public class XamlBackgroundReader : XamlReader, IXamlLineInfo
	{
		// Token: 0x06000190 RID: 400 RVA: 0x0001F6B0 File Offset: 0x0001E4B0
		public XamlBackgroundReader(XamlReader wrappedReader)
		{
			if (wrappedReader == null)
			{
				throw new ArgumentNullException("wrappedReader");
			}
			this.Initialize(wrappedReader, 64);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001F6D0 File Offset: 0x0001E4D0
		private void Initialize(XamlReader wrappedReader, int bufferSize)
		{
			this._providerFullEvent = new EventWaitHandle(false, EventResetMode.AutoReset);
			this._dataReceivedEvent = new EventWaitHandle(false, EventResetMode.AutoReset);
			this._incoming = new XamlNode[bufferSize];
			this._outgoing = new XamlNode[bufferSize];
			this._wrappedReader = wrappedReader;
			this._wrappedReaderHasLineInfo = ((IXamlLineInfo)this._wrappedReader).HasLineInfo;
			XamlNodeAddDelegate add = new XamlNodeAddDelegate(this.Add);
			XamlLineInfoAddDelegate addlineInfoDelegate = null;
			if (this._wrappedReaderHasLineInfo)
			{
				addlineInfoDelegate = new XamlLineInfoAddDelegate(this.AddLineInfo);
			}
			this._writer = new WriterDelegate(add, addlineInfoDelegate, this._wrappedReader.SchemaContext);
			XamlNodeNextDelegate next;
			if (this._wrappedReaderHasLineInfo)
			{
				next = new XamlNodeNextDelegate(this.Next_ProcessLineInfo);
			}
			else
			{
				next = new XamlNodeNextDelegate(this.Next);
			}
			this._internalReader = new ReaderDelegate(this._wrappedReader.SchemaContext, next, this._wrappedReaderHasLineInfo);
			this._currentNode = new XamlNode(XamlNode.InternalNodeType.StartOfStream);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0001F7B5 File Offset: 0x0001E5B5
		public void StartThread()
		{
			this.StartThread("XAML reader thread");
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001F7C4 File Offset: 0x0001E5C4
		public void StartThread(string threadName)
		{
			if (this._thread != null)
			{
				throw new InvalidOperationException(SR.Get("ThreadAlreadyStarted"));
			}
			ParameterizedThreadStart start = new ParameterizedThreadStart(this.XamlReaderThreadStart);
			this._thread = new Thread(start);
			this._thread.Name = threadName;
			this._thread.Start();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0001F81C File Offset: 0x0001E61C
		private void XamlReaderThreadStart(object none)
		{
			try
			{
				this.InterruptableTransform(this._wrappedReader, this._writer, true);
			}
			catch (Exception caughtException)
			{
				this._writer.Close();
				this._caughtException = caughtException;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0001F864 File Offset: 0x0001E664
		internal bool IncomingFull
		{
			get
			{
				return this._inIdx >= this._incoming.Length;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0001F879 File Offset: 0x0001E679
		internal bool OutgoingEmpty
		{
			get
			{
				return this._outIdx >= this._outValid;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0001F88C File Offset: 0x0001E68C
		private void SwapBuffers()
		{
			XamlNode[] incoming = this._incoming;
			this._incoming = this._outgoing;
			this._outgoing = incoming;
			this._outIdx = 0;
			this._outValid = this._inIdx;
			this._inIdx = 0;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0001F8D0 File Offset: 0x0001E6D0
		private void AddToBuffer(XamlNode node)
		{
			this._incoming[this._inIdx] = node;
			this._inIdx++;
			if (this.IncomingFull)
			{
				this._providerFullEvent.Set();
				this._dataReceivedEvent.WaitOne();
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0001F91D File Offset: 0x0001E71D
		private void Add(XamlNodeType nodeType, object data)
		{
			if (base.IsDisposed)
			{
				return;
			}
			if (nodeType != XamlNodeType.None)
			{
				this.AddToBuffer(new XamlNode(nodeType, data));
				return;
			}
			this.AddToBuffer(new XamlNode(XamlNode.InternalNodeType.EndOfStream));
			this._providerFullEvent.Set();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0001F954 File Offset: 0x0001E754
		private void AddLineInfo(int lineNumber, int linePosition)
		{
			if (base.IsDisposed)
			{
				return;
			}
			LineInfo lineInfo = new LineInfo(lineNumber, linePosition);
			XamlNode node = new XamlNode(lineInfo);
			this.AddToBuffer(node);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001F984 File Offset: 0x0001E784
		private XamlNode Next()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlBackgroundReader");
			}
			if (this.OutgoingEmpty)
			{
				if (this._currentNode.IsEof)
				{
					return this._currentNode;
				}
				this._providerFullEvent.WaitOne();
				this.SwapBuffers();
				this._dataReceivedEvent.Set();
			}
			XamlNode[] outgoing = this._outgoing;
			int outIdx = this._outIdx;
			this._outIdx = outIdx + 1;
			this._currentNode = outgoing[outIdx];
			if (this._currentNode.IsEof && this._thread != null)
			{
				this._thread.Join();
				if (this._caughtException != null)
				{
					Exception caughtException = this._caughtException;
					this._caughtException = null;
					throw caughtException;
				}
			}
			return this._currentNode;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001FA3C File Offset: 0x0001E83C
		private XamlNode Next_ProcessLineInfo()
		{
			bool flag = false;
			while (!flag)
			{
				this.Next();
				if (this._currentNode.IsLineInfo)
				{
					this._lineNumber = this._currentNode.LineInfo.LineNumber;
					this._linePosition = this._currentNode.LineInfo.LinePosition;
				}
				else
				{
					flag = true;
				}
			}
			return this._currentNode;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001FA9C File Offset: 0x0001E89C
		private void InterruptableTransform(XamlReader reader, XamlWriter writer, bool closeWriter)
		{
			IXamlLineInfo xamlLineInfo = reader as IXamlLineInfo;
			IXamlLineInfoConsumer xamlLineInfoConsumer = writer as IXamlLineInfoConsumer;
			bool flag = false;
			if (xamlLineInfo != null && xamlLineInfo.HasLineInfo && xamlLineInfoConsumer != null && xamlLineInfoConsumer.ShouldProvideLineInfo)
			{
				flag = true;
			}
			while (reader.Read() && !base.IsDisposed)
			{
				if (flag && xamlLineInfo.LineNumber != 0)
				{
					xamlLineInfoConsumer.SetLineInfo(xamlLineInfo.LineNumber, xamlLineInfo.LinePosition);
				}
				writer.WriteNode(reader);
			}
			if (closeWriter)
			{
				writer.Close();
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0001FB10 File Offset: 0x0001E910
		public override bool Read()
		{
			return this._internalReader.Read();
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0001FB1D File Offset: 0x0001E91D
		public override XamlNodeType NodeType
		{
			get
			{
				return this._internalReader.NodeType;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0001FB2A File Offset: 0x0001E92A
		public override bool IsEof
		{
			get
			{
				return this._internalReader.IsEof;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0001FB37 File Offset: 0x0001E937
		public override NamespaceDeclaration Namespace
		{
			get
			{
				return this._internalReader.Namespace;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0001FB44 File Offset: 0x0001E944
		public override XamlType Type
		{
			get
			{
				return this._internalReader.Type;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0001FB51 File Offset: 0x0001E951
		public override object Value
		{
			get
			{
				return this._internalReader.Value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0001FB5E File Offset: 0x0001E95E
		public override XamlMember Member
		{
			get
			{
				return this._internalReader.Member;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0001FB6B File Offset: 0x0001E96B
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._internalReader.SchemaContext;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0001FB78 File Offset: 0x0001E978
		public bool HasLineInfo
		{
			get
			{
				return this._wrappedReaderHasLineInfo;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0001FB80 File Offset: 0x0001E980
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0001FB88 File Offset: 0x0001E988
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001FB90 File Offset: 0x0001E990
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			this._dataReceivedEvent.Set();
			((IDisposable)this._dataReceivedEvent).Dispose();
			((IDisposable)this._internalReader).Dispose();
			((IDisposable)this._providerFullEvent).Dispose();
			((IDisposable)this._writer).Dispose();
		}

		// Token: 0x040001BE RID: 446
		private EventWaitHandle _providerFullEvent;

		// Token: 0x040001BF RID: 447
		private EventWaitHandle _dataReceivedEvent;

		// Token: 0x040001C0 RID: 448
		private XamlNode[] _incoming;

		// Token: 0x040001C1 RID: 449
		private int _inIdx;

		// Token: 0x040001C2 RID: 450
		private XamlNode[] _outgoing;

		// Token: 0x040001C3 RID: 451
		private int _outIdx;

		// Token: 0x040001C4 RID: 452
		private int _outValid;

		// Token: 0x040001C5 RID: 453
		private XamlNode _currentNode;

		// Token: 0x040001C6 RID: 454
		private XamlReader _wrappedReader;

		// Token: 0x040001C7 RID: 455
		private XamlReader _internalReader;

		// Token: 0x040001C8 RID: 456
		private XamlWriter _writer;

		// Token: 0x040001C9 RID: 457
		private bool _wrappedReaderHasLineInfo;

		// Token: 0x040001CA RID: 458
		private int _lineNumber;

		// Token: 0x040001CB RID: 459
		private int _linePosition;

		// Token: 0x040001CC RID: 460
		private Thread _thread;

		// Token: 0x040001CD RID: 461
		private Exception _caughtException;
	}
}
