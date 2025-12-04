using System;
using System.Collections;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000467 RID: 1127
	internal class CopyCodeAction : Action
	{
		// Token: 0x06002E31 RID: 11825 RVA: 0x0015ED2C File Offset: 0x0015D92C
		internal CopyCodeAction()
		{
			this._copyEvents = new ArrayList();
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x0015ED3F File Offset: 0x0015D93F
		internal void AddEvent(Event copyEvent)
		{
			this._copyEvents.Add(copyEvent);
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x0015ED4E File Offset: 0x0015D94E
		internal void AddEvents(ArrayList copyEvents)
		{
			this._copyEvents.AddRange(copyEvents);
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0015ED5C File Offset: 0x0015D95C
		internal override void ReplaceNamespaceAlias(Compiler compiler)
		{
			int count = this._copyEvents.Count;
			for (int i = 0; i < count; i++)
			{
				((Event)this._copyEvents[i]).ReplaceNamespaceAlias(compiler);
			}
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x0015ED98 File Offset: 0x0015D998
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 2)
				{
					return;
				}
			}
			else
			{
				frame.Counter = 0;
				frame.State = 2;
			}
			while (processor.CanContinue)
			{
				Event @event = (Event)this._copyEvents[frame.Counter];
				if (!@event.Output(processor, frame))
				{
					break;
				}
				if (frame.IncrementCounter() >= this._copyEvents.Count)
				{
					frame.Finished();
					return;
				}
			}
		}

		// Token: 0x040019BE RID: 6590
		private readonly ArrayList _copyEvents;
	}
}
