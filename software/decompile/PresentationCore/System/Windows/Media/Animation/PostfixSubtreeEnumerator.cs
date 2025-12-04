using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000790 RID: 1936
	internal struct PostfixSubtreeEnumerator
	{
		// Token: 0x06004A52 RID: 19026 RVA: 0x0017E21B File Offset: 0x0017C81B
		internal PostfixSubtreeEnumerator(Clock root, bool processRoot)
		{
			this._rootClock = root;
			this._currentClock = null;
			this._flags = (processRoot ? (SubtreeFlag.Reset | SubtreeFlag.ProcessRoot) : SubtreeFlag.Reset);
		}

		// Token: 0x06004A53 RID: 19027 RVA: 0x0017E238 File Offset: 0x0017C838
		public bool MoveNext()
		{
			if ((this._flags & SubtreeFlag.Reset) != (SubtreeFlag)0)
			{
				this._currentClock = this._rootClock;
				this._flags &= ~SubtreeFlag.Reset;
			}
			else if (this._currentClock == this._rootClock)
			{
				this._currentClock = null;
			}
			if (this._currentClock != null)
			{
				Clock currentClock = this._currentClock;
				if (this._currentClock != this._rootClock && (currentClock = this._currentClock.NextSibling) == null)
				{
					this._currentClock = this._currentClock.InternalParent;
				}
				else
				{
					do
					{
						this._currentClock = currentClock;
					}
					while ((currentClock = this._currentClock.FirstChild) != null);
				}
				if (this._currentClock == this._rootClock && (this._flags & SubtreeFlag.ProcessRoot) == (SubtreeFlag)0)
				{
					this._currentClock = null;
				}
			}
			return this._currentClock != null;
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06004A54 RID: 19028 RVA: 0x0017E2FE File Offset: 0x0017C8FE
		internal Clock Current
		{
			get
			{
				return this._currentClock;
			}
		}

		// Token: 0x04002DC3 RID: 11715
		private Clock _rootClock;

		// Token: 0x04002DC4 RID: 11716
		private Clock _currentClock;

		// Token: 0x04002DC5 RID: 11717
		private SubtreeFlag _flags;
	}
}
