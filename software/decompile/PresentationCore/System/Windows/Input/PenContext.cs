using System;
using System.Collections.Generic;
using MS.Internal;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x02000507 RID: 1287
	internal sealed class PenContext
	{
		// Token: 0x06003453 RID: 13395 RVA: 0x00138CCC File Offset: 0x001372CC
		internal PenContext(IPimcContext3 pimcContext, IntPtr hwnd, PenContexts contexts, bool supportInRange, bool isIntegrated, int id, IntPtr commHandle, int tabletDeviceId, uint wispContextKey)
		{
			this._contexts = contexts;
			this._pimcContext = new SecurityCriticalDataClass<IPimcContext3>(pimcContext);
			this._id = id;
			this._tabletDeviceId = tabletDeviceId;
			this._commHandle = new SecurityCriticalData<IntPtr>(commHandle);
			this._hwnd = new SecurityCriticalData<IntPtr>(hwnd);
			this._supportInRange = supportInRange;
			this._isIntegrated = isIntegrated;
			this.WispContextKey = wispContextKey;
			this.UpdateScreenMeasurementsPending = false;
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x00138D44 File Offset: 0x00137344
		~PenContext()
		{
			this.TryRemove(false);
			this._pimcContext = null;
			this._contexts = null;
			GC.KeepAlive(this);
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x00138D88 File Offset: 0x00137388
		internal PenContexts Contexts
		{
			get
			{
				return this._contexts;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003456 RID: 13398 RVA: 0x00138D90 File Offset: 0x00137390
		internal IntPtr CommHandle
		{
			get
			{
				return this._commHandle.Value;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x00138D9D File Offset: 0x0013739D
		internal int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x00138DA5 File Offset: 0x001373A5
		internal int TabletDeviceId
		{
			get
			{
				return this._tabletDeviceId;
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x00138DAD File Offset: 0x001373AD
		internal StylusPointDescription StylusPointDescription
		{
			get
			{
				if (this._stylusPointDescription == null)
				{
					this.InitStylusPointDescription();
				}
				return this._stylusPointDescription;
			}
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x00138DC4 File Offset: 0x001373C4
		private void InitStylusPointDescription()
		{
			int num = -1;
			int num2;
			int num3;
			this._pimcContext.Value.GetPacketDescriptionInfo(out num2, out num3);
			List<StylusPointPropertyInfo> list = new List<StylusPointPropertyInfo>(num2 + num3 + 3);
			for (int i = 0; i < num2; i++)
			{
				Guid guid;
				int minimum;
				int maximum;
				int unit;
				float resolution;
				this._pimcContext.Value.GetPacketPropertyInfo(i, out guid, out minimum, out maximum, out unit, out resolution);
				if (num == -1 && guid == StylusPointPropertyIds.NormalPressure)
				{
					num = i;
				}
				if (this._statusPropertyIndex == -1 && guid == StylusPointPropertyIds.PacketStatus)
				{
					this._statusPropertyIndex = i;
				}
				StylusPointPropertyInfo item = new StylusPointPropertyInfo(new StylusPointProperty(guid, false), minimum, maximum, (StylusPointPropertyUnit)unit, resolution);
				list.Add(item);
			}
			if (list != null)
			{
				for (int j = 0; j < num3; j++)
				{
					Guid identifier;
					this._pimcContext.Value.GetPacketButtonInfo(j, out identifier);
					StylusPointPropertyInfo item2 = new StylusPointPropertyInfo(new StylusPointProperty(identifier, true));
					list.Add(item2);
				}
				if (num == -1)
				{
					list.Insert(StylusPointDescription.RequiredPressureIndex, StylusPointPropertyInfoDefaults.NormalPressure);
				}
				this._infoX = list[0];
				this._infoY = list[1];
				this._stylusPointDescription = new StylusPointDescription(list, num);
			}
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x00138EEA File Offset: 0x001374EA
		internal void Enable()
		{
			if (this._pimcContext != null && this._pimcContext.Value != null)
			{
				this._penThreadPenContext = PenThreadPool.GetPenThreadForPenContext(this);
			}
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x00138F0D File Offset: 0x0013750D
		internal void Disable(bool shutdownWorkerThread)
		{
			if (this.TryRemove(shutdownWorkerThread))
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x00138F1E File Offset: 0x0013751E
		private bool TryRemove(bool shutdownWorkerThread)
		{
			if (this._penThreadPenContext != null && this._penThreadPenContext.RemovePenContext(this))
			{
				if (shutdownWorkerThread)
				{
					PenThread penThreadPenContext = this._penThreadPenContext;
					if (penThreadPenContext != null)
					{
						penThreadPenContext.Dispose();
					}
				}
				this._penThreadPenContext = null;
				return true;
			}
			return false;
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x00138F54 File Offset: 0x00137554
		internal bool SupportInRange
		{
			get
			{
				return this._supportInRange;
			}
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x00138F5C File Offset: 0x0013755C
		internal bool IsInRange(int stylusPointerId)
		{
			if (stylusPointerId == 0)
			{
				return this._stylusDevicesInRange != null && this._stylusDevicesInRange.Count > 0;
			}
			return this._stylusDevicesInRange != null && this._stylusDevicesInRange.Contains(stylusPointerId);
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x00138F90 File Offset: 0x00137590
		internal void FirePenDown(int stylusPointerId, int[] data, int timestamp)
		{
			timestamp = this.EnsureTimestampUnique(timestamp);
			this._lastInRangeTime = timestamp;
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			this._contexts.OnPenDown(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x00138FC5 File Offset: 0x001375C5
		internal void FirePenUp(int stylusPointerId, int[] data, int timestamp)
		{
			timestamp = this.EnsureTimestampUnique(timestamp);
			this._lastInRangeTime = timestamp;
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			this._contexts.OnPenUp(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x00138FFC File Offset: 0x001375FC
		internal void FirePackets(int stylusPointerId, int[] data, int timestamp)
		{
			timestamp = this.EnsureTimestampUnique(timestamp);
			this._lastInRangeTime = timestamp;
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			bool flag = false;
			if (this._statusPropertyIndex != -1)
			{
				flag = ((data[this._statusPropertyIndex] & 1) != 0);
			}
			if (flag)
			{
				this._contexts.OnPackets(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
				return;
			}
			this._contexts.OnInAirPackets(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x00139070 File Offset: 0x00137670
		internal void FirePenInRange(int stylusPointerId, int[] data, int timestamp)
		{
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			if (data == null)
			{
				this._lastInRangeTime = timestamp;
				this._queuedInRangeCount++;
				this._contexts.OnPenInRange(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
				return;
			}
			if (!this.IsInRange(stylusPointerId))
			{
				this._lastInRangeTime = timestamp;
				if (this._stylusDevicesInRange == null)
				{
					this._stylusDevicesInRange = new List<int>();
				}
				this._stylusDevicesInRange.Add(stylusPointerId);
				this._contexts.OnPenInRange(this, this._tabletDeviceId, stylusPointerId, data, timestamp);
			}
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00139100 File Offset: 0x00137700
		internal void FirePenOutOfRange(int stylusPointerId, int timestamp)
		{
			if (stylusPointerId != 0)
			{
				if (this.IsInRange(stylusPointerId))
				{
					timestamp = this.EnsureTimestampUnique(timestamp);
					this._lastInRangeTime = timestamp;
					if (this._stylusPointDescription == null)
					{
						this.InitStylusPointDescription();
					}
					this._stylusDevicesInRange.Remove(stylusPointerId);
					this._contexts.OnPenOutOfRange(this, this._tabletDeviceId, stylusPointerId, timestamp);
					if (this._stylusDevicesInRange.Count == 0)
					{
						this._stylusDevicesInRange = null;
						return;
					}
				}
			}
			else if (this._stylusDevicesInRange != null)
			{
				timestamp = this.EnsureTimestampUnique(timestamp);
				this._lastInRangeTime = timestamp;
				if (this._stylusPointDescription == null)
				{
					this.InitStylusPointDescription();
				}
				for (int i = 0; i < this._stylusDevicesInRange.Count; i++)
				{
					this._contexts.OnPenOutOfRange(this, this._tabletDeviceId, this._stylusDevicesInRange[i], timestamp);
				}
				this._stylusDevicesInRange = null;
			}
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x001391D4 File Offset: 0x001377D4
		internal void FireSystemGesture(int stylusPointerId, int timestamp)
		{
			timestamp = this.EnsureTimestampUnique(timestamp);
			this._lastInRangeTime = timestamp;
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			int id;
			int num;
			int num2;
			int gestureX;
			int gestureY;
			int num3;
			int buttonState;
			UnsafeNativeMethods.GetLastSystemEventData(this._commHandle.Value, out id, out num, out num2, out gestureX, out gestureY, out num3, out buttonState);
			this._contexts.OnSystemEvent(this, this._tabletDeviceId, stylusPointerId, timestamp, (SystemGesture)id, gestureX, gestureY, buttonState);
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x0013923C File Offset: 0x0013783C
		internal void CheckForRectMappingChanged(int[] data, int numPackets)
		{
			if (this.UpdateScreenMeasurementsPending)
			{
				return;
			}
			if (this._stylusPointDescription == null)
			{
				this.InitStylusPointDescription();
			}
			if (this._statusPropertyIndex == -1)
			{
				return;
			}
			int num = data.Length / numPackets;
			for (int i = 0; i < numPackets; i++)
			{
				if ((data[i * num + this._statusPropertyIndex] & 16) != 0)
				{
					this.UpdateScreenMeasurementsPending = true;
					return;
				}
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06003467 RID: 13415 RVA: 0x00139295 File Offset: 0x00137895
		// (set) Token: 0x06003468 RID: 13416 RVA: 0x0013929D File Offset: 0x0013789D
		internal bool UpdateScreenMeasurementsPending { get; set; }

		// Token: 0x06003469 RID: 13417 RVA: 0x001392A6 File Offset: 0x001378A6
		private int EnsureTimestampUnique(int timestamp)
		{
			if (this._lastInRangeTime - timestamp >= 0)
			{
				timestamp = this._lastInRangeTime + 1;
			}
			return timestamp;
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x0600346A RID: 13418 RVA: 0x001392BE File Offset: 0x001378BE
		internal int LastInRangeTime
		{
			get
			{
				return this._lastInRangeTime;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x0600346B RID: 13419 RVA: 0x001392C6 File Offset: 0x001378C6
		internal int QueuedInRangeCount
		{
			get
			{
				return this._queuedInRangeCount;
			}
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x001392CE File Offset: 0x001378CE
		internal void DecrementQueuedInRangeCount()
		{
			this._queuedInRangeCount--;
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x0600346D RID: 13421 RVA: 0x001392DE File Offset: 0x001378DE
		// (set) Token: 0x0600346E RID: 13422 RVA: 0x001392E6 File Offset: 0x001378E6
		internal uint WispContextKey { get; private set; }

		// Token: 0x0400222B RID: 8747
		internal SecurityCriticalDataClass<IPimcContext3> _pimcContext;

		// Token: 0x0400222C RID: 8748
		private SecurityCriticalData<IntPtr> _hwnd;

		// Token: 0x0400222D RID: 8749
		private SecurityCriticalData<IntPtr> _commHandle;

		// Token: 0x0400222E RID: 8750
		private PenContexts _contexts;

		// Token: 0x0400222F RID: 8751
		private PenThread _penThreadPenContext;

		// Token: 0x04002230 RID: 8752
		private int _id;

		// Token: 0x04002231 RID: 8753
		private int _tabletDeviceId;

		// Token: 0x04002232 RID: 8754
		private StylusPointPropertyInfo _infoX;

		// Token: 0x04002233 RID: 8755
		private StylusPointPropertyInfo _infoY;

		// Token: 0x04002234 RID: 8756
		private bool _supportInRange;

		// Token: 0x04002235 RID: 8757
		private List<int> _stylusDevicesInRange;

		// Token: 0x04002236 RID: 8758
		private bool _isIntegrated;

		// Token: 0x04002237 RID: 8759
		private StylusPointDescription _stylusPointDescription;

		// Token: 0x04002238 RID: 8760
		private int _statusPropertyIndex = -1;

		// Token: 0x04002239 RID: 8761
		private int _lastInRangeTime;

		// Token: 0x0400223A RID: 8762
		private int _queuedInRangeCount;
	}
}
