using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200076F RID: 1903
	public class ClockCollection : ICollection<Clock>, IEnumerable<Clock>, IEnumerable
	{
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06004946 RID: 18758 RVA: 0x0017BB80 File Offset: 0x0017A180
		public int Count
		{
			get
			{
				ClockGroup clockGroup = this._owner as ClockGroup;
				if (clockGroup != null)
				{
					List<Clock> internalChildren = clockGroup.InternalChildren;
					if (internalChildren != null)
					{
						return internalChildren.Count;
					}
				}
				return 0;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06004947 RID: 18759 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Add(Clock item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x00087AF7 File Offset: 0x000860F7
		public bool Remove(Clock item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x0017BBB0 File Offset: 0x0017A1B0
		public bool Contains(Clock item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			using (IEnumerator<Clock> enumerator = ((IEnumerable<Clock>)this).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Equals(item))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x0017BC10 File Offset: 0x0017A210
		public void CopyTo(Clock[] array, int index)
		{
			ClockGroup clockGroup = this._owner as ClockGroup;
			if (clockGroup != null)
			{
				List<Clock> internalChildren = clockGroup.InternalChildren;
				if (internalChildren != null)
				{
					internalChildren.CopyTo(array, index);
				}
			}
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x0017BC40 File Offset: 0x0017A240
		IEnumerator<Clock> IEnumerable<Clock>.GetEnumerator()
		{
			List<Clock> list = null;
			ClockGroup clockGroup = this._owner as ClockGroup;
			if (clockGroup != null)
			{
				list = clockGroup.InternalChildren;
			}
			if (list != null)
			{
				return list.GetEnumerator();
			}
			return new ClockCollection.ClockEnumerator(this._owner);
		}

		// Token: 0x0600494E RID: 18766 RVA: 0x0017BC84 File Offset: 0x0017A284
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ClockCollection.ClockEnumerator(this._owner);
		}

		// Token: 0x0600494F RID: 18767 RVA: 0x0017BC96 File Offset: 0x0017A296
		public override bool Equals(object obj)
		{
			return obj is ClockCollection && this == (ClockCollection)obj;
		}

		// Token: 0x06004950 RID: 18768 RVA: 0x0017BCAE File Offset: 0x0017A2AE
		public static bool Equals(ClockCollection objA, ClockCollection objB)
		{
			return objA == objB;
		}

		// Token: 0x06004951 RID: 18769 RVA: 0x0017BCB7 File Offset: 0x0017A2B7
		public static bool operator ==(ClockCollection objA, ClockCollection objB)
		{
			return objA == objB || (objA != null && objB != null && objA._owner == objB._owner);
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x0017BCD5 File Offset: 0x0017A2D5
		public static bool operator !=(ClockCollection objA, ClockCollection objB)
		{
			return !(objA == objB);
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x0017BCE1 File Offset: 0x0017A2E1
		public override int GetHashCode()
		{
			return this._owner.GetHashCode();
		}

		// Token: 0x17000FA8 RID: 4008
		public Clock this[int index]
		{
			get
			{
				List<Clock> list = null;
				ClockGroup clockGroup = this._owner as ClockGroup;
				if (clockGroup != null)
				{
					list = clockGroup.InternalChildren;
				}
				if (list == null)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return list[index];
			}
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x0017BD2A File Offset: 0x0017A32A
		internal ClockCollection(Clock owner)
		{
			this._owner = owner;
		}

		// Token: 0x06004956 RID: 18774 RVA: 0x00084533 File Offset: 0x00082B33
		private ClockCollection()
		{
		}

		// Token: 0x04002D8A RID: 11658
		private Clock _owner;

		// Token: 0x02000792 RID: 1938
		internal struct ClockEnumerator : IEnumerator<Clock>, IEnumerator, IDisposable
		{
			// Token: 0x06004A59 RID: 19033 RVA: 0x0017E4AD File Offset: 0x0017CAAD
			internal ClockEnumerator(Clock owner)
			{
				this._owner = owner;
			}

			// Token: 0x06004A5A RID: 19034 RVA: 0x00087B63 File Offset: 0x00086163
			public void Dispose()
			{
			}

			// Token: 0x17000FDD RID: 4061
			// (get) Token: 0x06004A5B RID: 19035 RVA: 0x0017E4B6 File Offset: 0x0017CAB6
			Clock IEnumerator<Clock>.Current
			{
				get
				{
					throw new InvalidOperationException(SR.Get("Timing_EnumeratorOutOfRange"));
				}
			}

			// Token: 0x17000FDE RID: 4062
			// (get) Token: 0x06004A5C RID: 19036 RVA: 0x0017E4C7 File Offset: 0x0017CAC7
			object IEnumerator.Current
			{
				get
				{
					return ((IEnumerator<Clock>)this).Current;
				}
			}

			// Token: 0x06004A5D RID: 19037 RVA: 0x00088FFD File Offset: 0x000875FD
			void IEnumerator.Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06004A5E RID: 19038 RVA: 0x0017E4DC File Offset: 0x0017CADC
			public bool MoveNext()
			{
				ClockGroup clockGroup = this._owner as ClockGroup;
				if (clockGroup != null && clockGroup.InternalChildren != null)
				{
					throw new InvalidOperationException(SR.Get("Timing_EnumeratorInvalidated"));
				}
				return false;
			}

			// Token: 0x04002DCA RID: 11722
			private Clock _owner;
		}
	}
}
