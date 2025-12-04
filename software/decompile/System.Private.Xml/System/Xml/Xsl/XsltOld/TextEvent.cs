using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200049C RID: 1180
	internal class TextEvent : Event
	{
		// Token: 0x06003032 RID: 12338 RVA: 0x0016755D File Offset: 0x0016615D
		protected TextEvent()
		{
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x00167565 File Offset: 0x00166165
		public TextEvent(string text)
		{
			this._text = text;
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x00167574 File Offset: 0x00166174
		public TextEvent(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			this._text = input.Value;
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0016759A File Offset: 0x0016619A
		public override bool Output(Processor processor, ActionFrame frame)
		{
			return processor.TextEvent(this._text);
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x001675A8 File Offset: 0x001661A8
		public virtual string Evaluate(Processor processor, ActionFrame frame)
		{
			return this._text;
		}

		// Token: 0x04001AC2 RID: 6850
		private readonly string _text;
	}
}
