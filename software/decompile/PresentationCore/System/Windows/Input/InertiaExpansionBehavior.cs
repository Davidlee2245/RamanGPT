using System;
using System.Windows.Input.Manipulations;

namespace System.Windows.Input
{
	// Token: 0x02000488 RID: 1160
	public class InertiaExpansionBehavior
	{
		// Token: 0x0600309E RID: 12446 RVA: 0x0012D7B8 File Offset: 0x0012BDB8
		public InertiaExpansionBehavior()
		{
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x0012D824 File Offset: 0x0012BE24
		internal InertiaExpansionBehavior(Vector initialVelocity)
		{
			this._initialVelocity = initialVelocity;
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0012D896 File Offset: 0x0012BE96
		// (set) Token: 0x060030A1 RID: 12449 RVA: 0x0012D89E File Offset: 0x0012BE9E
		public Vector InitialVelocity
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

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x0012D8AE File Offset: 0x0012BEAE
		// (set) Token: 0x060030A3 RID: 12451 RVA: 0x0012D8B8 File Offset: 0x0012BEB8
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
				this._isDesiredExpansionSet = false;
				this._desiredExpansion = new Vector(double.NaN, double.NaN);
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x0012D912 File Offset: 0x0012BF12
		// (set) Token: 0x060030A5 RID: 12453 RVA: 0x0012D91A File Offset: 0x0012BF1A
		public Vector DesiredExpansion
		{
			get
			{
				return this._desiredExpansion;
			}
			set
			{
				this._isDesiredExpansionSet = true;
				this._desiredExpansion = value;
				this._isDesiredDecelerationSet = false;
				this._desiredDeceleration = double.NaN;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x0012D940 File Offset: 0x0012BF40
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x0012D948 File Offset: 0x0012BF48
		public double InitialRadius
		{
			get
			{
				return this._initialRadius;
			}
			set
			{
				this._isInitialRadiusSet = true;
				this._initialRadius = value;
			}
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x0012D958 File Offset: 0x0012BF58
		internal bool CanUseForInertia()
		{
			return this._isInitialVelocitySet || this._isInitialRadiusSet || this._isDesiredDecelerationSet || this._isDesiredExpansionSet;
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x0012D97C File Offset: 0x0012BF7C
		internal static void ApplyParameters(InertiaExpansionBehavior behavior, InertiaProcessor2D processor, Vector initialVelocity)
		{
			if (behavior != null && behavior.CanUseForInertia())
			{
				InertiaExpansionBehavior2D inertiaExpansionBehavior2D = new InertiaExpansionBehavior2D();
				if (behavior._isInitialVelocitySet)
				{
					inertiaExpansionBehavior2D.InitialVelocityX = (float)behavior._initialVelocity.X;
					inertiaExpansionBehavior2D.InitialVelocityY = (float)behavior._initialVelocity.Y;
				}
				else
				{
					inertiaExpansionBehavior2D.InitialVelocityX = (float)initialVelocity.X;
					inertiaExpansionBehavior2D.InitialVelocityY = (float)initialVelocity.Y;
				}
				if (behavior._isDesiredDecelerationSet)
				{
					inertiaExpansionBehavior2D.DesiredDeceleration = (float)behavior._desiredDeceleration;
				}
				if (behavior._isDesiredExpansionSet)
				{
					inertiaExpansionBehavior2D.DesiredExpansionX = (float)behavior._desiredExpansion.X;
					inertiaExpansionBehavior2D.DesiredExpansionY = (float)behavior._desiredExpansion.Y;
				}
				if (behavior._isInitialRadiusSet)
				{
					inertiaExpansionBehavior2D.InitialRadius = (float)behavior._initialRadius;
				}
				processor.ExpansionBehavior = inertiaExpansionBehavior2D;
			}
		}

		// Token: 0x04001F87 RID: 8071
		private bool _isInitialVelocitySet;

		// Token: 0x04001F88 RID: 8072
		private Vector _initialVelocity = new Vector(double.NaN, double.NaN);

		// Token: 0x04001F89 RID: 8073
		private bool _isDesiredDecelerationSet;

		// Token: 0x04001F8A RID: 8074
		private double _desiredDeceleration = double.NaN;

		// Token: 0x04001F8B RID: 8075
		private bool _isDesiredExpansionSet;

		// Token: 0x04001F8C RID: 8076
		private Vector _desiredExpansion = new Vector(double.NaN, double.NaN);

		// Token: 0x04001F8D RID: 8077
		private bool _isInitialRadiusSet;

		// Token: 0x04001F8E RID: 8078
		private double _initialRadius = 1.0;
	}
}
