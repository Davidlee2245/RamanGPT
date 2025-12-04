using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000458 RID: 1112
	internal sealed class AvtEvent : TextEvent
	{
		// Token: 0x06002D72 RID: 11634 RVA: 0x0015BA37 File Offset: 0x0015A637
		public AvtEvent(int key)
		{
			this._key = key;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x0015BA46 File Offset: 0x0015A646
		public override bool Output(Processor processor, ActionFrame frame)
		{
			return processor.TextEvent(processor.EvaluateString(frame, this._key));
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x0015BA5B File Offset: 0x0015A65B
		public override string Evaluate(Processor processor, ActionFrame frame)
		{
			return processor.EvaluateString(frame, this._key);
		}

		// Token: 0x04001981 RID: 6529
		private readonly int _key;
	}
}
