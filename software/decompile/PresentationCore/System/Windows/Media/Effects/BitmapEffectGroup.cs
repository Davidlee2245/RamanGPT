using System;
using System.Runtime.InteropServices;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A5 RID: 2213
	[ContentProperty("Children")]
	public sealed class BitmapEffectGroup : BitmapEffect
	{
		// Token: 0x06005738 RID: 22328 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x06005739 RID: 22329 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x0600573A RID: 22330 RVA: 0x001A5BA3 File Offset: 0x001A41A3
		public new BitmapEffectGroup Clone()
		{
			return (BitmapEffectGroup)base.Clone();
		}

		// Token: 0x0600573B RID: 22331 RVA: 0x001A5BB0 File Offset: 0x001A41B0
		public new BitmapEffectGroup CloneCurrentValue()
		{
			return (BitmapEffectGroup)base.CloneCurrentValue();
		}

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x0600573C RID: 22332 RVA: 0x001A5BBD File Offset: 0x001A41BD
		// (set) Token: 0x0600573D RID: 22333 RVA: 0x001A5BCF File Offset: 0x001A41CF
		public BitmapEffectCollection Children
		{
			get
			{
				return (BitmapEffectCollection)base.GetValue(BitmapEffectGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(BitmapEffectGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x0600573E RID: 22334 RVA: 0x001A5BDD File Offset: 0x001A41DD
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapEffectGroup();
		}

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x0600573F RID: 22335 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06005740 RID: 22336 RVA: 0x001A5BE4 File Offset: 0x001A41E4
		static BitmapEffectGroup()
		{
			Type typeFromHandle = typeof(BitmapEffectGroup);
			BitmapEffectGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(BitmapEffectCollection), typeFromHandle, new FreezableDefaultValueFactory(BitmapEffectCollection.Empty), null, null, false, null);
		}

		// Token: 0x04003068 RID: 12392
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04003069 RID: 12393
		internal static BitmapEffectCollection s_Children = BitmapEffectCollection.Empty;
	}
}
