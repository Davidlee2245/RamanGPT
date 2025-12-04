using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200078C RID: 1932
	internal struct ResolvedKeyFrameEntry : IComparable
	{
		// Token: 0x06004A43 RID: 19011 RVA: 0x0017E034 File Offset: 0x0017C634
		public int CompareTo(object other)
		{
			ResolvedKeyFrameEntry resolvedKeyFrameEntry = (ResolvedKeyFrameEntry)other;
			if (resolvedKeyFrameEntry._resolvedKeyTime > this._resolvedKeyTime)
			{
				return -1;
			}
			if (resolvedKeyFrameEntry._resolvedKeyTime < this._resolvedKeyTime)
			{
				return 1;
			}
			if (resolvedKeyFrameEntry._originalKeyFrameIndex > this._originalKeyFrameIndex)
			{
				return -1;
			}
			if (resolvedKeyFrameEntry._originalKeyFrameIndex < this._originalKeyFrameIndex)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04002DBB RID: 11707
		internal int _originalKeyFrameIndex;

		// Token: 0x04002DBC RID: 11708
		internal TimeSpan _resolvedKeyTime;
	}
}
