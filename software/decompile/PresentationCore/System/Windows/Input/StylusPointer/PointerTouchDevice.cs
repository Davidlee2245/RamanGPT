using System;
using System.Windows.Media;
using MS.Internal;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x02000543 RID: 1347
	internal sealed class PointerTouchDevice : StylusTouchDeviceBase
	{
		// Token: 0x060036D6 RID: 14038 RVA: 0x001463A4 File Offset: 0x001449A4
		internal PointerTouchDevice(PointerStylusDevice stylusDevice) : base(stylusDevice)
		{
			this._stylusDevice = stylusDevice;
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x001463B4 File Offset: 0x001449B4
		protected override void OnManipulationEnded(bool cancel)
		{
			base.OnManipulationEnded(cancel);
			if (cancel)
			{
				base.PromotingToOther = true;
				return;
			}
			base.PromotingToOther = false;
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x0014338E File Offset: 0x0014198E
		protected override void OnManipulationStarted()
		{
			base.OnManipulationStarted();
			base.PromotingToOther = false;
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x001463D0 File Offset: 0x001449D0
		protected override double GetStylusPointWidthOrHeight(StylusPoint stylusPoint, bool isWidth)
		{
			double num = 96.0;
			PresentationSource activeSource = this.ActiveSource;
			if (((activeSource != null) ? activeSource.RootVisual : null) != null)
			{
				num = VisualTreeHelper.GetDpi(this.ActiveSource.RootVisual).PixelsPerInchX;
			}
			StylusPointProperty stylusPointProperty = isWidth ? StylusPointProperties.Width : StylusPointProperties.Height;
			double num2 = 0.0;
			if (stylusPoint.HasProperty(stylusPointProperty))
			{
				num2 = (double)stylusPoint.GetPropertyValue(stylusPointProperty);
				StylusPointPropertyInfo propertyInfo = stylusPoint.Description.GetPropertyInfo(stylusPointProperty);
				if (!DoubleUtil.AreClose((double)propertyInfo.Resolution, 0.0))
				{
					num2 /= (double)propertyInfo.Resolution;
				}
				else
				{
					num2 = 0.0;
				}
				if (propertyInfo.Unit == StylusPointPropertyUnit.Centimeters)
				{
					num2 /= 2.54;
				}
				num2 *= num;
			}
			return num2;
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x00087B63 File Offset: 0x00086163
		protected override void OnActivateImpl()
		{
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x00087B63 File Offset: 0x00086163
		protected override void OnDeactivateImpl()
		{
		}

		// Token: 0x040023D7 RID: 9175
		private PointerStylusDevice _stylusDevice;
	}
}
