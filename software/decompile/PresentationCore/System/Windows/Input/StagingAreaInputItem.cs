using System;
using System.Collections;

namespace System.Windows.Input
{
	// Token: 0x02000471 RID: 1137
	public class StagingAreaInputItem
	{
		// Token: 0x06002FFB RID: 12283 RVA: 0x0012C4E8 File Offset: 0x0012AAE8
		internal StagingAreaInputItem(bool isMarker)
		{
			this._isMarker = isMarker;
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x0012C4F8 File Offset: 0x0012AAF8
		internal void Reset(InputEventArgs input, StagingAreaInputItem promote)
		{
			this._input = input;
			if (promote != null && promote._dictionary != null)
			{
				this._dictionary = (Hashtable)promote._dictionary.Clone();
				return;
			}
			if (this._dictionary != null)
			{
				this._dictionary.Clear();
				return;
			}
			this._dictionary = new Hashtable();
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002FFD RID: 12285 RVA: 0x0012C54D File Offset: 0x0012AB4D
		public InputEventArgs Input
		{
			get
			{
				return this._input;
			}
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x0012C555 File Offset: 0x0012AB55
		public object GetData(object key)
		{
			return this._dictionary[key];
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x0012C563 File Offset: 0x0012AB63
		public void SetData(object key, object value)
		{
			this._dictionary[key] = value;
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06003000 RID: 12288 RVA: 0x0012C572 File Offset: 0x0012AB72
		internal bool IsMarker
		{
			get
			{
				return this._isMarker;
			}
		}

		// Token: 0x04001F3D RID: 7997
		private bool _isMarker;

		// Token: 0x04001F3E RID: 7998
		private InputEventArgs _input;

		// Token: 0x04001F3F RID: 7999
		private Hashtable _dictionary;
	}
}
