using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000526 RID: 1318
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XmlSortKeyAccumulator
	{
		// Token: 0x060033FA RID: 13306 RVA: 0x00174C45 File Offset: 0x00173845
		public void Create()
		{
			if (this._keys == null)
			{
				this._keys = new XmlSortKey[64];
			}
			this._pos = 0;
			this._keys[0] = null;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00174C6C File Offset: 0x0017386C
		public void AddStringSortKey(XmlCollation collation, string value)
		{
			this.AppendSortKey(collation.CreateSortKey(value));
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00174C7B File Offset: 0x0017387B
		public void AddDecimalSortKey(XmlCollation collation, decimal value)
		{
			this.AppendSortKey(new XmlDecimalSortKey(value, collation));
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x00174C8A File Offset: 0x0017388A
		public void AddIntegerSortKey(XmlCollation collation, long value)
		{
			this.AppendSortKey(new XmlIntegerSortKey(value, collation));
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x00174C99 File Offset: 0x00173899
		public void AddIntSortKey(XmlCollation collation, int value)
		{
			this.AppendSortKey(new XmlIntSortKey(value, collation));
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x00174CA8 File Offset: 0x001738A8
		public void AddDoubleSortKey(XmlCollation collation, double value)
		{
			this.AppendSortKey(new XmlDoubleSortKey(value, collation));
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x00174CB7 File Offset: 0x001738B7
		public void AddDateTimeSortKey(XmlCollation collation, DateTime value)
		{
			this.AppendSortKey(new XmlDateTimeSortKey(value, collation));
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x00174CC6 File Offset: 0x001738C6
		public void AddEmptySortKey(XmlCollation collation)
		{
			this.AppendSortKey(new XmlEmptySortKey(collation));
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x00174CD4 File Offset: 0x001738D4
		public void FinishSortKeys()
		{
			this._pos++;
			if (this._pos >= this._keys.Length)
			{
				XmlSortKey[] array = new XmlSortKey[this._pos * 2];
				Array.Copy(this._keys, array, this._keys.Length);
				this._keys = array;
			}
			this._keys[this._pos] = null;
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x00174D36 File Offset: 0x00173936
		private void AppendSortKey(XmlSortKey key)
		{
			key.Priority = this._pos;
			if (this._keys[this._pos] == null)
			{
				this._keys[this._pos] = key;
				return;
			}
			this._keys[this._pos].AddSortKey(key);
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06003404 RID: 13316 RVA: 0x00174D76 File Offset: 0x00173976
		public Array Keys
		{
			get
			{
				return this._keys;
			}
		}

		// Token: 0x04001D16 RID: 7446
		private XmlSortKey[] _keys;

		// Token: 0x04001D17 RID: 7447
		private int _pos;
	}
}
