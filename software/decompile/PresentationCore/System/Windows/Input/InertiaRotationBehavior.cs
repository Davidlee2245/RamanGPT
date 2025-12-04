using System;
using System.Windows.Input.Manipulations;

namespace System.Windows.Input
{
	// Token: 0x02000489 RID: 1161
	public class InertiaRotationBehavior
	{
		// Token: 0x060030AA RID: 12458 RVA: 0x0012DA47 File Offset: 0x0012C047
		public InertiaRotationBehavior()
		{
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x0012DA7C File Offset: 0x0012C07C
		internal InertiaRotationBehavior(double initialVelocity)
		{
			this._initialVelocity = initialVelocity;
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x0012DAB8 File Offset: 0x0012C0B8
		// (set) Token: 0x060030AD RID: 12461 RVA: 0x0012DAC0 File Offset: 0x0012C0C0
		public double InitialVelocity
		{
			get
			{
				return this._initialVelocity;
			}
			set
			{
				this._isInitialVelocitySet = true;
				this._initialVelocity = value;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x0012DAD0 File Offset: 0x0012C0D0
		// (set) Token: 0x060030AF RID: 12463 RVA: 0x0012DAD8 File Offset: 0x0012C0D8
		public double DesiredDeceleration
		{
			get
			{
				return this._desiredDeceleration;
			}
			set
			{
				if (double.IsInfinity(value) || double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._isDesiredDecelerationSet = true;
				this._desiredDeceleration = value;
				this._isDesiredRotationSet = false;
				this._desiredRotation = double.NaN;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x060030B0 RID: 12464 RVA: 0x0012DB24 File Offset: 0x0012C124
		// (set) Token: 0x060030B1 RID: 12465 RVA: 0x0012DB2C File Offset: 0x0012C12C
		public double DesiredRotation
		{
			get
			{
				return this._desiredRotation;
			}
			set
			{
				if (double.IsInfinity(value) || double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._isDesiredRotationSet = true;
				this._desiredRotation = value;
				this._isDesiredDecelerationSet = false;
				this._desiredDeceleration = double.NaN;
			}
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x0012DB78 File Offset: 0x0012C178
		internal bool CanUseForInertia()
		{
			return this._isInitialVelocitySet || this._isDesiredDecelerationSet || this._isDesiredRotationSet;
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x0012DB94 File Offset: 0x0012C194
		internal static void ApplyParameters(InertiaRotationBehavior behavior, InertiaProcessor2D processor, double initialVelocity)
		{
			if (behavior != null && behavior.CanUseForInertia())
			{
				InertiaRotationBehavior2D inertiaRotationBehavior2D = new InertiaRotationBehavior2D();
				if (behavior._isInitialVelocitySet)
				{
					inertiaRotationBehavior2D.InitialVelocity = (float)AngleUtil.DegreesToRadians(behavior._initialVelocity);
				}
				else
				{
					inertiaRotationBehavior2D.InitialVelocity = (float)AngleUtil.DegreesToRadians(initialVelocity);
				}
				if (behavior._isDesiredDecelerationSet)
				{
					inertiaRotationBehavior2D.DesiredDeceleration = (float)AngleUtil.DegreesToRadians(behavior._desiredDeceleration);
				}
				if (behavior._isDesiredRotationSet)
				{
					inertiaRotationBehavior2D.DesiredRotation = (float)AngleUtil.DegreesToRadians(behavior._desiredRotation);
				}
				processor.RotationBehavior = inertiaRotationBehavior2D;
			}
		}

		// Token: 0x04001F8F RID: 8079
		private bool _isInitialVelocitySet;

		// Token: 0x04001F90 RID: 8080
		private double _initialVelocity = double.NaN;

		// Token: 0x04001F91 RID: 8081
		private bool _isDesiredDecelerationSet;

		// Token: 0x04001F92 RID: 8082
		private double _desiredDeceleration = double.NaN;

		// Token: 0x04001F93 RID: 8083
		private bool _isDesiredRotationSet;

		// Token: 0x04001F94 RID: 8084
		private double _desiredRotation = double.NaN;
	}
}
