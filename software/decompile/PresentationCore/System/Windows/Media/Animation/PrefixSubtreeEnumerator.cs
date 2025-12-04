using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200076C RID: 1900
	internal struct PrefixSubtreeEnumerator
	{
		// Token: 0x06004932 RID: 18738 RVA: 0x0017B8E8 File Offset: 0x00179EE8
		internal PrefixSubtreeEnumerator(Clock root, bool processRoot)
		{
			this._rootClock = root;
			this._currentClock = null;
			this._flags = (processRoot ? (SubtreeFlag.Reset | SubtreeFlag.ProcessRoot) : SubtreeFlag.Reset);
		}

		// Token: 0x06004933 RID: 18739 RVA: 0x0017B905 File Offset: 0x00179F05
		internal void SkipSubtree()
		{
			this._flags |= SubtreeFlag.SkipSubtree;
		}

		// Token: 0x06004934 RID: 18740 RVA: 0x0017B918 File Offset: 0x00179F18
		public bool MoveNext()
		{
			if ((this._flags & SubtreeFlag.Reset) != (SubtreeFlag)0)
			{
				if ((this._flags & SubtreeFlag.ProcessRoot) != (SubtreeFlag)0)
				{
					this._currentClock = this._rootClock;
				}
				else if (this._rootClock != null)
				{
					ClockGroup clockGroup = this._rootClock as ClockGroup;
					if (clockGroup != null)
					{
						this._currentClock = clockGroup.FirstChild;
					}
					else
					{
						this._currentClock = null;
					}
				}
				this._flags &= ~SubtreeFlag.Reset;
			}
			else if (this._currentClock != null)
			{
				ClockGroup clockGroup2 = this._currentClock as ClockGroup;
				Clock clock = (clockGroup2 == null) ? null : clockGroup2.FirstChild;
				if ((this._flags & SubtreeFlag.SkipSubtree) == (SubtreeFlag)0)
				{
					if (clock != null)
					{
						goto IL_DF;
					}
				}
				while (this._currentClock != this._rootClock && (clock = this._currentClock.NextSibling) == null)
				{
					this._currentClock = this._currentClock.InternalParent;
				}
				if (this._currentClock == this._rootClock)
				{
					clock = null;
				}
				this._flags &= ~SubtreeFlag.SkipSubtree;
				IL_DF:
				this._currentClock = clock;
			}
			return this._currentClock != null;
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x0017BA14 File Offset: 0x0017A014
		public void Reset()
		{
			this._currentClock = null;
			this._flags = ((this._flags & SubtreeFlag.ProcessRoot) | SubtreeFlag.Reset);
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06004936 RID: 18742 RVA: 0x0017BA2D File Offset: 0x0017A02D
		internal Clock Current
		{
			get
			{
				return this._currentClock;
			}
		}

		// Token: 0x04002D81 RID: 11649
		private Clock _rootClock;

		// Token: 0x04002D82 RID: 11650
		private Clock _currentClock;

		// Token: 0x04002D83 RID: 11651
		private SubtreeFlag _flags;
	}
}
