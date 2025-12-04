using System;
using System.IO;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200049E RID: 1182
	internal class TextOutput : SequentialOutput
	{
		// Token: 0x0600303D RID: 12349 RVA: 0x0016766B File Offset: 0x0016626B
		internal TextOutput(Processor processor, Stream stream) : base(processor)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.encoding = processor.Output.Encoding;
			this._writer = new StreamWriter(stream, this.encoding);
		}

		// Token: 0x0600303E RID: 12350 RVA: 0x001676A5 File Offset: 0x001662A5
		internal TextOutput(Processor processor, TextWriter writer) : base(processor)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.encoding = writer.Encoding;
			this._writer = writer;
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x001676CF File Offset: 0x001662CF
		internal override void Write(char outputChar)
		{
			this._writer.Write(outputChar);
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x001676DD File Offset: 0x001662DD
		internal override void Write(string outputText)
		{
			this._writer.Write(outputText);
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x001676EB File Offset: 0x001662EB
		internal override void Close()
		{
			this._writer.Flush();
			this._writer = null;
		}

		// Token: 0x04001AC5 RID: 6853
		private TextWriter _writer;
	}
}
