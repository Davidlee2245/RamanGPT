using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000186 RID: 390
	internal sealed class ZoomControlMargin : ZoomControl, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0003CA20 File Offset: 0x0003AC20
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsZoomControlEnabled() && this.wpfTextViewHost.TextView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0003CA50 File Offset: 0x0003AC50
		public double MarginSize
		{
			get
			{
				return base.ActualHeight;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0003CA58 File Offset: 0x0003AC58
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0003CA5C File Offset: 0x0003AC5C
		public ZoomControlMargin(IWpfTextViewHost wpfTextViewHost, IEditorOperations editorOperations)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
			if (editorOperations == null)
			{
				throw new ArgumentNullException("editorOperations");
			}
			this.editorOperations = editorOperations;
			base.IsVisibleChanged += this.ZoomControlMargin_IsVisibleChanged;
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			base.SetResourceReference(FrameworkElement.StyleProperty, typeof(ComboBox));
			base.SetResourceReference(ItemsControl.ItemContainerStyleProperty, typeof(ComboBoxItem));
			base.MinHeight = 0.0;
			base.Margin = new Thickness(0.0);
			base.Width = 60.0;
			this.UpdateVisibility();
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0003CB2B File Offset: 0x0003AD2B
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0003CB3F File Offset: 0x0003AD3F
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("ZoomControl", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0003CB58 File Offset: 0x0003AD58
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/ZoomControl" || e.OptionId == "TextViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
				return;
			}
			if (this.Enabled && e.OptionId == "TextView/ZoomLevel")
			{
				this.UpdateTextWithZoomLevel();
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0003CBB0 File Offset: 0x0003ADB0
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x0003CBC4 File Offset: 0x0003ADC4
		private double TextViewZoomLevel
		{
			get
			{
				return this.wpfTextViewHost.TextView.ZoomLevel;
			}
			set
			{
				if (this.wpfTextViewHost.TextView.Options.IsOptionDefined<double>(DefaultWpfViewOptions.ZoomLevelId, true))
				{
					this.wpfTextViewHost.TextView.Options.SetOptionValue<double>(DefaultWpfViewOptions.ZoomLevelId, value);
					return;
				}
				this.editorOperations.ZoomTo(value);
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0003CC16 File Offset: 0x0003AE16
		protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
			base.OnGotKeyboardFocus(e);
			this.originalZoomLevel = new double?(this.TextViewZoomLevel);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0003CC30 File Offset: 0x0003AE30
		protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
		{
			base.OnLostKeyboardFocus(e);
			this.originalZoomLevel = null;
			this.UpdateTextWithZoomLevel();
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0003CC4C File Offset: 0x0003AE4C
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (this.Enabled)
			{
				if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Return)
				{
					this.TryUpdateZoomLevel();
					this.wpfTextViewHost.TextView.VisualElement.Focus();
					e.Handled = true;
					return;
				}
				if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Escape)
				{
					double? num = this.originalZoomLevel;
					if (num != null)
					{
						this.TextViewZoomLevel = this.originalZoomLevel.Value;
					}
					this.UpdateTextWithZoomLevel();
					this.wpfTextViewHost.TextView.VisualElement.Focus();
					e.Handled = true;
					return;
				}
			}
			base.OnKeyDown(e);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0003CCF6 File Offset: 0x0003AEF6
		protected override void OnSelectionChanged(SelectionChangedEventArgs e)
		{
			base.OnSelectionChanged(e);
			this.TryUpdateZoomLevel();
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0003CD08 File Offset: 0x0003AF08
		private void ZoomControlMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.originalZoomLevel = null;
				this.RegisterEvents();
				this.UpdateTextWithZoomLevel();
				if (this.horizontalScrollBarMargin == null)
				{
					this.horizontalScrollBarMargin = this.wpfTextViewHost.GetTextViewMargin("HorizontalScrollBar");
					if (this.horizontalScrollBarMargin != null)
					{
						this.horizontalScrollBarMargin.VisualElement.SizeChanged += this.VisualElement_SizeChanged;
					}
				}
				if (this.horizontalScrollBarMargin != null)
				{
					base.Height = this.horizontalScrollBarMargin.VisualElement.Height;
					return;
				}
			}
			else
			{
				this.UnregisterEvents();
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0003CD9C File Offset: 0x0003AF9C
		private void VisualElement_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			base.Height = e.NewSize.Height;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0003CDBD File Offset: 0x0003AFBD
		private void TextView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			this.UpdateTextWithZoomLevel();
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0003CDC8 File Offset: 0x0003AFC8
		private void UpdateTextWithZoomLevel()
		{
			string s = ZoomControlMargin.zoomLevelConverter.Convert(this.TextViewZoomLevel, typeof(string), null, CultureInfo.CurrentUICulture) as string;
			base.Text = (s ?? this.TextViewZoomLevel.ToString("F0"));
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0003CE20 File Offset: 0x0003B020
		private bool TryUpdateZoomLevel()
		{
			double? newValue = ZoomControlMargin.zoomLevelConverter.ConvertBack(base.Text, typeof(double), null, CultureInfo.CurrentUICulture) as double?;
			if (newValue == null || newValue.Value < 20.0 || newValue.Value > 400.0)
			{
				return false;
			}
			this.TextViewZoomLevel = newValue.Value;
			return true;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0003CE95 File Offset: 0x0003B095
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.wpfTextViewHost.TextView.ZoomLevelChanged += this.TextView_ZoomLevelChanged;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0003CED1 File Offset: 0x0003B0D1
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfTextViewHost.TextView.ZoomLevelChanged -= this.TextView_ZoomLevelChanged;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0003CEF8 File Offset: 0x0003B0F8
		public void Dispose()
		{
			base.IsVisibleChanged -= this.ZoomControlMargin_IsVisibleChanged;
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			if (this.horizontalScrollBarMargin != null)
			{
				this.horizontalScrollBarMargin.VisualElement.SizeChanged -= this.VisualElement_SizeChanged;
			}
			this.UnregisterEvents();
		}

		// Token: 0x0400049D RID: 1181
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x0400049E RID: 1182
		private readonly IEditorOperations editorOperations;

		// Token: 0x0400049F RID: 1183
		private double? originalZoomLevel;

		// Token: 0x040004A0 RID: 1184
		private static readonly ZoomLevelConverter zoomLevelConverter = new ZoomLevelConverter();

		// Token: 0x040004A1 RID: 1185
		private IWpfTextViewMargin horizontalScrollBarMargin;

		// Token: 0x040004A2 RID: 1186
		private bool hasRegisteredEvents;
	}
}
