using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000469 RID: 1129
	internal sealed class CopyNodeSetAction : Action
	{
		// Token: 0x06002E3A RID: 11834 RVA: 0x0015EEE1 File Offset: 0x0015DAE1
		internal static CopyNodeSetAction GetAction()
		{
			return CopyNodeSetAction.s_Action;
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x0015EEE8 File Offset: 0x0015DAE8
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			while (processor.CanContinue)
			{
				switch (frame.State)
				{
				case 0:
					if (!frame.NextNode(processor))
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
				{
					XPathNodeType nodeType = frame.Node.NodeType;
					if (nodeType == XPathNodeType.Element || nodeType == XPathNodeType.Root)
					{
						processor.PushActionFrame(CopyNamespacesAction.GetAction(), frame.NodeSet);
						frame.State = 4;
						return;
					}
					if (CopyNodeSetAction.SendTextEvent(processor, frame.Node))
					{
						frame.State = 7;
						continue;
					}
					return;
				}
				case 4:
					processor.PushActionFrame(CopyAttributesAction.GetAction(), frame.NodeSet);
					frame.State = 5;
					return;
				case 5:
					if (frame.Node.HasChildren)
					{
						processor.PushActionFrame(CopyNodeSetAction.GetAction(), frame.Node.SelectChildren(XPathNodeType.All));
						frame.State = 6;
						return;
					}
					frame.State = 7;
					goto IL_107;
				case 6:
					frame.State = 7;
					continue;
				case 7:
					goto IL_107;
				default:
					return;
				}
				if (CopyNodeSetAction.SendBeginEvent(processor, frame.Node))
				{
					frame.State = 3;
					continue;
				}
				break;
				IL_107:
				if (!CopyNodeSetAction.SendEndEvent(processor, frame.Node))
				{
					break;
				}
				frame.State = 0;
			}
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x0015F01C File Offset: 0x0015DC1C
		private static bool SendBeginEvent(Processor processor, XPathNavigator node)
		{
			return processor.CopyBeginEvent(node, node.IsEmptyElement);
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0015F02B File Offset: 0x0015DC2B
		private static bool SendTextEvent(Processor processor, XPathNavigator node)
		{
			return processor.CopyTextEvent(node);
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x0015F034 File Offset: 0x0015DC34
		private static bool SendEndEvent(Processor processor, XPathNavigator node)
		{
			return processor.CopyEndEvent(node);
		}

		// Token: 0x040019C0 RID: 6592
		private static readonly CopyNodeSetAction s_Action = new CopyNodeSetAction();
	}
}
