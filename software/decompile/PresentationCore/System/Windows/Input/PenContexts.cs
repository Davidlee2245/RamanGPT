using System;
using System.Collections.Generic;
using System.Windows.Input.StylusPlugIns;
using System.Windows.Input.StylusWisp;
using System.Windows.Input.Tracing;
using System.Windows.Interop;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200051C RID: 1308
	internal sealed class PenContexts
	{
		// Token: 0x0600353F RID: 13631 RVA: 0x0013EBA0 File Offset: 0x0013D1A0
		internal PenContexts(WispLogic stylusLogic, PresentationSource inputSource)
		{
			HwndSource hwndSource = inputSource as HwndSource;
			if (hwndSource == null || IntPtr.Zero == hwndSource.CriticalHandle)
			{
				throw new InvalidOperationException(SR.Get("Stylus_PenContextFailure"));
			}
			this._stylusLogic = stylusLogic;
			this._inputSource = new SecurityCriticalData<HwndSource>(hwndSource);
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x0013EC28 File Offset: 0x0013D228
		internal void Enable()
		{
			if (this._contexts == null)
			{
				this._contexts = this._stylusLogic.WispTabletDevices.CreateContexts(this._inputSource.Value.CriticalHandle, this);
				PenContext[] contexts = this._contexts;
				for (int i = 0; i < contexts.Length; i++)
				{
					contexts[i].Enable();
				}
			}
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x0013EC84 File Offset: 0x0013D284
		internal void Disable(bool shutdownWorkerThread)
		{
			if (this._contexts != null)
			{
				PenContext[] contexts = this._contexts;
				for (int i = 0; i < contexts.Length; i++)
				{
					contexts[i].Disable(shutdownWorkerThread);
				}
				this._contexts = null;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x0013ECBE File Offset: 0x0013D2BE
		// (set) Token: 0x06003543 RID: 13635 RVA: 0x0013ECC6 File Offset: 0x0013D2C6
		internal bool IsWindowDisabled
		{
			get
			{
				return this._isWindowDisabled;
			}
			set
			{
				this._isWindowDisabled = value;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x0013ECCF File Offset: 0x0013D2CF
		// (set) Token: 0x06003545 RID: 13637 RVA: 0x0013ECD7 File Offset: 0x0013D2D7
		internal Point DestroyedLocation
		{
			get
			{
				return this._destroyedLocation;
			}
			set
			{
				this._destroyedLocation = value;
			}
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x0013ECE0 File Offset: 0x0013D2E0
		internal void OnPenDown(PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this.ProcessInput(RawStylusActions.Down, penContext, tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x0013ECF0 File Offset: 0x0013D2F0
		internal void OnPenUp(PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this.ProcessInput(RawStylusActions.Up, penContext, tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x0013ED00 File Offset: 0x0013D300
		internal void OnPackets(PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this.ProcessInput(RawStylusActions.Move, penContext, tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x0013ED11 File Offset: 0x0013D311
		internal void OnInAirPackets(PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this.ProcessInput(RawStylusActions.InAirMove, penContext, tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x0013ED22 File Offset: 0x0013D322
		internal void OnPenInRange(PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this.ProcessInput(RawStylusActions.InRange, penContext, tabletDeviceId, stylusPointerId, data, timestamp);
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x0013ED33 File Offset: 0x0013D333
		internal void OnPenOutOfRange(PenContext penContext, int tabletDeviceId, int stylusPointerId, int timestamp)
		{
			this.ProcessInput(RawStylusActions.OutOfRange, penContext, tabletDeviceId, stylusPointerId, new int[0], timestamp);
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x0013ED4C File Offset: 0x0013D34C
		internal void OnSystemEvent(PenContext penContext, int tabletDeviceId, int stylusPointerId, int timestamp, SystemGesture id, int gestureX, int gestureY, int buttonState)
		{
			this._stylusLogic.ProcessSystemEvent(penContext, tabletDeviceId, stylusPointerId, timestamp, id, gestureX, gestureY, buttonState, this._inputSource.Value);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x0013ED7C File Offset: 0x0013D37C
		private void ProcessInput(RawStylusActions actions, PenContext penContext, int tabletDeviceId, int stylusPointerId, int[] data, int timestamp)
		{
			this._stylusLogic.ProcessInput(actions, penContext, tabletDeviceId, stylusPointerId, data, timestamp, this._inputSource.Value);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x0013EDA0 File Offset: 0x0013D3A0
		internal PenContext GetTabletDeviceIDPenContext(int tabletDeviceId)
		{
			if (this._contexts != null)
			{
				for (int i = 0; i < this._contexts.Length; i++)
				{
					PenContext penContext = this._contexts[i];
					if (penContext.TabletDeviceId == tabletDeviceId)
					{
						return penContext;
					}
				}
			}
			return null;
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x0013EDE0 File Offset: 0x0013D3E0
		internal bool ConsiderInRange(int timestamp)
		{
			if (this._contexts != null)
			{
				for (int i = 0; i < this._contexts.Length; i++)
				{
					PenContext penContext = this._contexts[i];
					if (penContext.QueuedInRangeCount > 0 || Math.Abs(timestamp - penContext.LastInRangeTime) <= 500)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x0013EE34 File Offset: 0x0013D434
		internal void AddContext(uint index)
		{
			if (this._contexts != null && (ulong)index <= (ulong)((long)this._contexts.Length) && this._inputSource.Value.CriticalHandle != IntPtr.Zero)
			{
				PenContext[] array = new PenContext[this._contexts.Length + 1];
				uint num = (uint)(this._contexts.Length - (int)index);
				Array.Copy(this._contexts, 0L, array, 0L, (long)((ulong)index));
				PenContext penContext = this._stylusLogic.TabletDevices[(int)index].As<WispTabletDevice>().CreateContext(this._inputSource.Value.CriticalHandle, this);
				array[(int)index] = penContext;
				Array.Copy(this._contexts, (long)((ulong)index), array, (long)((ulong)(index + 1U)), (long)((ulong)num));
				this._contexts = array;
				penContext.Enable();
			}
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x0013EEFC File Offset: 0x0013D4FC
		internal void RemoveContext(uint index)
		{
			if (this._contexts != null && (ulong)index < (ulong)((long)this._contexts.Length))
			{
				PenContext penContext = this._contexts[(int)index];
				PenContext[] array = new PenContext[this._contexts.Length - 1];
				uint num = (uint)(this._contexts.Length - (int)index - 1);
				Array.Copy(this._contexts, 0L, array, 0L, (long)((ulong)index));
				Array.Copy(this._contexts, (long)((ulong)(index + 1U)), array, (long)((ulong)index), (long)((ulong)num));
				penContext.Disable(false);
				this._contexts = array;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003552 RID: 13650 RVA: 0x0013EF78 File Offset: 0x0013D578
		internal object SyncRoot
		{
			get
			{
				return this.__rtiLock;
			}
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x0013EF80 File Offset: 0x0013D580
		internal void AddStylusPlugInCollection(StylusPlugInCollection pic)
		{
			this._plugInCollectionList.Insert(this.FindZOrderIndex(pic), pic);
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x0013EF95 File Offset: 0x0013D595
		internal void RemoveStylusPlugInCollection(StylusPlugInCollection pic)
		{
			this._plugInCollectionList.Remove(pic);
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x0013EFA4 File Offset: 0x0013D5A4
		internal int FindZOrderIndex(StylusPlugInCollection spicAdding)
		{
			DependencyObject dependencyObject = spicAdding.Element;
			int i;
			for (i = 0; i < this._plugInCollectionList.Count; i++)
			{
				DependencyObject dependencyObject2 = this._plugInCollectionList[i].Element;
				if (VisualTreeHelper.IsAncestorOf(dependencyObject, dependencyObject2))
				{
					for (i++; i < this._plugInCollectionList.Count; i++)
					{
						dependencyObject2 = this._plugInCollectionList[i].Element;
						if (!VisualTreeHelper.IsAncestorOf(dependencyObject, dependencyObject2))
						{
							break;
						}
					}
					return i;
				}
				DependencyObject dependencyObject3 = VisualTreeHelper.FindCommonAncestor(dependencyObject, dependencyObject2);
				if (dependencyObject3 != null)
				{
					if (dependencyObject2 == dependencyObject3)
					{
						return i;
					}
					while (VisualTreeHelper.GetParentInternal(dependencyObject) != dependencyObject3)
					{
						dependencyObject = VisualTreeHelper.GetParentInternal(dependencyObject);
					}
					while (VisualTreeHelper.GetParentInternal(dependencyObject2) != dependencyObject3)
					{
						dependencyObject2 = VisualTreeHelper.GetParentInternal(dependencyObject2);
					}
					int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject3);
					for (int j = 0; j < childrenCount; j++)
					{
						DependencyObject child = VisualTreeHelper.GetChild(dependencyObject3, j);
						if (child == dependencyObject)
						{
							return i;
						}
						if (child == dependencyObject2)
						{
							break;
						}
					}
				}
			}
			return i;
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x0013F088 File Offset: 0x0013D688
		internal StylusPlugInCollection InvokeStylusPluginCollectionForMouse(RawStylusInputReport inputReport, IInputElement directlyOver, StylusPlugInCollection currentPlugInCollection)
		{
			StylusPlugInCollection stylusPlugInCollection = null;
			object _rtiLock = this.__rtiLock;
			lock (_rtiLock)
			{
				if (directlyOver != null)
				{
					UIElement uielement = InputElement.GetContainingUIElement(directlyOver as DependencyObject) as UIElement;
					if (uielement != null)
					{
						stylusPlugInCollection = this.FindPlugInCollection(uielement);
					}
				}
				if (currentPlugInCollection != null && currentPlugInCollection != stylusPlugInCollection)
				{
					RawStylusInput rawStylusInput = new RawStylusInput(inputReport, currentPlugInCollection.ViewToElement, currentPlugInCollection);
					currentPlugInCollection.FireEnterLeave(false, rawStylusInput, true);
					this._stylusLogic.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.StylusPluginsUsed;
				}
				if (stylusPlugInCollection != null)
				{
					RawStylusInput rawStylusInput2 = new RawStylusInput(inputReport, stylusPlugInCollection.ViewToElement, stylusPlugInCollection);
					inputReport.RawStylusInput = rawStylusInput2;
					if (stylusPlugInCollection != currentPlugInCollection)
					{
						stylusPlugInCollection.FireEnterLeave(true, rawStylusInput2, true);
					}
					stylusPlugInCollection.FireRawStylusInput(rawStylusInput2);
					this._stylusLogic.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.StylusPluginsUsed;
					foreach (RawStylusInputCustomData rawStylusInputCustomData in rawStylusInput2.CustomDataList)
					{
						rawStylusInputCustomData.Owner.FireCustomData(rawStylusInputCustomData.Data, inputReport.Actions, true);
					}
				}
			}
			return stylusPlugInCollection;
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x0013F1C0 File Offset: 0x0013D7C0
		internal void InvokeStylusPluginCollection(RawStylusInputReport inputReport)
		{
			object _rtiLock = this.__rtiLock;
			lock (_rtiLock)
			{
				RawStylusActions actions = inputReport.Actions;
				if (actions == RawStylusActions.Down || actions == RawStylusActions.Up || actions == RawStylusActions.Move)
				{
					StylusPlugInCollection stylusPlugInCollection = this.TargetPlugInCollection(inputReport);
					WispStylusDevice wispStylusDevice = inputReport.StylusDevice.As<WispStylusDevice>();
					StylusPlugInCollection currentNonVerifiedTarget = wispStylusDevice.CurrentNonVerifiedTarget;
					if (currentNonVerifiedTarget != null && currentNonVerifiedTarget != stylusPlugInCollection)
					{
						GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
						generalTransformGroup.Children.Add(new MatrixTransform(this._stylusLogic.GetTabletToViewTransform(wispStylusDevice.TabletDevice)));
						generalTransformGroup.Children.Add(currentNonVerifiedTarget.ViewToElement);
						generalTransformGroup.Freeze();
						RawStylusInput rawStylusInput = new RawStylusInput(inputReport, generalTransformGroup, currentNonVerifiedTarget);
						currentNonVerifiedTarget.FireEnterLeave(false, rawStylusInput, false);
						this._stylusLogic.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.StylusPluginsUsed;
						wispStylusDevice.CurrentNonVerifiedTarget = null;
					}
					if (stylusPlugInCollection != null)
					{
						GeneralTransformGroup generalTransformGroup2 = new GeneralTransformGroup();
						generalTransformGroup2.Children.Add(new MatrixTransform(this._stylusLogic.GetTabletToViewTransform(wispStylusDevice.TabletDevice)));
						generalTransformGroup2.Children.Add(stylusPlugInCollection.ViewToElement);
						generalTransformGroup2.Freeze();
						RawStylusInput rawStylusInput2 = new RawStylusInput(inputReport, generalTransformGroup2, stylusPlugInCollection);
						inputReport.RawStylusInput = rawStylusInput2;
						if (stylusPlugInCollection != currentNonVerifiedTarget)
						{
							wispStylusDevice.CurrentNonVerifiedTarget = stylusPlugInCollection;
							stylusPlugInCollection.FireEnterLeave(true, rawStylusInput2, false);
						}
						stylusPlugInCollection.FireRawStylusInput(rawStylusInput2);
						this._stylusLogic.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.StylusPluginsUsed;
					}
				}
			}
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x0013F354 File Offset: 0x0013D954
		internal StylusPlugInCollection TargetPlugInCollection(RawStylusInputReport inputReport)
		{
			WispStylusDevice wispStylusDevice = inputReport.StylusDevice.As<WispStylusDevice>();
			bool flag = false;
			StylusPlugInCollection stylusPlugInCollection = wispStylusDevice.GetCapturedPlugInCollection(ref flag);
			int inputArrayLengthPerPoint = inputReport.PenContext.StylusPointDescription.GetInputArrayLengthPerPoint();
			if (flag && !this._plugInCollectionList.Contains(stylusPlugInCollection))
			{
				flag = false;
			}
			if (!flag && inputReport.Data != null && inputReport.Data.Length >= inputArrayLengthPerPoint)
			{
				int[] data = inputReport.Data;
				Point point = new Point((double)data[data.Length - inputArrayLengthPerPoint], (double)data[data.Length - inputArrayLengthPerPoint + 1]);
				point *= wispStylusDevice.TabletDevice.TabletDeviceImpl.TabletToScreen;
				point.X = (double)((int)Math.Round(point.X));
				point.Y = (double)((int)Math.Round(point.Y));
				point = this._stylusLogic.MeasureUnitsFromDeviceUnits(point);
				stylusPlugInCollection = this.HittestPlugInCollection(point);
			}
			return stylusPlugInCollection;
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x0013F440 File Offset: 0x0013DA40
		internal StylusPlugInCollection FindPlugInCollection(UIElement element)
		{
			foreach (StylusPlugInCollection stylusPlugInCollection in this._plugInCollectionList)
			{
				if (stylusPlugInCollection.Element == element || stylusPlugInCollection.Element.IsAncestorOf(element))
				{
					return stylusPlugInCollection;
				}
			}
			return null;
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x0013F4AC File Offset: 0x0013DAAC
		private StylusPlugInCollection HittestPlugInCollection(Point pt)
		{
			foreach (StylusPlugInCollection stylusPlugInCollection in this._plugInCollectionList)
			{
				if (stylusPlugInCollection.IsHit(pt))
				{
					return stylusPlugInCollection;
				}
			}
			return null;
		}

		// Token: 0x040022EA RID: 8938
		internal SecurityCriticalData<HwndSource> _inputSource;

		// Token: 0x040022EB RID: 8939
		private WispLogic _stylusLogic;

		// Token: 0x040022EC RID: 8940
		private object __rtiLock = new object();

		// Token: 0x040022ED RID: 8941
		private List<StylusPlugInCollection> _plugInCollectionList = new List<StylusPlugInCollection>();

		// Token: 0x040022EE RID: 8942
		private PenContext[] _contexts;

		// Token: 0x040022EF RID: 8943
		private bool _isWindowDisabled;

		// Token: 0x040022F0 RID: 8944
		private Point _destroyedLocation = new Point(0.0, 0.0);
	}
}
