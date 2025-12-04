using System;
using System.Collections.ObjectModel;

namespace System.Windows.Input
{
	// Token: 0x0200050C RID: 1292
	public sealed class TabletDevice : InputDevice
	{
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x00139647 File Offset: 0x00137C47
		// (set) Token: 0x0600348B RID: 13451 RVA: 0x0013964F File Offset: 0x00137C4F
		internal TabletDeviceBase TabletDeviceImpl { get; set; }

		// Token: 0x0600348C RID: 13452 RVA: 0x00139658 File Offset: 0x00137C58
		internal TabletDevice(TabletDeviceBase impl)
		{
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			this.TabletDeviceImpl = impl;
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x0600348D RID: 13453 RVA: 0x00139675 File Offset: 0x00137C75
		public override IInputElement Target
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.Target;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x00139688 File Offset: 0x00137C88
		public override PresentationSource ActiveSource
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.ActiveSource;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x0013969B File Offset: 0x00137C9B
		public int Id
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.Id;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06003490 RID: 13456 RVA: 0x001396AE File Offset: 0x00137CAE
		public string Name
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.Name;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x001396C1 File Offset: 0x00137CC1
		public string ProductId
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.ProductId;
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x001396D4 File Offset: 0x00137CD4
		public TabletHardwareCapabilities TabletHardwareCapabilities
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.TabletHardwareCapabilities;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x001396E7 File Offset: 0x00137CE7
		public ReadOnlyCollection<StylusPointProperty> SupportedStylusPointProperties
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.SupportedStylusPointProperties;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x001396FA File Offset: 0x00137CFA
		public TabletDeviceType Type
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.Type;
			}
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x0013970D File Offset: 0x00137D0D
		public override string ToString()
		{
			return this.TabletDeviceImpl.ToString();
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x0013971A File Offset: 0x00137D1A
		public StylusDeviceCollection StylusDevices
		{
			get
			{
				base.VerifyAccess();
				return this.TabletDeviceImpl.StylusDevices;
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x0013972D File Offset: 0x00137D2D
		internal T As<T>() where T : TabletDeviceBase
		{
			return this.TabletDeviceImpl as T;
		}
	}
}
