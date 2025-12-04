using System;
using System.Collections.Generic;
using System.Windows.Input.Manipulations;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004C3 RID: 1219
	internal sealed class ManipulationLogic
	{
		// Token: 0x060031FD RID: 12797 RVA: 0x0013203E File Offset: 0x0013063E
		internal ManipulationLogic(ManipulationDevice manipulationDevice)
		{
			this._manipulationDevice = manipulationDevice;
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00132065 File Offset: 0x00130665
		private void OnManipulationStarted(object sender, Manipulation2DStartedEventArgs e)
		{
			this.PushEvent(new ManipulationStartedEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point((double)e.OriginX, (double)e.OriginY)));
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x00132098 File Offset: 0x00130698
		private void OnManipulationDelta(object sender, Manipulation2DDeltaEventArgs e)
		{
			ManipulationDeltaEventArgs e2 = new ManipulationDeltaEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point((double)e.OriginX, (double)e.OriginY), ManipulationLogic.ConvertDelta(e.Delta, null), ManipulationLogic.ConvertDelta(e.Cumulative, this._lastManipulationBeforeInertia), ManipulationLogic.ConvertVelocities(e.Velocities), this.IsInertiaActive);
			this.PushEvent(e2);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x00132108 File Offset: 0x00130708
		private void OnManipulationCompleted(object sender, Manipulation2DCompletedEventArgs e)
		{
			if (this._manualComplete && !this._manualCompleteWithInertia)
			{
				ManipulationCompletedEventArgs e2 = this.ConvertCompletedArguments(e);
				this.RaiseManipulationCompleted(e2);
			}
			else
			{
				this._lastManipulationBeforeInertia = ManipulationLogic.ConvertDelta(e.Total, null);
				ManipulationInertiaStartingEventArgs e3 = new ManipulationInertiaStartingEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point((double)e.OriginX, (double)e.OriginY), ManipulationLogic.ConvertVelocities(e.Velocities), false);
				this.PushEvent(e3);
			}
			this._manipulationProcessor = null;
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x00132190 File Offset: 0x00130790
		private void OnInertiaCompleted(object sender, Manipulation2DCompletedEventArgs e)
		{
			this.ClearTimer();
			if (this._manualComplete && this._manualCompleteWithInertia)
			{
				this._lastManipulationBeforeInertia = ManipulationLogic.ConvertDelta(e.Total, this._lastManipulationBeforeInertia);
				ManipulationInertiaStartingEventArgs e2 = new ManipulationInertiaStartingEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point((double)e.OriginX, (double)e.OriginY), ManipulationLogic.ConvertVelocities(e.Velocities), true);
				this.PushEvent(e2);
			}
			else
			{
				ManipulationCompletedEventArgs e3 = this.ConvertCompletedArguments(e);
				this.RaiseManipulationCompleted(e3);
			}
			this._inertiaProcessor = null;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x00132220 File Offset: 0x00130820
		private void RaiseManipulationCompleted(ManipulationCompletedEventArgs e)
		{
			this.PushEvent(e);
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x00132229 File Offset: 0x00130829
		internal void OnCompleted()
		{
			this._lastManipulationBeforeInertia = null;
			this.SetContainer(null);
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0013223C File Offset: 0x0013083C
		private ManipulationCompletedEventArgs ConvertCompletedArguments(Manipulation2DCompletedEventArgs e)
		{
			return new ManipulationCompletedEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point((double)e.OriginX, (double)e.OriginY), ManipulationLogic.ConvertDelta(e.Total, this._lastManipulationBeforeInertia), ManipulationLogic.ConvertVelocities(e.Velocities), this.IsInertiaActive);
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x00132298 File Offset: 0x00130898
		private static ManipulationDelta ConvertDelta(ManipulationDelta2D delta, ManipulationDelta add)
		{
			if (add != null)
			{
				return new ManipulationDelta(new Vector((double)delta.TranslationX + add.Translation.X, (double)delta.TranslationY + add.Translation.Y), AngleUtil.RadiansToDegrees((double)delta.Rotation) + add.Rotation, new Vector((double)delta.ScaleX * add.Scale.X, (double)delta.ScaleY * add.Scale.Y), new Vector((double)delta.ExpansionX + add.Expansion.X, (double)delta.ExpansionY + add.Expansion.Y));
			}
			return new ManipulationDelta(new Vector((double)delta.TranslationX, (double)delta.TranslationY), AngleUtil.RadiansToDegrees((double)delta.Rotation), new Vector((double)delta.ScaleX, (double)delta.ScaleY), new Vector((double)delta.ExpansionX, (double)delta.ExpansionY));
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x001323A1 File Offset: 0x001309A1
		private static ManipulationVelocities ConvertVelocities(ManipulationVelocities2D velocities)
		{
			return new ManipulationVelocities(new Vector((double)velocities.LinearVelocityX, (double)velocities.LinearVelocityY), AngleUtil.RadiansToDegrees((double)velocities.AngularVelocity), new Vector((double)velocities.ExpansionVelocityX, (double)velocities.ExpansionVelocityY));
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x001323DC File Offset: 0x001309DC
		internal void Complete(bool withInertia)
		{
			try
			{
				this._manualComplete = true;
				this._manualCompleteWithInertia = withInertia;
				if (this.IsManipulationActive)
				{
					this._manipulationProcessor.CompleteManipulation(ManipulationLogic.GetCurrentTimestamp());
				}
				else if (this.IsInertiaActive)
				{
					this._inertiaProcessor.Complete(ManipulationLogic.GetCurrentTimestamp());
				}
			}
			finally
			{
				this._manualComplete = false;
				this._manualCompleteWithInertia = false;
			}
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x0013244C File Offset: 0x00130A4C
		private ManipulationCompletedEventArgs GetManipulationCompletedArguments(ManipulationInertiaStartingEventArgs e)
		{
			return new ManipulationCompletedEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, new Point(e.ManipulationOrigin.X, e.ManipulationOrigin.Y), this._lastManipulationBeforeInertia, e.InitialVelocities, this.IsInertiaActive);
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x001324A4 File Offset: 0x00130AA4
		internal void BeginInertia(ManipulationInertiaStartingEventArgs e)
		{
			if (e.CanBeginInertia())
			{
				this._inertiaProcessor = new InertiaProcessor2D();
				this._inertiaProcessor.Delta += this.OnManipulationDelta;
				this._inertiaProcessor.Completed += this.OnInertiaCompleted;
				e.ApplyParameters(this._inertiaProcessor);
				this._inertiaTimer = new DispatcherTimer();
				this._inertiaTimer.Interval = TimeSpan.FromMilliseconds(15.0);
				this._inertiaTimer.Tick += this.OnInertiaTick;
				this._inertiaTimer.Start();
				return;
			}
			ManipulationCompletedEventArgs manipulationCompletedArguments = this.GetManipulationCompletedArguments(e);
			this.RaiseManipulationCompleted(manipulationCompletedArguments);
			this.PushEventsToDevice();
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x0013255D File Offset: 0x00130B5D
		internal static long GetCurrentTimestamp()
		{
			return MediaContext.CurrentTicks;
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x00132564 File Offset: 0x00130B64
		private void OnInertiaTick(object sender, EventArgs e)
		{
			if (this.IsInertiaActive)
			{
				if (!this._inertiaProcessor.Process(ManipulationLogic.GetCurrentTimestamp()))
				{
					this.ClearTimer();
				}
				this.PushEventsToDevice();
				return;
			}
			this.ClearTimer();
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x00132593 File Offset: 0x00130B93
		private void ClearTimer()
		{
			if (this._inertiaTimer != null)
			{
				this._inertiaTimer.Stop();
				this._inertiaTimer = null;
			}
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x001325AF File Offset: 0x00130BAF
		private void PushEvent(InputEventArgs e)
		{
			this._generatedEvent = e;
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x001325B8 File Offset: 0x00130BB8
		internal void PushEventsToDevice()
		{
			if (this._generatedEvent != null)
			{
				InputEventArgs generatedEvent = this._generatedEvent;
				this._generatedEvent = null;
				this._manipulationDevice.ProcessManipulationInput(generatedEvent);
			}
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x001325E8 File Offset: 0x00130BE8
		internal void RaiseBoundaryFeedback(ManipulationDelta unusedManipulation, bool requestedComplete)
		{
			bool flag = unusedManipulation != null;
			if ((!flag || requestedComplete) && this.HasPendingBoundaryFeedback)
			{
				unusedManipulation = new ManipulationDelta(default(Vector), 0.0, new Vector(1.0, 1.0), default(Vector));
				this.HasPendingBoundaryFeedback = false;
			}
			else if (flag)
			{
				this.HasPendingBoundaryFeedback = true;
			}
			if (unusedManipulation != null)
			{
				this.PushEvent(new ManipulationBoundaryFeedbackEventArgs(this._manipulationDevice, this.LastTimestamp, this._currentContainer, unusedManipulation));
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x00132677 File Offset: 0x00130C77
		// (set) Token: 0x06003211 RID: 12817 RVA: 0x0013267F File Offset: 0x00130C7F
		private bool HasPendingBoundaryFeedback { get; set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x00132688 File Offset: 0x00130C88
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x00132690 File Offset: 0x00130C90
		private int LastTimestamp { get; set; }

		// Token: 0x06003214 RID: 12820 RVA: 0x0013269C File Offset: 0x00130C9C
		internal void ReportFrame(ICollection<IManipulator> manipulators)
		{
			long currentTimestamp = ManipulationLogic.GetCurrentTimestamp();
			this.LastTimestamp = SafeNativeMethods.GetMessageTime();
			int count = manipulators.Count;
			if (this.IsInertiaActive && count > 0)
			{
				this._inertiaProcessor.Complete(currentTimestamp);
				this.PushEventsToDevice();
			}
			if (!this.IsManipulationActive && count > 0)
			{
				ManipulationStartingEventArgs manipulationStartingEventArgs = this.RaiseStarting();
				if (!manipulationStartingEventArgs.RequestedCancel && manipulationStartingEventArgs.Mode != ManipulationModes.None && (manipulationStartingEventArgs.IsSingleTouchEnabled || count >= 2))
				{
					this.SetContainer(manipulationStartingEventArgs.ManipulationContainer);
					this._mode = manipulationStartingEventArgs.Mode;
					this._pivot = manipulationStartingEventArgs.Pivot;
					IList<ManipulationParameters2D> parameters = manipulationStartingEventArgs.Parameters;
					this._manipulationProcessor = new ManipulationProcessor2D(ManipulationLogic.ConvertMode(this._mode), ManipulationLogic.ConvertPivot(this._pivot));
					if (parameters != null)
					{
						int count2 = parameters.Count;
						for (int i = 0; i < parameters.Count; i++)
						{
							this._manipulationProcessor.SetParameters(parameters[i]);
						}
					}
					this._manipulationProcessor.Started += this.OnManipulationStarted;
					this._manipulationProcessor.Delta += this.OnManipulationDelta;
					this._manipulationProcessor.Completed += this.OnManipulationCompleted;
					this._currentManipulators.Clear();
				}
			}
			if (this.IsManipulationActive)
			{
				this.UpdateManipulators(manipulators);
				this._manipulationProcessor.ProcessManipulators(currentTimestamp, this.CurrentManipulators);
				this.PushEventsToDevice();
			}
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x00132814 File Offset: 0x00130E14
		private ManipulationStartingEventArgs RaiseStarting()
		{
			ManipulationStartingEventArgs manipulationStartingEventArgs = new ManipulationStartingEventArgs(this._manipulationDevice, Environment.TickCount);
			manipulationStartingEventArgs.ManipulationContainer = this._manipulationDevice.Target;
			this._manipulationDevice.ProcessManipulationInput(manipulationStartingEventArgs);
			return manipulationStartingEventArgs;
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x00132850 File Offset: 0x00130E50
		// (set) Token: 0x06003217 RID: 12823 RVA: 0x00132858 File Offset: 0x00130E58
		internal IInputElement ManipulationContainer
		{
			get
			{
				return this._currentContainer;
			}
			set
			{
				this.SetContainer(value);
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x00132861 File Offset: 0x00130E61
		// (set) Token: 0x06003219 RID: 12825 RVA: 0x00132869 File Offset: 0x00130E69
		internal ManipulationModes ManipulationMode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
				if (this._manipulationProcessor != null)
				{
					this._manipulationProcessor.SupportedManipulations = ManipulationLogic.ConvertMode(this._mode);
				}
			}
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x00132890 File Offset: 0x00130E90
		private static Manipulations2D ConvertMode(ManipulationModes mode)
		{
			Manipulations2D manipulations2D = Manipulations2D.None;
			if ((mode & ManipulationModes.TranslateX) != ManipulationModes.None)
			{
				manipulations2D |= Manipulations2D.TranslateX;
			}
			if ((mode & ManipulationModes.TranslateY) != ManipulationModes.None)
			{
				manipulations2D |= Manipulations2D.TranslateY;
			}
			if ((mode & ManipulationModes.Scale) != ManipulationModes.None)
			{
				manipulations2D |= Manipulations2D.Scale;
			}
			if ((mode & ManipulationModes.Rotate) != ManipulationModes.None)
			{
				manipulations2D |= Manipulations2D.Rotate;
			}
			return manipulations2D;
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x001328C4 File Offset: 0x00130EC4
		// (set) Token: 0x0600321C RID: 12828 RVA: 0x001328CC File Offset: 0x00130ECC
		internal ManipulationPivot ManipulationPivot
		{
			get
			{
				return this._pivot;
			}
			set
			{
				this._pivot = value;
				if (this._manipulationProcessor != null)
				{
					this._manipulationProcessor.Pivot = ManipulationLogic.ConvertPivot(value);
				}
			}
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x001328F0 File Offset: 0x00130EF0
		private static ManipulationPivot2D ConvertPivot(ManipulationPivot pivot)
		{
			if (pivot != null)
			{
				Point center = pivot.Center;
				return new ManipulationPivot2D
				{
					X = (float)center.X,
					Y = (float)center.Y,
					Radius = (float)Math.Max(1.0, pivot.Radius)
				};
			}
			return null;
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x00132945 File Offset: 0x00130F45
		internal void SetManipulationParameters(ManipulationParameters2D parameter)
		{
			if (this._manipulationProcessor != null)
			{
				this._manipulationProcessor.SetParameters(parameter);
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x0013295C File Offset: 0x00130F5C
		private void UpdateManipulators(ICollection<IManipulator> updatedManipulators)
		{
			this._removedManipulators.Clear();
			Dictionary<int, Manipulator2D> removedManipulators = this._removedManipulators;
			this._removedManipulators = this._currentManipulators;
			this._currentManipulators = removedManipulators;
			UIElement uielement = this._currentContainer as UIElement;
			if (uielement != null)
			{
				if (!uielement.IsVisible)
				{
					return;
				}
			}
			else
			{
				UIElement3D uielement3D = this._currentContainer as UIElement3D;
				if (uielement3D != null && !uielement3D.IsVisible)
				{
					return;
				}
			}
			foreach (IManipulator manipulator in updatedManipulators)
			{
				int id = manipulator.Id;
				this._removedManipulators.Remove(id);
				Point point = manipulator.GetPosition(this._currentContainer);
				point = this._manipulationDevice.GetTransformedManipulatorPosition(point);
				this._currentManipulators[id] = new Manipulator2D(id, (float)point.X, (float)point.Y);
			}
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x00132A48 File Offset: 0x00131048
		private void SetContainer(IInputElement newContainer)
		{
			this.UnsubscribeFromLayoutUpdated();
			this._containerPivotPoint = default(Point);
			this._containerSize = default(Size);
			this._root = null;
			this._currentContainer = newContainer;
			if (newContainer != null)
			{
				PresentationSource presentationSource = PresentationSource.CriticalFromVisual((Visual)newContainer);
				if (presentationSource != null)
				{
					this._root = (presentationSource.RootVisual as UIElement);
				}
				if (this._containerLayoutUpdated != null)
				{
					this.SubscribeToLayoutUpdated();
				}
			}
		}

		// Token: 0x14000189 RID: 393
		// (add) Token: 0x06003221 RID: 12833 RVA: 0x00132AB2 File Offset: 0x001310B2
		// (remove) Token: 0x06003222 RID: 12834 RVA: 0x00132AE4 File Offset: 0x001310E4
		internal event EventHandler<EventArgs> ContainerLayoutUpdated
		{
			add
			{
				bool flag = this._containerLayoutUpdated == null;
				this._containerLayoutUpdated = (EventHandler<EventArgs>)Delegate.Combine(this._containerLayoutUpdated, value);
				if (flag && this._containerLayoutUpdated != null)
				{
					this.SubscribeToLayoutUpdated();
				}
			}
			remove
			{
				bool flag = this._containerLayoutUpdated == null;
				this._containerLayoutUpdated = (EventHandler<EventArgs>)Delegate.Remove(this._containerLayoutUpdated, value);
				if (!flag && this._containerLayoutUpdated == null)
				{
					this.UnsubscribeFromLayoutUpdated();
				}
			}
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x00132B18 File Offset: 0x00131118
		private void SubscribeToLayoutUpdated()
		{
			UIElement uielement = this._currentContainer as UIElement;
			if (uielement != null)
			{
				uielement.LayoutUpdated += this.OnLayoutUpdated;
			}
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x00132B48 File Offset: 0x00131148
		private void UnsubscribeFromLayoutUpdated()
		{
			UIElement uielement = this._currentContainer as UIElement;
			if (uielement != null)
			{
				uielement.LayoutUpdated -= this.OnLayoutUpdated;
			}
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x00132B76 File Offset: 0x00131176
		private void OnLayoutUpdated(object sender, EventArgs e)
		{
			if (this.UpdateCachedPositionAndSize())
			{
				this._containerLayoutUpdated(this, EventArgs.Empty);
			}
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x00132B94 File Offset: 0x00131194
		private bool UpdateCachedPositionAndSize()
		{
			if (this._root == null)
			{
				return false;
			}
			UIElement uielement = this._currentContainer as UIElement;
			if (uielement == null)
			{
				return false;
			}
			Size renderSize = uielement.RenderSize;
			Point point = this._root.TranslatePoint(ManipulationLogic.LayoutUpdateDetectionPivotPoint, uielement);
			bool flag = !DoubleUtil.AreClose(renderSize, this._containerSize) || !DoubleUtil.AreClose(point, this._containerPivotPoint);
			if (flag)
			{
				this._containerSize = renderSize;
				this._containerPivotPoint = point;
			}
			return flag;
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x00132C06 File Offset: 0x00131206
		private IEnumerable<Manipulator2D> CurrentManipulators
		{
			get
			{
				if (this._currentManipulators.Count <= 0)
				{
					return null;
				}
				return this._currentManipulators.Values;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x00132C23 File Offset: 0x00131223
		internal bool IsManipulationActive
		{
			get
			{
				return this._manipulationProcessor != null;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06003229 RID: 12841 RVA: 0x00132C2E File Offset: 0x0013122E
		private bool IsInertiaActive
		{
			get
			{
				return this._inertiaProcessor != null;
			}
		}

		// Token: 0x04002090 RID: 8336
		private ManipulationDevice _manipulationDevice;

		// Token: 0x04002091 RID: 8337
		private IInputElement _currentContainer;

		// Token: 0x04002092 RID: 8338
		private ManipulationPivot _pivot;

		// Token: 0x04002093 RID: 8339
		private ManipulationModes _mode;

		// Token: 0x04002094 RID: 8340
		private ManipulationProcessor2D _manipulationProcessor;

		// Token: 0x04002095 RID: 8341
		private InertiaProcessor2D _inertiaProcessor;

		// Token: 0x04002096 RID: 8342
		private Dictionary<int, Manipulator2D> _currentManipulators = new Dictionary<int, Manipulator2D>(2);

		// Token: 0x04002097 RID: 8343
		private Dictionary<int, Manipulator2D> _removedManipulators = new Dictionary<int, Manipulator2D>(2);

		// Token: 0x04002098 RID: 8344
		private ManipulationDelta _lastManipulationBeforeInertia;

		// Token: 0x04002099 RID: 8345
		private InputEventArgs _generatedEvent;

		// Token: 0x0400209A RID: 8346
		private DispatcherTimer _inertiaTimer;

		// Token: 0x0400209B RID: 8347
		private bool _manualComplete;

		// Token: 0x0400209C RID: 8348
		private bool _manualCompleteWithInertia;

		// Token: 0x0400209D RID: 8349
		private EventHandler<EventArgs> _containerLayoutUpdated;

		// Token: 0x0400209E RID: 8350
		private static readonly Point LayoutUpdateDetectionPivotPoint = new Point(-10234.1234, -10234.1234);

		// Token: 0x0400209F RID: 8351
		private Point _containerPivotPoint;

		// Token: 0x040020A0 RID: 8352
		private Size _containerSize;

		// Token: 0x040020A1 RID: 8353
		private UIElement _root;
	}
}
