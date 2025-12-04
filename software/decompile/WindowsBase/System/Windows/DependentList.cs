using System;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x0200014E RID: 334
	internal class DependentList : FrugalObjectList<Dependent>
	{
		// Token: 0x06000C26 RID: 3110 RVA: 0x0004E7B0 File Offset: 0x0004CDB0
		public void Add(DependencyObject d, DependencyProperty dp, Expression expr)
		{
			if (base.Count == base.Capacity)
			{
				this.CleanUpDeadWeakReferences();
			}
			Dependent value = new Dependent(d, dp, expr);
			base.Add(value);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0004E7E4 File Offset: 0x0004CDE4
		public void Remove(DependencyObject d, DependencyProperty dp, Expression expr)
		{
			Dependent value = new Dependent(d, dp, expr);
			base.Remove(value);
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0004E804 File Offset: 0x0004CE04
		public bool IsEmpty
		{
			get
			{
				for (int i = base.Count - 1; i >= 0; i--)
				{
					if (base[i].IsValid())
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0004E838 File Offset: 0x0004CE38
		public void InvalidateDependents(DependencyObject source, DependencyPropertyChangedEventArgs sourceArgs)
		{
			Dependent[] array = base.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				Expression expr = array[i].Expr;
				if (expr != null)
				{
					expr.OnPropertyInvalidation(source, sourceArgs);
					if (!expr.ForwardsInvalidations)
					{
						DependencyObject @do = array[i].DO;
						DependencyProperty dp = array[i].DP;
						if (@do != null && dp != null)
						{
							@do.InvalidateProperty(dp);
						}
					}
				}
			}
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0004E8A4 File Offset: 0x0004CEA4
		private void CleanUpDeadWeakReferences()
		{
			int num = 0;
			for (int i = base.Count - 1; i >= 0; i--)
			{
				if (base[i].IsValid())
				{
					num++;
				}
			}
			if (num == base.Count)
			{
				return;
			}
			FrugalObjectList<Dependent>.Compacter compacter = new FrugalObjectList<Dependent>.Compacter(this, num);
			int start = 0;
			bool flag = false;
			int j = 0;
			int count = base.Count;
			while (j < count)
			{
				if (flag != base[j].IsValid())
				{
					if (flag)
					{
						compacter.Include(start, j);
					}
					start = j;
					flag = !flag;
				}
				j++;
			}
			if (flag)
			{
				compacter.Include(start, base.Count);
			}
			compacter.Finish();
		}
	}
}
