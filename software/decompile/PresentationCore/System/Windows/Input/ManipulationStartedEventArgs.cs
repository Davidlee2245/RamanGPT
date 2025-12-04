using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x020003F1 RID: 1009
	public sealed class ManipulationStartedEventArgs : InputEventArgs
	{
		// Token: 0x06002A1C RID: 10780 RVA: 0x00117976 File Offset: 0x00115F76
		internal ManipulationStartedEventArgs(ManipulationDevice manipulationDevice, int timestamp, IInputElement manipulationContainer, Point origin) : base(manipulationDevice, timestamp)
		{
			base.RoutedEvent = Manipulation.ManipulationStartedEvent;
			this.ManipulationContainer = manipulationContainer;
			this.ManipulationOrigin = origin;
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x0011799C File Offset: 0x00115F9C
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
			if (base.RoutedEvent == Manipulation.ManipulationStartedEvent)
			{
				((EventHandler<ManipulationStartedEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x001179E8 File Offset: 0x00115FE8
		// (set) Token: 0x06002A1F RID: 10783 RVA: 0x001179F0 File Offset: 0x00115FF0
		public IInputElement ManipulationContainer { get; private set; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x001179F9 File Offset: 0x00115FF9
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x00117A01 File Offset: 0x00116001
		public Point ManipulationOrigin { get; private set; }

		// Token: 0x06002A22 RID: 10786 RVA: 0x00117A0A File Offset: 0x0011600A
		public void Complete()
		{
			this.RequestedComplete = true;
			this.RequestedCancel = false;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x00117A1A File Offset: 0x0011601A
		public bool Cancel()
		{
			this.RequestedCancel = true;
			this.RequestedComplete = false;
			return true;
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x00117A2B File Offset: 0x0011602B
		// (set) Token: 0x06002A25 RID: 10789 RVA: 0x00117A33 File Offset: 0x00116033
		internal bool RequestedComplete { get; private set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x00117A3C File Offset: 0x0011603C
		// (set) Token: 0x06002A27 RID: 10791 RVA: 0x00117A44 File Offset: 0x00116044
		internal bool RequestedCancel { get; private set; }

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x00117A4D File Offset: 0x0011604D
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

		// Token: 0x04001D58 RID: 7512
		private IEnumerable<IManipulator> _manipulators;
	}
}
