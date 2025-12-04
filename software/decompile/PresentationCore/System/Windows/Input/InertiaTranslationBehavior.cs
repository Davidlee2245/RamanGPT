using System;
using System.Windows.Input.Manipulations;

namespace System.Windows.Input
{
	// Token: 0x0200048A RID: 1162
	public class InertiaTranslationBehavior
	{
		// Token: 0x060030B4 RID: 12468 RVA: 0x0012DC18 File Offset: 0x0012C218
		public InertiaTranslationBehavior()
		{
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x0012DC68 File Offset: 0x0012C268
		internal InertiaTranslationBehavior(Vector initialVelocity)
		{
			this._initialVelocity = initialVelocity;
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x060030B6 RID: 12470 RVA: 0x0012DCBD File Offset: 0x0012C2BD
		// (set) Token: 0x060030B7 RID: 12471 RVA: 0x0012DCC5 File Offset: 0x0012C2C5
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

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x060030B8 RID: 12472 RVA: 0x0012DCD5 File Offset: 0x0012C2D5
		// (set) Token: 0x060030B9 RID: 12473 RVA: 0x0012DCE0 File Offset: 0x0012C2E0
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
				this._isDesiredDisplacementSet = false;
				this._desiredDisplacement = double.NaN;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x060030BA RID: 12474 RVA: 0x0012DD2C File Offset: 0x0012C32C
		// (set) Token: 0x060030BB RID: 12475 RVA: 0x0012DD34 File Offset: 0x0012C334
		public double DesiredDisplacement
		{
			get
			{
				return this._desiredDisplacement;
			}
			set
			{
				if (double.IsInfinity(value) || double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._isDesiredDisplacementSet = true;
				this._desiredDisplacement = value;
				this._isDesiredDecelerationSet = false;
				this._desiredDeceleration = double.NaN;
			}
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x0012DD80 File Offset: 0x0012C380
		internal bool CanUseForInertia()
		{
			return this._isInitialVelocitySet || this._isDesiredDecelerationSet || this._isDesiredDisplacementSet;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x0012DD9C File Offset: 0x0012C39C
		internal static void ApplyParameters(InertiaTranslationBehavior behavior, InertiaProcessor2D processor, Vector initialVelocity)
		{
			if (behavior != null && behavior.CanUseForInertia())
			{
				InertiaTranslationBehavior2D inertiaTranslationBehavior2D = new InertiaTranslationBehavior2D();
				if (behavior._isInitialVelocitySet)
				{
					inertiaTranslationBehavior2D.InitialVelocityX = (float)behavior._initialVelocity.X;
					inertiaTranslationBehavior2D.InitialVelocityY = (float)behavior._initialVelocity.Y;
				}
				else
				{
					inertiaTranslationBehavior2D.InitialVelocityX = (float)initialVelocity.X;
					inertiaTranslationBehavior2D.InitialVelocityY = (float)initialVelocity.Y;
				}
				if (behavior._isDesiredDecelerationSet)
				{
					inertiaTranslationBehavior2D.DesiredDeceleration = (float)behavior._desiredDeceleration;
				}
				if (behavior._isDesiredDisplacementSet)
				{
					inertiaTranslationBehavior2D.DesiredDisplacement = (float)behavior._desiredDisplacement;
				}
				processor.TranslationBehavior = inertiaTranslationBehavior2D;
			}
		}

		// Token: 0x04001F95 RID: 8085
		private bool _isInitialVelocitySet;

		// Token: 0x04001F96 RID: 8086
		private Vector _initialVelocity = new Vector(double.NaN, double.NaN);

		// Token: 0x04001F97 RID: 8087
		private bool _isDesiredDecelerationSet;

		// Token: 0x04001F98 RID: 8088
		private double _desiredDeceleration = double.NaN;

		// Token: 0x04001F99 RID: 8089
		private bool _isDesiredDisplacementSet;

		// Token: 0x04001F9A RID: 8090
		private double _desiredDisplacement = double.NaN;
	}
}
