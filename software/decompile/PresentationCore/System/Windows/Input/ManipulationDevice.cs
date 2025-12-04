using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input.Manipulations;
using System.Windows.Media;
using MS.Utility;

namespace System.Windows.Input
{
	// Token: 0x020004BE RID: 1214
	internal sealed class ManipulationDevice : InputDevice
	{
		// Token: 0x060031C5 RID: 12741 RVA: 0x001317E4 File Offset: 0x0012FDE4
		private ManipulationDevice(UIElement element)
		{
			this._target = element;
			this._activeSource = PresentationSource.CriticalFromVisual(element);
			this._inputManager = InputManager.UnsecureCurrent;
			this._inputManager.PostProcessInput += this.PostProcessInput;
			this._manipulationLogic = new ManipulationLogic(this);
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x00131838 File Offset: 0x0012FE38
		private void DetachManipulationDevice()
		{
			this._inputManager.PostProcessInput -= this.PostProcessInput;
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060031C7 RID: 12743 RVA: 0x00131851 File Offset: 0x0012FE51
		public override IInputElement Target
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x00131859 File Offset: 0x0012FE59
		public override PresentationSource ActiveSource
		{
			get
			{
				return this._activeSource;
			}
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x00131864 File Offset: 0x0012FE64
		internal static ManipulationDevice AddManipulationDevice(UIElement element)
		{
			element.VerifyAccess();
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice == null)
			{
				if (ManipulationDevice._manipulationDevices == null)
				{
					ManipulationDevice._manipulationDevices = new Dictionary<UIElement, ManipulationDevice>(2);
				}
				manipulationDevice = new ManipulationDevice(element);
				ManipulationDevice._manipulationDevices[element] = manipulationDevice;
			}
			return manipulationDevice;
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x001318A8 File Offset: 0x0012FEA8
		internal static ManipulationDevice GetManipulationDevice(UIElement element)
		{
			if (ManipulationDevice._manipulationDevices != null)
			{
				ManipulationDevice result;
				ManipulationDevice._manipulationDevices.TryGetValue(element, out result);
				return result;
			}
			return null;
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x001318CD File Offset: 0x0012FECD
		private void RemoveManipulationDevice()
		{
			this._wasTicking = false;
			this.StopTicking();
			this.DetachManipulationDevice();
			this._compensateForBoundaryFeedback = null;
			this.RemoveAllManipulators();
			if (ManipulationDevice._manipulationDevices != null)
			{
				ManipulationDevice._manipulationDevices.Remove(this._target);
			}
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x00131908 File Offset: 0x0012FF08
		private void RemoveAllManipulators()
		{
			if (this._manipulators != null)
			{
				for (int i = this._manipulators.Count - 1; i >= 0; i--)
				{
					this._manipulators[i].Updated -= this.OnManipulatorUpdated;
				}
				this._manipulators.Clear();
			}
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x00131960 File Offset: 0x0012FF60
		internal void AddManipulator(IManipulator manipulator)
		{
			base.VerifyAccess();
			this._manipulationEnded = false;
			if (this._manipulators == null)
			{
				this._manipulators = new List<IManipulator>(2);
			}
			this._manipulators.Add(manipulator);
			manipulator.Updated += this.OnManipulatorUpdated;
			this.OnManipulatorUpdated(manipulator, EventArgs.Empty);
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x001319B8 File Offset: 0x0012FFB8
		internal void RemoveManipulator(IManipulator manipulator)
		{
			base.VerifyAccess();
			manipulator.Updated -= this.OnManipulatorUpdated;
			if (this._manipulators != null)
			{
				this._manipulators.Remove(manipulator);
			}
			this.OnManipulatorUpdated(manipulator, EventArgs.Empty);
			if (!this._manipulationEnded)
			{
				if (this._manipulators == null || this._manipulators.Count == 0)
				{
					this._removedManipulator = manipulator;
				}
				this.ReportFrame();
				this._removedManipulator = null;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x00131A2F File Offset: 0x0013002F
		// (set) Token: 0x060031D0 RID: 12752 RVA: 0x00131A3C File Offset: 0x0013003C
		internal ManipulationModes ManipulationMode
		{
			get
			{
				return this._manipulationLogic.ManipulationMode;
			}
			set
			{
				this._manipulationLogic.ManipulationMode = value;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x00131A4A File Offset: 0x0013004A
		// (set) Token: 0x060031D2 RID: 12754 RVA: 0x00131A57 File Offset: 0x00130057
		internal ManipulationPivot ManipulationPivot
		{
			get
			{
				return this._manipulationLogic.ManipulationPivot;
			}
			set
			{
				this._manipulationLogic.ManipulationPivot = value;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x00131A65 File Offset: 0x00130065
		// (set) Token: 0x060031D4 RID: 12756 RVA: 0x00131A72 File Offset: 0x00130072
		internal IInputElement ManipulationContainer
		{
			get
			{
				return this._manipulationLogic.ManipulationContainer;
			}
			set
			{
				this._manipulationLogic.ManipulationContainer = value;
			}
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x00131A80 File Offset: 0x00130080
		internal IEnumerable<IManipulator> GetManipulatorsReadOnly()
		{
			if (this._manipulators != null)
			{
				return new ReadOnlyCollection<IManipulator>(this._manipulators);
			}
			return new ReadOnlyCollection<IManipulator>(new List<IManipulator>(2));
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x00131AA1 File Offset: 0x001300A1
		internal void OnManipulatorUpdated(object sender, EventArgs e)
		{
			ManipulationDevice.LastUpdatedTimestamp = ManipulationLogic.GetCurrentTimestamp();
			ManipulationDevice.ResumeAllTicking();
			this.StartTicking();
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x00131AB8 File Offset: 0x001300B8
		internal Point GetTransformedManipulatorPosition(Point point)
		{
			if (this._compensateForBoundaryFeedback != null)
			{
				return this._compensateForBoundaryFeedback(point);
			}
			return point;
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x00131AD0 File Offset: 0x001300D0
		private static void ResumeAllTicking()
		{
			if (ManipulationDevice._manipulationDevices != null)
			{
				foreach (UIElement key in ManipulationDevice._manipulationDevices.Keys)
				{
					ManipulationDevice manipulationDevice = ManipulationDevice._manipulationDevices[key];
					if (manipulationDevice != null && manipulationDevice._wasTicking)
					{
						manipulationDevice.StartTicking();
						manipulationDevice._wasTicking = false;
					}
				}
			}
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x00131B4C File Offset: 0x0013014C
		private void StartTicking()
		{
			if (!this._ticking)
			{
				this._ticking = true;
				CompositionTarget.Rendering += this.OnRendering;
				this.SubscribeToLayoutUpdate();
			}
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x00131B74 File Offset: 0x00130174
		private void StopTicking()
		{
			if (this._ticking)
			{
				CompositionTarget.Rendering -= this.OnRendering;
				this._ticking = false;
				this.UnsubscribeFromLayoutUpdate();
			}
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x00131B9C File Offset: 0x0013019C
		private void SubscribeToLayoutUpdate()
		{
			this._manipulationLogic.ContainerLayoutUpdated += this.OnContainerLayoutUpdated;
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x00131BB5 File Offset: 0x001301B5
		private void UnsubscribeFromLayoutUpdate()
		{
			this._manipulationLogic.ContainerLayoutUpdated -= this.OnContainerLayoutUpdated;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x00131BCE File Offset: 0x001301CE
		private void OnContainerLayoutUpdated(object sender, EventArgs e)
		{
			this.ReportFrame();
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x00131BD6 File Offset: 0x001301D6
		private void OnRendering(object sender, EventArgs e)
		{
			this.ReportFrame();
			if (!this.IsManipulationActive || ManipulationLogic.GetCurrentTimestamp() - ManipulationDevice.LastUpdatedTimestamp > 50000000L)
			{
				this._wasTicking = this._ticking;
				this.StopTicking();
			}
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x00131C0B File Offset: 0x0013020B
		private void ReportFrame()
		{
			if (!this._manipulationEnded)
			{
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, EventTrace.Event.ManipulationReportFrame, 0);
				this._manipulationLogic.ReportFrame(this._manipulators);
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x00131C39 File Offset: 0x00130239
		internal bool IsManipulationActive
		{
			get
			{
				return this._manipulationLogic.IsManipulationActive;
			}
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x00131C48 File Offset: 0x00130248
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			InputEventArgs input = e.StagingItem.Input;
			if (input.Device == this)
			{
				RoutedEvent routedEvent = input.RoutedEvent;
				if (routedEvent == Manipulation.ManipulationDeltaEvent)
				{
					ManipulationDeltaEventArgs manipulationDeltaEventArgs = input as ManipulationDeltaEventArgs;
					if (manipulationDeltaEventArgs != null)
					{
						ManipulationDelta unusedManipulation = manipulationDeltaEventArgs.UnusedManipulation;
						this._manipulationLogic.RaiseBoundaryFeedback(unusedManipulation, manipulationDeltaEventArgs.RequestedComplete);
						this._manipulationLogic.PushEventsToDevice();
						if (manipulationDeltaEventArgs.RequestedComplete)
						{
							this._manipulationLogic.Complete(manipulationDeltaEventArgs.RequestedInertia);
							this._manipulationLogic.PushEventsToDevice();
							return;
						}
						if (manipulationDeltaEventArgs.RequestedCancel)
						{
							this.OnManipulationCancel();
							return;
						}
					}
				}
				else if (routedEvent == Manipulation.ManipulationStartingEvent)
				{
					ManipulationStartingEventArgs manipulationStartingEventArgs = input as ManipulationStartingEventArgs;
					if (manipulationStartingEventArgs != null && manipulationStartingEventArgs.RequestedCancel)
					{
						this.OnManipulationCancel();
						return;
					}
				}
				else if (routedEvent == Manipulation.ManipulationStartedEvent)
				{
					ManipulationStartedEventArgs manipulationStartedEventArgs = input as ManipulationStartedEventArgs;
					if (manipulationStartedEventArgs != null)
					{
						if (manipulationStartedEventArgs.RequestedComplete)
						{
							this._manipulationLogic.Complete(false);
							this._manipulationLogic.PushEventsToDevice();
							return;
						}
						if (manipulationStartedEventArgs.RequestedCancel)
						{
							this.OnManipulationCancel();
							return;
						}
						ManipulationDevice.ResumeAllTicking();
						this.StartTicking();
						return;
					}
				}
				else if (routedEvent == Manipulation.ManipulationInertiaStartingEvent)
				{
					this.StopTicking();
					this.RemoveAllManipulators();
					ManipulationInertiaStartingEventArgs manipulationInertiaStartingEventArgs = input as ManipulationInertiaStartingEventArgs;
					if (manipulationInertiaStartingEventArgs != null)
					{
						if (manipulationInertiaStartingEventArgs.RequestedCancel)
						{
							this.OnManipulationCancel();
							return;
						}
						this._manipulationLogic.BeginInertia(manipulationInertiaStartingEventArgs);
						return;
					}
				}
				else if (routedEvent == Manipulation.ManipulationCompletedEvent)
				{
					this._manipulationLogic.OnCompleted();
					ManipulationCompletedEventArgs manipulationCompletedEventArgs = input as ManipulationCompletedEventArgs;
					if (manipulationCompletedEventArgs != null)
					{
						if (manipulationCompletedEventArgs.RequestedCancel)
						{
							this.OnManipulationCancel();
							return;
						}
						if (!manipulationCompletedEventArgs.IsInertial || !this._ticking)
						{
							this.OnManipulationComplete();
							return;
						}
					}
				}
				else if (routedEvent == Manipulation.ManipulationBoundaryFeedbackEvent)
				{
					ManipulationBoundaryFeedbackEventArgs manipulationBoundaryFeedbackEventArgs = input as ManipulationBoundaryFeedbackEventArgs;
					if (manipulationBoundaryFeedbackEventArgs != null)
					{
						this._compensateForBoundaryFeedback = manipulationBoundaryFeedbackEventArgs.CompensateForBoundaryFeedback;
					}
				}
			}
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x00131E0C File Offset: 0x0013040C
		private void OnManipulationCancel()
		{
			this._manipulationEnded = true;
			if (this._manipulators != null)
			{
				if (this._removedManipulator != null)
				{
					this._removedManipulator.ManipulationEnded(true);
				}
				else
				{
					foreach (IManipulator manipulator in new List<IManipulator>(this._manipulators))
					{
						manipulator.ManipulationEnded(true);
					}
				}
			}
			this.RemoveManipulationDevice();
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x00131E90 File Offset: 0x00130490
		private void OnManipulationComplete()
		{
			this._manipulationEnded = true;
			if (this._manipulators != null)
			{
				foreach (IManipulator manipulator in new List<IManipulator>(this._manipulators))
				{
					manipulator.ManipulationEnded(false);
				}
			}
			this.RemoveManipulationDevice();
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x00131EFC File Offset: 0x001304FC
		internal void SetManipulationParameters(ManipulationParameters2D parameter)
		{
			this._manipulationLogic.SetManipulationParameters(parameter);
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x00131F0A File Offset: 0x0013050A
		internal void CompleteManipulation(bool withInertia)
		{
			if (this._manipulationLogic != null)
			{
				this._manipulationLogic.Complete(withInertia);
				this._manipulationLogic.PushEventsToDevice();
			}
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x00131F2B File Offset: 0x0013052B
		internal void ProcessManipulationInput(InputEventArgs e)
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, EventTrace.Event.ManipulationEventRaised, 0);
			this._inputManager.ProcessInput(e);
		}

		// Token: 0x04002070 RID: 8304
		private InputManager _inputManager;

		// Token: 0x04002071 RID: 8305
		private ManipulationLogic _manipulationLogic;

		// Token: 0x04002072 RID: 8306
		private PresentationSource _activeSource;

		// Token: 0x04002073 RID: 8307
		private UIElement _target;

		// Token: 0x04002074 RID: 8308
		private List<IManipulator> _manipulators;

		// Token: 0x04002075 RID: 8309
		private bool _ticking;

		// Token: 0x04002076 RID: 8310
		private bool _wasTicking;

		// Token: 0x04002077 RID: 8311
		private Func<Point, Point> _compensateForBoundaryFeedback;

		// Token: 0x04002078 RID: 8312
		private bool _manipulationEnded;

		// Token: 0x04002079 RID: 8313
		private IManipulator _removedManipulator;

		// Token: 0x0400207A RID: 8314
		[ThreadStatic]
		private static long LastUpdatedTimestamp;

		// Token: 0x0400207B RID: 8315
		private const long ThrottleTimeout = 50000000L;

		// Token: 0x0400207C RID: 8316
		[ThreadStatic]
		private static Dictionary<UIElement, ManipulationDevice> _manipulationDevices;
	}
}
