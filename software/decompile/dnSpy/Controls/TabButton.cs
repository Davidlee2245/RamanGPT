using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace dnSpy.Controls
{
	// Token: 0x020006C7 RID: 1735
	internal class TabButton : ButtonBase
	{
		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003476 RID: 13430 RVA: 0x000D2347 File Offset: 0x000D0547
		// (set) Token: 0x06003477 RID: 13431 RVA: 0x000D2359 File Offset: 0x000D0559
		public Brush GlyphForeground
		{
			get
			{
				return (Brush)base.GetValue(TabButton.GlyphForegroundProperty);
			}
			set
			{
				base.SetValue(TabButton.GlyphForegroundProperty, value);
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x000D2367 File Offset: 0x000D0567
		// (set) Token: 0x06003479 RID: 13433 RVA: 0x000D2379 File Offset: 0x000D0579
		public Brush HoverBackground
		{
			get
			{
				return (Brush)base.GetValue(TabButton.HoverBackgroundProperty);
			}
			set
			{
				base.SetValue(TabButton.HoverBackgroundProperty, value);
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x000D2387 File Offset: 0x000D0587
		// (set) Token: 0x0600347B RID: 13435 RVA: 0x000D2399 File Offset: 0x000D0599
		public Brush HoverBorderBrush
		{
			get
			{
				return (Brush)base.GetValue(TabButton.HoverBorderBrushProperty);
			}
			set
			{
				base.SetValue(TabButton.HoverBorderBrushProperty, value);
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x000D23A7 File Offset: 0x000D05A7
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x000D23B9 File Offset: 0x000D05B9
		public Brush HoverForeground
		{
			get
			{
				return (Brush)base.GetValue(TabButton.HoverForegroundProperty);
			}
			set
			{
				base.SetValue(TabButton.HoverForegroundProperty, value);
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x000D23C7 File Offset: 0x000D05C7
		// (set) Token: 0x0600347F RID: 13439 RVA: 0x000D23D9 File Offset: 0x000D05D9
		public Brush PressedBackground
		{
			get
			{
				return (Brush)base.GetValue(TabButton.PressedBackgroundProperty);
			}
			set
			{
				base.SetValue(TabButton.PressedBackgroundProperty, value);
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x000D23E7 File Offset: 0x000D05E7
		// (set) Token: 0x06003481 RID: 13441 RVA: 0x000D23F9 File Offset: 0x000D05F9
		public Brush PressedBorderBrush
		{
			get
			{
				return (Brush)base.GetValue(TabButton.PressedBorderBrushProperty);
			}
			set
			{
				base.SetValue(TabButton.PressedBorderBrushProperty, value);
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x000D2407 File Offset: 0x000D0607
		// (set) Token: 0x06003483 RID: 13443 RVA: 0x000D2419 File Offset: 0x000D0619
		public Brush PressedForeground
		{
			get
			{
				return (Brush)base.GetValue(TabButton.PressedForegroundProperty);
			}
			set
			{
				base.SetValue(TabButton.PressedForegroundProperty, value);
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x000D2427 File Offset: 0x000D0627
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x000D2439 File Offset: 0x000D0639
		public Thickness HoverBorderThickness
		{
			get
			{
				return (Thickness)base.GetValue(TabButton.HoverBorderThicknessProperty);
			}
			set
			{
				base.SetValue(TabButton.HoverBorderThicknessProperty, value);
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x000D244C File Offset: 0x000D064C
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x000D245E File Offset: 0x000D065E
		public Thickness PressedBorderThickness
		{
			get
			{
				return (Thickness)base.GetValue(TabButton.PressedBorderThicknessProperty);
			}
			set
			{
				base.SetValue(TabButton.PressedBorderThicknessProperty, value);
			}
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x000D2474 File Offset: 0x000D0674
		static TabButton()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TabButton), new FrameworkPropertyMetadata(typeof(TabButton)));
		}

		// Token: 0x04001461 RID: 5217
		public static readonly DependencyProperty GlyphForegroundProperty = DependencyProperty.Register("GlyphForeground", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001462 RID: 5218
		public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register("HoverBackground", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001463 RID: 5219
		public static readonly DependencyProperty HoverBorderBrushProperty = DependencyProperty.Register("HoverBorderBrush", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001464 RID: 5220
		public static readonly DependencyProperty HoverForegroundProperty = DependencyProperty.Register("HoverForeground", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001465 RID: 5221
		public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001466 RID: 5222
		public static readonly DependencyProperty PressedBorderBrushProperty = DependencyProperty.Register("PressedBorderBrush", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001467 RID: 5223
		public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register("PressedForeground", typeof(Brush), typeof(TabButton), new FrameworkPropertyMetadata(null));

		// Token: 0x04001468 RID: 5224
		public static readonly DependencyProperty HoverBorderThicknessProperty = DependencyProperty.Register("HoverBorderThickness", typeof(Thickness), typeof(TabButton), new FrameworkPropertyMetadata(default(Thickness)));

		// Token: 0x04001469 RID: 5225
		public static readonly DependencyProperty PressedBorderThicknessProperty = DependencyProperty.Register("PressedBorderThickness", typeof(Thickness), typeof(TabButton), new FrameworkPropertyMetadata(default(Thickness)));
	}
}
