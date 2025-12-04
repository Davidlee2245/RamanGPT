using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x020003F4 RID: 1012
	public sealed class ManipulationBoundaryFeedbackEventArgs : InputEventArgs
	{
		// Token: 0x06002A5B RID: 10843 RVA: 0x00117F93 File Offset: 0x00116593
		internal ManipulationBoundaryFeedbackEventArgs(ManipulationDevice manipulationDevice, int timestamp, IInputElement manipulationContainer, ManipulationDelta boundaryFeedback) : base(manipulationDevice, timestamp)
		{
			base.RoutedEvent = Manipulation.ManipulationBoundaryFeedbackEvent;
			this.ManipulationContainer = manipulationContainer;
			this.BoundaryFeedback = boundaryFeedback;
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x00117FB8 File Offset: 0x001165B8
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
			if (base.RoutedEvent == Manipulation.ManipulationBoundaryFeedbackEvent)
			{
				((EventHandler<ManipulationBoundaryFeedbackEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x00118004 File Offset: 0x00116604
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x0011800C File Offset: 0x0011660C
		public IInputElement ManipulationContainer { get; private set; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06002A5F RID: 10847 RVA: 0x00118015 File Offset: 0x00116615
		// (set) Token: 0x06002A60 RID: 10848 RVA: 0x0011801D File Offset: 0x0011661D
		public ManipulationDelta BoundaryFeedback { get; private set; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x00118026 File Offset: 0x00116626
		// (set) Token: 0x06002A62 RID: 10850 RVA: 0x0011802E File Offset: 0x0011662E
		internal Func<Point, Point> CompensateForBoundaryFeedback { get; set; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x00118037 File Offset: 0x00116637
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

		// Token: 0x04001D72 RID: 7538
		private IEnumerable<IManipulator> _manipulators;
	}
}
