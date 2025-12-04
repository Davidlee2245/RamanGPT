using System;

namespace System.Windows
{
	// Token: 0x0200014F RID: 335
	internal struct Dependent
	{
		// Token: 0x06000C2C RID: 3116 RVA: 0x0004E956 File Offset: 0x0004CF56
		public bool IsValid()
		{
			return this._wrEX.IsAlive && (this._wrDO == null || this._wrDO.IsAlive);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0004E97F File Offset: 0x0004CF7F
		public Dependent(DependencyObject o, DependencyProperty p, Expression e)
		{
			this._wrEX = ((e == null) ? null : new WeakReference(e));
			this._DP = p;
			this._wrDO = ((o == null) ? null : new WeakReference(o));
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x0004E9AC File Offset: 0x0004CFAC
		public DependencyObject DO
		{
			get
			{
				if (this._wrDO == null)
				{
					return null;
				}
				return (DependencyObject)this._wrDO.Target;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x0004E9C8 File Offset: 0x0004CFC8
		public DependencyProperty DP
		{
			get
			{
				return this._DP;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0004E9D0 File Offset: 0x0004CFD0
		public Expression Expr
		{
			get
			{
				if (this._wrEX == null)
				{
					return null;
				}
				return (Expression)this._wrEX.Target;
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0004E9EC File Offset: 0x0004CFEC
		public override bool Equals(object o)
		{
			if (!(o is Dependent))
			{
				return false;
			}
			Dependent dependent = (Dependent)o;
			if (!this.IsValid() || !dependent.IsValid())
			{
				return false;
			}
			if (this._wrEX.Target != dependent._wrEX.Target)
			{
				return false;
			}
			if (this._DP != dependent._DP)
			{
				return false;
			}
			if (this._wrDO != null && dependent._wrDO != null)
			{
				if (this._wrDO.Target != dependent._wrDO.Target)
				{
					return false;
				}
			}
			else if (this._wrDO != null || dependent._wrDO != null)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0004EA84 File Offset: 0x0004D084
		public static bool operator ==(Dependent first, Dependent second)
		{
			return first.Equals(second);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0004EA99 File Offset: 0x0004D099
		public static bool operator !=(Dependent first, Dependent second)
		{
			return !first.Equals(second);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0004EAB4 File Offset: 0x0004D0B4
		public override int GetHashCode()
		{
			Expression expression = (Expression)this._wrEX.Target;
			int num = (expression == null) ? 0 : expression.GetHashCode();
			if (this._wrDO != null)
			{
				DependencyObject dependencyObject = (DependencyObject)this._wrDO.Target;
				num += ((dependencyObject == null) ? 0 : dependencyObject.GetHashCode());
			}
			return num + ((this._DP == null) ? 0 : this._DP.GetHashCode());
		}

		// Token: 0x040011B8 RID: 4536
		private DependencyProperty _DP;

		// Token: 0x040011B9 RID: 4537
		private WeakReference _wrDO;

		// Token: 0x040011BA RID: 4538
		private WeakReference _wrEX;
	}
}
