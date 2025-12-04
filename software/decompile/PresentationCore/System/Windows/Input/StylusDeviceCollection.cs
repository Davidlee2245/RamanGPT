using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Windows.Input
{
	// Token: 0x0200050D RID: 1293
	public class StylusDeviceCollection : ReadOnlyCollection<StylusDevice>
	{
		// Token: 0x06003498 RID: 13464 RVA: 0x00139740 File Offset: 0x00137D40
		internal StylusDeviceCollection(IEnumerable<StylusDeviceBase> styluses) : base(new List<StylusDevice>())
		{
			foreach (StylusDeviceBase stylusDeviceBase in styluses)
			{
				base.Items.Add(stylusDeviceBase.StylusDevice);
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x001397A0 File Offset: 0x00137DA0
		internal void Dispose()
		{
			foreach (StylusDevice stylusDevice in base.Items)
			{
				stylusDevice.StylusDeviceImpl.Dispose();
			}
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x001397F0 File Offset: 0x00137DF0
		internal void AddStylusDevice(int index, StylusDeviceBase stylusDevice)
		{
			base.Items.Insert(index, stylusDevice.StylusDevice);
		}
	}
}
