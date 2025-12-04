using System;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000295 RID: 661
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class TextEffect : Animatable
	{
		// Token: 0x06001CEA RID: 7402 RVA: 0x000DE524 File Offset: 0x000DCB24
		public TextEffect(Transform transform, Brush foreground, Geometry clip, int positionStart, int positionCount)
		{
			if (positionCount < 0)
			{
				throw new ArgumentOutOfRangeException("positionCount", SR.Get("ParameterCannotBeNegative"));
			}
			this.Transform = transform;
			this.Foreground = foreground;
			this.Clip = clip;
			this.PositionStart = positionStart;
			this.PositionCount = positionCount;
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public TextEffect()
		{
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x000DE576 File Offset: 0x000DCB76
		private static bool OnPositionStartChanging(int value)
		{
			return value >= 0;
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000DE576 File Offset: 0x000DCB76
		private static bool OnPositionCountChanging(int value)
		{
			return value >= 0;
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000DE57F File Offset: 0x000DCB7F
		public new TextEffect Clone()
		{
			return (TextEffect)base.Clone();
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000DE58C File Offset: 0x000DCB8C
		public new TextEffect CloneCurrentValue()
		{
			return (TextEffect)base.CloneCurrentValue();
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000DE599 File Offset: 0x000DCB99
		private static bool ValidatePositionStartValue(object value)
		{
			return TextEffect.OnPositionStartChanging((int)value);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000DE5AB File Offset: 0x000DCBAB
		private static bool ValidatePositionCountValue(object value)
		{
			return TextEffect.OnPositionCountChanging((int)value);
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x000DE5BD File Offset: 0x000DCBBD
		// (set) Token: 0x06001CF3 RID: 7411 RVA: 0x000DE5CF File Offset: 0x000DCBCF
		public Transform Transform
		{
			get
			{
				return (Transform)base.GetValue(TextEffect.TransformProperty);
			}
			set
			{
				base.SetValueInternal(TextEffect.TransformProperty, value);
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x000DE5DD File Offset: 0x000DCBDD
		// (set) Token: 0x06001CF5 RID: 7413 RVA: 0x000DE5EF File Offset: 0x000DCBEF
		public Geometry Clip
		{
			get
			{
				return (Geometry)base.GetValue(TextEffect.ClipProperty);
			}
			set
			{
				base.SetValueInternal(TextEffect.ClipProperty, value);
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x000DE5FD File Offset: 0x000DCBFD
		// (set) Token: 0x06001CF7 RID: 7415 RVA: 0x000DE60F File Offset: 0x000DCC0F
		public Brush Foreground
		{
			get
			{
				return (Brush)base.GetValue(TextEffect.ForegroundProperty);
			}
			set
			{
				base.SetValueInternal(TextEffect.ForegroundProperty, value);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x000DE61D File Offset: 0x000DCC1D
		// (set) Token: 0x06001CF9 RID: 7417 RVA: 0x000DE62F File Offset: 0x000DCC2F
		public int PositionStart
		{
			get
			{
				return (int)base.GetValue(TextEffect.PositionStartProperty);
			}
			set
			{
				base.SetValueInternal(TextEffect.PositionStartProperty, value);
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x000DE642 File Offset: 0x000DCC42
		// (set) Token: 0x06001CFB RID: 7419 RVA: 0x000DE654 File Offset: 0x000DCC54
		public int PositionCount
		{
			get
			{
				return (int)base.GetValue(TextEffect.PositionCountProperty);
			}
			set
			{
				base.SetValueInternal(TextEffect.PositionCountProperty, value);
			}
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x000DE667 File Offset: 0x000DCC67
		protected override Freezable CreateInstanceCore()
		{
			return new TextEffect();
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x000DE670 File Offset: 0x000DCC70
		static TextEffect()
		{
			Type typeFromHandle = typeof(TextEffect);
			TextEffect.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform), typeFromHandle, null, null, null, false, null);
			TextEffect.ClipProperty = Animatable.RegisterProperty("Clip", typeof(Geometry), typeFromHandle, null, null, null, false, null);
			TextEffect.ForegroundProperty = Animatable.RegisterProperty("Foreground", typeof(Brush), typeFromHandle, null, null, null, false, null);
			TextEffect.PositionStartProperty = Animatable.RegisterProperty("PositionStart", typeof(int), typeFromHandle, 0, null, new ValidateValueCallback(TextEffect.ValidatePositionStartValue), false, null);
			TextEffect.PositionCountProperty = Animatable.RegisterProperty("PositionCount", typeof(int), typeFromHandle, 0, null, new ValidateValueCallback(TextEffect.ValidatePositionCountValue), false, null);
		}

		// Token: 0x04001364 RID: 4964
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04001365 RID: 4965
		public static readonly DependencyProperty ClipProperty;

		// Token: 0x04001366 RID: 4966
		public static readonly DependencyProperty ForegroundProperty;

		// Token: 0x04001367 RID: 4967
		public static readonly DependencyProperty PositionStartProperty;

		// Token: 0x04001368 RID: 4968
		public static readonly DependencyProperty PositionCountProperty;

		// Token: 0x04001369 RID: 4969
		internal const int c_PositionStart = 0;

		// Token: 0x0400136A RID: 4970
		internal const int c_PositionCount = 0;
	}
}
