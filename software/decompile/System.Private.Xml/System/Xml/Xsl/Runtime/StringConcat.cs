using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E7 RID: 1255
	[Nullable(0)]
	[NullableContext(2)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct StringConcat
	{
		// Token: 0x060031C2 RID: 12738 RVA: 0x0016E675 File Offset: 0x0016D275
		public void Clear()
		{
			this._idxStr = 0;
			this._delimiter = null;
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x0016E685 File Offset: 0x0016D285
		// (set) Token: 0x060031C4 RID: 12740 RVA: 0x0016E68D File Offset: 0x0016D28D
		public string Delimiter
		{
			get
			{
				return this._delimiter;
			}
			set
			{
				this._delimiter = value;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x0016E696 File Offset: 0x0016D296
		internal int Count
		{
			get
			{
				return this._idxStr;
			}
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x0016E69E File Offset: 0x0016D29E
		[NullableContext(1)]
		public void Concat(string value)
		{
			if (this._delimiter != null && this._idxStr != 0)
			{
				this.ConcatNoDelimiter(this._delimiter);
			}
			this.ConcatNoDelimiter(value);
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x0016E6C4 File Offset: 0x0016D2C4
		[NullableContext(1)]
		public string GetResult()
		{
			string result;
			switch (this._idxStr)
			{
			case 0:
				result = string.Empty;
				break;
			case 1:
				result = (this._s1 ?? string.Empty);
				break;
			case 2:
				result = this._s1 + this._s2;
				break;
			case 3:
				result = this._s1 + this._s2 + this._s3;
				break;
			case 4:
				result = this._s1 + this._s2 + this._s3 + this._s4;
				break;
			default:
				result = string.Concat(this._strList.ToArray());
				break;
			}
			return result;
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x0016E770 File Offset: 0x0016D370
		internal void ConcatNoDelimiter(string s)
		{
			switch (this._idxStr)
			{
			case 0:
				this._s1 = s;
				goto IL_AA;
			case 1:
				this._s2 = s;
				goto IL_AA;
			case 2:
				this._s3 = s;
				goto IL_AA;
			case 3:
				this._s4 = s;
				goto IL_AA;
			case 4:
			{
				int capacity = (this._strList == null) ? 8 : this._strList.Count;
				List<string> list = this._strList = new List<string>(capacity);
				list.Add(this._s1);
				list.Add(this._s2);
				list.Add(this._s3);
				list.Add(this._s4);
				break;
			}
			}
			this._strList.Add(s);
			IL_AA:
			this._idxStr++;
		}

		// Token: 0x04001C40 RID: 7232
		private string _s1;

		// Token: 0x04001C41 RID: 7233
		private string _s2;

		// Token: 0x04001C42 RID: 7234
		private string _s3;

		// Token: 0x04001C43 RID: 7235
		private string _s4;

		// Token: 0x04001C44 RID: 7236
		private string _delimiter;

		// Token: 0x04001C45 RID: 7237
		private List<string> _strList;

		// Token: 0x04001C46 RID: 7238
		private int _idxStr;
	}
}
