using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000155 RID: 341
	internal sealed class TextCaret : ITextCaret
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000331E4 File Offset: 0x000313E4
		public double Left
		{
			get
			{
				return this.textCaretLayer.Left;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x000331F1 File Offset: 0x000313F1
		public double Right
		{
			get
			{
				return this.textCaretLayer.Right;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x000331FE File Offset: 0x000313FE
		public double Top
		{
			get
			{
				return this.textCaretLayer.Top;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x0003320B File Offset: 0x0003140B
		public double Bottom
		{
			get
			{
				return this.textCaretLayer.Bottom;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00033218 File Offset: 0x00031418
		public double Width
		{
			get
			{
				return this.textCaretLayer.Width;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00033225 File Offset: 0x00031425
		public double Height
		{
			get
			{
				return this.textCaretLayer.Height;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x00033232 File Offset: 0x00031432
		public bool InVirtualSpace
		{
			get
			{
				return this.currentPosition.VirtualSpaces > 0;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00033242 File Offset: 0x00031442
		public bool OverwriteMode
		{
			get
			{
				return this.textCaretLayer.OverwriteMode;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0003324F File Offset: 0x0003144F
		public ITextViewLine ContainingTextViewLine
		{
			get
			{
				return this.GetLine(this.currentPosition.Position, this.Affinity);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00033268 File Offset: 0x00031468
		internal VirtualSnapshotPoint CurrentPosition
		{
			get
			{
				return this.currentPosition;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x00033270 File Offset: 0x00031470
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x00033278 File Offset: 0x00031478
		private PositionAffinity Affinity { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x00033281 File Offset: 0x00031481
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0003328E File Offset: 0x0003148E
		public bool IsHidden
		{
			get
			{
				return this.textCaretLayer.IsHidden;
			}
			set
			{
				this.textCaretLayer.IsHidden = value;
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06000B19 RID: 2841 RVA: 0x0003329C File Offset: 0x0003149C
		// (remove) Token: 0x06000B1A RID: 2842 RVA: 0x000332D4 File Offset: 0x000314D4
		public event EventHandler<CaretPositionChangedEventArgs> PositionChanged;

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00033309 File Offset: 0x00031509
		public CaretPosition Position
		{
			get
			{
				return new CaretPosition(this.currentPosition, this.textView.BufferGraph.CreateMappingPoint(this.currentPosition.Position, PointTrackingMode.Positive), this.Affinity);
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00033338 File Offset: 0x00031538
		public TextCaret(IWpfTextView textView, IAdornmentLayer caretLayer, ISmartIndentationService smartIndentationService, IClassificationFormatMap classificationFormatMap)
		{
			if (caretLayer == null)
			{
				throw new ArgumentNullException("caretLayer");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.imeState = new TextCaret.ImeState();
			if (smartIndentationService == null)
			{
				throw new ArgumentNullException("smartIndentationService");
			}
			this.smartIndentationService = smartIndentationService;
			this.preferredXCoordinate = 0.0;
			this.__preferredYCoordinate = 0.0;
			this.Affinity = PositionAffinity.Successor;
			this.currentPosition = new VirtualSnapshotPoint(textView.TextSnapshot, 0);
			textView.TextBuffer.ChangedHighPriority += this.TextBuffer_ChangedHighPriority;
			textView.TextBuffer.ContentTypeChanged += this.TextBuffer_ContentTypeChanged;
			textView.Options.OptionChanged += this.Options_OptionChanged;
			textView.VisualElement.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_GotKeyboardFocus), true);
			textView.VisualElement.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_LostKeyboardFocus), true);
			textView.LayoutChanged += this.TextView_LayoutChanged;
			this.textCaretLayer = new TextCaretLayer(this, caretLayer, classificationFormatMap);
			InputMethod.SetIsInputMethodSuspended(textView.VisualElement, true);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00033482 File Offset: 0x00031682
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (e.OldSnapshot != e.NewSnapshot)
			{
				this.OnImplicitCaretPositionChanged();
			}
			if (this.imeState.CompositionStarted)
			{
				this.MoveImeCompositionWindow();
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x000334AB File Offset: 0x000316AB
		private void VisualElement_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.InitializeIME();
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000334B3 File Offset: 0x000316B3
		private void VisualElement_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.StopIME(true);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000334BC File Offset: 0x000316BC
		private void CancelCompositionString()
		{
			if (this.imeState.Context == IntPtr.Zero)
			{
				return;
			}
			TextCaret.ImeState.ImmNotifyIME(this.imeState.Context, 21U, 4U, 0U);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000334EC File Offset: 0x000316EC
		private void InitializeIME()
		{
			if (this.imeState.HwndSource != null)
			{
				return;
			}
			this.imeState.HwndSource = (PresentationSource.FromVisual(this.textView.VisualElement) as HwndSource);
			if (this.imeState.HwndSource == null)
			{
				return;
			}
			if (this.textView.Options.DoesViewProhibitUserInput())
			{
				this.imeState.Context = IntPtr.Zero;
				this.imeState.HWND = IntPtr.Zero;
			}
			else
			{
				this.imeState.HWND = TextCaret.ImeState.ImmGetDefaultIMEWnd(IntPtr.Zero);
				this.imeState.Context = TextCaret.ImeState.ImmGetContext(this.imeState.HWND);
			}
			this.imeState.OldContext = TextCaret.ImeState.ImmAssociateContext(this.imeState.HwndSource.Handle, this.imeState.Context);
			this.imeState.HwndSource.AddHook(new HwndSourceHook(this.WndProc));
			TextCaret.TfThreadMgrHelper.SetFocus();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000335E8 File Offset: 0x000317E8
		private void StopIME(bool cancelCompositionString)
		{
			if (this.imeState.HwndSource == null)
			{
				return;
			}
			if (cancelCompositionString)
			{
				this.CancelCompositionString();
			}
			TextCaret.ImeState.ImmAssociateContext(this.imeState.HwndSource.Handle, this.imeState.OldContext);
			TextCaret.ImeState.ImmReleaseContext(this.imeState.HWND, this.imeState.Context);
			this.imeState.HwndSource.RemoveHook(new HwndSourceHook(this.WndProc));
			this.imeState.Clear();
			this.textCaretLayer.SetImeStarted(false);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0003367C File Offset: 0x0003187C
		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (this.textView.IsClosed)
			{
				return IntPtr.Zero;
			}
			if (msg == 271)
			{
				this.MoveImeCompositionWindow();
				return IntPtr.Zero;
			}
			if (msg == 269)
			{
				this.imeState.CompositionStarted = true;
				this.EnsureVisible();
				this.textCaretLayer.SetImeStarted(true);
				this.MoveImeCompositionWindow();
				return IntPtr.Zero;
			}
			if (msg == 270)
			{
				this.imeState.CompositionStarted = false;
				this.textCaretLayer.SetImeStarted(false);
				return IntPtr.Zero;
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00033710 File Offset: 0x00031910
		private void MoveImeCompositionWindow()
		{
			if (this.imeState.Context == IntPtr.Zero)
			{
				return;
			}
			ITextViewLine line = this.ContainingTextViewLine;
			if (line.VisibilityState == VisibilityState.Unattached)
			{
				return;
			}
			TextBounds charBounds = line.GetExtendedCharacterBounds(this.currentPosition);
			TextCaret.ImeState.COMPOSITIONFORM compForm = default(TextCaret.ImeState.COMPOSITIONFORM);
			compForm.dwStyle = 0;
			Visual rootVisual = this.imeState.HwndSource.RootVisual;
			GeneralTransform generalTransform = null;
			if (rootVisual != null && rootVisual.IsAncestorOf(this.textView.VisualElement))
			{
				generalTransform = this.textView.VisualElement.TransformToAncestor(rootVisual);
			}
			HwndTarget compTarget = this.imeState.HwndSource.CompositionTarget;
			if (generalTransform != null && compTarget != null)
			{
				Matrix transform = compTarget.TransformToDevice;
				compForm.dwStyle = 32;
				Point caretPoint = transform.Transform(generalTransform.Transform(new Point(charBounds.Left - this.textView.ViewportLeft, charBounds.TextTop - this.textView.ViewportTop)));
				Point viewPointTop = transform.Transform(generalTransform.Transform(new Point(0.0, 0.0)));
				Point viewPointBottom = transform.Transform(generalTransform.Transform(new Point(this.textView.ViewportWidth, this.textView.ViewportHeight)));
				compForm.ptCurrentPos = new TextCaret.ImeState.POINT(Math.Max(0, (int)caretPoint.X), Math.Max(0, (int)caretPoint.Y));
				compForm.rcArea = new TextCaret.ImeState.RECT(Math.Max(0, (int)viewPointTop.X), Math.Max(0, (int)viewPointTop.Y), Math.Max(0, (int)viewPointBottom.X), Math.Max(0, (int)viewPointBottom.Y));
			}
			TextCaret.ImeState.ImmSetCompositionWindow(this.imeState.Context, ref compForm);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000338E0 File Offset: 0x00031AE0
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextView/UseVirtualSpace")
			{
				if (this.currentPosition.VirtualSpaces > 0 && this.textView.Selection.Mode != TextSelectionMode.Box && !this.textView.Options.IsVirtualSpaceEnabled())
				{
					this.MoveTo(this.currentPosition.Position);
					return;
				}
			}
			else
			{
				if (e.OptionId == "TextView/OverwriteMode")
				{
					this.textCaretLayer.OverwriteMode = this.textView.Options.IsOverwriteModeEnabled();
					return;
				}
				if (e.OptionId == "TextView/ProhibitUserInput")
				{
					this.StopIME(false);
					this.InitializeIME();
				}
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00033995 File Offset: 0x00031B95
		private void TextBuffer_ContentTypeChanged(object sender, ContentTypeChangedEventArgs e)
		{
			this.OnImplicitCaretPositionChanged();
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0003399D File Offset: 0x00031B9D
		private void TextBuffer_ChangedHighPriority(object sender, TextContentChangedEventArgs e)
		{
			this.OnImplicitCaretPositionChanged();
			if (this.textView.Options.IsAutoScrollEnabled())
			{
				this.textView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(this.AutoScrollCaret));
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x000339DC File Offset: 0x00031BDC
		private void AutoScrollCaret()
		{
			if (this.textView.IsClosed)
			{
				return;
			}
			if (!this.textView.Options.IsAutoScrollEnabled())
			{
				return;
			}
			ITextViewLine line = this.ContainingTextViewLine;
			if (line.IsLastDocumentLine())
			{
				this.MoveTo(line.End);
				if (this.textView.ViewportHeight != 0.0)
				{
					this.EnsureVisible();
				}
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00033A42 File Offset: 0x00031C42
		private void OnImplicitCaretPositionChanged()
		{
			this.SetPositionCore(this.currentPosition.TranslateTo(this.textView.TextSnapshot));
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00033A60 File Offset: 0x00031C60
		private void SetPositionCore(VirtualSnapshotPoint bufferPosition)
		{
			if (this.currentPosition != bufferPosition)
			{
				this.currentPosition = bufferPosition;
				this.textCaretLayer.CaretPositionChanged();
				if (this.imeState.CompositionStarted)
				{
					this.MoveImeCompositionWindow();
				}
			}
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00033A98 File Offset: 0x00031C98
		private void SetExplicitPosition(VirtualSnapshotPoint bufferPosition)
		{
			CaretPosition oldPos = this.Position;
			this.SetPositionCore(bufferPosition);
			CaretPosition newPos = this.Position;
			if (oldPos != newPos)
			{
				EventHandler<CaretPositionChangedEventArgs> positionChanged = this.PositionChanged;
				if (positionChanged == null)
				{
					return;
				}
				positionChanged(this, new CaretPositionChangedEventArgs(this.textView, oldPos, newPos));
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00033AE4 File Offset: 0x00031CE4
		public void EnsureVisible()
		{
			ITextViewLine line = this.ContainingTextViewLine;
			if (line.VisibilityState != VisibilityState.FullyVisible)
			{
				IWpfTextViewLineCollection textViewLines = this.textView.TextViewLines;
				IWpfTextViewLine firstVisibleLine = (textViewLines != null) ? textViewLines.FirstVisibleLine : null;
				ViewRelativePosition relativeTo;
				if (firstVisibleLine == null || !firstVisibleLine.IsVisible())
				{
					relativeTo = ViewRelativePosition.Top;
				}
				else if (line.Start.Position <= firstVisibleLine.Start.Position)
				{
					relativeTo = ViewRelativePosition.Top;
				}
				else
				{
					relativeTo = ViewRelativePosition.Bottom;
				}
				this.textView.DisplayTextLineContainingBufferPosition(line.Start, 0.0, relativeTo);
			}
			double left = this.textCaretLayer.Left;
			double right = this.textCaretLayer.Right;
			double availWidth = Math.Max(0.0, this.textView.ViewportWidth - this.textCaretLayer.Width);
			double extraScroll;
			if (availWidth >= 200.0)
			{
				extraScroll = 200.0;
			}
			else
			{
				extraScroll = availWidth / 2.0;
			}
			if (this.textView.ViewportWidth != 0.0)
			{
				if (left < this.textView.ViewportLeft)
				{
					this.textView.ViewportLeft = left - extraScroll;
					return;
				}
				if (right > this.textView.ViewportRight)
				{
					this.textView.ViewportLeft = right + extraScroll - this.textView.ViewportWidth;
				}
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00033C32 File Offset: 0x00031E32
		private bool CanAutoIndent(ITextViewLine line)
		{
			return !(line.Start != line.End) && !this.textView.Options.IsVirtualSpaceEnabled() && this.textView.Selection.Mode == TextSelectionMode.Stream;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00033C74 File Offset: 0x00031E74
		private VirtualSnapshotPoint FilterColumn(VirtualSnapshotPoint pos)
		{
			if (!pos.IsInVirtualSpace)
			{
				return pos;
			}
			if (this.textView.Options.IsVirtualSpaceEnabled())
			{
				return pos;
			}
			if (this.textView.Selection.Mode != TextSelectionMode.Stream)
			{
				return pos;
			}
			return new VirtualSnapshotPoint(pos.Position);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00033CC0 File Offset: 0x00031EC0
		public CaretPosition MoveTo(ITextViewLine textLine)
		{
			return this.MoveTo(textLine, this.preferredXCoordinate, false, true, true);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00033CD2 File Offset: 0x00031ED2
		public CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate)
		{
			return this.MoveTo(textLine, xCoordinate, true, true, true);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00033CDF File Offset: 0x00031EDF
		public CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate, bool captureHorizontalPosition)
		{
			return this.MoveTo(textLine, xCoordinate, captureHorizontalPosition, true, true);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00033CEC File Offset: 0x00031EEC
		private CaretPosition MoveTo(ITextViewLine textLine, double xCoordinate, bool captureHorizontalPosition, bool captureVerticalPosition, bool canAutoIndent)
		{
			if (textLine == null)
			{
				throw new ArgumentNullException("textLine");
			}
			bool filterPos = true;
			if (canAutoIndent && this.CanAutoIndent(textLine) && xCoordinate > textLine.TextRight && this.textView != null)
			{
				int indentation = IndentHelper.GetDesiredIndentation(this.textView, this.smartIndentationService, textLine.Start.GetContainingLine()).GetValueOrDefault();
				xCoordinate = textLine.GetExtendedCharacterBounds(new VirtualSnapshotPoint(textLine.Start, indentation)).Leading;
				filterPos = false;
			}
			VirtualSnapshotPoint bufferPosition = textLine.GetInsertionBufferPositionFromXCoordinate(xCoordinate);
			this.Affinity = ((textLine.IsLastTextViewLineForSnapshotLine || bufferPosition.Position != textLine.End) ? PositionAffinity.Successor : PositionAffinity.Predecessor);
			if (filterPos)
			{
				bufferPosition = this.FilterColumn(bufferPosition);
			}
			this.SetExplicitPosition(bufferPosition);
			if (captureHorizontalPosition)
			{
				this.preferredXCoordinate = this.Left;
			}
			if (captureVerticalPosition)
			{
				this.SavePreferredYCoordinate();
			}
			return this.Position;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00033DCE File Offset: 0x00031FCE
		public CaretPosition MoveTo(SnapshotPoint bufferPosition)
		{
			return this.MoveTo(new VirtualSnapshotPoint(bufferPosition));
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00033DDC File Offset: 0x00031FDC
		public CaretPosition MoveTo(SnapshotPoint bufferPosition, PositionAffinity caretAffinity)
		{
			return this.MoveTo(new VirtualSnapshotPoint(bufferPosition), caretAffinity);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00033DEB File Offset: 0x00031FEB
		public CaretPosition MoveTo(SnapshotPoint bufferPosition, PositionAffinity caretAffinity, bool captureHorizontalPosition)
		{
			return this.MoveTo(new VirtualSnapshotPoint(bufferPosition), caretAffinity, captureHorizontalPosition);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00033DFB File Offset: 0x00031FFB
		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition)
		{
			return this.MoveTo(bufferPosition, PositionAffinity.Successor);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00033E05 File Offset: 0x00032005
		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition, PositionAffinity caretAffinity)
		{
			return this.MoveTo(bufferPosition, caretAffinity, true);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00033E10 File Offset: 0x00032010
		public CaretPosition MoveTo(VirtualSnapshotPoint bufferPosition, PositionAffinity caretAffinity, bool captureHorizontalPosition)
		{
			if (bufferPosition.Position.Snapshot != this.textView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			this.Affinity = caretAffinity;
			this.SetExplicitPosition(bufferPosition);
			if (captureHorizontalPosition)
			{
				this.preferredXCoordinate = this.Left;
			}
			this.SavePreferredYCoordinate();
			return this.Position;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00033E68 File Offset: 0x00032068
		public CaretPosition MoveToNextCaretPosition()
		{
			if (this.textView.Options.IsVirtualSpaceEnabled() || this.textView.Selection.Mode == TextSelectionMode.Box)
			{
				bool useVirtSpaces;
				if (this.currentPosition.VirtualSpaces > 0)
				{
					useVirtSpaces = true;
				}
				else
				{
					ITextSnapshotLine snapshotLine = this.currentPosition.Position.GetContainingLine();
					useVirtSpaces = (this.currentPosition.Position >= snapshotLine.End);
				}
				if (useVirtSpaces)
				{
					if (this.currentPosition.VirtualSpaces != 2147483647)
					{
						return this.MoveTo(new VirtualSnapshotPoint(this.currentPosition.Position, this.currentPosition.VirtualSpaces + 1));
					}
					return this.Position;
				}
			}
			if (this.currentPosition.Position.Position == this.currentPosition.Position.Snapshot.Length)
			{
				return this.Position;
			}
			return this.MoveTo(this.textView.GetTextViewLineContainingBufferPosition(this.currentPosition.Position).GetTextElementSpan(this.currentPosition.Position).End);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00033F8C File Offset: 0x0003218C
		public CaretPosition MoveToPreviousCaretPosition()
		{
			if (this.currentPosition.VirtualSpaces > 0 && (this.textView.Options.IsVirtualSpaceEnabled() || this.textView.Selection.Mode == TextSelectionMode.Box))
			{
				return this.MoveTo(new VirtualSnapshotPoint(this.currentPosition.Position, this.currentPosition.VirtualSpaces - 1));
			}
			if (this.currentPosition.Position.Position == 0)
			{
				return this.Position;
			}
			IWpfTextViewLine currentLine = this.textView.GetTextViewLineContainingBufferPosition(this.currentPosition.Position);
			SnapshotPoint newPos = currentLine.GetTextElementSpan(this.currentPosition.Position).Start;
			if (this.currentPosition.VirtualSpaces == 0 && newPos.Position != 0)
			{
				newPos -= 1;
				IWpfTextViewLine line = this.textView.GetTextViewLineContainingBufferPosition(newPos);
				if (line.IsLastTextViewLineForSnapshotLine && newPos > line.End)
				{
					newPos = line.End;
				}
				newPos = line.GetTextElementSpan(newPos).Start;
			}
			if ((this.textView.Options.IsVirtualSpaceEnabled() || this.textView.Selection.Mode == TextSelectionMode.Box) && this.textView.GetTextViewLineContainingBufferPosition(newPos).ExtentIncludingLineBreak != currentLine.ExtentIncludingLineBreak)
			{
				newPos = currentLine.Start;
			}
			return this.MoveTo(newPos);
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000340EC File Offset: 0x000322EC
		private double PreferredYCoordinate
		{
			get
			{
				return Math.Min(this.__preferredYCoordinate, this.textView.ViewportHeight) + this.textView.ViewportTop;
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00034110 File Offset: 0x00032310
		private ITextViewLine GetVisibleCaretLine()
		{
			if (this.textView.TextViewLines == null)
			{
				return null;
			}
			ITextViewLine line = this.ContainingTextViewLine;
			if (line.IsVisible())
			{
				return line;
			}
			IWpfTextViewLine firstVisLine = this.textView.TextViewLines.FirstVisibleLine;
			if (line.Start.TranslateTo(this.textView.TextSnapshot, PointTrackingMode.Negative) <= firstVisLine.Start.TranslateTo(this.textView.TextSnapshot, PointTrackingMode.Negative))
			{
				return this.textView.TextViewLines.FirstOrDefault((ITextViewLine a) => a.IsVisible());
			}
			return this.textView.TextViewLines.LastOrDefault((ITextViewLine a) => a.IsVisible());
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x000341F0 File Offset: 0x000323F0
		private void SavePreferredYCoordinate()
		{
			ITextViewLine line = this.GetVisibleCaretLine();
			if (line != null)
			{
				this.__preferredYCoordinate = (line.Top + line.Bottom) / 2.0 - this.textView.ViewportTop;
				return;
			}
			this.__preferredYCoordinate = 0.0;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00034240 File Offset: 0x00032440
		public CaretPosition MoveToPreferredCoordinates()
		{
			ITextViewLine textLine = this.textView.TextViewLines.GetTextViewLineContainingYCoordinate(this.PreferredYCoordinate);
			if (textLine == null || !textLine.IsVisible())
			{
				textLine = ((this.PreferredYCoordinate <= this.textView.ViewportTop) ? this.textView.TextViewLines.FirstVisibleLine : this.textView.TextViewLines.LastVisibleLine);
			}
			return this.MoveTo(textLine, this.preferredXCoordinate, false, false, true);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000342B8 File Offset: 0x000324B8
		private ITextViewLine GetLine(SnapshotPoint bufferPosition, PositionAffinity affinity)
		{
			bufferPosition = bufferPosition.TranslateTo(this.textView.TextSnapshot, TextCaret.GetPointTrackingMode(affinity));
			IWpfTextViewLine line = this.textView.GetTextViewLineContainingBufferPosition(bufferPosition);
			if (line == null)
			{
				return null;
			}
			if (affinity == PositionAffinity.Successor)
			{
				return line;
			}
			if (line.Start.Position == 0 || line.Start != bufferPosition)
			{
				return line;
			}
			if (bufferPosition.GetContainingLine().Start == bufferPosition)
			{
				return line;
			}
			return this.textView.GetTextViewLineContainingBufferPosition(bufferPosition - 1);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0003433F File Offset: 0x0003253F
		private static PointTrackingMode GetPointTrackingMode(PositionAffinity affinity)
		{
			if (affinity != PositionAffinity.Predecessor)
			{
				return PointTrackingMode.Positive;
			}
			return PointTrackingMode.Negative;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00034348 File Offset: 0x00032548
		public void Dispose()
		{
			this.StopIME(true);
			this.textView.TextBuffer.ChangedHighPriority -= this.TextBuffer_ChangedHighPriority;
			this.textView.TextBuffer.ContentTypeChanged -= this.TextBuffer_ContentTypeChanged;
			this.textView.Options.OptionChanged -= this.Options_OptionChanged;
			this.textView.VisualElement.GotKeyboardFocus -= this.VisualElement_GotKeyboardFocus;
			this.textView.VisualElement.LostKeyboardFocus -= this.VisualElement_LostKeyboardFocus;
			this.textView.LayoutChanged -= this.TextView_LayoutChanged;
			this.textCaretLayer.Dispose();
		}

		// Token: 0x040003C5 RID: 965
		private VirtualSnapshotPoint currentPosition;

		// Token: 0x040003C6 RID: 966
		private readonly IWpfTextView textView;

		// Token: 0x040003C7 RID: 967
		private readonly ISmartIndentationService smartIndentationService;

		// Token: 0x040003C8 RID: 968
		private readonly TextCaretLayer textCaretLayer;

		// Token: 0x040003C9 RID: 969
		private readonly TextCaret.ImeState imeState;

		// Token: 0x040003CA RID: 970
		private double preferredXCoordinate;

		// Token: 0x040003CB RID: 971
		private double __preferredYCoordinate;

		// Token: 0x02000808 RID: 2056
		private static class TfThreadMgrHelper
		{
			// Token: 0x06003CA3 RID: 15523
			[DllImport("msctf")]
			private static extern int TF_CreateThreadMgr(out TextCaret.TfThreadMgrHelper.ITfThreadMgr pptim);

			// Token: 0x06003CA4 RID: 15524 RVA: 0x000E9E45 File Offset: 0x000E8045
			public static void SetFocus()
			{
				if (!TextCaret.TfThreadMgrHelper.initd)
				{
					TextCaret.TfThreadMgrHelper.initd = true;
					TextCaret.TfThreadMgrHelper.TF_CreateThreadMgr(out TextCaret.TfThreadMgrHelper.tfThreadMgr);
				}
				TextCaret.TfThreadMgrHelper.ITfThreadMgr tfThreadMgr = TextCaret.TfThreadMgrHelper.tfThreadMgr;
				if (tfThreadMgr == null)
				{
					return;
				}
				tfThreadMgr.SetFocus(IntPtr.Zero);
			}

			// Token: 0x0400191C RID: 6428
			private static bool initd;

			// Token: 0x0400191D RID: 6429
			private static TextCaret.TfThreadMgrHelper.ITfThreadMgr tfThreadMgr;

			// Token: 0x02000C73 RID: 3187
			[Guid("AA80E801-2021-11D2-93E0-0060B067B86E")]
			[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
			[ComImport]
			private interface ITfThreadMgr
			{
				// Token: 0x06004CE0 RID: 19680
				void _VtblGap0_5();

				// Token: 0x06004CE1 RID: 19681
				[PreserveSig]
				int SetFocus(IntPtr pdimFocus);
			}
		}

		// Token: 0x02000809 RID: 2057
		private sealed class ImeState
		{
			// Token: 0x06003CA5 RID: 15525
			[DllImport("imm32")]
			public static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hWnd);

			// Token: 0x06003CA6 RID: 15526
			[DllImport("imm32")]
			public static extern IntPtr ImmGetContext(IntPtr hWnd);

			// Token: 0x06003CA7 RID: 15527
			[DllImport("imm32")]
			public static extern IntPtr ImmAssociateContext(IntPtr hWnd, IntPtr hIMC);

			// Token: 0x06003CA8 RID: 15528
			[DllImport("imm32")]
			public static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

			// Token: 0x06003CA9 RID: 15529
			[DllImport("imm32")]
			public static extern bool ImmNotifyIME(IntPtr hIMC, uint dwAction, uint dwIndex, uint dwValue);

			// Token: 0x06003CAA RID: 15530
			[DllImport("imm32")]
			public static extern bool ImmSetCompositionWindow(IntPtr hIMC, ref TextCaret.ImeState.COMPOSITIONFORM lpCompForm);

			// Token: 0x06003CAB RID: 15531 RVA: 0x000E9E74 File Offset: 0x000E8074
			public void Clear()
			{
				this.HwndSource = null;
				this.Context = IntPtr.Zero;
				this.HWND = IntPtr.Zero;
				this.OldContext = IntPtr.Zero;
				this.CompositionStarted = false;
			}

			// Token: 0x0400191E RID: 6430
			public HwndSource HwndSource;

			// Token: 0x0400191F RID: 6431
			public IntPtr Context;

			// Token: 0x04001920 RID: 6432
			public IntPtr HWND;

			// Token: 0x04001921 RID: 6433
			public IntPtr OldContext;

			// Token: 0x04001922 RID: 6434
			public bool CompositionStarted;

			// Token: 0x02000C74 RID: 3188
			public struct COMPOSITIONFORM
			{
				// Token: 0x0400241C RID: 9244
				public int dwStyle;

				// Token: 0x0400241D RID: 9245
				public TextCaret.ImeState.POINT ptCurrentPos;

				// Token: 0x0400241E RID: 9246
				public TextCaret.ImeState.RECT rcArea;
			}

			// Token: 0x02000C75 RID: 3189
			[StructLayout(LayoutKind.Sequential)]
			public class POINT
			{
				// Token: 0x06004CE2 RID: 19682 RVA: 0x00114BE7 File Offset: 0x00112DE7
				public POINT(int x, int y)
				{
					this.x = x;
					this.y = y;
				}

				// Token: 0x0400241F RID: 9247
				public int x;

				// Token: 0x04002420 RID: 9248
				public int y;
			}

			// Token: 0x02000C76 RID: 3190
			public struct RECT
			{
				// Token: 0x06004CE3 RID: 19683 RVA: 0x00114BFD File Offset: 0x00112DFD
				public RECT(int left, int top, int right, int bottom)
				{
					this.left = left;
					this.top = top;
					this.right = right;
					this.bottom = bottom;
				}

				// Token: 0x04002421 RID: 9249
				public int left;

				// Token: 0x04002422 RID: 9250
				public int top;

				// Token: 0x04002423 RID: 9251
				public int right;

				// Token: 0x04002424 RID: 9252
				public int bottom;
			}
		}
	}
}
