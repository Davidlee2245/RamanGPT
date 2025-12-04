using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x020003F2 RID: 1010
	public sealed class ManipulationDeltaEventArgs : InputEventArgs
	{
		// Token: 0x06002A29 RID: 10793 RVA: 0x00117A74 File Offset: 0x00116074
		internal ManipulationDeltaEventArgs(ManipulationDevice manipulationDevice, int timestamp, IInputElement manipulationContainer, Point origin, ManipulationDelta delta, ManipulationDelta cumulative, ManipulationVelocities velocities, bool isInertial) : base(manipulationDevice, timestamp)
		{
			if (delta == null)
			{
				throw new ArgumentNullException("delta");
			}
			if (cumulative == null)
			{
				throw new ArgumentNullException("cumulative");
			}
			if (velocities == null)
			{
				throw new ArgumentNullException("velocities");
			}
			base.RoutedEvent = Manipulation.ManipulationDeltaEvent;
			this.ManipulationContainer = manipulationContainer;
			this.ManipulationOrigin = origin;
			this.DeltaManipulation = delta;
			this.CumulativeManipulation = cumulative;
			this.Velocities = velocities;
			this.IsInertial = isInertial;
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x00117AF0 File Offset: 0x001160F0
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			if (genericHandler == null)
			{
				throw new ArgumentNullException("genericHandler");
			}
			if (genericTarget == null)
			{
				throw new ArgumentNullException("genericTarget");
			}
			if (base.RoutedEvent == Manipulation.ManipulationDeltaEvent)
			{
				((EventHandler<ManipulationDeltaEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x00117B3C File Offset: 0x0011613C
		// (set) Token: 0x06002A2C RID: 10796 RVA: 0x00117B44 File Offset: 0x00116144
		public bool IsInertial { get; private set; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x00117B4D File Offset: 0x0011614D
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x00117B55 File Offset: 0x00116155
		public IInputElement ManipulationContainer { get; private set; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x00117B5E File Offset: 0x0011615E
		// (set) Token: 0x06002A30 RID: 10800 RVA: 0x00117B66 File Offset: 0x00116166
		public Point ManipulationOrigin { get; private set; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x00117B6F File Offset: 0x0011616F
		// (set) Token: 0x06002A32 RID: 10802 RVA: 0x00117B77 File Offset: 0x00116177
		public ManipulationDelta CumulativeManipulation { get; private set; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x00117B80 File Offset: 0x00116180
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x00117B88 File Offset: 0x00116188
		public ManipulationDelta DeltaManipulation { get; private set; }

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x00117B91 File Offset: 0x00116191
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x00117B99 File Offset: 0x00116199
		public ManipulationVelocities Velocities { get; private set; }

		// Token: 0x06002A37 RID: 10807 RVA: 0x00117BA2 File Offset: 0x001161A2
		public void ReportBoundaryFeedback(ManipulationDelta unusedManipulation)
		{
			if (unusedManipulation == null)
			{
				throw new ArgumentNullException("unusedManipulation");
			}
			this.UnusedManipulation = unusedManipulation;
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x00117BB9 File Offset: 0x001161B9
		// (set) Token: 0x06002A39 RID: 10809 RVA: 0x00117BC1 File Offset: 0x001161C1
		internal ManipulationDelta UnusedManipulation { get; private set; }

		// Token: 0x06002A3A RID: 10810 RVA: 0x00117BCA File Offset: 0x001161CA
		public void Complete()
		{
			this.RequestedComplete = true;
			this.RequestedInertia = false;
			this.RequestedCancel = false;
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x00117BE1 File Offset: 0x001161E1
		public void StartInertia()
		{
			this.RequestedComplete = true;
			this.RequestedInertia = true;
			this.RequestedCancel = false;
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x00117BF8 File Offset: 0x001161F8
		public bool Cancel()
		{
			if (!this.IsInertial)
			{
				this.RequestedCancel = true;
				this.RequestedComplete = false;
				this.RequestedInertia = false;
				return true;
			}
			return false;
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x00117C1A File Offset: 0x0011621A
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x00117C22 File Offset: 0x00116222
		internal bool RequestedComplete { get; private set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x00117C2B File Offset: 0x0011622B
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x00117C33 File Offset: 0x00116233
		internal bool RequestedInertia { get; private set; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x00117C3C File Offset: 0x0011623C
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x00117C44 File Offset: 0x00116244
		internal bool RequestedCancel { get; private set; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x00117C4D File Offset: 0x0011624D
		public IEnumerable<IManipulator> Manipulators
		{
			get
			{
				if (this._manipulators == null)
				{
					this._manipulators = ((ManipulationDevice)base.Device).GetManipulatorsReadOnly();
				}
				return this._manipulators;
			}
		}

		// Token: 0x04001D63 RID: 7523
		private IEnumerable<IManipulator> _manipulators;
	}
}
