using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000466 RID: 1126
	internal sealed class CopyAttributesAction : Action
	{
		// Token: 0x06002E2A RID: 11818 RVA: 0x0015EC0A File Offset: 0x0015D80A
		internal static CopyAttributesAction GetAction()
		{
			return CopyAttributesAction.s_Action;
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x0015EC14 File Offset: 0x0015D814
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			while (processor.CanContinue)
			{
				switch (frame.State)
				{
				case 0:
					if (!frame.Node.HasAttributes || !frame.Node.MoveToFirstAttribute())
					{
						frame.Finished();
						return;
					}
					frame.State = 2;
					break;
				case 1:
					return;
				case 2:
					break;
				case 3:
					if (CopyAttributesAction.SendTextEvent(processor, frame.Node))
					{
						frame.State = 4;
						continue;
					}
					return;
				case 4:
					if (CopyAttributesAction.SendEndEvent(processor, frame.Node))
					{
						frame.State = 5;
						continue;
					}
					return;
				case 5:
					if (frame.Node.MoveToNextAttribute())
					{
						frame.State = 2;
						continue;
					}
					frame.Node.MoveToParent();
					frame.Finished();
					return;
				default:
					return;
				}
				if (!CopyAttributesAction.SendBeginEvent(processor, frame.Node))
				{
					break;
				}
				frame.State = 3;
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x0015ECED File Offset: 0x0015D8ED
		private static bool SendBeginEvent(Processor processor, XPathNavigator node)
		{
			return processor.BeginEvent(XPathNodeType.Attribute, node.Prefix, node.LocalName, node.NamespaceURI, false);
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0015ED09 File Offset: 0x0015D909
		private static bool SendTextEvent(Processor processor, XPathNavigator node)
		{
			return processor.TextEvent(node.Value);
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x0015ED17 File Offset: 0x0015D917
		private static bool SendEndEvent(Processor processor, XPathNavigator node)
		{
			return processor.EndEvent(XPathNodeType.Attribute);
		}

		// Token: 0x040019BD RID: 6589
		private static readonly CopyAttributesAction s_Action = new CopyAttributesAction();
	}
}
