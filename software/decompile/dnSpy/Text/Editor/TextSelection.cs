using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200015F RID: 351
	internal sealed class TextSelection : ITextSelection
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00035E73 File Offset: 0x00034073
		ITextView ITextSelection.TextView
		{
			get
			{
				return this.TextView;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00035E7B File Offset: 0x0003407B
		public IWpfTextView TextView { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00035E83 File Offset: 0x00034083
		public bool IsEmpty
		{
			get
			{
				return this.AnchorPoint == this.ActivePoint;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00035E96 File Offset: 0x00034096
		public bool IsReversed
		{
			get
			{
				return this.ActivePoint < this.AnchorPoint;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00035EA9 File Offset: 0x000340A9
		public VirtualSnapshotPoint AnchorPoint
		{
			get
			{
				return this.anchorPoint;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00035EB1 File Offset: 0x000340B1
		public VirtualSnapshotPoint ActivePoint
		{
			get
			{
				return this.activePoint;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00035EB9 File Offset: 0x000340B9
		public VirtualSnapshotPoint Start
		{
			get
			{
				if (!(this.AnchorPoint < this.ActivePoint))
				{
					return this.ActivePoint;
				}
				return this.AnchorPoint;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00035EDB File Offset: 0x000340DB
		public VirtualSnapshotPoint End
		{
			get
			{
				if (!(this.AnchorPoint < this.ActivePoint))
				{
					return this.AnchorPoint;
				}
				return this.ActivePoint;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00035EFD File Offset: 0x000340FD
		public VirtualSnapshotSpan StreamSelectionSpan
		{
			get
			{
				return new VirtualSnapshotSpan(this.Start, this.End);
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06000BA1 RID: 2977 RVA: 0x00035F10 File Offset: 0x00034110
		// (remove) Token: 0x06000BA2 RID: 2978 RVA: 0x00035F48 File Offset: 0x00034148
		public event EventHandler SelectionChanged;

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00035F7D File Offset: 0x0003417D
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00035F8A File Offset: 0x0003418A
		public bool IsActive
		{
			get
			{
				return this.textSelectionLayer.IsActive;
			}
			set
			{
				this.textSelectionLayer.IsActive = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00035F98 File Offset: 0x00034198
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x00035FA0 File Offset: 0x000341A0
		public bool ActivationTracksFocus
		{
			get
			{
				return this.activationTracksFocus;
			}
			set
			{
				if (this.activationTracksFocus == value)
				{
					return;
				}
				this.activationTracksFocus = value;
				if (value)
				{
					this.IsActive = this.TextView.HasAggregateFocus;
				}
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00035FC7 File Offset: 0x000341C7
		public NormalizedSnapshotSpanCollection SelectedSpans
		{
			get
			{
				return new NormalizedSnapshotSpanCollection(from a in this.GetSelectedSpans()
				select a.SnapshotSpan);
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00035FF8 File Offset: 0x000341F8
		public ReadOnlyCollection<VirtualSnapshotSpan> VirtualSelectedSpans
		{
			get
			{
				return new ReadOnlyCollection<VirtualSnapshotSpan>(this.GetSelectedSpans());
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00036008 File Offset: 0x00034208
		private List<VirtualSnapshotSpan> GetSelectedSpans()
		{
			List<VirtualSnapshotSpan> list = new List<VirtualSnapshotSpan>();
			if (this.Mode == TextSelectionMode.Stream)
			{
				list.Add(this.StreamSelectionSpan);
			}
			else
			{
				BoxSelectionHelper helper = new BoxSelectionHelper(this);
				VirtualSnapshotPoint start = this.Start;
				while (start <= this.End)
				{
					IWpfTextViewLine line = this.TextView.GetTextViewLineContainingBufferPosition(start.Position);
					list.Add(helper.GetSpan(line));
					if (line.IsLastDocumentLine())
					{
						break;
					}
					start = new VirtualSnapshotPoint(line.GetPointAfterLineBreak());
				}
			}
			if (list.Count == 0)
			{
				list.Add(this.StreamSelectionSpan);
			}
			return list;
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0003609B File Offset: 0x0003429B
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x000360A4 File Offset: 0x000342A4
		public TextSelectionMode Mode
		{
			get
			{
				return this.mode;
			}
			set
			{
				if (this.mode == value)
				{
					return;
				}
				if (this.mode != TextSelectionMode.Stream && this.mode != TextSelectionMode.Box)
				{
					throw new ArgumentOutOfRangeException("mode");
				}
				if (!this.TextView.Options.IsAllowBoxSelectionEnabled())
				{
					return;
				}
				this.mode = value;
				this.textSelectionLayer.OnModeUpdated();
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000360FC File Offset: 0x000342FC
		public TextSelection(IWpfTextView textView, IAdornmentLayer selectionLayer, IEditorFormatMap editorFormatMap)
		{
			if (selectionLayer == null)
			{
				throw new ArgumentNullException("selectionLayer");
			}
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			this.Mode = TextSelectionMode.Stream;
			this.activePoint = (this.anchorPoint = new VirtualSnapshotPoint(this.TextView.TextSnapshot, 0));
			this.TextView.TextBuffer.ChangedHighPriority += this.TextBuffer_ChangedHighPriority;
			this.TextView.Options.OptionChanged += this.Options_OptionChanged;
			this.TextView.GotAggregateFocus += this.TextView_GotAggregateFocus;
			this.TextView.LostAggregateFocus += this.TextView_LostAggregateFocus;
			this.textSelectionLayer = new TextSelectionLayer(this, selectionLayer, editorFormatMap);
			this.ActivationTracksFocus = true;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000361E4 File Offset: 0x000343E4
		private void TextBuffer_ChangedHighPriority(object sender, TextContentChangedEventArgs e)
		{
			VirtualSnapshotPoint newAnchorPoint = this.anchorPoint.TranslateTo(this.TextView.TextSnapshot);
			VirtualSnapshotPoint newActivePoint = this.activePoint.TranslateTo(this.TextView.TextSnapshot);
			this.Select(newAnchorPoint, newActivePoint);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00036228 File Offset: 0x00034428
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextView/UseVirtualSpace" && this.Mode == TextSelectionMode.Stream && !this.TextView.Options.IsVirtualSpaceEnabled())
			{
				this.Select(new VirtualSnapshotPoint(this.AnchorPoint.Position), new VirtualSnapshotPoint(this.ActivePoint.Position));
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0003628D File Offset: 0x0003448D
		private void TextView_GotAggregateFocus(object sender, EventArgs e)
		{
			if (this.ActivationTracksFocus)
			{
				this.IsActive = true;
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0003629E File Offset: 0x0003449E
		private void TextView_LostAggregateFocus(object sender, EventArgs e)
		{
			if (this.ActivationTracksFocus)
			{
				this.IsActive = false;
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000362AF File Offset: 0x000344AF
		public void Clear()
		{
			this.Mode = TextSelectionMode.Stream;
			this.ClearInternal();
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000362C0 File Offset: 0x000344C0
		private void ClearInternal()
		{
			bool isEmpty = this.IsEmpty;
			this.ActivationTracksFocus = true;
			this.activePoint = this.activePoint.TranslateTo(this.TextView.TextSnapshot);
			this.anchorPoint = this.activePoint;
			if (!isEmpty)
			{
				EventHandler selectionChanged = this.SelectionChanged;
				if (selectionChanged == null)
				{
					return;
				}
				selectionChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003631C File Offset: 0x0003451C
		public VirtualSnapshotSpan? GetSelectionOnTextViewLine(ITextViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (line.Snapshot != this.TextView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			if (this.IsEmpty)
			{
				if (line.ContainsBufferPosition(this.ActivePoint.Position))
				{
					return new VirtualSnapshotSpan?(new VirtualSnapshotSpan(this.ActivePoint, this.ActivePoint));
				}
				return null;
			}
			else if (this.Mode == TextSelectionMode.Stream)
			{
				SnapshotSpan? spanTmp = line.ExtentIncludingLineBreak.Intersection(this.StreamSelectionSpan.SnapshotSpan);
				if (spanTmp == null)
				{
					return null;
				}
				SnapshotSpan span = spanTmp.Value;
				if (this.End > new VirtualSnapshotPoint(line.End))
				{
					span = new SnapshotSpan(span.Start, line.EndIncludingLineBreak);
				}
				if (span.Length == 0)
				{
					return null;
				}
				return new VirtualSnapshotSpan?(new VirtualSnapshotSpan(span));
			}
			else
			{
				if (!line.IntersectsBufferSpan(this.StreamSelectionSpan.SnapshotSpan))
				{
					return null;
				}
				BoxSelectionHelper helper = new BoxSelectionHelper(this);
				return new VirtualSnapshotSpan?(helper.GetSpan(line));
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00036458 File Offset: 0x00034658
		public void Select(SnapshotSpan selectionSpan, bool isReversed)
		{
			if (isReversed)
			{
				this.Select(new VirtualSnapshotPoint(selectionSpan.End), new VirtualSnapshotPoint(selectionSpan.Start));
				return;
			}
			this.Select(new VirtualSnapshotPoint(selectionSpan.Start), new VirtualSnapshotPoint(selectionSpan.End));
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000364A8 File Offset: 0x000346A8
		public void Select(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint)
		{
			if (anchorPoint.Position.Snapshot != activePoint.Position.Snapshot)
			{
				throw new ArgumentException();
			}
			if (anchorPoint.Position.Snapshot != this.TextView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			if (anchorPoint == activePoint)
			{
				this.ClearInternal();
				return;
			}
			this.ActivationTracksFocus = true;
			this.anchorPoint = this.anchorPoint.TranslateTo(this.TextView.TextSnapshot);
			this.activePoint = this.activePoint.TranslateTo(this.TextView.TextSnapshot);
			if (!TextSelection.SamePoint(this.anchorPoint, anchorPoint) || !TextSelection.SamePoint(this.activePoint, activePoint))
			{
				this.anchorPoint = anchorPoint;
				this.activePoint = activePoint;
				EventHandler selectionChanged = this.SelectionChanged;
				if (selectionChanged == null)
				{
					return;
				}
				selectionChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00036590 File Offset: 0x00034790
		private static bool SamePoint(VirtualSnapshotPoint a, VirtualSnapshotPoint b)
		{
			return a.VirtualSpaces == b.VirtualSpaces && a.Position.Position == b.Position.Position;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000365D0 File Offset: 0x000347D0
		internal void Dispose()
		{
			this.TextView.TextBuffer.ChangedHighPriority -= this.TextBuffer_ChangedHighPriority;
			this.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.TextView.GotAggregateFocus -= this.TextView_GotAggregateFocus;
			this.TextView.LostAggregateFocus -= this.TextView_LostAggregateFocus;
			this.textSelectionLayer.Dispose();
		}

		// Token: 0x04000409 RID: 1033
		private bool activationTracksFocus;

		// Token: 0x0400040A RID: 1034
		private TextSelectionMode mode;

		// Token: 0x0400040B RID: 1035
		private readonly TextSelectionLayer textSelectionLayer;

		// Token: 0x0400040C RID: 1036
		private VirtualSnapshotPoint anchorPoint;

		// Token: 0x0400040D RID: 1037
		private VirtualSnapshotPoint activePoint;
	}
}
