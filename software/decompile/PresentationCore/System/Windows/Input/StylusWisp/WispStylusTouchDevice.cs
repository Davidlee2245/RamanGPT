using System;
using MS.Internal;

namespace System.Windows.Input.StylusWisp
{
	// Token: 0x02000534 RID: 1332
	internal sealed class WispStylusTouchDevice : StylusTouchDeviceBase
	{
		// Token: 0x06003641 RID: 13889 RVA: 0x001432D7 File Offset: 0x001418D7
		internal WispStylusTouchDevice(StylusDeviceBase stylusDevice) : base(stylusDevice)
		{
			this._stylusLogic = StylusLogic.GetCurrentStylusLogicAs<WispLogic>();
			base.PromotingToOther = true;
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x001432F4 File Offset: 0x001418F4
		protected override double GetStylusPointWidthOrHeight(StylusPoint stylusPoint, bool isWidth)
		{
			double num = 96.0;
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

		// Token: 0x06003643 RID: 13891 RVA: 0x0014338E File Offset: 0x0014198E
		protected override void OnManipulationStarted()
		{
			base.OnManipulationStarted();
			base.PromotingToOther = false;
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x0014339D File Offset: 0x0014199D
		protected override void OnManipulationEnded(bool cancel)
		{
			base.OnManipulationEnded(cancel);
			if (cancel)
			{
				base.PromotingToOther = true;
				this._stylusLogic.PromoteStoredItemsToMouse(this);
			}
			else
			{
				base.PromotingToOther = false;
			}
			if (this._storedStagingAreaItems != null)
			{
				this._storedStagingAreaItems.Clear();
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06003645 RID: 13893 RVA: 0x001433D8 File Offset: 0x001419D8
		internal WispLogic.StagingAreaInputItemList StoredStagingAreaItems
		{
			get
			{
				if (this._storedStagingAreaItems == null)
				{
					this._storedStagingAreaItems = new WispLogic.StagingAreaInputItemList();
				}
				return this._storedStagingAreaItems;
			}
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x001433F3 File Offset: 0x001419F3
		protected override void OnActivateImpl()
		{
			if (StylusTouchDeviceBase.ActiveDeviceCount == 1)
			{
				this._stylusLogic.CurrentMousePromotionStylusDevice = base.StylusDevice;
			}
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x00143410 File Offset: 0x00141A10
		protected override void OnDeactivateImpl()
		{
			if (this._storedStagingAreaItems != null)
			{
				this._storedStagingAreaItems.Clear();
			}
			if (StylusTouchDeviceBase.ActiveDeviceCount == 0)
			{
				this._stylusLogic.CurrentMousePromotionStylusDevice = null;
				return;
			}
			if (base.IsPrimary)
			{
				this._stylusLogic.CurrentMousePromotionStylusDevice = WispStylusTouchDevice.NoMousePromotionStylusDevice;
			}
		}

		// Token: 0x04002364 RID: 9060
		private WispLogic _stylusLogic;

		// Token: 0x04002365 RID: 9061
		private WispLogic.StagingAreaInputItemList _storedStagingAreaItems;

		// Token: 0x04002366 RID: 9062
		private static object NoMousePromotionStylusDevice = new object();
	}
}
