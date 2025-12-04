using System;

namespace System.Windows
{
	// Token: 0x02000148 RID: 328
	public sealed class DependencyPropertyKey
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0004E21A File Offset: 0x0004C81A
		public DependencyProperty DependencyProperty
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0004E222 File Offset: 0x0004C822
		internal DependencyPropertyKey(DependencyProperty dp)
		{
			this._dp = dp;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0004E231 File Offset: 0x0004C831
		public void OverrideMetadata(Type forType, PropertyMetadata typeMetadata)
		{
			if (this._dp == null)
			{
				throw new InvalidOperationException();
			}
			this._dp.OverrideMetadata(forType, typeMetadata, this);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0004E24F File Offset: 0x0004C84F
		internal void SetDependencyProperty(DependencyProperty dp)
		{
			this._dp = dp;
		}

		// Token: 0x040011A9 RID: 4521
		private DependencyProperty _dp;
	}
}
