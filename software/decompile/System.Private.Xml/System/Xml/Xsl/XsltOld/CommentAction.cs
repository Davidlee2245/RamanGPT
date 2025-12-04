using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045D RID: 1117
	internal class CommentAction : ContainerAction
	{
		// Token: 0x06002D95 RID: 11669 RVA: 0x0015C1B6 File Offset: 0x0015ADB6
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x0015C1D8 File Offset: 0x0015ADD8
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 1)
				{
					return;
				}
				if (processor.EndEvent(XPathNodeType.Comment))
				{
					frame.Finished();
				}
			}
			else if (processor.BeginEvent(XPathNodeType.Comment, string.Empty, string.Empty, string.Empty, false))
			{
				processor.PushActionFrame(frame);
				frame.State = 1;
				return;
			}
		}
	}
}
