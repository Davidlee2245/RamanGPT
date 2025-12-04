using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.Utils;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B8 RID: 696
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(LocalList_CollectionDebugView))]
	public sealed class LocalList : IListListener<Local>, IList<Local>, ICollection<Local>, IEnumerable<Local>, IEnumerable
	{
		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x000640C3 File Offset: 0x000622C3
		public int Count
		{
			get
			{
				return this.locals.Count;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x000640D0 File Offset: 0x000622D0
		public IList<Local> Locals
		{
			get
			{
				return this.locals;
			}
		}

		// Token: 0x17000981 RID: 2433
		public Local this[int index]
		{
			get
			{
				return this.locals[index];
			}
			set
			{
				this.locals[index] = value;
			}
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000640F5 File Offset: 0x000622F5
		public LocalList()
		{
			this.locals = new LazyList<Local>(this);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x0006410C File Offset: 0x0006230C
		public LocalList(IList<Local> locals)
		{
			this.locals = new LazyList<Local>(this);
			for (int i = 0; i < locals.Count; i++)
			{
				this.locals.Add(locals[i]);
			}
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x0006414E File Offset: 0x0006234E
		public Local Add(Local local)
		{
			this.locals.Add(local);
			return local;
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x0006415D File Offset: 0x0006235D
		void IListListener<Local>.OnLazyAdd(int index, ref Local value)
		{
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x0006415F File Offset: 0x0006235F
		void IListListener<Local>.OnAdd(int index, Local value)
		{
			value.Index = index;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x00064168 File Offset: 0x00062368
		void IListListener<Local>.OnRemove(int index, Local value)
		{
			value.Index = -1;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x00064174 File Offset: 0x00062374
		void IListListener<Local>.OnResize(int index)
		{
			for (int i = index; i < this.locals.Count_NoLock; i++)
			{
				this.locals.Get_NoLock(i).Index = i;
			}
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000641AC File Offset: 0x000623AC
		void IListListener<Local>.OnClear()
		{
			foreach (Local local in this.locals.GetEnumerable_NoLock())
			{
				local.Index = -1;
			}
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000641FC File Offset: 0x000623FC
		public int IndexOf(Local item)
		{
			return this.locals.IndexOf(item);
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x0006420A File Offset: 0x0006240A
		public void Insert(int index, Local item)
		{
			this.locals.Insert(index, item);
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x00064219 File Offset: 0x00062419
		public void RemoveAt(int index)
		{
			this.locals.RemoveAt(index);
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00064227 File Offset: 0x00062427
		void ICollection<Local>.Add(Local item)
		{
			this.locals.Add(item);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x00064235 File Offset: 0x00062435
		public void Clear()
		{
			this.locals.Clear();
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x00064242 File Offset: 0x00062442
		public bool Contains(Local item)
		{
			return this.locals.Contains(item);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00064250 File Offset: 0x00062450
		public void CopyTo(Local[] array, int arrayIndex)
		{
			this.locals.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002079 RID: 8313 RVA: 0x0006425F File Offset: 0x0006245F
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00064262 File Offset: 0x00062462
		public bool Remove(Local item)
		{
			return this.locals.Remove(item);
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x00064270 File Offset: 0x00062470
		public LazyList<Local>.Enumerator GetEnumerator()
		{
			return this.locals.GetEnumerator();
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x0006427D File Offset: 0x0006247D
		IEnumerator<Local> IEnumerable<Local>.GetEnumerator()
		{
			return this.locals.GetEnumerator();
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x0006428F File Offset: 0x0006248F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Local>)this).GetEnumerator();
		}

		// Token: 0x04000E38 RID: 3640
		private readonly LazyList<Local> locals;
	}
}
