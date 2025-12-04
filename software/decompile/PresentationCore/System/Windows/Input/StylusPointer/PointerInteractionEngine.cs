using System;
using System.Collections.Generic;
using System.Windows.Media;
using MS.Internal;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x0200053E RID: 1342
	internal class PointerInteractionEngine : IDisposable
	{
		// Token: 0x1400018F RID: 399
		// (add) Token: 0x060036AC RID: 13996 RVA: 0x001449C4 File Offset: 0x00142FC4
		// (remove) Token: 0x060036AD RID: 13997 RVA: 0x001449FC File Offset: 0x00142FFC
		internal event EventHandler<RawStylusSystemGestureInputReport> InteractionDetected;

		// Token: 0x060036AE RID: 13998 RVA: 0x00144A34 File Offset: 0x00143034
		internal PointerInteractionEngine(PointerStylusDevice stylusDevice, List<UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION> configuration = null)
		{
			this._stylusDevice = stylusDevice;
			TabletDeviceType type = this._stylusDevice.TabletDevice.Type;
			IntPtr zero = IntPtr.Zero;
			UnsafeNativeMethods.CreateInteractionContext(out zero);
			this._interactionContext = new SecurityCriticalDataForSet<IntPtr>(zero);
			if (configuration == null)
			{
				configuration = PointerInteractionEngine.DefaultConfiguration;
			}
			if (this._interactionContext.Value != IntPtr.Zero)
			{
				UnsafeNativeMethods.SetPropertyInteractionContext(this._interactionContext.Value, UnsafeNativeMethods.INTERACTION_CONTEXT_PROPERTY.INTERACTION_CONTEXT_PROPERTY_FILTER_POINTERS, Convert.ToUInt32(false));
				UnsafeNativeMethods.SetPropertyInteractionContext(this._interactionContext.Value, UnsafeNativeMethods.INTERACTION_CONTEXT_PROPERTY.INTERACTION_CONTEXT_PROPERTY_MEASUREMENT_UNITS, 1U);
				UnsafeNativeMethods.SetInteractionConfigurationInteractionContext(this._interactionContext.Value, (uint)configuration.Count, configuration.ToArray());
				this._callbackDelegate = new UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT_CALLBACK(this.Callback);
				UnsafeNativeMethods.RegisterOutputCallbackInteractionContext(this._interactionContext.Value, this._callbackDelegate, (IntPtr)0);
			}
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x00144B18 File Offset: 0x00143118
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (this._interactionContext.Value != IntPtr.Zero)
				{
					UnsafeNativeMethods.DestroyInteractionContext(this._interactionContext.Value);
					this._interactionContext.Value = IntPtr.Zero;
				}
				this._disposed = true;
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x00144B6C File Offset: 0x0014316C
		~PointerInteractionEngine()
		{
			this.Dispose(false);
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x00144B9C File Offset: 0x0014319C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x00144BAC File Offset: 0x001431AC
		internal void Update(RawStylusInputReport rsir)
		{
			try
			{
				UnsafeNativeMethods.BufferPointerPacketsInteractionContext(this._interactionContext.Value, 1U, new UnsafeNativeMethods.POINTER_INFO[]
				{
					this._stylusDevice.CurrentPointerInfo
				});
				this.DetectHover();
				this.DetectFlick(rsir);
				UnsafeNativeMethods.ProcessBufferedPacketsInteractionContext(this._interactionContext.Value);
			}
			catch
			{
			}
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x00144C14 File Offset: 0x00143214
		private void Callback(IntPtr clientData, ref UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT output)
		{
			SystemGesture systemGesture = SystemGesture.None;
			switch (output.interactionId)
			{
			case UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_MANIPULATION:
				systemGesture = this.DetectDragOrFlick(output);
				break;
			case UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_TAP:
				systemGesture = SystemGesture.Tap;
				break;
			case UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_SECONDARY_TAP:
				systemGesture = SystemGesture.RightTap;
				break;
			case UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_HOLD:
				this._firedHold = true;
				if (output.interactionFlags.HasFlag(UnsafeNativeMethods.INTERACTION_FLAGS.INTERACTION_FLAG_BEGIN))
				{
					systemGesture = SystemGesture.HoldEnter;
				}
				else
				{
					systemGesture = SystemGesture.HoldLeave;
				}
				break;
			}
			if (systemGesture != SystemGesture.None)
			{
				EventHandler<RawStylusSystemGestureInputReport> interactionDetected = this.InteractionDetected;
				if (interactionDetected == null)
				{
					return;
				}
				interactionDetected(this, new RawStylusSystemGestureInputReport(InputMode.Foreground, Environment.TickCount, this._stylusDevice.CriticalActiveSource, null, -1, -1, systemGesture, Convert.ToInt32(output.x), Convert.ToInt32(output.y), 0));
			}
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x00144CCC File Offset: 0x001432CC
		private void DetectFlick(RawStylusInputReport rsir)
		{
			PointerFlickEngine flickEngine = this._flickEngine;
			if (flickEngine != null)
			{
				flickEngine.Update(rsir, false);
			}
			if (rsir.Actions == RawStylusActions.Up)
			{
				PointerFlickEngine flickEngine2 = this._flickEngine;
				bool? flag;
				if (flickEngine2 == null)
				{
					flag = null;
				}
				else
				{
					PointerFlickEngine.FlickResult result = flickEngine2.Result;
					flag = ((result != null) ? new bool?(result.CanBeFlick) : null);
				}
				bool? flag2 = flag;
				if (flag2.GetValueOrDefault())
				{
					EventHandler<RawStylusSystemGestureInputReport> interactionDetected = this.InteractionDetected;
					if (interactionDetected != null)
					{
						interactionDetected(this, new RawStylusSystemGestureInputReport(InputMode.Foreground, Environment.TickCount, this._stylusDevice.CriticalActiveSource, null, -1, -1, SystemGesture.Flick, Convert.ToInt32(this._flickEngine.Result.TabletStart.X), Convert.ToInt32(this._flickEngine.Result.TabletStart.Y), 0));
					}
					this._firedFlick = true;
				}
			}
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x00144DA4 File Offset: 0x001433A4
		private void DetectHover()
		{
			if (this._stylusDevice.TabletDevice.Type == TabletDeviceType.Stylus)
			{
				SystemGesture systemGesture = SystemGesture.None;
				if (this._stylusDevice.IsNew)
				{
					this._hoverState = PointerInteractionEngine.HoverState.AwaitingHover;
				}
				switch (this._hoverState)
				{
				case PointerInteractionEngine.HoverState.AwaitingHover:
					if (this._stylusDevice.InAir)
					{
						this._hoverStartTicks = this._stylusDevice.TimeStamp;
						this._hoverState = PointerInteractionEngine.HoverState.TimingHover;
					}
					break;
				case PointerInteractionEngine.HoverState.TimingHover:
					if (this._stylusDevice.InAir)
					{
						if (this._stylusDevice.TimeStamp < this._hoverStartTicks)
						{
							this._hoverStartTicks = this._stylusDevice.TimeStamp;
						}
						else if (this._stylusDevice.TimeStamp - this._hoverStartTicks > 275U)
						{
							systemGesture = SystemGesture.HoverEnter;
							this._hoverState = PointerInteractionEngine.HoverState.InHover;
						}
					}
					else if (this._stylusDevice.IsDown)
					{
						this._hoverState = PointerInteractionEngine.HoverState.HoverCancelled;
					}
					break;
				case PointerInteractionEngine.HoverState.HoverCancelled:
					if (this._stylusDevice.InAir)
					{
						this._hoverState = PointerInteractionEngine.HoverState.AwaitingHover;
					}
					break;
				case PointerInteractionEngine.HoverState.InHover:
					if (this._stylusDevice.IsDown || !this._stylusDevice.InRange)
					{
						systemGesture = SystemGesture.HoverLeave;
						this._hoverState = PointerInteractionEngine.HoverState.HoverCancelled;
					}
					break;
				}
				if (systemGesture != SystemGesture.None)
				{
					EventHandler<RawStylusSystemGestureInputReport> interactionDetected = this.InteractionDetected;
					if (interactionDetected == null)
					{
						return;
					}
					interactionDetected(this, new RawStylusSystemGestureInputReport(InputMode.Foreground, Environment.TickCount, this._stylusDevice.CriticalActiveSource, null, -1, -1, systemGesture, Convert.ToInt32(this._stylusDevice.RawStylusPoint.X), Convert.ToInt32(this._stylusDevice.RawStylusPoint.Y), 0));
				}
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x00144F34 File Offset: 0x00143534
		private SystemGesture DetectDragOrFlick(UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT output)
		{
			SystemGesture result = SystemGesture.None;
			if (output.interactionFlags.HasFlag(UnsafeNativeMethods.INTERACTION_FLAGS.INTERACTION_FLAG_END))
			{
				this._firedDrag = false;
				this._firedHold = false;
				this._firedFlick = false;
			}
			else if (!this._firedDrag && !this._firedFlick)
			{
				PointerFlickEngine flickEngine = this._flickEngine;
				bool? flag;
				if (flickEngine == null)
				{
					flag = null;
				}
				else
				{
					PointerFlickEngine.FlickResult result2 = flickEngine.Result;
					flag = ((result2 != null) ? new bool?(!result2.CanBeFlick) : null);
				}
				if (flag ?? true)
				{
					DpiScale dpi = VisualTreeHelper.GetDpi(this._stylusDevice.CriticalActiveSource.RootVisual);
					double num = (double)output.arguments.manipulation.cumulative.translationX / dpi.PixelsPerInchX;
					double num2 = (double)output.arguments.manipulation.cumulative.translationY / dpi.PixelsPerInchY;
					if (num > 0.106299 || num2 > 0.106299)
					{
						result = (this._firedHold ? SystemGesture.RightDrag : SystemGesture.Drag);
						this._firedDrag = true;
					}
				}
			}
			return result;
		}

		// Token: 0x040023B8 RID: 9144
		private const int HoverActivationThresholdTicks = 275;

		// Token: 0x040023B9 RID: 9145
		private const double DragThresholdInches = 0.106299;

		// Token: 0x040023BA RID: 9146
		private static List<UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION> DefaultConfiguration = new List<UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION>
		{
			new UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION
			{
				enable = UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION,
				interactionId = UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_TAP
			},
			new UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION
			{
				enable = UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION,
				interactionId = UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_HOLD
			},
			new UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION
			{
				enable = UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION,
				interactionId = UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_SECONDARY_TAP
			},
			new UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION
			{
				enable = (UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION | UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_X | UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_Y | UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS.INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_INERTIA),
				interactionId = UnsafeNativeMethods.INTERACTION_ID.INTERACTION_ID_MANIPULATION
			}
		};

		// Token: 0x040023BB RID: 9147
		private SecurityCriticalDataForSet<IntPtr> _interactionContext = new SecurityCriticalDataForSet<IntPtr>(IntPtr.Zero);

		// Token: 0x040023BC RID: 9148
		private PointerStylusDevice _stylusDevice;

		// Token: 0x040023BD RID: 9149
		private UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT_CALLBACK _callbackDelegate;

		// Token: 0x040023BE RID: 9150
		private bool _firedDrag;

		// Token: 0x040023BF RID: 9151
		private bool _firedHold;

		// Token: 0x040023C0 RID: 9152
		private bool _firedFlick;

		// Token: 0x040023C1 RID: 9153
		private PointerInteractionEngine.HoverState _hoverState;

		// Token: 0x040023C2 RID: 9154
		private uint _hoverStartTicks;

		// Token: 0x040023C3 RID: 9155
		private PointerFlickEngine _flickEngine;

		// Token: 0x040023C5 RID: 9157
		private bool _disposed;

		// Token: 0x0200053F RID: 1343
		private enum HoverState
		{
			// Token: 0x040023C7 RID: 9159
			AwaitingHover,
			// Token: 0x040023C8 RID: 9160
			TimingHover,
			// Token: 0x040023C9 RID: 9161
			HoverCancelled,
			// Token: 0x040023CA RID: 9162
			InHover
		}
	}
}
