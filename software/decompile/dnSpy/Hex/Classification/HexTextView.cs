using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004EE RID: 1262
	internal sealed class HexTextView : IWpfTextView, ITextView, IPropertyOwner
	{
		// Token: 0x060028C8 RID: 10440 RVA: 0x000A9C7F File Offset: 0x000A7E7F
		public HexTextView(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			hexView.Closed += this.HexView_Closed;
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000A9CB0 File Offset: 0x000A7EB0
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.hexView.Closed -= this.HexView_Closed;
			EventHandler closed = this.Closed;
			if (closed != null)
			{
				closed(this, EventArgs.Empty);
			}
			this.hexView.Properties.RemoveProperty(typeof(HexTextView));
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000A9D08 File Offset: 0x000A7F08
		public static HexTextView GetOrCreate(HexView hexView)
		{
			return hexView.Properties.GetOrCreateSingletonProperty<HexTextView>(typeof(HexTextView), () => new HexTextView(hexView));
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x000A9D48 File Offset: 0x000A7F48
		bool ITextView.IsClosed
		{
			get
			{
				return this.hexView.IsClosed;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x000A9D55 File Offset: 0x000A7F55
		IEditorOptions ITextView.Options
		{
			get
			{
				return this.hexView.Options;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000A9D62 File Offset: 0x000A7F62
		PropertyCollection IPropertyOwner.Properties
		{
			get
			{
				return this.hexView.Properties;
			}
		}

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x060028CE RID: 10446 RVA: 0x000A9D70 File Offset: 0x000A7F70
		// (remove) Token: 0x060028CF RID: 10447 RVA: 0x000A9DA8 File Offset: 0x000A7FA8
		public event EventHandler Closed;

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x000A9DDD File Offset: 0x000A7FDD
		// (set) Token: 0x060028D1 RID: 10449 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
		Brush IWpfTextView.Background
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x000A9DEB File Offset: 0x000A7FEB
		IBufferGraph ITextView.BufferGraph
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x000A9DF2 File Offset: 0x000A7FF2
		ITextCaret ITextView.Caret
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060028D4 RID: 10452 RVA: 0x000A9DF9 File Offset: 0x000A7FF9
		IFormattedLineSource IWpfTextView.FormattedLineSource
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x000A9E00 File Offset: 0x000A8000
		bool ITextView.HasAggregateFocus
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x000A9E07 File Offset: 0x000A8007
		bool ITextView.InLayout
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x000A9E0E File Offset: 0x000A800E
		bool ITextView.IsMouseOverViewOrAdornments
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x000A9E15 File Offset: 0x000A8015
		double ITextView.LineHeight
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000A9E1C File Offset: 0x000A801C
		ILineTransformSource IWpfTextView.LineTransformSource
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x000A9E23 File Offset: 0x000A8023
		double ITextView.MaxTextRightCoordinate
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x000A9E2A File Offset: 0x000A802A
		// (set) Token: 0x060028DC RID: 10460 RVA: 0x000A9E31 File Offset: 0x000A8031
		ITrackingSpan ITextView.ProvisionalTextHighlight
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x000A9E38 File Offset: 0x000A8038
		ITextViewRoleSet ITextView.Roles
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x000A9E3F File Offset: 0x000A803F
		ITextSelection ITextView.Selection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060028DF RID: 10463 RVA: 0x000A9E46 File Offset: 0x000A8046
		ITextBuffer ITextView.TextBuffer
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x000A9E4D File Offset: 0x000A804D
		ITextDataModel ITextView.TextDataModel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x000A9E54 File Offset: 0x000A8054
		ITextSnapshot ITextView.TextSnapshot
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060028E2 RID: 10466 RVA: 0x000A9E5B File Offset: 0x000A805B
		ITextViewLineCollection ITextView.TextViewLines
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060028E3 RID: 10467 RVA: 0x000A9E62 File Offset: 0x000A8062
		IWpfTextViewLineCollection IWpfTextView.TextViewLines
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x000A9E69 File Offset: 0x000A8069
		ITextViewModel ITextView.TextViewModel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x000A9E70 File Offset: 0x000A8070
		double ITextView.ViewportBottom
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x000A9E77 File Offset: 0x000A8077
		double ITextView.ViewportHeight
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000A9E7E File Offset: 0x000A807E
		// (set) Token: 0x060028E8 RID: 10472 RVA: 0x000A9E85 File Offset: 0x000A8085
		double ITextView.ViewportLeft
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000A9E8C File Offset: 0x000A808C
		double ITextView.ViewportRight
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x000A9E93 File Offset: 0x000A8093
		double ITextView.ViewportTop
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x060028EB RID: 10475 RVA: 0x000A9E9A File Offset: 0x000A809A
		double ITextView.ViewportWidth
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060028EC RID: 10476 RVA: 0x000A9EA1 File Offset: 0x000A80A1
		IViewScroller ITextView.ViewScroller
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060028ED RID: 10477 RVA: 0x000A9EA8 File Offset: 0x000A80A8
		FrameworkElement IWpfTextView.VisualElement
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060028EE RID: 10478 RVA: 0x000A9EAF File Offset: 0x000A80AF
		ITextSnapshot ITextView.VisualSnapshot
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060028EF RID: 10479 RVA: 0x000A9EB6 File Offset: 0x000A80B6
		// (set) Token: 0x060028F0 RID: 10480 RVA: 0x000A9EBD File Offset: 0x000A80BD
		double IWpfTextView.ZoomLevel
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x060028F1 RID: 10481 RVA: 0x000A9EC4 File Offset: 0x000A80C4
		// (remove) Token: 0x060028F2 RID: 10482 RVA: 0x000A9ECB File Offset: 0x000A80CB
		event EventHandler<BackgroundBrushChangedEventArgs> IWpfTextView.BackgroundBrushChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x060028F3 RID: 10483 RVA: 0x000A9ED2 File Offset: 0x000A80D2
		// (remove) Token: 0x060028F4 RID: 10484 RVA: 0x000A9ED9 File Offset: 0x000A80D9
		event EventHandler ITextView.GotAggregateFocus
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x060028F5 RID: 10485 RVA: 0x000A9EE0 File Offset: 0x000A80E0
		// (remove) Token: 0x060028F6 RID: 10486 RVA: 0x000A9EE7 File Offset: 0x000A80E7
		event EventHandler<TextViewLayoutChangedEventArgs> ITextView.LayoutChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x060028F7 RID: 10487 RVA: 0x000A9EEE File Offset: 0x000A80EE
		// (remove) Token: 0x060028F8 RID: 10488 RVA: 0x000A9EF5 File Offset: 0x000A80F5
		event EventHandler ITextView.LostAggregateFocus
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x060028F9 RID: 10489 RVA: 0x000A9EFC File Offset: 0x000A80FC
		// (remove) Token: 0x060028FA RID: 10490 RVA: 0x000A9F03 File Offset: 0x000A8103
		event EventHandler<MouseHoverEventArgs> ITextView.MouseHover
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x060028FB RID: 10491 RVA: 0x000A9F0A File Offset: 0x000A810A
		// (remove) Token: 0x060028FC RID: 10492 RVA: 0x000A9F11 File Offset: 0x000A8111
		event EventHandler ITextView.ViewportHeightChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x060028FD RID: 10493 RVA: 0x000A9F18 File Offset: 0x000A8118
		// (remove) Token: 0x060028FE RID: 10494 RVA: 0x000A9F1F File Offset: 0x000A811F
		event EventHandler ITextView.ViewportLeftChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x060028FF RID: 10495 RVA: 0x000A9F26 File Offset: 0x000A8126
		// (remove) Token: 0x06002900 RID: 10496 RVA: 0x000A9F2D File Offset: 0x000A812D
		event EventHandler ITextView.ViewportWidthChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x140000CB RID: 203
		// (add) Token: 0x06002901 RID: 10497 RVA: 0x000A9F34 File Offset: 0x000A8134
		// (remove) Token: 0x06002902 RID: 10498 RVA: 0x000A9F3B File Offset: 0x000A813B
		event EventHandler<ZoomLevelChangedEventArgs> IWpfTextView.ZoomLevelChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000A9F42 File Offset: 0x000A8142
		void ITextView.Close()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000A9F49 File Offset: 0x000A8149
		void ITextView.DisplayTextLineContainingBufferPosition(SnapshotPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000A9F50 File Offset: 0x000A8150
		void ITextView.DisplayTextLineContainingBufferPosition(SnapshotPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo, double? viewportWidthOverride, double? viewportHeightOverride)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000A9F57 File Offset: 0x000A8157
		IAdornmentLayer IWpfTextView.GetAdornmentLayer(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000A9F5E File Offset: 0x000A815E
		ISpaceReservationManager IWpfTextView.GetSpaceReservationManager(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000A9F68 File Offset: 0x000A8168
		SnapshotSpan ITextView.GetTextElementSpan(SnapshotPoint point)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000A9F7A File Offset: 0x000A817A
		ITextViewLine ITextView.GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x000A9F81 File Offset: 0x000A8181
		IWpfTextViewLine IWpfTextView.GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x000A9F88 File Offset: 0x000A8188
		void ITextView.QueueSpaceReservationStackRefresh()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000FC6 RID: 4038
		private readonly HexView hexView;
	}
}
