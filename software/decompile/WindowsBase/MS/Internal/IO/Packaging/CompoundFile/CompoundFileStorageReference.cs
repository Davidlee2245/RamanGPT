using System;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DB RID: 219
	internal class CompoundFileStorageReference : CompoundFileReference, IComparable
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0003E070 File Offset: 0x0003C670
		public override string FullName
		{
			get
			{
				return this._fullName;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0003E078 File Offset: 0x0003C678
		public CompoundFileStorageReference(string fullName)
		{
			this.SetFullName(fullName);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0003E088 File Offset: 0x0003C688
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			if (o.GetType() != base.GetType())
			{
				return false;
			}
			CompoundFileStorageReference compoundFileStorageReference = (CompoundFileStorageReference)o;
			return string.CompareOrdinal(this._fullName.ToUpperInvariant(), compoundFileStorageReference._fullName.ToUpperInvariant()) == 0;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0003E0D4 File Offset: 0x0003C6D4
		public override int GetHashCode()
		{
			return this._fullName.GetHashCode();
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0003E0E4 File Offset: 0x0003C6E4
		int IComparable.CompareTo(object o)
		{
			if (o == null)
			{
				return 1;
			}
			if (o.GetType() != base.GetType())
			{
				throw new ArgumentException(SR.Get("CanNotCompareDiffTypes"));
			}
			CompoundFileStorageReference compoundFileStorageReference = (CompoundFileStorageReference)o;
			return string.CompareOrdinal(this._fullName.ToUpperInvariant(), compoundFileStorageReference._fullName.ToUpperInvariant());
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0003E13C File Offset: 0x0003C73C
		private void SetFullName(string fullName)
		{
			if (fullName == null || fullName.Length == 0)
			{
				this._fullName = string.Empty;
				return;
			}
			if (fullName.StartsWith(ContainerUtilities.PathSeparatorAsString, StringComparison.Ordinal))
			{
				throw new ArgumentException(SR.Get("DelimiterLeading"), "fullName");
			}
			this._fullName = fullName;
			if (ContainerUtilities.ConvertBackSlashPathToStringArrayPath(this._fullName).Length == 0)
			{
				throw new ArgumentException(SR.Get("CompoundFilePathNullEmpty"), "fullName");
			}
		}

		// Token: 0x04000CFC RID: 3324
		private string _fullName;
	}
}
