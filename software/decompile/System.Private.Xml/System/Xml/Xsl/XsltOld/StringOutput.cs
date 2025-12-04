using System;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000492 RID: 1170
	internal class StringOutput : SequentialOutput
	{
		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06002FF3 RID: 12275 RVA: 0x00166593 File Offset: 0x00165193
		internal string Result
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x0016659B File Offset: 0x0016519B
		internal StringOutput(Processor processor) : base(processor)
		{
			this._builder = new StringBuilder();
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x001665AF File Offset: 0x001651AF
		internal override void Write(char outputChar)
		{
			this._builder.Append(outputChar);
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x001665BE File Offset: 0x001651BE
		internal override void Write(string outputText)
		{
			this._builder.Append(outputText);
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x001665CD File Offset: 0x001651CD
		internal override void Close()
		{
			this._result = this._builder.ToString();
		}

		// Token: 0x04001AA3 RID: 6819
		private readonly StringBuilder _builder;

		// Token: 0x04001AA4 RID: 6820
		private string _result;
	}
}
