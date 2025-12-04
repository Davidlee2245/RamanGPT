using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input.Manipulations;

namespace System.Windows.Input
{
	// Token: 0x020003F3 RID: 1011
	public sealed class ManipulationInertiaStartingEventArgs : InputEventArgs
	{
		// Token: 0x06002A44 RID: 10820 RVA: 0x00117C74 File Offset: 0x00116274
		internal ManipulationInertiaStartingEventArgs(ManipulationDevice manipulationDevice, int timestamp, IInputElement manipulationContainer, Point origin, ManipulationVelocities initialVelocities, bool isInInertia) : base(manipulationDevice, timestamp)
		{
			if (initialVelocities == null)
			{
				throw new ArgumentNullException("initialVelocities");
			}
			base.RoutedEvent = Manipulation.ManipulationInertiaStartingEvent;
			this.ManipulationContainer = manipulationContainer;
			this.ManipulationOrigin = origin;
			this.InitialVelocities = initialVelocities;
			this._isInInertia = isInInertia;
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x00117CC4 File Offset: 0x001162C4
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
			if (base.RoutedEvent == Manipulation.ManipulationInertiaStartingEvent)
			{
				((EventHandler<ManipulationInertiaStartingEventArgs>)genericHandler)(genericTarget, this);
				return;
			}
			base.InvokeEventHandler(genericHandler, genericTarget);
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x00117D10 File Offset: 0x00116310
		// (set) Token: 0x06002A47 RID: 10823 RVA: 0x00117D18 File Offset: 0x00116318
		public IInputElement ManipulationContainer { get; private set; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x00117D21 File Offset: 0x00116321
		// (set) Token: 0x06002A49 RID: 10825 RVA: 0x00117D29 File Offset: 0x00116329
		public Point ManipulationOrigin { get; set; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002A4A RID: 10826 RVA: 0x00117D32 File Offset: 0x00116332
		// (set) Token: 0x06002A4B RID: 10827 RVA: 0x00117D3A File Offset: 0x0011633A
		public ManipulationVelocities InitialVelocities { get; private set; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002A4C RID: 10828 RVA: 0x00117D43 File Offset: 0x00116343
		// (set) Token: 0x06002A4D RID: 10829 RVA: 0x00117D71 File Offset: 0x00116371
		public InertiaTranslationBehavior TranslationBehavior
		{
			get
			{
				if (!this.IsBehaviorSet(ManipulationInertiaStartingEventArgs.Behaviors.Translation))
				{
					this._translationBehavior = new InertiaTranslationBehavior(this.InitialVelocities.LinearVelocity);
					this.SetBehavior(ManipulationInertiaStartingEventArgs.Behaviors.Translation);
				}
				return this._translationBehavior;
			}
			set
			{
				this._translationBehavior = value;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002A4E RID: 10830 RVA: 0x00117D7A File Offset: 0x0011637A
		// (set) Token: 0x06002A4F RID: 10831 RVA: 0x00117DA8 File Offset: 0x001163A8
		public InertiaRotationBehavior RotationBehavior
		{
			get
			{
				if (!this.IsBehaviorSet(ManipulationInertiaStartingEventArgs.Behaviors.Rotation))
				{
					this._rotationBehavior = new InertiaRotationBehavior(this.InitialVelocities.AngularVelocity);
					this.SetBehavior(ManipulationInertiaStartingEventArgs.Behaviors.Rotation);
				}
				return this._rotationBehavior;
			}
			set
			{
				this._rotationBehavior = value;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06002A50 RID: 10832 RVA: 0x00117DB1 File Offset: 0x001163B1
		// (set) Token: 0x06002A51 RID: 10833 RVA: 0x00117DDF File Offset: 0x001163DF
		public InertiaExpansionBehavior ExpansionBehavior
		{
			get
			{
				if (!this.IsBehaviorSet(ManipulationInertiaStartingEventArgs.Behaviors.Expansion))
				{
					this._expansionBehavior = new InertiaExpansionBehavior(this.InitialVelocities.ExpansionVelocity);
					this.SetBehavior(ManipulationInertiaStartingEventArgs.Behaviors.Expansion);
				}
				return this._expansionBehavior;
			}
			set
			{
				this._expansionBehavior = value;
			}
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x00117DE8 File Offset: 0x001163E8
		public bool Cancel()
		{
			if (!this._isInInertia)
			{
				this.RequestedCancel = true;
				return true;
			}
			return false;
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06002A53 RID: 10835 RVA: 0x00117DFC File Offset: 0x001163FC
		// (set) Token: 0x06002A54 RID: 10836 RVA: 0x00117E04 File Offset: 0x00116404
		internal bool RequestedCancel { get; private set; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x00117E0D File Offset: 0x0011640D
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

		// Token: 0x06002A56 RID: 10838 RVA: 0x00117E33 File Offset: 0x00116433
		[Browsable(false)]
		public void SetInertiaParameter(InertiaParameters2D parameter)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (this._inertiaParameters == null)
			{
				this._inertiaParameters = new List<InertiaParameters2D>();
			}
			this._inertiaParameters.Add(parameter);
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x00117E64 File Offset: 0x00116464
		internal bool CanBeginInertia()
		{
			return (this._inertiaParameters != null && this._inertiaParameters.Count > 0) || (this._translationBehavior != null && this._translationBehavior.CanUseForInertia()) || (this._rotationBehavior != null && this._rotationBehavior.CanUseForInertia()) || (this._expansionBehavior != null && this._expansionBehavior.CanUseForInertia());
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x00117ED0 File Offset: 0x001164D0
		internal void ApplyParameters(InertiaProcessor2D processor)
		{
			processor.InitialOriginX = (float)this.ManipulationOrigin.X;
			processor.InitialOriginY = (float)this.ManipulationOrigin.Y;
			ManipulationVelocities initialVelocities = this.InitialVelocities;
			InertiaTranslationBehavior.ApplyParameters(this._translationBehavior, processor, initialVelocities.LinearVelocity);
			InertiaRotationBehavior.ApplyParameters(this._rotationBehavior, processor, initialVelocities.AngularVelocity);
			InertiaExpansionBehavior.ApplyParameters(this._expansionBehavior, processor, initialVelocities.ExpansionVelocity);
			if (this._inertiaParameters != null)
			{
				int i = 0;
				int count = this._inertiaParameters.Count;
				while (i < count)
				{
					processor.SetParameters(this._inertiaParameters[i]);
					i++;
				}
			}
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x00117F76 File Offset: 0x00116576
		private bool IsBehaviorSet(ManipulationInertiaStartingEventArgs.Behaviors behavior)
		{
			return (this._behaviors & behavior) == behavior;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x00117F83 File Offset: 0x00116583
		private void SetBehavior(ManipulationInertiaStartingEventArgs.Behaviors behavior)
		{
			this._behaviors |= behavior;
		}

		// Token: 0x04001D68 RID: 7528
		private List<InertiaParameters2D> _inertiaParameters;

		// Token: 0x04001D69 RID: 7529
		private InertiaTranslationBehavior _translationBehavior;

		// Token: 0x04001D6A RID: 7530
		private InertiaRotationBehavior _rotationBehavior;

		// Token: 0x04001D6B RID: 7531
		private InertiaExpansionBehavior _expansionBehavior;

		// Token: 0x04001D6C RID: 7532
		private ManipulationInertiaStartingEventArgs.Behaviors _behaviors;

		// Token: 0x04001D6D RID: 7533
		private bool _isInInertia;

		// Token: 0x04001D6E RID: 7534
		private IEnumerable<IManipulator> _manipulators;

		// Token: 0x020004C4 RID: 1220
		[Flags]
		private enum Behaviors
		{
			// Token: 0x040020A3 RID: 8355
			None = 0,
			// Token: 0x040020A4 RID: 8356
			Translation = 1,
			// Token: 0x040020A5 RID: 8357
			Rotation = 2,
			// Token: 0x040020A6 RID: 8358
			Expansion = 4
		}
	}
}
