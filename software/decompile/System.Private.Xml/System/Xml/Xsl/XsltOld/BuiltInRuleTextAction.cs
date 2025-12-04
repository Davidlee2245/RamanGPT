using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A2 RID: 1186
	internal class BuiltInRuleTextAction : Action
	{
		// Token: 0x0600304E RID: 12366 RVA: 0x00167954 File Offset: 0x00166554
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 2)
				{
					return;
				}
				processor.TextEvent(frame.StoredOutput);
				frame.Finished();
				return;
			}
			else
			{
				string text = processor.ValueOf(frame.NodeSet.Current);
				if (processor.TextEvent(text, false))
				{
					frame.Finished();
					return;
				}
				frame.StoredOutput = text;
				frame.State = 2;
				return;
			}
		}
	}
}
