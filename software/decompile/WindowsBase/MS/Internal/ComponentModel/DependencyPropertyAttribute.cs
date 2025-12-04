using System;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AA RID: 170
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class DependencyPropertyAttribute : Attribute
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x0003765B File Offset: 0x00035C5B
		internal DependencyPropertyAttribute(DependencyProperty dependencyProperty, bool isAttached)
		{
			if (dependencyProperty == null)
			{
				throw new ArgumentNullException("dependencyProperty");
			}
			this._dp = dependencyProperty;
			this._isAttached = isAttached;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00037680 File Offset: 0x00035C80
		public override bool Equals(object value)
		{
			DependencyPropertyAttribute dependencyPropertyAttribute = value as DependencyPropertyAttribute;
			return dependencyPropertyAttribute != null && dependencyPropertyAttribute._dp == this._dp && dependencyPropertyAttribute._isAttached == this._isAttached;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000376B6 File Offset: 0x00035CB6
		public override int GetHashCode()
		{
			return this._dp.GetHashCode();
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x000376C3 File Offset: 0x00035CC3
		public override object TypeId
		{
			get
			{
				return typeof(DependencyPropertyAttribute);
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000376CF File Offset: 0x00035CCF
		internal bool IsAttached
		{
			get
			{
				return this._isAttached;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x000376D7 File Offset: 0x00035CD7
		internal DependencyProperty DependencyProperty
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x04000BFC RID: 3068
		private DependencyProperty _dp;

		// Token: 0x04000BFD RID: 3069
		private bool _isAttached;
	}
}
