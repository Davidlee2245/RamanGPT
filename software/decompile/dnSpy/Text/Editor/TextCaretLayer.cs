using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000156 RID: 342
	internal sealed class TextCaretLayer : UIElement
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0003440A File Offset: 0x0003260A
		public double Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00034412 File Offset: 0x00032612
		public double Right
		{
			get
			{
				return this.Left + this.Width;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00034421 File Offset: 0x00032621
		public double Bottom
		{
			get
			{
				return this.Top + this.Height;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00034430 File Offset: 0x00032630
		public double Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00034438 File Offset: 0x00032638
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00034440 File Offset: 0x00032640
		public bool OverwriteMode
		{
			get
			{
				return this.overwriteMode;
			}
			set
			{
				if (this.overwriteMode != value)
				{
					this.overwriteMode = value;
					this.UpdateCaretProperties();
				}
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00034458 File Offset: 0x00032658
		public double Top
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.top;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0003446E File Offset: 0x0003266E
		public double Height
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.height;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00034484 File Offset: 0x00032684
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x0003448C File Offset: 0x0003268C
		public bool IsHidden
		{
			get
			{
				return this.isHidden;
			}
			set
			{
				if (this.isHidden == value)
				{
					return;
				}
				this.isHidden = value;
				if (this.isHidden)
				{
					this.RemoveAdornment();
					return;
				}
				this.AddAdornment();
				this.UpdateCaretProperties();
			}
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x000344BC File Offset: 0x000326BC
		public TextCaretLayer(TextCaret textCaret, IAdornmentLayer layer, IClassificationFormatMap classificationFormatMap)
		{
			if (textCaret == null)
			{
				throw new ArgumentNullException("textCaret");
			}
			this.textCaret = textCaret;
			if (layer == null)
			{
				throw new ArgumentNullException("layer");
			}
			this.layer = layer;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			this.caretGeometry = new TextCaretLayer.CaretGeometry();
			layer.TextView.LayoutChanged += this.TextView_LayoutChanged;
			layer.TextView.Selection.SelectionChanged += this.Selection_SelectionChanged;
			layer.TextView.VisualElement.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_GotKeyboardFocus), true);
			layer.TextView.VisualElement.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_LostKeyboardFocus), true);
			layer.TextView.VisualElement.IsVisibleChanged += this.VisualElement_IsVisibleChanged;
			classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.AddAdornment();
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000345C7 File Offset: 0x000327C7
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.caretBrush = null;
			this.overwriteCaretBrush = null;
			base.InvalidateVisual();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000345DD File Offset: 0x000327DD
		private void VisualElement_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (!this.layer.TextView.VisualElement.IsVisible)
			{
				this.StopTimer();
				return;
			}
			this.UpdateCaretProperties();
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00034603 File Offset: 0x00032803
		private void VisualElement_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			if (!this.IsHidden)
			{
				this.UpdateCaretProperties();
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00034613 File Offset: 0x00032813
		private void VisualElement_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.layer.Opacity = 0.0;
			this.StopTimer();
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0003462F File Offset: 0x0003282F
		private void RemoveAdornment()
		{
			this.layer.RemoveAllAdornments();
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0003463C File Offset: 0x0003283C
		private void AddAdornment()
		{
			this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this, null);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00034664 File Offset: 0x00032864
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			if (!new TextCaretLayer.SelectionState(this.layer.TextView.Selection).Equals(this.oldSelectionState))
			{
				this.layer.TextView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(this.UpdateCaretProperties));
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000346BF File Offset: 0x000328BF
		internal void CaretPositionChanged()
		{
			this.UpdateCaretProperties();
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000346C7 File Offset: 0x000328C7
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.UpdateCaretProperties();
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000346CF File Offset: 0x000328CF
		public void SetImeStarted(bool started)
		{
			if (this.imeStarted == started)
			{
				return;
			}
			this.imeStarted = started;
			this.UpdateCaretProperties(true);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000346E9 File Offset: 0x000328E9
		private void UpdateCaretProperties()
		{
			this.UpdateCaretProperties(false);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000346F4 File Offset: 0x000328F4
		private void UpdateCaretProperties(bool forceInvalidateVisual)
		{
			if (this.inUpdateCaretPropertiesCore)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
				{
					this.UpdateCaretProperties(forceInvalidateVisual);
				}));
				return;
			}
			this.inUpdateCaretPropertiesCore = true;
			try
			{
				this.UpdateCaretPropertiesCore(forceInvalidateVisual);
			}
			finally
			{
				this.inUpdateCaretPropertiesCore = false;
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00034768 File Offset: 0x00032968
		private void UpdateCaretPropertiesCore(bool forceInvalidateVisual)
		{
			if (this.layer.TextView.IsClosed)
			{
				return;
			}
			this.StopTimer();
			ITextViewLine line = this.textCaret.ContainingTextViewLine;
			this.oldSelectionState = new TextCaretLayer.SelectionState(this.layer.TextView.Selection);
			bool oldDrawCaretShape = this.drawCaretShape;
			this.drawCaretShape = (line.VisibilityState > VisibilityState.Unattached);
			bool drawOverwriteMode = this.OverwriteMode && this.textCaret.CurrentPosition.Position < line.End && this.layer.TextView.Selection.IsEmpty;
			VirtualSnapshotPoint vpos = this.textCaret.CurrentPosition;
			if (drawOverwriteMode)
			{
				TextBounds textBounds = line.GetExtendedCharacterBounds(vpos);
				this.left = textBounds.Left;
				this.width = textBounds.Width;
			}
			else
			{
				if (vpos.Position != line.Start && !vpos.IsInVirtualSpace)
				{
					this.left = line.GetExtendedCharacterBounds(vpos.Position - 1).Trailing;
				}
				else
				{
					this.left = line.GetExtendedCharacterBounds(vpos).Leading;
				}
				this.width = SystemParameters.CaretWidth;
			}
			this.height = line.TextHeight;
			if (this.drawCaretShape)
			{
				if (!this.imeStarted && this.layer.TextView.VisualElement.IsKeyboardFocused && this.layer.TextView.VisualElement.IsVisible)
				{
					this.StartTimer();
				}
				this.top = line.TextTop;
				Canvas.SetLeft(this, this.left);
				Canvas.SetTop(this, this.top);
			}
			else
			{
				this.layer.Opacity = 0.0;
				this.top = double.NaN;
			}
			if (this.caretGeometry.SetProperties(this.width, this.height, drawOverwriteMode) | (forceInvalidateVisual || oldDrawCaretShape != this.drawCaretShape))
			{
				base.InvalidateVisual();
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0003496F File Offset: 0x00032B6F
		private void StopTimer()
		{
			DispatcherTimer dispatcherTimer = this.dispatcherTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.dispatcherTimer = null;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0003498C File Offset: 0x00032B8C
		private void StartTimer()
		{
			if (this.dispatcherTimer != null)
			{
				throw new InvalidOperationException();
			}
			this.layer.Opacity = 1.0;
			int blinkTimeMs = SystemTextCaret.BlinkTimeMilliSeconds;
			if (blinkTimeMs > 0)
			{
				this.dispatcherTimer = new DispatcherTimer(TimeSpan.FromMilliseconds((double)blinkTimeMs), DispatcherPriority.Background, new EventHandler(this.OnToggleBlink), this.layer.TextView.VisualElement.Dispatcher);
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000349F9 File Offset: 0x00032BF9
		private void OnToggleBlink(object sender, EventArgs e)
		{
			this.layer.Opacity = (double)((this.layer.Opacity == 0.0) ? 1 : 0);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00034A24 File Offset: 0x00032C24
		protected override void OnRender(DrawingContext drawingContext)
		{
			base.OnRender(drawingContext);
			if (this.caretBrush == null)
			{
				this.caretBrush = this.classificationFormatMap.DefaultTextProperties.ForegroundBrush;
				if (this.classificationFormatMap.DefaultTextProperties.ForegroundBrushEmpty)
				{
					this.caretBrush = Brushes.Black;
				}
				this.caretBrush = this.caretBrush.Clone();
				this.overwriteCaretBrush = this.caretBrush.Clone();
				this.overwriteCaretBrush.Opacity = 0.5;
				if (this.caretBrush.CanFreeze)
				{
					this.caretBrush.Freeze();
				}
				if (this.overwriteCaretBrush.CanFreeze)
				{
					this.overwriteCaretBrush.Freeze();
				}
			}
			drawingContext.DrawGeometry(this.caretGeometry.IsOverwriteMode ? this.overwriteCaretBrush : this.caretBrush, null, this.caretGeometry.Geometry);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00034B0C File Offset: 0x00032D0C
		public void Dispose()
		{
			this.StopTimer();
			this.layer.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.layer.TextView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.layer.TextView.VisualElement.GotKeyboardFocus -= this.VisualElement_GotKeyboardFocus;
			this.layer.TextView.VisualElement.LostKeyboardFocus -= this.VisualElement_LostKeyboardFocus;
			this.layer.TextView.VisualElement.IsVisibleChanged -= this.VisualElement_IsVisibleChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
		}

		// Token: 0x040003CC RID: 972
		private double left;

		// Token: 0x040003CD RID: 973
		private double top;

		// Token: 0x040003CE RID: 974
		private double width;

		// Token: 0x040003CF RID: 975
		private double height;

		// Token: 0x040003D0 RID: 976
		private bool drawCaretShape;

		// Token: 0x040003D1 RID: 977
		private bool overwriteMode;

		// Token: 0x040003D2 RID: 978
		private DispatcherTimer dispatcherTimer;

		// Token: 0x040003D3 RID: 979
		private readonly TextCaretLayer.CaretGeometry caretGeometry;

		// Token: 0x040003D4 RID: 980
		private Brush caretBrush;

		// Token: 0x040003D5 RID: 981
		private Brush overwriteCaretBrush;

		// Token: 0x040003D6 RID: 982
		private bool isHidden;

		// Token: 0x040003D7 RID: 983
		private readonly TextCaret textCaret;

		// Token: 0x040003D8 RID: 984
		private readonly IAdornmentLayer layer;

		// Token: 0x040003D9 RID: 985
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040003DA RID: 986
		private TextCaretLayer.SelectionState oldSelectionState;

		// Token: 0x040003DB RID: 987
		private bool imeStarted;

		// Token: 0x040003DC RID: 988
		private bool inUpdateCaretPropertiesCore;

		// Token: 0x0200080B RID: 2059
		private readonly struct SelectionState
		{
			// Token: 0x06003CB1 RID: 15537 RVA: 0x000E9ED1 File Offset: 0x000E80D1
			public SelectionState(ITextSelection selection)
			{
				this.state = (byte)((selection.IsEmpty ? 1 : 0) | ((selection.Mode == TextSelectionMode.Box) ? 2 : 0));
			}

			// Token: 0x06003CB2 RID: 15538 RVA: 0x000E9EF4 File Offset: 0x000E80F4
			public bool Equals(TextCaretLayer.SelectionState other)
			{
				return this.state == other.state;
			}

			// Token: 0x04001926 RID: 6438
			private readonly byte state;
		}

		// Token: 0x0200080C RID: 2060
		private sealed class CaretGeometry
		{
			// Token: 0x17001085 RID: 4229
			// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x000E9F04 File Offset: 0x000E8104
			// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x000E9F0C File Offset: 0x000E810C
			public bool IsOverwriteMode { get; private set; }

			// Token: 0x17001086 RID: 4230
			// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x000E9F18 File Offset: 0x000E8118
			public Geometry Geometry
			{
				get
				{
					if (this.geometry == null)
					{
						RectangleGeometry geo = new RectangleGeometry(new Rect(0.0, 0.0, this.width, this.height));
						geo.Freeze();
						this.geometry = geo;
					}
					return this.geometry;
				}
			}

			// Token: 0x06003CB6 RID: 15542 RVA: 0x000E9F69 File Offset: 0x000E8169
			public CaretGeometry()
			{
				this.width = double.NaN;
				this.height = double.NaN;
				this.IsOverwriteMode = false;
			}

			// Token: 0x06003CB7 RID: 15543 RVA: 0x000E9F98 File Offset: 0x000E8198
			public bool SetProperties(double width, double height, bool overwriteMode)
			{
				bool sameWidthHeight = this.width == width && this.height == height;
				if (sameWidthHeight && this.IsOverwriteMode == overwriteMode)
				{
					return false;
				}
				if (!sameWidthHeight)
				{
					this.geometry = null;
				}
				this.width = width;
				this.height = height;
				this.IsOverwriteMode = overwriteMode;
				return true;
			}

			// Token: 0x04001928 RID: 6440
			private Geometry geometry;

			// Token: 0x04001929 RID: 6441
			private double width;

			// Token: 0x0400192A RID: 6442
			private double height;
		}
	}
}
