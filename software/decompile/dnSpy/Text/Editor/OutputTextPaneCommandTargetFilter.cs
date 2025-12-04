using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Output;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000135 RID: 309
	internal sealed class OutputTextPaneCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x060009EF RID: 2543 RVA: 0x0002DD40 File Offset: 0x0002BF40
		public OutputTextPaneCommandTargetFilter(ITextView textView)
		{
			this.textView = textView;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0002DD50 File Offset: 0x0002BF50
		private IOutputTextPane TryGetInstance()
		{
			IOutputTextPane result;
			if ((result = this.__outputTextPane) == null)
			{
				result = (this.__outputTextPane = OutputTextPaneUtils.TryGetInstance(this.textView));
			}
			return result;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0002DD7B File Offset: 0x0002BF7B
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.TryGetInstance() == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == CommandConstants.OutputTextPaneGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId == 0)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0002DD9C File Offset: 0x0002BF9C
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0002DDB8 File Offset: 0x0002BFB8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			IOutputTextPane textPane = this.TryGetInstance();
			if (textPane == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == CommandConstants.OutputTextPaneGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId == 0)
			{
				textPane.Clear();
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0002DDEC File Offset: 0x0002BFEC
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002DDEE File Offset: 0x0002BFEE
		public void Dispose()
		{
		}

		// Token: 0x04000356 RID: 854
		private readonly ITextView textView;

		// Token: 0x04000357 RID: 855
		private IOutputTextPane __outputTextPane;
	}
}
