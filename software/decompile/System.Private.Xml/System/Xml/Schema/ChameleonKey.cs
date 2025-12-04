using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B7 RID: 695
	internal class ChameleonKey
	{
		// Token: 0x06001D58 RID: 7512 RVA: 0x001033A3 File Offset: 0x00101FA3
		public ChameleonKey(string ns, XmlSchema originalSchema)
		{
			this.targetNS = ns;
			this.chameleonLocation = originalSchema.BaseUri;
			if (this.chameleonLocation.OriginalString.Length == 0)
			{
				this.originalSchema = originalSchema;
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x001033D8 File Offset: 0x00101FD8
		public override int GetHashCode()
		{
			if (this._hashCode == 0)
			{
				this._hashCode = this.targetNS.GetHashCode() + this.chameleonLocation.GetHashCode() + ((this.originalSchema == null) ? 0 : this.originalSchema.GetHashCode());
			}
			return this._hashCode;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x00103428 File Offset: 0x00102028
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			ChameleonKey chameleonKey = obj as ChameleonKey;
			return chameleonKey != null && (this.targetNS.Equals(chameleonKey.targetNS) && this.chameleonLocation.Equals(chameleonKey.chameleonLocation)) && this.originalSchema == chameleonKey.originalSchema;
		}

		// Token: 0x04000FB5 RID: 4021
		internal string targetNS;

		// Token: 0x04000FB6 RID: 4022
		internal Uri chameleonLocation;

		// Token: 0x04000FB7 RID: 4023
		internal XmlSchema originalSchema;

		// Token: 0x04000FB8 RID: 4024
		private int _hashCode;
	}
}
