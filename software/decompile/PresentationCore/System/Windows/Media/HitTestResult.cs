using System;

namespace System.Windows.Media
{
	// Token: 0x020001BF RID: 447
	public abstract class HitTestResult
	{
		// Token: 0x060014B5 RID: 5301 RVA: 0x000BF88E File Offset: 0x000BDE8E
		internal HitTestResult(DependencyObject visualHit)
		{
			this._visualHit = visualHit;
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x000BF89D File Offset: 0x000BDE9D
		public DependencyObject VisualHit
		{
			get
			{
				return this._visualHit;
			}
		}

		// Token: 0x04000DF7 RID: 3575
		private DependencyObject _visualHit;
	}
}
