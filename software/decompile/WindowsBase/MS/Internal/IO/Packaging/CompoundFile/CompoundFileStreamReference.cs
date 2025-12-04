using System;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DA RID: 218
	internal class CompoundFileStreamReference : CompoundFileReference, IComparable
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0003DEDB File Offset: 0x0003C4DB
		public override string FullName
		{
			get
			{
				return this._fullName;
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0003DEE3 File Offset: 0x0003C4E3
		public CompoundFileStreamReference(string fullName)
		{
			this.SetFullName(fullName);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0003DEF4 File Offset: 0x0003C4F4
		public CompoundFileStreamReference(string storageName, string streamName)
		{
			ContainerUtilities.CheckStringAgainstNullAndEmpty(streamName, "streamName");
			if (storageName == null || storageName.Length == 0)
			{
				this._fullName = streamName;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(storageName, storageName.Length + 1 + streamName.Length);
			stringBuilder.Append(ContainerUtilities.PathSeparator);
			stringBuilder.Append(streamName);
			this._fullName = stringBuilder.ToString();
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0003DF5C File Offset: 0x0003C55C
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
			CompoundFileStreamReference compoundFileStreamReference = (CompoundFileStreamReference)o;
			return string.CompareOrdinal(this._fullName.ToUpperInvariant(), compoundFileStreamReference._fullName.ToUpperInvariant()) == 0;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0003DFA8 File Offset: 0x0003C5A8
		public override int GetHashCode()
		{
			return this._fullName.GetHashCode();
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0003DFB8 File Offset: 0x0003C5B8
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
			CompoundFileStreamReference compoundFileStreamReference = (CompoundFileStreamReference)o;
			return string.CompareOrdinal(this._fullName.ToUpperInvariant(), compoundFileStreamReference._fullName.ToUpperInvariant());
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0003E010 File Offset: 0x0003C610
		private void SetFullName(string fullName)
		{
			ContainerUtilities.CheckStringAgainstNullAndEmpty(fullName, "fullName");
			if (fullName.StartsWith(ContainerUtilities.PathSeparatorAsString, StringComparison.Ordinal))
			{
				throw new ArgumentException(SR.Get("DelimiterLeading"), "fullName");
			}
			this._fullName = fullName;
			if (ContainerUtilities.ConvertBackSlashPathToStringArrayPath(fullName).Length == 0)
			{
				throw new ArgumentException(SR.Get("CompoundFilePathNullEmpty"), "fullName");
			}
		}

		// Token: 0x04000CFB RID: 3323
		private string _fullName;
	}
}
