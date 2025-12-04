using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000413 RID: 1043
	internal struct FunctionFocus : IFocus
	{
		// Token: 0x06002ABE RID: 10942 RVA: 0x001487A8 File Offset: 0x001473A8
		public void StartFocus(IList<QilNode> args, XslFlags flags)
		{
			int num = 0;
			if ((flags & XslFlags.Current) != XslFlags.None)
			{
				this._current = (QilParameter)args[num++];
			}
			if ((flags & XslFlags.Position) != XslFlags.None)
			{
				this._position = (QilParameter)args[num++];
			}
			if ((flags & XslFlags.Last) != XslFlags.None)
			{
				this._last = (QilParameter)args[num++];
			}
			this._isSet = true;
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x0014881C File Offset: 0x0014741C
		public void StopFocus()
		{
			this._isSet = false;
			this._current = (this._position = (this._last = null));
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x00148849 File Offset: 0x00147449
		public bool IsFocusSet
		{
			get
			{
				return this._isSet;
			}
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x00148851 File Offset: 0x00147451
		public QilNode GetCurrent()
		{
			return this._current;
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x00148859 File Offset: 0x00147459
		public QilNode GetPosition()
		{
			return this._position;
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x00148861 File Offset: 0x00147461
		public QilNode GetLast()
		{
			return this._last;
		}

		// Token: 0x0400179D RID: 6045
		private bool _isSet;

		// Token: 0x0400179E RID: 6046
		private QilParameter _current;

		// Token: 0x0400179F RID: 6047
		private QilParameter _position;

		// Token: 0x040017A0 RID: 6048
		private QilParameter _last;
	}
}
