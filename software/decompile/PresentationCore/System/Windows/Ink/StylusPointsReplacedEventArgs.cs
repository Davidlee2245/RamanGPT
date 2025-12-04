using System;
using System.Windows.Input;

namespace System.Windows.Ink
{
	// Token: 0x02000348 RID: 840
	public class StylusPointsReplacedEventArgs : EventArgs
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x000FD5DC File Offset: 0x000FBBDC
		public StylusPointsReplacedEventArgs(StylusPointCollection newStylusPoints, StylusPointCollection previousStylusPoints)
		{
			if (newStylusPoints == null)
			{
				throw new ArgumentNullException("newStylusPoints");
			}
			if (previousStylusPoints == null)
			{
				throw new ArgumentNullException("previousStylusPoints");
			}
			this._newStylusPoints = newStylusPoints;
			this._previousStylusPoints = previousStylusPoints;
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x000FD60E File Offset: 0x000FBC0E
		public StylusPointCollection NewStylusPoints
		{
			get
			{
				return this._newStylusPoints;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x000FD616 File Offset: 0x000FBC16
		public StylusPointCollection PreviousStylusPoints
		{
			get
			{
				return this._previousStylusPoints;
			}
		}

		// Token: 0x040016C1 RID: 5825
		private StylusPointCollection _newStylusPoints;

		// Token: 0x040016C2 RID: 5826
		private StylusPointCollection _previousStylusPoints;
	}
}
