using System;
using System.Collections.Generic;
using System.Windows.Ink;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal.Ink;
using MS.Internal.PresentationCore;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x0200054B RID: 1355
	public class DynamicRenderer : StylusPlugIn
	{
		// Token: 0x060036F5 RID: 14069 RVA: 0x0014681C File Offset: 0x00144E1C
		public DynamicRenderer()
		{
			this._zeroSizedFrozenRect = new RectangleGeometry(new Rect(0.0, 0.0, 0.0, 0.0));
			this._zeroSizedFrozenRect.Freeze();
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x0014689C File Offset: 0x00144E9C
		public virtual void Reset(StylusDevice stylusDevice, StylusPointCollection stylusPoints)
		{
			if (this._mainContainerVisual == null || this._applicationDispatcher == null || !base.IsActiveForInput)
			{
				return;
			}
			this._applicationDispatcher.VerifyAccess();
			if ((stylusDevice != null) ? stylusDevice.InAir : (Mouse.PrimaryDevice.LeftButton == MouseButtonState.Released))
			{
				throw new ArgumentException(SR.Get("Stylus_MustBeDownToCallReset"), "stylusDevice");
			}
			using (this._applicationDispatcher.DisableProcessing())
			{
				object _siLock = this.__siLock;
				lock (_siLock)
				{
					this.AbortAllStrokes();
					DynamicRenderer.StrokeInfo strokeInfo = new DynamicRenderer.StrokeInfo(this.DrawingAttributes, (stylusDevice != null) ? stylusDevice.Id : 0, Environment.TickCount, this.GetCurrentHostVisual());
					this._strokeInfoList.Add(strokeInfo);
					strokeInfo.IsReset = true;
					if (stylusPoints != null)
					{
						this.RenderPackets(stylusPoints, strokeInfo);
					}
				}
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060036F7 RID: 14071 RVA: 0x00146998 File Offset: 0x00144F98
		public Visual RootVisual
		{
			get
			{
				if (this._mainContainerVisual == null)
				{
					this.CreateInkingVisuals();
				}
				return this._mainContainerVisual;
			}
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x001469AE File Offset: 0x00144FAE
		protected override void OnAdded()
		{
			this._applicationDispatcher = base.Element.Dispatcher;
			if (base.IsActiveForInput)
			{
				this.CreateRealTimeVisuals();
			}
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x001469CF File Offset: 0x00144FCF
		protected override void OnRemoved()
		{
			this.DestroyRealTimeVisuals();
			this._applicationDispatcher = null;
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x001469DE File Offset: 0x00144FDE
		protected override void OnIsActiveForInputChanged()
		{
			if (base.IsActiveForInput)
			{
				this.CreateRealTimeVisuals();
				return;
			}
			this.DestroyRealTimeVisuals();
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x001469F5 File Offset: 0x00144FF5
		protected override void OnStylusEnter(RawStylusInput rawStylusInput, bool confirmed)
		{
			this.HandleStylusEnterLeave(rawStylusInput, true, confirmed);
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x00146A00 File Offset: 0x00145000
		protected override void OnStylusLeave(RawStylusInput rawStylusInput, bool confirmed)
		{
			this.HandleStylusEnterLeave(rawStylusInput, false, confirmed);
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x00146A0C File Offset: 0x0014500C
		private void HandleStylusEnterLeave(RawStylusInput rawStylusInput, bool isEnter, bool isConfirmed)
		{
			if (isConfirmed)
			{
				DynamicRenderer.StrokeInfo strokeInfo = this.FindStrokeInfo(rawStylusInput.Timestamp);
				if (strokeInfo != null && rawStylusInput.StylusDeviceId == strokeInfo.StylusId && ((isEnter && rawStylusInput.Timestamp > strokeInfo.StartTime) || (!isEnter && !strokeInfo.SeenUp)))
				{
					this.TransitionStrokeVisuals(strokeInfo, true);
				}
			}
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x00146A5E File Offset: 0x0014505E
		protected override void OnEnabledChanged()
		{
			if (!base.Enabled)
			{
				this.AbortAllStrokes();
			}
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x00146A70 File Offset: 0x00145070
		protected override void OnStylusDown(RawStylusInput rawStylusInput)
		{
			if (this._mainContainerVisual != null)
			{
				object _siLock = this.__siLock;
				DynamicRenderer.StrokeInfo strokeInfo;
				lock (_siLock)
				{
					strokeInfo = this.FindStrokeInfo(rawStylusInput.Timestamp);
					if (strokeInfo != null)
					{
						return;
					}
					strokeInfo = new DynamicRenderer.StrokeInfo(this.DrawingAttributes, rawStylusInput.StylusDeviceId, rawStylusInput.Timestamp, this.GetCurrentHostVisual());
					this._strokeInfoList.Add(strokeInfo);
				}
				rawStylusInput.NotifyWhenProcessed(strokeInfo);
				this.RenderPackets(rawStylusInput.GetStylusPoints(), strokeInfo);
			}
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x00146B04 File Offset: 0x00145104
		protected override void OnStylusMove(RawStylusInput rawStylusInput)
		{
			if (this._mainContainerVisual != null)
			{
				DynamicRenderer.StrokeInfo strokeInfo = this.FindStrokeInfo(rawStylusInput.Timestamp);
				if (strokeInfo != null && strokeInfo.StylusId == rawStylusInput.StylusDeviceId && strokeInfo.IsTimestampAfter(rawStylusInput.Timestamp))
				{
					strokeInfo.LastTime = rawStylusInput.Timestamp;
					this.RenderPackets(rawStylusInput.GetStylusPoints(), strokeInfo);
				}
			}
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x00146B60 File Offset: 0x00145160
		protected override void OnStylusUp(RawStylusInput rawStylusInput)
		{
			if (this._mainContainerVisual != null)
			{
				DynamicRenderer.StrokeInfo strokeInfo = this.FindStrokeInfo(rawStylusInput.Timestamp);
				if (strokeInfo != null && (strokeInfo.StylusId == rawStylusInput.StylusDeviceId || (rawStylusInput.StylusDeviceId == 0 && (strokeInfo.IsReset || (strokeInfo.IsTimestampAfter(rawStylusInput.Timestamp) && this.IsStylusUp(strokeInfo.StylusId))))))
				{
					strokeInfo.SeenUp = true;
					strokeInfo.LastTime = rawStylusInput.Timestamp;
					rawStylusInput.NotifyWhenProcessed(strokeInfo);
				}
			}
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x00146BDC File Offset: 0x001451DC
		private bool IsStylusUp(int stylusId)
		{
			TabletDeviceCollection tabletDevices = Tablet.TabletDevices;
			for (int i = 0; i < tabletDevices.Count; i++)
			{
				TabletDevice tabletDevice = tabletDevices[i];
				for (int j = 0; j < tabletDevice.StylusDevices.Count; j++)
				{
					StylusDevice stylusDevice = tabletDevice.StylusDevices[j];
					if (stylusId == stylusDevice.Id)
					{
						return stylusDevice.InAir;
					}
				}
			}
			return true;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x00146C40 File Offset: 0x00145240
		private void OnRenderComplete()
		{
			DynamicRenderer.StrokeInfo renderCompleteStrokeInfo = this._renderCompleteStrokeInfo;
			if (renderCompleteStrokeInfo != null)
			{
				if (renderCompleteStrokeInfo.StrokeHV.Clip == null)
				{
					this.TransitionComplete(renderCompleteStrokeInfo);
					this._renderCompleteStrokeInfo = null;
					return;
				}
				this.RemoveDynamicRendererVisualAndNotifyWhenDone(renderCompleteStrokeInfo);
			}
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x00146C7C File Offset: 0x0014527C
		private void RemoveDynamicRendererVisualAndNotifyWhenDone(DynamicRenderer.StrokeInfo si)
		{
			if (si != null)
			{
				DynamicRendererThreadManager renderingThread = this._renderingThread;
				if (renderingThread != null)
				{
					renderingThread.ThreadDispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
					{
						if (si.StrokeRTICV != null)
						{
							if (this._onDRThreadRenderComplete == null)
							{
								this._onDRThreadRenderComplete = new EventHandler(this.OnDRThreadRenderComplete);
							}
							this._renderCompleteDRThreadStrokeInfoList.Enqueue(si);
							if (!this._waitingForDRThreadRenderComplete)
							{
								((ContainerVisual)si.StrokeHV.VisualTarget.RootVisual).Children.Remove(si.StrokeRTICV);
								si.StrokeRTICV = null;
								MediaContext.From(renderingThread.ThreadDispatcher).RenderComplete += this._onDRThreadRenderComplete;
								this._waitingForDRThreadRenderComplete = true;
							}
						}
						else
						{
							this.NotifyAppOfDRThreadRenderComplete(si);
						}
						return null;
					}), null);
				}
			}
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x00146CDC File Offset: 0x001452DC
		private void NotifyAppOfDRThreadRenderComplete(DynamicRenderer.StrokeInfo si)
		{
			Dispatcher applicationDispatcher = this._applicationDispatcher;
			if (applicationDispatcher != null)
			{
				applicationDispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
				{
					if (si == this._renderCompleteStrokeInfo)
					{
						if (si.StrokeHV.Clip != null)
						{
							si.StrokeHV.Clip = null;
							this.NotifyOnNextRenderComplete();
						}
						else
						{
							this.TransitionComplete(si);
						}
					}
					else
					{
						this.TransitionComplete(si);
					}
					return null;
				}), null);
			}
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x00146D20 File Offset: 0x00145320
		private void OnDRThreadRenderComplete(object sender, EventArgs e)
		{
			DynamicRendererThreadManager renderingThread = this._renderingThread;
			if (renderingThread != null)
			{
				Dispatcher threadDispatcher = renderingThread.ThreadDispatcher;
				if (threadDispatcher != null)
				{
					if (this._renderCompleteDRThreadStrokeInfoList.Count > 0)
					{
						DynamicRenderer.StrokeInfo si = this._renderCompleteDRThreadStrokeInfoList.Dequeue();
						this.NotifyAppOfDRThreadRenderComplete(si);
					}
					if (this._renderCompleteDRThreadStrokeInfoList.Count == 0)
					{
						MediaContext.From(threadDispatcher).RenderComplete -= this._onDRThreadRenderComplete;
						this._waitingForDRThreadRenderComplete = false;
						return;
					}
					DynamicRenderer.StrokeInfo siNext = this._renderCompleteDRThreadStrokeInfoList.Peek();
					if (siNext.StrokeRTICV != null)
					{
						threadDispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
						{
							((ContainerVisual)siNext.StrokeHV.VisualTarget.RootVisual).Children.Remove(siNext.StrokeRTICV);
							siNext.StrokeRTICV = null;
							return null;
						}), null);
					}
				}
			}
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x00146DCC File Offset: 0x001453CC
		protected override void OnStylusDownProcessed(object callbackData, bool targetVerified)
		{
			DynamicRenderer.StrokeInfo strokeInfo = callbackData as DynamicRenderer.StrokeInfo;
			if (strokeInfo == null)
			{
				return;
			}
			if (!targetVerified)
			{
				this.TransitionStrokeVisuals(strokeInfo, true);
			}
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x00146DF0 File Offset: 0x001453F0
		protected override void OnStylusUpProcessed(object callbackData, bool targetVerified)
		{
			DynamicRenderer.StrokeInfo strokeInfo = callbackData as DynamicRenderer.StrokeInfo;
			if (strokeInfo == null)
			{
				return;
			}
			this.TransitionStrokeVisuals(strokeInfo, !targetVerified);
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x00146E14 File Offset: 0x00145414
		private void OnInternalRenderComplete(object sender, EventArgs e)
		{
			MediaContext.From(this._applicationDispatcher).RenderComplete -= this._onRenderComplete;
			this._waitingForRenderComplete = false;
			using (this._applicationDispatcher.DisableProcessing())
			{
				this.OnRenderComplete();
			}
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x00146E70 File Offset: 0x00145470
		private void NotifyOnNextRenderComplete()
		{
			if (this._applicationDispatcher == null)
			{
				return;
			}
			this._applicationDispatcher.VerifyAccess();
			if (this._onRenderComplete == null)
			{
				this._onRenderComplete = new EventHandler(this.OnInternalRenderComplete);
			}
			if (!this._waitingForRenderComplete)
			{
				MediaContext.From(this._applicationDispatcher).RenderComplete += this._onRenderComplete;
				this._waitingForRenderComplete = true;
			}
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x00146ED0 File Offset: 0x001454D0
		protected virtual void OnDraw(DrawingContext drawingContext, StylusPointCollection stylusPoints, Geometry geometry, Brush fillBrush)
		{
			if (drawingContext == null)
			{
				throw new ArgumentNullException("drawingContext");
			}
			drawingContext.DrawGeometry(fillBrush, null, geometry);
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDrawingAttributesReplaced()
		{
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x00146EEA File Offset: 0x001454EA
		protected Dispatcher GetDispatcher()
		{
			if (this._renderingThread == null)
			{
				return null;
			}
			return this._renderingThread.ThreadDispatcher;
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x00146F04 File Offset: 0x00145504
		private void RenderPackets(StylusPointCollection stylusPoints, DynamicRenderer.StrokeInfo si)
		{
			if (stylusPoints.Count == 0 || this._applicationDispatcher == null)
			{
				return;
			}
			si.StrokeNodeIterator = si.StrokeNodeIterator.GetIteratorForNextSegment(stylusPoints);
			if (si.StrokeNodeIterator != null)
			{
				Geometry strokeGeometry;
				Rect rect;
				StrokeRenderer.CalcGeometryAndBounds(si.StrokeNodeIterator, si.DrawingAttributes, false, out strokeGeometry, out rect);
				if (this._applicationDispatcher.CheckAccess())
				{
					if (si.StrokeCV == null)
					{
						si.StrokeCV = new ContainerVisual();
						if (!si.DrawingAttributes.IsHighlighter)
						{
							si.StrokeCV.Opacity = si.Opacity;
						}
						this._mainRawInkContainerVisual.Children.Add(si.StrokeCV);
					}
					DrawingVisual drawingVisual = new DrawingVisual();
					DrawingContext drawingContext = drawingVisual.RenderOpen();
					try
					{
						this.OnDraw(drawingContext, stylusPoints, strokeGeometry, si.FillBrush);
					}
					finally
					{
						drawingContext.Close();
					}
					if (si.StrokeCV != null)
					{
						si.StrokeCV.Children.Add(drawingVisual);
						return;
					}
				}
				else
				{
					DynamicRendererThreadManager renderingThread = this._renderingThread;
					Dispatcher dispatcher = (renderingThread != null) ? renderingThread.ThreadDispatcher : null;
					if (dispatcher != null)
					{
						dispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
						{
							SolidColorBrush fillBrush = si.FillBrush;
							if (fillBrush != null)
							{
								if (si.StrokeRTICV == null)
								{
									si.StrokeRTICV = new ContainerVisual();
									if (!si.DrawingAttributes.IsHighlighter)
									{
										si.StrokeRTICV.Opacity = si.Opacity;
									}
									((ContainerVisual)si.StrokeHV.VisualTarget.RootVisual).Children.Add(si.StrokeRTICV);
								}
								DrawingVisual drawingVisual2 = new DrawingVisual();
								DrawingContext drawingContext2 = drawingVisual2.RenderOpen();
								try
								{
									this.OnDraw(drawingContext2, stylusPoints, strokeGeometry, fillBrush);
								}
								finally
								{
									drawingContext2.Close();
								}
								si.StrokeRTICV.Children.Add(drawingVisual2);
							}
							return null;
						}), null);
					}
				}
			}
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x001470AC File Offset: 0x001456AC
		private void AbortAllStrokes()
		{
			object _siLock = this.__siLock;
			lock (_siLock)
			{
				while (this._strokeInfoList.Count > 0)
				{
					this.TransitionStrokeVisuals(this._strokeInfoList[0], true);
				}
			}
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x0014710C File Offset: 0x0014570C
		private void TransitionStrokeVisuals(DynamicRenderer.StrokeInfo si, bool abortStroke)
		{
			this.RemoveStrokeInfo(si);
			if (si.StrokeCV != null)
			{
				if (this._mainRawInkContainerVisual != null)
				{
					this._mainRawInkContainerVisual.Children.Remove(si.StrokeCV);
				}
				si.StrokeCV = null;
			}
			si.FillBrush = null;
			if (this._rawInkHostVisual1 == null)
			{
				return;
			}
			bool flag = false;
			if (!abortStroke && this._renderCompleteStrokeInfo == null)
			{
				using (this._applicationDispatcher.DisableProcessing())
				{
					object _siLock = this.__siLock;
					lock (_siLock)
					{
						if (si.StrokeHV.HasSingleReference)
						{
							si.StrokeHV.Clip = this._zeroSizedFrozenRect;
							this._renderCompleteStrokeInfo = si;
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				this.NotifyOnNextRenderComplete();
				return;
			}
			this.RemoveDynamicRendererVisualAndNotifyWhenDone(si);
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x001471F8 File Offset: 0x001457F8
		private DynamicRenderer.DynamicRendererHostVisual GetCurrentHostVisual()
		{
			if (this._currentHostVisual == null)
			{
				this._currentHostVisual = this._rawInkHostVisual1;
			}
			else
			{
				HostVisual hostVisual = (this._renderCompleteStrokeInfo != null) ? this._renderCompleteStrokeInfo.StrokeHV : null;
				if (this._currentHostVisual.InUse)
				{
					if (this._currentHostVisual == this._rawInkHostVisual1)
					{
						if (!this._rawInkHostVisual2.InUse || this._rawInkHostVisual1 == hostVisual)
						{
							this._currentHostVisual = this._rawInkHostVisual2;
						}
					}
					else if (!this._rawInkHostVisual1.InUse || this._rawInkHostVisual2 == hostVisual)
					{
						this._currentHostVisual = this._rawInkHostVisual1;
					}
				}
			}
			return this._currentHostVisual;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x0014729C File Offset: 0x0014589C
		private void TransitionComplete(DynamicRenderer.StrokeInfo si)
		{
			using (this._applicationDispatcher.DisableProcessing())
			{
				object _siLock = this.__siLock;
				lock (_siLock)
				{
					si.StrokeHV.RemoveStrokeInfoRef(si);
				}
			}
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x00147308 File Offset: 0x00145908
		private void RemoveStrokeInfo(DynamicRenderer.StrokeInfo si)
		{
			object _siLock = this.__siLock;
			lock (_siLock)
			{
				this._strokeInfoList.Remove(si);
			}
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x00147350 File Offset: 0x00145950
		private DynamicRenderer.StrokeInfo FindStrokeInfo(int timestamp)
		{
			object _siLock = this.__siLock;
			lock (_siLock)
			{
				for (int i = 0; i < this._strokeInfoList.Count; i++)
				{
					DynamicRenderer.StrokeInfo strokeInfo = this._strokeInfoList[i];
					if (strokeInfo.IsTimestampWithin(timestamp))
					{
						return strokeInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06003715 RID: 14101 RVA: 0x001473C0 File Offset: 0x001459C0
		// (set) Token: 0x06003716 RID: 14102 RVA: 0x001473C8 File Offset: 0x001459C8
		public DrawingAttributes DrawingAttributes
		{
			get
			{
				return this._drawAttrsSource;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._drawAttrsSource = value;
				this.OnDrawingAttributesReplaced();
			}
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x001473EC File Offset: 0x001459EC
		private void CreateInkingVisuals()
		{
			if (this._mainContainerVisual == null)
			{
				this._mainContainerVisual = new ContainerVisual();
				this._mainRawInkContainerVisual = new ContainerVisual();
				this._mainContainerVisual.Children.Add(this._mainRawInkContainerVisual);
			}
			if (base.IsActiveForInput)
			{
				using (base.Element.Dispatcher.DisableProcessing())
				{
					this.CreateRealTimeVisuals();
				}
			}
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x00147470 File Offset: 0x00145A70
		private void CreateRealTimeVisuals()
		{
			if (this._mainContainerVisual != null && this._rawInkHostVisual1 == null)
			{
				this._rawInkHostVisual1 = new DynamicRenderer.DynamicRendererHostVisual();
				this._rawInkHostVisual2 = new DynamicRenderer.DynamicRendererHostVisual();
				this._currentHostVisual = null;
				this._mainContainerVisual.Children.Add(this._rawInkHostVisual1);
				this._mainContainerVisual.Children.Add(this._rawInkHostVisual2);
				this._renderingThread = DynamicRendererThreadManager.GetCurrentThreadInstance();
			}
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x001474E4 File Offset: 0x00145AE4
		private void DestroyRealTimeVisuals()
		{
			if (this._mainContainerVisual != null && this._rawInkHostVisual1 != null)
			{
				if (this._waitingForRenderComplete)
				{
					MediaContext.From(this._applicationDispatcher).RenderComplete -= this._onRenderComplete;
					this._waitingForRenderComplete = false;
				}
				this._mainContainerVisual.Children.Remove(this._rawInkHostVisual1);
				this._mainContainerVisual.Children.Remove(this._rawInkHostVisual2);
				this._renderCompleteStrokeInfo = null;
				DynamicRendererThreadManager renderingThread = this._renderingThread;
				Dispatcher drDispatcher = (renderingThread != null) ? renderingThread.ThreadDispatcher : null;
				if (drDispatcher != null)
				{
					drDispatcher.BeginInvoke(DispatcherPriority.Send, new DispatcherOperationCallback(delegate(object unused)
					{
						this._renderCompleteDRThreadStrokeInfoList.Clear();
						drDispatcher = renderingThread.ThreadDispatcher;
						if (drDispatcher != null && this._waitingForDRThreadRenderComplete)
						{
							MediaContext.From(drDispatcher).RenderComplete -= this._onDRThreadRenderComplete;
						}
						this._waitingForDRThreadRenderComplete = false;
						return null;
					}), null);
				}
				this._renderingThread = null;
				this._rawInkHostVisual1 = null;
				this._rawInkHostVisual2 = null;
				this._currentHostVisual = null;
				this.AbortAllStrokes();
			}
		}

		// Token: 0x040023E2 RID: 9186
		private Dispatcher _applicationDispatcher;

		// Token: 0x040023E3 RID: 9187
		private Geometry _zeroSizedFrozenRect;

		// Token: 0x040023E4 RID: 9188
		private DrawingAttributes _drawAttrsSource = new DrawingAttributes();

		// Token: 0x040023E5 RID: 9189
		private List<DynamicRenderer.StrokeInfo> _strokeInfoList = new List<DynamicRenderer.StrokeInfo>();

		// Token: 0x040023E6 RID: 9190
		private ContainerVisual _mainContainerVisual;

		// Token: 0x040023E7 RID: 9191
		private ContainerVisual _mainRawInkContainerVisual;

		// Token: 0x040023E8 RID: 9192
		private DynamicRenderer.DynamicRendererHostVisual _rawInkHostVisual1;

		// Token: 0x040023E9 RID: 9193
		private DynamicRenderer.DynamicRendererHostVisual _rawInkHostVisual2;

		// Token: 0x040023EA RID: 9194
		private DynamicRenderer.DynamicRendererHostVisual _currentHostVisual;

		// Token: 0x040023EB RID: 9195
		private EventHandler _onRenderComplete;

		// Token: 0x040023EC RID: 9196
		private bool _waitingForRenderComplete;

		// Token: 0x040023ED RID: 9197
		private object __siLock = new object();

		// Token: 0x040023EE RID: 9198
		private DynamicRenderer.StrokeInfo _renderCompleteStrokeInfo;

		// Token: 0x040023EF RID: 9199
		private DynamicRendererThreadManager _renderingThread;

		// Token: 0x040023F0 RID: 9200
		private EventHandler _onDRThreadRenderComplete;

		// Token: 0x040023F1 RID: 9201
		private bool _waitingForDRThreadRenderComplete;

		// Token: 0x040023F2 RID: 9202
		private Queue<DynamicRenderer.StrokeInfo> _renderCompleteDRThreadStrokeInfoList = new Queue<DynamicRenderer.StrokeInfo>();

		// Token: 0x0200054C RID: 1356
		private class StrokeInfo
		{
			// Token: 0x0600371A RID: 14106 RVA: 0x001475DC File Offset: 0x00145BDC
			public StrokeInfo(DrawingAttributes drawingAttributes, int stylusDeviceId, int startTimestamp, DynamicRenderer.DynamicRendererHostVisual hostVisual)
			{
				this._stylusId = stylusDeviceId;
				this._startTime = startTimestamp;
				this._lastTime = this._startTime;
				this._drawingAttributes = drawingAttributes.Clone();
				this._strokeNodeIterator = new StrokeNodeIterator(this._drawingAttributes);
				Color color = this._drawingAttributes.Color;
				this._opacity = (this._drawingAttributes.IsHighlighter ? 0.0 : ((double)color.A / (double)StrokeRenderer.SolidStrokeAlpha));
				color.A = StrokeRenderer.SolidStrokeAlpha;
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				solidColorBrush.Freeze();
				this._fillBrush = solidColorBrush;
				this._strokeHV = hostVisual;
				hostVisual.AddStrokeInfoRef(this);
			}

			// Token: 0x17000B5B RID: 2907
			// (get) Token: 0x0600371B RID: 14107 RVA: 0x0014768F File Offset: 0x00145C8F
			public int StylusId
			{
				get
				{
					return this._stylusId;
				}
			}

			// Token: 0x17000B5C RID: 2908
			// (get) Token: 0x0600371C RID: 14108 RVA: 0x00147697 File Offset: 0x00145C97
			public int StartTime
			{
				get
				{
					return this._startTime;
				}
			}

			// Token: 0x17000B5D RID: 2909
			// (get) Token: 0x0600371D RID: 14109 RVA: 0x0014769F File Offset: 0x00145C9F
			// (set) Token: 0x0600371E RID: 14110 RVA: 0x001476A7 File Offset: 0x00145CA7
			public int LastTime
			{
				get
				{
					return this._lastTime;
				}
				set
				{
					this._lastTime = value;
				}
			}

			// Token: 0x17000B5E RID: 2910
			// (get) Token: 0x0600371F RID: 14111 RVA: 0x001476B0 File Offset: 0x00145CB0
			// (set) Token: 0x06003720 RID: 14112 RVA: 0x001476B8 File Offset: 0x00145CB8
			public ContainerVisual StrokeCV
			{
				get
				{
					return this._strokeCV;
				}
				set
				{
					this._strokeCV = value;
				}
			}

			// Token: 0x17000B5F RID: 2911
			// (get) Token: 0x06003721 RID: 14113 RVA: 0x001476C1 File Offset: 0x00145CC1
			// (set) Token: 0x06003722 RID: 14114 RVA: 0x001476C9 File Offset: 0x00145CC9
			public ContainerVisual StrokeRTICV
			{
				get
				{
					return this._strokeRTICV;
				}
				set
				{
					this._strokeRTICV = value;
				}
			}

			// Token: 0x17000B60 RID: 2912
			// (get) Token: 0x06003723 RID: 14115 RVA: 0x001476D2 File Offset: 0x00145CD2
			// (set) Token: 0x06003724 RID: 14116 RVA: 0x001476DA File Offset: 0x00145CDA
			public bool SeenUp
			{
				get
				{
					return this._seenUp;
				}
				set
				{
					this._seenUp = value;
				}
			}

			// Token: 0x17000B61 RID: 2913
			// (get) Token: 0x06003725 RID: 14117 RVA: 0x001476E3 File Offset: 0x00145CE3
			// (set) Token: 0x06003726 RID: 14118 RVA: 0x001476EB File Offset: 0x00145CEB
			public bool IsReset
			{
				get
				{
					return this._isReset;
				}
				set
				{
					this._isReset = value;
				}
			}

			// Token: 0x17000B62 RID: 2914
			// (get) Token: 0x06003727 RID: 14119 RVA: 0x001476F4 File Offset: 0x00145CF4
			// (set) Token: 0x06003728 RID: 14120 RVA: 0x001476FC File Offset: 0x00145CFC
			public StrokeNodeIterator StrokeNodeIterator
			{
				get
				{
					return this._strokeNodeIterator;
				}
				set
				{
					if (value == null)
					{
						throw new ArgumentNullException("StrokeNodeIterator");
					}
					this._strokeNodeIterator = value;
				}
			}

			// Token: 0x17000B63 RID: 2915
			// (get) Token: 0x06003729 RID: 14121 RVA: 0x00147713 File Offset: 0x00145D13
			// (set) Token: 0x0600372A RID: 14122 RVA: 0x0014771B File Offset: 0x00145D1B
			public SolidColorBrush FillBrush
			{
				get
				{
					return this._fillBrush;
				}
				set
				{
					this._fillBrush = value;
				}
			}

			// Token: 0x17000B64 RID: 2916
			// (get) Token: 0x0600372B RID: 14123 RVA: 0x00147724 File Offset: 0x00145D24
			public DrawingAttributes DrawingAttributes
			{
				get
				{
					return this._drawingAttributes;
				}
			}

			// Token: 0x17000B65 RID: 2917
			// (get) Token: 0x0600372C RID: 14124 RVA: 0x0014772C File Offset: 0x00145D2C
			public double Opacity
			{
				get
				{
					return this._opacity;
				}
			}

			// Token: 0x17000B66 RID: 2918
			// (get) Token: 0x0600372D RID: 14125 RVA: 0x00147734 File Offset: 0x00145D34
			public DynamicRenderer.DynamicRendererHostVisual StrokeHV
			{
				get
				{
					return this._strokeHV;
				}
			}

			// Token: 0x0600372E RID: 14126 RVA: 0x0014773C File Offset: 0x00145D3C
			public bool IsTimestampWithin(int timestamp)
			{
				if (!this.SeenUp)
				{
					return true;
				}
				if (this.StartTime < this.LastTime)
				{
					return timestamp >= this.StartTime && timestamp <= this.LastTime;
				}
				return timestamp >= this.StartTime || timestamp <= this.LastTime;
			}

			// Token: 0x0600372F RID: 14127 RVA: 0x00147790 File Offset: 0x00145D90
			public bool IsTimestampAfter(int timestamp)
			{
				if (this.SeenUp)
				{
					return false;
				}
				if (this.LastTime >= this.StartTime)
				{
					return timestamp >= this.LastTime || (this.LastTime > 0 && timestamp < 0);
				}
				return timestamp >= this.LastTime && timestamp <= this.StartTime;
			}

			// Token: 0x040023F3 RID: 9203
			private int _stylusId;

			// Token: 0x040023F4 RID: 9204
			private int _startTime;

			// Token: 0x040023F5 RID: 9205
			private int _lastTime;

			// Token: 0x040023F6 RID: 9206
			private ContainerVisual _strokeCV;

			// Token: 0x040023F7 RID: 9207
			private ContainerVisual _strokeRTICV;

			// Token: 0x040023F8 RID: 9208
			private bool _seenUp;

			// Token: 0x040023F9 RID: 9209
			private bool _isReset;

			// Token: 0x040023FA RID: 9210
			private SolidColorBrush _fillBrush;

			// Token: 0x040023FB RID: 9211
			private DrawingAttributes _drawingAttributes;

			// Token: 0x040023FC RID: 9212
			private StrokeNodeIterator _strokeNodeIterator;

			// Token: 0x040023FD RID: 9213
			private double _opacity;

			// Token: 0x040023FE RID: 9214
			private DynamicRenderer.DynamicRendererHostVisual _strokeHV;
		}

		// Token: 0x0200054E RID: 1358
		private class DynamicRendererHostVisual : HostVisual
		{
			// Token: 0x17000B77 RID: 2935
			// (get) Token: 0x0600374F RID: 14159 RVA: 0x00147868 File Offset: 0x00145E68
			internal bool InUse
			{
				get
				{
					return this._strokeInfoList.Count > 0;
				}
			}

			// Token: 0x17000B78 RID: 2936
			// (get) Token: 0x06003750 RID: 14160 RVA: 0x00147878 File Offset: 0x00145E78
			internal bool HasSingleReference
			{
				get
				{
					return this._strokeInfoList.Count == 1;
				}
			}

			// Token: 0x06003751 RID: 14161 RVA: 0x00147888 File Offset: 0x00145E88
			internal void AddStrokeInfoRef(DynamicRenderer.StrokeInfo si)
			{
				this._strokeInfoList.Add(si);
			}

			// Token: 0x06003752 RID: 14162 RVA: 0x00147896 File Offset: 0x00145E96
			internal void RemoveStrokeInfoRef(DynamicRenderer.StrokeInfo si)
			{
				this._strokeInfoList.Remove(si);
			}

			// Token: 0x17000B79 RID: 2937
			// (get) Token: 0x06003753 RID: 14163 RVA: 0x001478A5 File Offset: 0x00145EA5
			internal VisualTarget VisualTarget
			{
				get
				{
					if (this._visualTarget == null)
					{
						this._visualTarget = new VisualTarget(this);
						this._visualTarget.RootVisual = new ContainerVisual();
					}
					return this._visualTarget;
				}
			}

			// Token: 0x04002400 RID: 9216
			private VisualTarget _visualTarget;

			// Token: 0x04002401 RID: 9217
			private List<DynamicRenderer.StrokeInfo> _strokeInfoList = new List<DynamicRenderer.StrokeInfo>();
		}
	}
}
