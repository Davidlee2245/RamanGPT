using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace System.Windows.Media.Effects
{
	// Token: 0x020003EB RID: 1003
	public sealed class BitmapEffectInput : Animatable
	{
		// Token: 0x060029CB RID: 10699 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public BitmapEffectInput()
		{
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x00116E55 File Offset: 0x00115455
		public BitmapEffectInput(BitmapSource input)
		{
			this.Input = input;
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x00116E64 File Offset: 0x00115464
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeInput()
		{
			return this.Input != BitmapEffectInput.ContextInputSource;
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060029CE RID: 10702 RVA: 0x00116E76 File Offset: 0x00115476
		public static BitmapSource ContextInputSource
		{
			get
			{
				if (BitmapEffectInput.s_defaultInputSource == null)
				{
					UnmanagedBitmapWrapper unmanagedBitmapWrapper = new UnmanagedBitmapWrapper(true);
					unmanagedBitmapWrapper.Freeze();
					BitmapEffectInput.s_defaultInputSource = unmanagedBitmapWrapper;
				}
				return BitmapEffectInput.s_defaultInputSource;
			}
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x00116E95 File Offset: 0x00115495
		public new BitmapEffectInput Clone()
		{
			return (BitmapEffectInput)base.Clone();
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x00116EA2 File Offset: 0x001154A2
		public new BitmapEffectInput CloneCurrentValue()
		{
			return (BitmapEffectInput)base.CloneCurrentValue();
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x00116EAF File Offset: 0x001154AF
		private static void AreaToApplyEffectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapEffectInput)d).PropertyChanged(BitmapEffectInput.AreaToApplyEffectProperty);
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x00116EC1 File Offset: 0x001154C1
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x00116ED3 File Offset: 0x001154D3
		public BitmapSource Input
		{
			get
			{
				return (BitmapSource)base.GetValue(BitmapEffectInput.InputProperty);
			}
			set
			{
				base.SetValueInternal(BitmapEffectInput.InputProperty, value);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x00116EE1 File Offset: 0x001154E1
		// (set) Token: 0x060029D5 RID: 10709 RVA: 0x00116EF3 File Offset: 0x001154F3
		public BrushMappingMode AreaToApplyEffectUnits
		{
			get
			{
				return (BrushMappingMode)base.GetValue(BitmapEffectInput.AreaToApplyEffectUnitsProperty);
			}
			set
			{
				base.SetValueInternal(BitmapEffectInput.AreaToApplyEffectUnitsProperty, value);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x00116F06 File Offset: 0x00115506
		// (set) Token: 0x060029D7 RID: 10711 RVA: 0x00116F18 File Offset: 0x00115518
		public Rect AreaToApplyEffect
		{
			get
			{
				return (Rect)base.GetValue(BitmapEffectInput.AreaToApplyEffectProperty);
			}
			set
			{
				base.SetValueInternal(BitmapEffectInput.AreaToApplyEffectProperty, value);
			}
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x00116F2B File Offset: 0x0011552B
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapEffectInput();
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x00116F34 File Offset: 0x00115534
		static BitmapEffectInput()
		{
			Type typeFromHandle = typeof(BitmapEffectInput);
			BitmapEffectInput.InputProperty = Animatable.RegisterProperty("Input", typeof(BitmapSource), typeFromHandle, BitmapEffectInput.ContextInputSource, null, null, false, null);
			BitmapEffectInput.AreaToApplyEffectUnitsProperty = Animatable.RegisterProperty("AreaToApplyEffectUnits", typeof(BrushMappingMode), typeFromHandle, BrushMappingMode.RelativeToBoundingBox, null, new ValidateValueCallback(ValidateEnums.IsBrushMappingModeValid), false, null);
			BitmapEffectInput.AreaToApplyEffectProperty = Animatable.RegisterProperty("AreaToApplyEffect", typeof(Rect), typeFromHandle, Rect.Empty, new PropertyChangedCallback(BitmapEffectInput.AreaToApplyEffectPropertyChanged), null, true, null);
		}

		// Token: 0x04001D39 RID: 7481
		private static BitmapSource s_defaultInputSource;

		// Token: 0x04001D3A RID: 7482
		public static readonly DependencyProperty InputProperty;

		// Token: 0x04001D3B RID: 7483
		public static readonly DependencyProperty AreaToApplyEffectUnitsProperty;

		// Token: 0x04001D3C RID: 7484
		public static readonly DependencyProperty AreaToApplyEffectProperty;

		// Token: 0x04001D3D RID: 7485
		internal static BitmapSource s_Input = BitmapEffectInput.ContextInputSource;

		// Token: 0x04001D3E RID: 7486
		internal const BrushMappingMode c_AreaToApplyEffectUnits = BrushMappingMode.RelativeToBoundingBox;

		// Token: 0x04001D3F RID: 7487
		internal static Rect s_AreaToApplyEffect = Rect.Empty;
	}
}
