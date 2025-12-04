using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200041E RID: 1054
	internal class OutputScopeManager
	{
		// Token: 0x06002AF6 RID: 10998 RVA: 0x0014A060 File Offset: 0x00148C60
		public OutputScopeManager()
		{
			this.Reset();
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x0014A07B File Offset: 0x00148C7B
		public void Reset()
		{
			this._records[0].prefix = null;
			this._records[0].nsUri = null;
			this.PushScope();
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x0014A0A7 File Offset: 0x00148CA7
		public void PushScope()
		{
			this._lastScopes++;
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x0014A0B8 File Offset: 0x00148CB8
		public void PopScope()
		{
			if (0 < this._lastScopes)
			{
				this._lastScopes--;
				return;
			}
			OutputScopeManager.ScopeReord[] records;
			int num;
			do
			{
				records = this._records;
				num = this._lastRecord - 1;
				this._lastRecord = num;
			}
			while (records[num].scopeCount == 0);
			this._lastScopes = this._records[this._lastRecord].scopeCount;
			this._lastScopes--;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x0014A12A File Offset: 0x00148D2A
		public void AddNamespace(string prefix, string uri)
		{
			this.AddRecord(prefix, uri);
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x0014A134 File Offset: 0x00148D34
		private void AddRecord(string prefix, string uri)
		{
			this._records[this._lastRecord].scopeCount = this._lastScopes;
			this._lastRecord++;
			if (this._lastRecord == this._records.Length)
			{
				OutputScopeManager.ScopeReord[] array = new OutputScopeManager.ScopeReord[this._lastRecord * 2];
				Array.Copy(this._records, array, this._lastRecord);
				this._records = array;
			}
			this._lastScopes = 0;
			this._records[this._lastRecord].prefix = prefix;
			this._records[this._lastRecord].nsUri = uri;
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x0014A1D7 File Offset: 0x00148DD7
		public void InvalidateAllPrefixes()
		{
			if (this._records[this._lastRecord].prefix == null)
			{
				return;
			}
			this.AddRecord(null, null);
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x0014A1FC File Offset: 0x00148DFC
		public void InvalidateNonDefaultPrefixes()
		{
			string text = this.LookupNamespace(string.Empty);
			if (text == null)
			{
				this.InvalidateAllPrefixes();
				return;
			}
			if (this._records[this._lastRecord].prefix.Length == 0 && this._records[this._lastRecord - 1].prefix == null)
			{
				return;
			}
			this.AddRecord(null, null);
			this.AddRecord(string.Empty, text);
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x0014A26C File Offset: 0x00148E6C
		public string LookupNamespace(string prefix)
		{
			int num = this._lastRecord;
			while (this._records[num].prefix != null)
			{
				if (this._records[num].prefix == prefix)
				{
					return this._records[num].nsUri;
				}
				num--;
			}
			return null;
		}

		// Token: 0x0400183D RID: 6205
		private OutputScopeManager.ScopeReord[] _records = new OutputScopeManager.ScopeReord[32];

		// Token: 0x0400183E RID: 6206
		private int _lastRecord;

		// Token: 0x0400183F RID: 6207
		private int _lastScopes;

		// Token: 0x0200041F RID: 1055
		public struct ScopeReord
		{
			// Token: 0x04001840 RID: 6208
			public int scopeCount;

			// Token: 0x04001841 RID: 6209
			public string prefix;

			// Token: 0x04001842 RID: 6210
			public string nsUri;
		}
	}
}
