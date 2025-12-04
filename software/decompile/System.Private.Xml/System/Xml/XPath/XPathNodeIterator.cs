using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Xml.XPath
{
	// Token: 0x02000585 RID: 1413
	[DebuggerDisplay("Position={CurrentPosition}, Current={debuggerDisplayProxy}")]
	public abstract class XPathNodeIterator : ICloneable, IEnumerable
	{
		// Token: 0x06003AB1 RID: 15025 RVA: 0x001923E6 File Offset: 0x00190FE6
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x06003AB2 RID: 15026
		[NullableContext(1)]
		public abstract XPathNodeIterator Clone();

		// Token: 0x06003AB3 RID: 15027
		public abstract bool MoveNext();

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003AB4 RID: 15028
		[Nullable(2)]
		public abstract XPathNavigator Current { [NullableContext(2)] get; }

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003AB5 RID: 15029
		public abstract int CurrentPosition { get; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003AB6 RID: 15030 RVA: 0x001923F0 File Offset: 0x00190FF0
		public virtual int Count
		{
			get
			{
				if (this.count == -1)
				{
					XPathNodeIterator xpathNodeIterator = this.Clone();
					while (xpathNodeIterator.MoveNext())
					{
					}
					this.count = xpathNodeIterator.CurrentPosition;
				}
				return this.count;
			}
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x00192427 File Offset: 0x00191027
		[NullableContext(1)]
		public virtual IEnumerator GetEnumerator()
		{
			return new XPathNodeIterator.Enumerator(this);
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003AB8 RID: 15032 RVA: 0x0019242F File Offset: 0x0019102F
		[Nullable(2)]
		private object debuggerDisplayProxy
		{
			get
			{
				if (this.Current != null)
				{
					return new XPathNavigator.DebuggerDisplayProxy(this.Current);
				}
				return null;
			}
		}

		// Token: 0x04002079 RID: 8313
		internal int count = -1;

		// Token: 0x02000586 RID: 1414
		private class Enumerator : IEnumerator
		{
			// Token: 0x06003ABA RID: 15034 RVA: 0x0019245A File Offset: 0x0019105A
			public Enumerator(XPathNodeIterator original)
			{
				this._original = original.Clone();
			}

			// Token: 0x17000EA7 RID: 3751
			// (get) Token: 0x06003ABB RID: 15035 RVA: 0x00192470 File Offset: 0x00191070
			public virtual object Current
			{
				get
				{
					if (!this._iterationStarted)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
					}
					if (this._current == null)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
					}
					return this._current.Current.Clone();
				}
			}

			// Token: 0x06003ABC RID: 15036 RVA: 0x001924C8 File Offset: 0x001910C8
			public virtual bool MoveNext()
			{
				if (!this._iterationStarted)
				{
					this._current = this._original.Clone();
					this._iterationStarted = true;
				}
				if (this._current == null || !this._current.MoveNext())
				{
					this._current = null;
					return false;
				}
				return true;
			}

			// Token: 0x06003ABD RID: 15037 RVA: 0x00192514 File Offset: 0x00191114
			public virtual void Reset()
			{
				this._iterationStarted = false;
			}

			// Token: 0x0400207A RID: 8314
			private readonly XPathNodeIterator _original;

			// Token: 0x0400207B RID: 8315
			private XPathNodeIterator _current;

			// Token: 0x0400207C RID: 8316
			private bool _iterationStarted;
		}
	}
}
