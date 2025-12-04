using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x02000526 RID: 1318
	internal sealed class PenThreadWorker
	{
		// Token: 0x060035F4 RID: 13812 RVA: 0x00141E94 File Offset: 0x00140494
		internal PenThreadWorker()
		{
			IntPtr value;
			UnsafeNativeMethods.CreateResetEvent(out value);
			this._pimcResetHandle = new SecurityCriticalData<IntPtr>(value);
			PenThreadWorker.WorkerOperationThreadStart workerOperationThreadStart = new PenThreadWorker.WorkerOperationThreadStart();
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationThreadStart);
			}
			new Thread(new ThreadStart(this.ThreadProc))
			{
				IsBackground = true
			}.Start();
			workerOperationThreadStart.DoneEvent.WaitOne();
			workerOperationThreadStart.DoneEvent.Close();
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x00141F70 File Offset: 0x00140570
		internal void Dispose()
		{
			if (!this.__disposed)
			{
				this.__disposed = true;
				UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			}
			GC.KeepAlive(this);
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x00141F9C File Offset: 0x0014059C
		internal bool WorkerAddPenContext(PenContext penContext)
		{
			if (this.__disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("Penservice_Disposed"));
			}
			PenThreadWorker.WorkerOperationAddContext workerOperationAddContext = new PenThreadWorker.WorkerOperationAddContext(penContext, this);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationAddContext);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationAddContext.DoneEvent.WaitOne();
			workerOperationAddContext.DoneEvent.Close();
			return workerOperationAddContext.Result;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x00142034 File Offset: 0x00140634
		internal bool WorkerRemovePenContext(PenContext penContext)
		{
			if (this.__disposed)
			{
				return true;
			}
			PenThreadWorker.WorkerOperationRemoveContext workerOperationRemoveContext = new PenThreadWorker.WorkerOperationRemoveContext(penContext, this);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationRemoveContext);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationRemoveContext.DoneEvent.WaitOne();
			workerOperationRemoveContext.DoneEvent.Close();
			return workerOperationRemoveContext.Result;
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x001420BC File Offset: 0x001406BC
		internal TabletDeviceInfo[] WorkerGetTabletsInfo()
		{
			PenThreadWorker.WorkerOperationGetTabletsInfo workerOperationGetTabletsInfo = new PenThreadWorker.WorkerOperationGetTabletsInfo();
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationGetTabletsInfo);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationGetTabletsInfo.DoneEvent.WaitOne();
			workerOperationGetTabletsInfo.DoneEvent.Close();
			return workerOperationGetTabletsInfo.TabletDevicesInfo;
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x00142138 File Offset: 0x00140738
		internal PenContextInfo WorkerCreateContext(IntPtr hwnd, IPimcTablet3 pimcTablet)
		{
			PenThreadWorker.WorkerOperationCreateContext workerOperationCreateContext = new PenThreadWorker.WorkerOperationCreateContext(hwnd, pimcTablet);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationCreateContext);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationCreateContext.DoneEvent.WaitOne();
			workerOperationCreateContext.DoneEvent.Close();
			return workerOperationCreateContext.Result;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x001421B4 File Offset: 0x001407B4
		internal bool WorkerAcquireTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
		{
			PenThreadWorker.WorkerOperationAcquireTabletLocks workerOperationAcquireTabletLocks = new PenThreadWorker.WorkerOperationAcquireTabletLocks(tablet, wispTabletKey);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationAcquireTabletLocks);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationAcquireTabletLocks.DoneEvent.WaitOne();
			workerOperationAcquireTabletLocks.DoneEvent.Close();
			return workerOperationAcquireTabletLocks.Result;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x00142230 File Offset: 0x00140830
		internal bool WorkerReleaseTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
		{
			PenThreadWorker.WorkerOperationReleaseTabletLocks workerOperationReleaseTabletLocks = new PenThreadWorker.WorkerOperationReleaseTabletLocks(tablet, wispTabletKey);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationReleaseTabletLocks);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationReleaseTabletLocks.DoneEvent.WaitOne();
			workerOperationReleaseTabletLocks.DoneEvent.Close();
			return workerOperationReleaseTabletLocks.Result;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x001422AC File Offset: 0x001408AC
		internal StylusDeviceInfo[] WorkerRefreshCursorInfo(IPimcTablet3 pimcTablet)
		{
			PenThreadWorker.WorkerOperationRefreshCursorInfo workerOperationRefreshCursorInfo = new PenThreadWorker.WorkerOperationRefreshCursorInfo(pimcTablet);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationRefreshCursorInfo);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationRefreshCursorInfo.DoneEvent.WaitOne();
			workerOperationRefreshCursorInfo.DoneEvent.Close();
			return workerOperationRefreshCursorInfo.StylusDevicesInfo;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x00142328 File Offset: 0x00140928
		internal TabletDeviceInfo WorkerGetTabletInfo(uint index)
		{
			PenThreadWorker.WorkerOperationGetTabletInfo workerOperationGetTabletInfo = new PenThreadWorker.WorkerOperationGetTabletInfo(index);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationGetTabletInfo);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationGetTabletInfo.DoneEvent.WaitOne();
			workerOperationGetTabletInfo.DoneEvent.Close();
			return workerOperationGetTabletInfo.TabletDeviceInfo;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x001423A4 File Offset: 0x001409A4
		internal TabletDeviceSizeInfo WorkerGetUpdatedSizes(IPimcTablet3 pimcTablet)
		{
			PenThreadWorker.WorkerOperationWorkerGetUpdatedSizes workerOperationWorkerGetUpdatedSizes = new PenThreadWorker.WorkerOperationWorkerGetUpdatedSizes(pimcTablet);
			object workerOperationLock = this._workerOperationLock;
			lock (workerOperationLock)
			{
				this._workerOperation.Add(workerOperationWorkerGetUpdatedSizes);
			}
			UnsafeNativeMethods.RaiseResetEvent(this._pimcResetHandle.Value);
			workerOperationWorkerGetUpdatedSizes.DoneEvent.WaitOne();
			workerOperationWorkerGetUpdatedSizes.DoneEvent.Close();
			return workerOperationWorkerGetUpdatedSizes.TabletDeviceSizeInfo;
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x00142420 File Offset: 0x00140A20
		private void FlushCache(bool goingOutOfRange)
		{
			if (this._cachedMoveData != null)
			{
				if (!goingOutOfRange || this._cachedMovePenContext.IsInRange(this._cachedMoveStylusPointerId))
				{
					this._cachedMovePenContext.FirePenInRange(this._cachedMoveStylusPointerId, this._cachedMoveData, this._cachedMoveStartTimestamp);
					this._cachedMovePenContext.FirePackets(this._cachedMoveStylusPointerId, this._cachedMoveData, this._cachedMoveStartTimestamp);
				}
				this._cachedMoveData = null;
				this._cachedMovePenContext = null;
				this._cachedMoveStylusPointerId = 0;
			}
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x0014249C File Offset: 0x00140A9C
		private bool DoCacheEvent(int evt, PenContext penContext, int stylusPointerId, int[] data, int timestamp)
		{
			if (evt == 711)
			{
				if (this._cachedMoveData == null)
				{
					this._cachedMovePenContext = penContext;
					this._cachedMoveStylusPointerId = stylusPointerId;
					this._cachedMoveStartTimestamp = timestamp;
					this._cachedMoveData = data;
					return true;
				}
				if (this._cachedMovePenContext == penContext && stylusPointerId == this._cachedMoveStylusPointerId)
				{
					int num = timestamp - this._cachedMoveStartTimestamp;
					if (timestamp < this._cachedMoveStartTimestamp)
					{
						num = int.MaxValue - this._cachedMoveStartTimestamp + timestamp;
					}
					if (8 > num)
					{
						int[] cachedMoveData = this._cachedMoveData;
						this._cachedMoveData = new int[cachedMoveData.Length + data.Length];
						cachedMoveData.CopyTo(this._cachedMoveData, 0);
						data.CopyTo(this._cachedMoveData, cachedMoveData.Length);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x00142550 File Offset: 0x00140B50
		internal void FireEvent(PenContext penContext, int evt, int stylusPointerId, int cPackets, int cbPacket, IntPtr pPackets)
		{
			if (this.__disposed)
			{
				return;
			}
			if (cbPacket % 4 != 0)
			{
				throw new InvalidOperationException(SR.Get("PenService_InvalidPacketData"));
			}
			int num = cPackets * (cbPacket / 4);
			int[] array;
			if (0 < num)
			{
				array = new int[num];
				Marshal.Copy(pPackets, array, 0, num);
				penContext.CheckForRectMappingChanged(array, cPackets);
			}
			else
			{
				array = null;
			}
			int tickCount = Environment.TickCount;
			if (this.DoCacheEvent(evt, penContext, stylusPointerId, array, tickCount))
			{
				return;
			}
			this.FlushCache(false);
			switch (evt)
			{
			case 707:
				penContext.FirePenInRange(stylusPointerId, null, tickCount);
				return;
			case 708:
				penContext.FirePenOutOfRange(stylusPointerId, tickCount);
				return;
			case 709:
				penContext.FirePenInRange(stylusPointerId, array, tickCount);
				penContext.FirePenDown(stylusPointerId, array, tickCount);
				return;
			case 710:
				penContext.FirePenInRange(stylusPointerId, array, tickCount);
				penContext.FirePenUp(stylusPointerId, array, tickCount);
				return;
			case 711:
				penContext.FirePenInRange(stylusPointerId, array, tickCount);
				penContext.FirePackets(stylusPointerId, array, tickCount);
				return;
			case 712:
			case 713:
				break;
			case 714:
				penContext.FireSystemGesture(stylusPointerId, tickCount);
				break;
			default:
				return;
			}
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x00142648 File Offset: 0x00140C48
		private static TabletDeviceInfo GetTabletInfoHelper(IPimcTablet3 pimcTablet)
		{
			TabletDeviceInfo tabletDeviceInfo = new TabletDeviceInfo();
			tabletDeviceInfo.PimcTablet = new SecurityCriticalDataClass<IPimcTablet3>(pimcTablet);
			pimcTablet.GetKey(out tabletDeviceInfo.Id);
			pimcTablet.GetName(out tabletDeviceInfo.Name);
			pimcTablet.GetPlugAndPlayId(out tabletDeviceInfo.PlugAndPlayId);
			int num;
			int num2;
			int num3;
			int num4;
			pimcTablet.GetTabletAndDisplaySize(out num, out num2, out num3, out num4);
			tabletDeviceInfo.SizeInfo = new TabletDeviceSizeInfo(new Size((double)num, (double)num2), new Size((double)num3, (double)num4));
			int hardwareCapabilities;
			pimcTablet.GetHardwareCaps(out hardwareCapabilities);
			tabletDeviceInfo.HardwareCapabilities = (TabletHardwareCapabilities)hardwareCapabilities;
			int num5;
			pimcTablet.GetDeviceType(out num5);
			tabletDeviceInfo.DeviceType = (TabletDeviceType)(num5 - 1);
			PenThreadWorker.InitializeSupportedStylusPointProperties(pimcTablet, tabletDeviceInfo);
			tabletDeviceInfo.StylusDevicesInfo = PenThreadWorker.GetStylusDevicesInfo(pimcTablet);
			tabletDeviceInfo.WispTabletKey = UnsafeNativeMethods.QueryWispTabletKey(pimcTablet);
			UnsafeNativeMethods.SetWispManagerKey(pimcTablet);
			UnsafeNativeMethods.LockWispManager();
			return tabletDeviceInfo;
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x00142704 File Offset: 0x00140D04
		private static void InitializeSupportedStylusPointProperties(IPimcTablet3 pimcTablet, TabletDeviceInfo tabletInfo)
		{
			int num = -1;
			int num2;
			int num3;
			pimcTablet.GetPacketDescriptionInfo(out num2, out num3);
			List<StylusPointProperty> list = new List<StylusPointProperty>(num2 + num3 + 3);
			for (int i = 0; i < num2; i++)
			{
				Guid guid;
				int num4;
				int num5;
				int num6;
				float num7;
				pimcTablet.GetPacketPropertyInfo(i, out guid, out num4, out num5, out num6, out num7);
				if (num == -1 && guid == StylusPointPropertyIds.NormalPressure)
				{
					num = i;
				}
				StylusPointProperty item = new StylusPointProperty(guid, false);
				list.Add(item);
			}
			for (int j = 0; j < num3; j++)
			{
				Guid identifier;
				pimcTablet.GetPacketButtonInfo(j, out identifier);
				StylusPointProperty item2 = new StylusPointProperty(identifier, true);
				list.Add(item2);
			}
			if (num == -1)
			{
				list.Insert(StylusPointDescription.RequiredPressureIndex, StylusPointProperties.NormalPressure);
			}
			else
			{
				tabletInfo.HardwareCapabilities |= TabletHardwareCapabilities.SupportsPressure;
			}
			tabletInfo.StylusPointProperties = new ReadOnlyCollection<StylusPointProperty>(list);
			tabletInfo.PressureIndex = num;
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x001427D8 File Offset: 0x00140DD8
		private static StylusDeviceInfo[] GetStylusDevicesInfo(IPimcTablet3 pimcTablet)
		{
			int num;
			pimcTablet.GetCursorCount(out num);
			StylusDeviceInfo[] array = new StylusDeviceInfo[num];
			for (int i = 0; i < num; i++)
			{
				string cursorName;
				int cursorId;
				bool cursorInverted;
				pimcTablet.GetCursorInfo(i, out cursorName, out cursorId, out cursorInverted);
				int num2;
				pimcTablet.GetCursorButtonCount(i, out num2);
				StylusButton[] array2 = new StylusButton[num2];
				for (int j = 0; j < num2; j++)
				{
					string name;
					Guid id;
					pimcTablet.GetCursorButtonInfo(i, j, out name, out id);
					array2[j] = new StylusButton(name, id);
				}
				StylusButtonCollection buttonCollection = new StylusButtonCollection(array2);
				array[i].CursorName = cursorName;
				array[i].CursorId = cursorId;
				array[i].CursorInverted = cursorInverted;
				array[i].ButtonCollection = buttonCollection;
			}
			return array;
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x00142894 File Offset: 0x00140E94
		internal bool AddPenContext(PenContext penContext)
		{
			List<PenContext> list = new List<PenContext>();
			bool result = false;
			for (int i = 0; i < this._penContexts.Length; i++)
			{
				if (this._penContexts[i].IsAlive)
				{
					PenContext penContext2 = this._penContexts[i].Target as PenContext;
					if (penContext2 != null)
					{
						list.Add(penContext2);
					}
				}
			}
			if (list.Count < 31)
			{
				list.Add(penContext);
				UnsafeNativeMethods.CheckedLockWispObjectFromGit(penContext.WispContextKey);
				this._pimcContexts = new IPimcContext3[list.Count];
				this._penContexts = new WeakReference[list.Count];
				this._handles = new IntPtr[list.Count];
				this._wispContextKeys = new uint[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					PenContext penContext3 = list[i];
					this._handles[i] = penContext3.CommHandle;
					this._pimcContexts[i] = penContext3._pimcContext.Value;
					this._penContexts[i] = new WeakReference(penContext3);
					this._wispContextKeys[i] = penContext3.WispContextKey;
				}
				result = true;
			}
			list.Clear();
			return result;
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x001429B4 File Offset: 0x00140FB4
		internal bool RemovePenContext(PenContext penContext)
		{
			List<PenContext> list = new List<PenContext>();
			for (int i = 0; i < this._penContexts.Length; i++)
			{
				if (this._penContexts[i].IsAlive)
				{
					PenContext penContext2 = this._penContexts[i].Target as PenContext;
					if (penContext2 != null && (penContext2 != penContext || penContext2.IsInRange(0)))
					{
						list.Add(penContext2);
					}
				}
			}
			bool flag = !list.Contains(penContext);
			this._pimcContexts = new IPimcContext3[list.Count];
			this._penContexts = new WeakReference[list.Count];
			this._handles = new IntPtr[list.Count];
			this._wispContextKeys = new uint[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				PenContext penContext3 = list[i];
				this._handles[i] = penContext3.CommHandle;
				this._pimcContexts[i] = penContext3._pimcContext.Value;
				this._penContexts[i] = new WeakReference(penContext3);
				this._wispContextKeys[i] = penContext3.WispContextKey;
			}
			list.Clear();
			if (flag)
			{
				UnsafeNativeMethods.CheckedUnlockWispObjectFromGit(penContext.WispContextKey);
				penContext._pimcContext.Value.ShutdownComm();
				Marshal.ReleaseComObject(penContext._pimcContext.Value);
			}
			return flag;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00142AFA File Offset: 0x001410FA
		private static bool IsKnownException(Exception e)
		{
			return e is COMException || e is ArgumentException || e is UnauthorizedAccessException || e is InvalidCastException;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x00142B20 File Offset: 0x00141120
		internal void ThreadProc()
		{
			Thread.CurrentThread.Name = "Stylus Input";
			try
			{
				while (!this.__disposed)
				{
					UnsafeNativeMethods.EnsurePenImcClassesActivated();
					PenThreadWorker.WorkerOperation[] array = null;
					object workerOperationLock = this._workerOperationLock;
					lock (workerOperationLock)
					{
						if (this._workerOperation.Count > 0)
						{
							array = this._workerOperation.ToArray();
							this._workerOperation.Clear();
						}
					}
					if (array != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							array[i].DoWork();
						}
						array = null;
					}
					for (;;)
					{
						int num;
						int stylusPointerId;
						int cPackets;
						int cbPacket;
						IntPtr pPackets;
						int num2;
						if (this._handles.Length == 1)
						{
							if (!UnsafeNativeMethods.GetPenEvent(this._handles[0], this._pimcResetHandle.Value, out num, out stylusPointerId, out cPackets, out cbPacket, out pPackets))
							{
								break;
							}
							num2 = 0;
						}
						else if (!UnsafeNativeMethods.GetPenEventMultiple(this._handles.Length, this._handles, this._pimcResetHandle.Value, out num2, out num, out stylusPointerId, out cPackets, out cbPacket, out pPackets))
						{
							break;
						}
						if (num != 1)
						{
							PenContext penContext = this._penContexts[num2].Target as PenContext;
							if (penContext != null)
							{
								this.FireEvent(penContext, num, stylusPointerId, cPackets, cbPacket, pPackets);
							}
						}
						else
						{
							this.FlushCache(true);
							for (int j = 0; j < this._penContexts.Length; j++)
							{
								PenContext penContext2 = this._penContexts[j].Target as PenContext;
								if (penContext2 != null)
								{
									penContext2.FirePenOutOfRange(0, Environment.TickCount);
								}
							}
						}
					}
				}
			}
			finally
			{
				this.__disposed = true;
				UnsafeNativeMethods.DestroyResetEvent(this._pimcResetHandle.Value);
				UnsafeNativeMethods.UnlockWispManager();
				UnsafeNativeMethods.ReleaseManagerExternalLock();
				for (int k = 0; k < this._pimcContexts.Length; k++)
				{
					UnsafeNativeMethods.CheckedUnlockWispObjectFromGit(this._wispContextKeys[k]);
					this._pimcContexts[k].ShutdownComm();
				}
				UnsafeNativeMethods.DeactivatePenImcClasses();
				GC.KeepAlive(this);
			}
		}

		// Token: 0x0400232E RID: 9006
		private const int PenEventNone = 0;

		// Token: 0x0400232F RID: 9007
		private const int PenEventTimeout = 1;

		// Token: 0x04002330 RID: 9008
		private const int PenEventPenInRange = 707;

		// Token: 0x04002331 RID: 9009
		private const int PenEventPenOutOfRange = 708;

		// Token: 0x04002332 RID: 9010
		private const int PenEventPenDown = 709;

		// Token: 0x04002333 RID: 9011
		private const int PenEventPenUp = 710;

		// Token: 0x04002334 RID: 9012
		private const int PenEventPackets = 711;

		// Token: 0x04002335 RID: 9013
		private const int PenEventSystem = 714;

		// Token: 0x04002336 RID: 9014
		private const int MaxContextPerThread = 31;

		// Token: 0x04002337 RID: 9015
		private const int EventsFrequency = 8;

		// Token: 0x04002338 RID: 9016
		private IntPtr[] _handles = Array.Empty<IntPtr>();

		// Token: 0x04002339 RID: 9017
		private WeakReference[] _penContexts = Array.Empty<WeakReference>();

		// Token: 0x0400233A RID: 9018
		private IPimcContext3[] _pimcContexts = Array.Empty<IPimcContext3>();

		// Token: 0x0400233B RID: 9019
		private uint[] _wispContextKeys = Array.Empty<uint>();

		// Token: 0x0400233C RID: 9020
		private SecurityCriticalData<IntPtr> _pimcResetHandle;

		// Token: 0x0400233D RID: 9021
		private volatile bool __disposed;

		// Token: 0x0400233E RID: 9022
		private List<PenThreadWorker.WorkerOperation> _workerOperation = new List<PenThreadWorker.WorkerOperation>();

		// Token: 0x0400233F RID: 9023
		private object _workerOperationLock = new object();

		// Token: 0x04002340 RID: 9024
		private PenContext _cachedMovePenContext;

		// Token: 0x04002341 RID: 9025
		private int _cachedMoveStylusPointerId;

		// Token: 0x04002342 RID: 9026
		private int _cachedMoveStartTimestamp;

		// Token: 0x04002343 RID: 9027
		private int[] _cachedMoveData;

		// Token: 0x02000527 RID: 1319
		private abstract class WorkerOperation
		{
			// Token: 0x06003609 RID: 13833 RVA: 0x00142D38 File Offset: 0x00141338
			internal WorkerOperation()
			{
				this._doneEvent = new AutoResetEvent(false);
			}

			// Token: 0x0600360A RID: 13834 RVA: 0x00142D4C File Offset: 0x0014134C
			internal void DoWork()
			{
				try
				{
					this.OnDoWork();
				}
				finally
				{
					this._doneEvent.Set();
				}
			}

			// Token: 0x0600360B RID: 13835
			protected abstract void OnDoWork();

			// Token: 0x17000B12 RID: 2834
			// (get) Token: 0x0600360C RID: 13836 RVA: 0x00142D80 File Offset: 0x00141380
			internal AutoResetEvent DoneEvent
			{
				get
				{
					return this._doneEvent;
				}
			}

			// Token: 0x04002344 RID: 9028
			private AutoResetEvent _doneEvent;
		}

		// Token: 0x02000528 RID: 1320
		private class WorkerOperationThreadStart : PenThreadWorker.WorkerOperation
		{
			// Token: 0x0600360D RID: 13837 RVA: 0x00087B63 File Offset: 0x00086163
			protected override void OnDoWork()
			{
			}
		}

		// Token: 0x02000529 RID: 1321
		private class WorkerOperationGetTabletsInfo : PenThreadWorker.WorkerOperation
		{
			// Token: 0x17000B13 RID: 2835
			// (get) Token: 0x0600360F RID: 13839 RVA: 0x00142D90 File Offset: 0x00141390
			internal TabletDeviceInfo[] TabletDevicesInfo
			{
				get
				{
					return this._tabletDevicesInfo;
				}
			}

			// Token: 0x06003610 RID: 13840 RVA: 0x00142D98 File Offset: 0x00141398
			protected override void OnDoWork()
			{
				try
				{
					IPimcManager3 pimcManager = UnsafeNativeMethods.PimcManager;
					uint num;
					pimcManager.GetTabletCount(out num);
					TabletDeviceInfo[] array = new TabletDeviceInfo[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						IPimcTablet3 pimcTablet;
						pimcManager.GetTablet(num2, out pimcTablet);
						array[(int)num2] = PenThreadWorker.GetTabletInfoHelper(pimcTablet);
					}
					this._tabletDevicesInfo = array;
				}
				catch (Exception e) when (PenThreadWorker.IsKnownException(e))
				{
				}
			}

			// Token: 0x04002345 RID: 9029
			private TabletDeviceInfo[] _tabletDevicesInfo = Array.Empty<TabletDeviceInfo>();
		}

		// Token: 0x0200052A RID: 1322
		private class WorkerOperationCreateContext : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003612 RID: 13842 RVA: 0x00142E1F File Offset: 0x0014141F
			internal WorkerOperationCreateContext(IntPtr hwnd, IPimcTablet3 pimcTablet)
			{
				this._hwnd = hwnd;
				this._pimcTablet = pimcTablet;
			}

			// Token: 0x17000B14 RID: 2836
			// (get) Token: 0x06003613 RID: 13843 RVA: 0x00142E35 File Offset: 0x00141435
			internal PenContextInfo Result
			{
				get
				{
					return this._result;
				}
			}

			// Token: 0x06003614 RID: 13844 RVA: 0x00142E40 File Offset: 0x00141440
			protected override void OnDoWork()
			{
				try
				{
					IPimcContext3 pimcContext;
					int contextId;
					long num;
					this._pimcTablet.CreateContext(this._hwnd, true, 250U, out pimcContext, out contextId, out num);
					PenContextInfo result;
					result.ContextId = contextId;
					result.PimcContext = new SecurityCriticalDataClass<IPimcContext3>(pimcContext);
					result.CommHandle = new SecurityCriticalDataClass<IntPtr>((IntPtr.Size == 4) ? new IntPtr((int)num) : new IntPtr(num));
					result.WispContextKey = UnsafeNativeMethods.QueryWispContextKey(pimcContext);
					this._result = result;
				}
				catch (Exception e) when (PenThreadWorker.IsKnownException(e))
				{
				}
			}

			// Token: 0x04002346 RID: 9030
			private IntPtr _hwnd;

			// Token: 0x04002347 RID: 9031
			private IPimcTablet3 _pimcTablet;

			// Token: 0x04002348 RID: 9032
			private PenContextInfo _result;
		}

		// Token: 0x0200052B RID: 1323
		private class WorkerOperationAcquireTabletLocks : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003615 RID: 13845 RVA: 0x00142EE4 File Offset: 0x001414E4
			internal WorkerOperationAcquireTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
			{
				this._tablet = tablet;
				this._wispTabletKey = wispTabletKey;
			}

			// Token: 0x17000B15 RID: 2837
			// (get) Token: 0x06003616 RID: 13846 RVA: 0x00142EFA File Offset: 0x001414FA
			// (set) Token: 0x06003617 RID: 13847 RVA: 0x00142F02 File Offset: 0x00141502
			internal bool Result { get; private set; }

			// Token: 0x06003618 RID: 13848 RVA: 0x00142F0B File Offset: 0x0014150B
			protected override void OnDoWork()
			{
				UnsafeNativeMethods.AcquireTabletExternalLock(this._tablet);
				UnsafeNativeMethods.CheckedLockWispObjectFromGit(this._wispTabletKey);
				this.Result = true;
			}

			// Token: 0x0400234A RID: 9034
			private IPimcTablet3 _tablet;

			// Token: 0x0400234B RID: 9035
			private uint _wispTabletKey;
		}

		// Token: 0x0200052C RID: 1324
		private class WorkerOperationReleaseTabletLocks : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003619 RID: 13849 RVA: 0x00142F2A File Offset: 0x0014152A
			internal WorkerOperationReleaseTabletLocks(IPimcTablet3 tablet, uint wispTabletKey)
			{
				this._tablet = tablet;
				this._wispTabletKey = wispTabletKey;
			}

			// Token: 0x17000B16 RID: 2838
			// (get) Token: 0x0600361A RID: 13850 RVA: 0x00142F40 File Offset: 0x00141540
			// (set) Token: 0x0600361B RID: 13851 RVA: 0x00142F48 File Offset: 0x00141548
			internal bool Result { get; private set; }

			// Token: 0x0600361C RID: 13852 RVA: 0x00142F51 File Offset: 0x00141551
			protected override void OnDoWork()
			{
				UnsafeNativeMethods.CheckedUnlockWispObjectFromGit(this._wispTabletKey);
				UnsafeNativeMethods.ReleaseTabletExternalLock(this._tablet);
				this.Result = true;
			}

			// Token: 0x0400234D RID: 9037
			private IPimcTablet3 _tablet;

			// Token: 0x0400234E RID: 9038
			private uint _wispTabletKey;
		}

		// Token: 0x0200052D RID: 1325
		private class WorkerOperationRefreshCursorInfo : PenThreadWorker.WorkerOperation
		{
			// Token: 0x0600361D RID: 13853 RVA: 0x00142F70 File Offset: 0x00141570
			internal WorkerOperationRefreshCursorInfo(IPimcTablet3 pimcTablet)
			{
				this._pimcTablet = pimcTablet;
			}

			// Token: 0x17000B17 RID: 2839
			// (get) Token: 0x0600361E RID: 13854 RVA: 0x00142F8A File Offset: 0x0014158A
			internal StylusDeviceInfo[] StylusDevicesInfo
			{
				get
				{
					return this._stylusDevicesInfo;
				}
			}

			// Token: 0x0600361F RID: 13855 RVA: 0x00142F94 File Offset: 0x00141594
			protected override void OnDoWork()
			{
				try
				{
					this._pimcTablet.RefreshCursorInfo();
					this._stylusDevicesInfo = PenThreadWorker.GetStylusDevicesInfo(this._pimcTablet);
				}
				catch (Exception e) when (PenThreadWorker.IsKnownException(e))
				{
				}
			}

			// Token: 0x0400234F RID: 9039
			private IPimcTablet3 _pimcTablet;

			// Token: 0x04002350 RID: 9040
			private StylusDeviceInfo[] _stylusDevicesInfo = Array.Empty<StylusDeviceInfo>();
		}

		// Token: 0x0200052E RID: 1326
		private class WorkerOperationGetTabletInfo : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003620 RID: 13856 RVA: 0x00142FE8 File Offset: 0x001415E8
			internal WorkerOperationGetTabletInfo(uint index)
			{
				this._index = index;
			}

			// Token: 0x17000B18 RID: 2840
			// (get) Token: 0x06003621 RID: 13857 RVA: 0x00143002 File Offset: 0x00141602
			internal TabletDeviceInfo TabletDeviceInfo
			{
				get
				{
					return this._tabletDeviceInfo;
				}
			}

			// Token: 0x06003622 RID: 13858 RVA: 0x0014300C File Offset: 0x0014160C
			protected override void OnDoWork()
			{
				try
				{
					IPimcTablet3 pimcTablet;
					UnsafeNativeMethods.PimcManager.GetTablet(this._index, out pimcTablet);
					this._tabletDeviceInfo = PenThreadWorker.GetTabletInfoHelper(pimcTablet);
				}
				catch (Exception e) when (PenThreadWorker.IsKnownException(e))
				{
				}
			}

			// Token: 0x04002351 RID: 9041
			private uint _index;

			// Token: 0x04002352 RID: 9042
			private TabletDeviceInfo _tabletDeviceInfo = new TabletDeviceInfo();
		}

		// Token: 0x0200052F RID: 1327
		private class WorkerOperationWorkerGetUpdatedSizes : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003623 RID: 13859 RVA: 0x00143064 File Offset: 0x00141664
			internal WorkerOperationWorkerGetUpdatedSizes(IPimcTablet3 pimcTablet)
			{
				this._pimcTablet = pimcTablet;
			}

			// Token: 0x17000B19 RID: 2841
			// (get) Token: 0x06003624 RID: 13860 RVA: 0x001430B7 File Offset: 0x001416B7
			internal TabletDeviceSizeInfo TabletDeviceSizeInfo
			{
				get
				{
					return this._tabletDeviceSizeInfo;
				}
			}

			// Token: 0x06003625 RID: 13861 RVA: 0x001430C0 File Offset: 0x001416C0
			protected override void OnDoWork()
			{
				try
				{
					int num;
					int num2;
					int num3;
					int num4;
					this._pimcTablet.GetTabletAndDisplaySize(out num, out num2, out num3, out num4);
					this._tabletDeviceSizeInfo = new TabletDeviceSizeInfo(new Size((double)num, (double)num2), new Size((double)num3, (double)num4));
				}
				catch (Exception e) when (PenThreadWorker.IsKnownException(e))
				{
				}
			}

			// Token: 0x04002353 RID: 9043
			private IPimcTablet3 _pimcTablet;

			// Token: 0x04002354 RID: 9044
			private TabletDeviceSizeInfo _tabletDeviceSizeInfo = new TabletDeviceSizeInfo(new Size(1.0, 1.0), new Size(1.0, 1.0));
		}

		// Token: 0x02000530 RID: 1328
		private class WorkerOperationAddContext : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003626 RID: 13862 RVA: 0x00143128 File Offset: 0x00141728
			internal WorkerOperationAddContext(PenContext penContext, PenThreadWorker penThreadWorker)
			{
				this._newPenContext = penContext;
				this._penThreadWorker = penThreadWorker;
			}

			// Token: 0x17000B1A RID: 2842
			// (get) Token: 0x06003627 RID: 13863 RVA: 0x0014313E File Offset: 0x0014173E
			internal bool Result
			{
				get
				{
					return this._result;
				}
			}

			// Token: 0x06003628 RID: 13864 RVA: 0x00143146 File Offset: 0x00141746
			protected override void OnDoWork()
			{
				this._result = this._penThreadWorker.AddPenContext(this._newPenContext);
			}

			// Token: 0x04002355 RID: 9045
			private PenContext _newPenContext;

			// Token: 0x04002356 RID: 9046
			private PenThreadWorker _penThreadWorker;

			// Token: 0x04002357 RID: 9047
			private bool _result;
		}

		// Token: 0x02000531 RID: 1329
		private class WorkerOperationRemoveContext : PenThreadWorker.WorkerOperation
		{
			// Token: 0x06003629 RID: 13865 RVA: 0x0014315F File Offset: 0x0014175F
			internal WorkerOperationRemoveContext(PenContext penContext, PenThreadWorker penThreadWorker)
			{
				this._penContextToRemove = penContext;
				this._penThreadWorker = penThreadWorker;
			}

			// Token: 0x17000B1B RID: 2843
			// (get) Token: 0x0600362A RID: 13866 RVA: 0x00143175 File Offset: 0x00141775
			internal bool Result
			{
				get
				{
					return this._result;
				}
			}

			// Token: 0x0600362B RID: 13867 RVA: 0x0014317D File Offset: 0x0014177D
			protected override void OnDoWork()
			{
				this._result = this._penThreadWorker.RemovePenContext(this._penContextToRemove);
			}

			// Token: 0x04002358 RID: 9048
			private PenContext _penContextToRemove;

			// Token: 0x04002359 RID: 9049
			private PenThreadWorker _penThreadWorker;

			// Token: 0x0400235A RID: 9050
			private bool _result;
		}
	}
}
