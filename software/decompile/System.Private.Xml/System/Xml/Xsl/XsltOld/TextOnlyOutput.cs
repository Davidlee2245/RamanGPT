using System;
using System.IO;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200049D RID: 1181
	internal sealed class TextOnlyOutput : IRecordOutput
	{
		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x001675B0 File Offset: 0x001661B0
		internal XsltOutput Output
		{
			get
			{
				return this._processor.Output;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x001675BD File Offset: 0x001661BD
		public TextWriter Writer
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x001675C5 File Offset: 0x001661C5
		internal TextOnlyOutput(Processor processor, Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this._processor = processor;
			this._writer = new StreamWriter(stream, this.Output.Encoding);
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x001675F9 File Offset: 0x001661F9
		internal TextOnlyOutput(Processor processor, TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this._processor = processor;
			this._writer = writer;
		}

		// Token: 0x0600303B RID: 12347 RVA: 0x00167620 File Offset: 0x00166220
		public Processor.OutputResult RecordDone(RecordBuilder record)
		{
			BuilderInfo mainNode = record.MainNode;
			XmlNodeType nodeType = mainNode.NodeType;
			if (nodeType == XmlNodeType.Text || nodeType - XmlNodeType.Whitespace <= 1)
			{
				this._writer.Write(mainNode.Value);
			}
			record.Reset();
			return Processor.OutputResult.Continue;
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x0016765E File Offset: 0x0016625E
		public void TheEnd()
		{
			this._writer.Flush();
		}

		// Token: 0x04001AC3 RID: 6851
		private readonly Processor _processor;

		// Token: 0x04001AC4 RID: 6852
		private readonly TextWriter _writer;
	}
}
