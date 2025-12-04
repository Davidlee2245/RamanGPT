using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x020003F5 RID: 1013
	public sealed class ManipulationCompletedEventArgs : InputEventArgs
	{
		// Token: 0x06002A64 RID: 10852 RVA: 0x00118060 File Offset: 0x00116660
		internal ManipulationCompletedEventArgs(ManipulationDevice manipulationDevice, int timestamp, IInputElement manipulationContainer, Point origin, ManipulationDelta total, ManipulationVelocities velocities, bool isInertial) : base(manipulationDevice, timestamp)
		{
			if (total == null)
			{
				throw new ArgumentNullException("total");
			}
			if (velocities == null)
			{
				throw new ArgumentNullException("velocities");
			}
			base.RoutedEvent = Manipulation.ManipulationCompletedEvent;
			this.ManipulationContainer = manipulationContainer;
			this.ManipulationOrigin = origin;
			this.TotalManipulation = total;
			this.FinalVelocities = velocities;
			this.IsInertial = isInertial;
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x001180C8 File Offset: 0x001166C8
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
			if (base.RoutedEvent == Manipulation.ManipulationCompletedEvent)
			{
				((EventHandler<ManipulationCompletedEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x00118114 File Offset: 0x00116714
		// (set) Token: 0x06002A67 RID: 10855 RVA: 0x0011811C File Offset: 0x0011671C
		public bool IsInertial { get; private set; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x00118125 File Offset: 0x00116725
		// (set) Token: 0x06002A69 RID: 10857 RVA: 0x0011812D File Offset: 0x0011672D
		public IInputElement ManipulationContainer { get; private set; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x00118136 File Offset: 0x00116736
		// (set) Token: 0x06002A6B RID: 10859 RVA: 0x0011813E File Offset: 0x0011673E
		public Point ManipulationOrigin { get; private set; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x00118147 File Offset: 0x00116747
		// (set) Token: 0x06002A6D RID: 10861 RVA: 0x0011814F File Offset: 0x0011674F
		public ManipulationDelta TotalManipulation { get; private set; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x00118158 File Offset: 0x00116758
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x00118160 File Offset: 0x00116760
		public ManipulationVelocities FinalVelocities { get; private set; }

		// Token: 0x06002A70 RID: 10864 RVA: 0x00118169 File Offset: 0x00116769
		public bool Cancel()
		{
			if (!this.IsInertial)
			{
				this.RequestedCancel = true;
				return true;
			}
			return false;
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x0011817D File Offset: 0x0011677D
		// (set) Token: 0x06002A72 RID: 10866 RVA: 0x00118185 File Offset: 0x00116785
		internal bool RequestedCancel { get; private set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x0011818E File Offset: 0x0011678E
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

		// Token: 0x04001D79 RID: 7545
		private IEnumerable<IManipulator> _manipulators;
	}
}
