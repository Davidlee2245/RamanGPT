using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input.Manipulations;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003F0 RID: 1008
	public sealed class ManipulationStartingEventArgs : InputEventArgs
	{
		// Token: 0x06002A0C RID: 10764 RVA: 0x0011783B File Offset: 0x00115E3B
		internal ManipulationStartingEventArgs(ManipulationDevice manipulationDevice, int timestamp) : base(manipulationDevice, timestamp)
		{
			base.RoutedEvent = Manipulation.ManipulationStartingEvent;
			this.Mode = ManipulationModes.All;
			this.IsSingleTouchEnabled = true;
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06002A0D RID: 10765 RVA: 0x0011785F File Offset: 0x00115E5F
		// (set) Token: 0x06002A0E RID: 10766 RVA: 0x00117867 File Offset: 0x00115E67
		public ManipulationModes Mode
		{
			get
			{
				return this._mode;
			}
			set
			{
				if ((value & ~(ManipulationModes.TranslateX | ManipulationModes.TranslateY | ManipulationModes.Rotate | ManipulationModes.Scale)) != ManipulationModes.None)
				{
					throw new ArgumentException(SR.Get("Manipulation_InvalidManipulationMode"), "value");
				}
				this._mode = value;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x0011788B File Offset: 0x00115E8B
		// (set) Token: 0x06002A10 RID: 10768 RVA: 0x00117893 File Offset: 0x00115E93
		public IInputElement ManipulationContainer { get; set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06002A11 RID: 10769 RVA: 0x0011789C File Offset: 0x00115E9C
		// (set) Token: 0x06002A12 RID: 10770 RVA: 0x001178A4 File Offset: 0x00115EA4
		public ManipulationPivot Pivot { get; set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06002A13 RID: 10771 RVA: 0x001178AD File Offset: 0x00115EAD
		// (set) Token: 0x06002A14 RID: 10772 RVA: 0x001178B5 File Offset: 0x00115EB5
		public bool IsSingleTouchEnabled { get; set; }

		// Token: 0x06002A15 RID: 10773 RVA: 0x001178BE File Offset: 0x00115EBE
		public bool Cancel()
		{
			this.RequestedCancel = true;
			return true;
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x001178C8 File Offset: 0x00115EC8
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x001178D0 File Offset: 0x00115ED0
		internal bool RequestedCancel { get; private set; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x001178D9 File Offset: 0x00115ED9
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

		// Token: 0x06002A19 RID: 10777 RVA: 0x00117900 File Offset: 0x00115F00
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
			if (base.RoutedEvent == Manipulation.ManipulationStartingEvent)
			{
				((EventHandler<ManipulationStartingEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x0011794C File Offset: 0x00115F4C
		[Browsable(false)]
		public void SetManipulationParameter(ManipulationParameters2D parameter)
		{
			if (this._parameters == null)
			{
				this._parameters = new List<ManipulationParameters2D>(1);
			}
			this._parameters.Add(parameter);
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x0011796E File Offset: 0x00115F6E
		internal IList<ManipulationParameters2D> Parameters
		{
			get
			{
				return this._parameters;
			}
		}

		// Token: 0x04001D51 RID: 7505
		private List<ManipulationParameters2D> _parameters;

		// Token: 0x04001D52 RID: 7506
		private ManipulationModes _mode;

		// Token: 0x04001D53 RID: 7507
		private IEnumerable<IManipulator> _manipulators;
	}
}
