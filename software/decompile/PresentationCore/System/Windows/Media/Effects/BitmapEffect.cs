using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Effects
{
	// Token: 0x020003E9 RID: 1001
	public abstract class BitmapEffect : Animatable
	{
		// Token: 0x060029A8 RID: 10664 RVA: 0x00116AD9 File Offset: 0x001150D9
		protected BitmapEffect()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				throw new InvalidOperationException(SR.Get("RequiresSTA"));
			}
		}

		// Token: 0x060029A9 RID: 10665
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected abstract void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect);

		// Token: 0x060029AA RID: 10666
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected abstract SafeHandle CreateUnmanagedEffect();

		// Token: 0x060029AB RID: 10667 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected static void SetValue(SafeHandle effect, string propertyName, object value)
		{
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected static SafeHandle CreateBitmapEffectOuter()
		{
			return null;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected static void InitializeBitmapEffect(SafeHandle outerObject, SafeHandle innerObject)
		{
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x00116B00 File Offset: 0x00115100
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapSource GetOutput(BitmapEffectInput input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.Input == null)
			{
				throw new ArgumentException(SR.Get("Effect_No_InputSource"), "input");
			}
			if (input.Input == BitmapEffectInput.ContextInputSource)
			{
				throw new InvalidOperationException(SR.Get("Effect_No_ContextInputSource", null));
			}
			return input.Input.Clone();
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanBeEmulatedUsingEffectPipeline()
		{
			return false;
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x00088FFD File Offset: 0x000875FD
		internal virtual Effect GetEmulatingEffect()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x00116B61 File Offset: 0x00115161
		public new BitmapEffect Clone()
		{
			return (BitmapEffect)base.Clone();
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x00116B6E File Offset: 0x0011516E
		public new BitmapEffect CloneCurrentValue()
		{
			return (BitmapEffect)base.CloneCurrentValue();
		}
	}
}
