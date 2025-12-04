using System;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F3 RID: 1523
	internal sealed class BracePairCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06002EFB RID: 12027 RVA: 0x000BE0CC File Offset: 0x000BC2CC
		public BracePairCommandTargetFilter(ITextView textView, IBracePairService bracePairService)
		{
			this.textView = textView;
			this.bracePairService = bracePairService;
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000BE0E4 File Offset: 0x000BC2E4
		private IDocumentViewer TryGetInstance()
		{
			IDocumentViewer result;
			if ((result = this.__documentViewer) == null)
			{
				result = (this.__documentViewer = this.textView.TextBuffer.TryGetDocumentViewer());
			}
			return result;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000BE114 File Offset: 0x000BC314
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.TryGetInstance() == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == CommandConstants.TextEditorGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId - 52 <= 1)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000BE148 File Offset: 0x000BC348
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000BE164 File Offset: 0x000BC364
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			IDocumentViewer documentViewer = this.TryGetInstance();
			if (documentViewer == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == CommandConstants.TextEditorGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId == 52)
			{
				BracePairCommandTargetFilter.MoveToMatchingBrace(documentViewer, false);
				return CommandTargetStatus.Handled;
			}
			if (cmdId != 53)
			{
				return CommandTargetStatus.NotHandled;
			}
			BracePairCommandTargetFilter.MoveToMatchingBrace(documentViewer, true);
			return CommandTargetStatus.Handled;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000BE1B0 File Offset: 0x000BC3B0
		private static void MoveToMatchingBrace(IDocumentViewer documentViewer, bool select)
		{
			ValueTuple<int?, BracePairResult>? t = BracePairCommandTargetFilter.GetMatchingBracePosition(documentViewer);
			if (t == null)
			{
				return;
			}
			int? pos = t.Value.Item1;
			if (pos == null)
			{
				return;
			}
			ITextSnapshot snapshot = documentViewer.TextView.TextSnapshot;
			if (pos.Value > snapshot.Length)
			{
				return;
			}
			BracePairResult bpResult = t.Value.Item2;
			if (bpResult.Left.End > snapshot.Length || bpResult.Right.End > snapshot.Length)
			{
				return;
			}
			if (bpResult.Left.Start > bpResult.Right.Start)
			{
				return;
			}
			if (select)
			{
				bool reverse = pos.Value == bpResult.Left.Start;
				documentViewer.Selection.Mode = TextSelectionMode.Stream;
				documentViewer.Selection.Select(new SnapshotSpan(snapshot, Span.FromBounds(bpResult.Left.Start, bpResult.Right.End)), reverse);
			}
			else
			{
				documentViewer.Selection.Clear();
			}
			documentViewer.Caret.MoveTo(new SnapshotPoint(snapshot, pos.Value));
			documentViewer.Caret.EnsureVisible();
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x000BE2F8 File Offset: 0x000BC4F8
		[return: TupleElementNames(new string[]
		{
			"position",
			"bracePairResult"
		})]
		private static ValueTuple<int?, BracePairResult>? GetMatchingBracePosition(IDocumentViewer documentViewer)
		{
			CaretPosition caretPos = documentViewer.TextView.Caret.Position;
			if (caretPos.VirtualSpaces > 0)
			{
				return null;
			}
			BracePairCollection coll = documentViewer.Content.GetCustomData<BracePairCollection>("BracePair-Content");
			if (coll == null)
			{
				return null;
			}
			int pos = caretPos.BufferPosition.Position;
			BracePairResultCollection? pairColl = coll.GetBracePairs(pos);
			if (pairColl == null)
			{
				return null;
			}
			BracePairResult pair = pairColl.Value.First;
			if (pair.Left.Start == pos)
			{
				return new ValueTuple<int?, BracePairResult>?(new ValueTuple<int?, BracePairResult>(new int?(pair.Right.End), pair));
			}
			if (pair.Right.End == pos)
			{
				return new ValueTuple<int?, BracePairResult>?(new ValueTuple<int?, BracePairResult>(new int?(pair.Left.Start), pair));
			}
			if (pair.Right.Start == pos)
			{
				BracePairResultCollection? pair2 = coll.GetBracePairs(pos - 1);
				if (pair2 != null)
				{
					BracePairResultCollection value = pair2.Value;
					if (value.First.Right.End == pos)
					{
						value = pair2.Value;
						return new ValueTuple<int?, BracePairResult>?(new ValueTuple<int?, BracePairResult>(new int?(value.First.Left.Start), pair2.Value.First));
					}
				}
			}
			if (pair.Left.Start <= pos && pos <= pair.Left.End)
			{
				return new ValueTuple<int?, BracePairResult>?(new ValueTuple<int?, BracePairResult>(new int?(pair.Right.End), pair));
			}
			if (pair.Right.Start <= pos && pos <= pair.Right.End)
			{
				return new ValueTuple<int?, BracePairResult>?(new ValueTuple<int?, BracePairResult>(new int?(pair.Left.Start), pair));
			}
			return null;
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x000BE50B File Offset: 0x000BC70B
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x000BE50D File Offset: 0x000BC70D
		public void Dispose()
		{
		}

		// Token: 0x040011FC RID: 4604
		private readonly ITextView textView;

		// Token: 0x040011FD RID: 4605
		private readonly IBracePairService bracePairService;

		// Token: 0x040011FE RID: 4606
		private IDocumentViewer __documentViewer;
	}
}
