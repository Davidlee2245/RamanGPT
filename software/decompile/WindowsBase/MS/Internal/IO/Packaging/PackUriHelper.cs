using System;
using System.IO.Packaging;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000CA RID: 202
	internal static class PackUriHelper
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x000392D9 File Offset: 0x000378D9
		internal static Uri PackageRootUri
		{
			get
			{
				return PackUriHelper._packageRootUri;
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000392E0 File Offset: 0x000378E0
		internal static bool IsPackUri(Uri uri)
		{
			return uri != null && string.Compare(uri.Scheme, PackUriHelper.UriSchemePack, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00039304 File Offset: 0x00037904
		internal static PackUriHelper.ValidatedPartUri ValidatePartUri(Uri partUri)
		{
			if (partUri is PackUriHelper.ValidatedPartUri)
			{
				return (PackUriHelper.ValidatedPartUri)partUri;
			}
			string partUriString;
			Exception exceptionIfPartUriInvalid = PackUriHelper.GetExceptionIfPartUriInvalid(partUri, out partUriString);
			if (exceptionIfPartUriInvalid != null)
			{
				throw exceptionIfPartUriInvalid;
			}
			return new PackUriHelper.ValidatedPartUri(partUriString);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00039334 File Offset: 0x00037934
		internal static string GetStringForPartUri(Uri partUri)
		{
			if (!(partUri is PackUriHelper.ValidatedPartUri))
			{
				partUri = PackUriHelper.ValidatePartUri(partUri);
			}
			return ((PackUriHelper.ValidatedPartUri)partUri).PartUriString;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00039354 File Offset: 0x00037954
		static PackUriHelper()
		{
			if (!UriParser.IsKnownScheme(PackUriHelper.UriSchemePack))
			{
				UriParser.Register(new GenericUriParser(GenericUriParserOptions.GenericAuthority), PackUriHelper.UriSchemePack, -1);
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000393A8 File Offset: 0x000379A8
		private static Exception GetExceptionIfPartUriInvalid(Uri partUri, out string partUriString)
		{
			partUriString = string.Empty;
			if (partUri == null)
			{
				return new ArgumentNullException("partUri");
			}
			Exception ex = PackUriHelper.GetExceptionIfAbsoluteUri(partUri);
			if (ex != null)
			{
				return ex;
			}
			string stringForPartUriFromAnyUri = PackUriHelper.GetStringForPartUriFromAnyUri(partUri);
			if (stringForPartUriFromAnyUri == string.Empty)
			{
				return new ArgumentException(SR.Get("PartUriIsEmpty"));
			}
			if (stringForPartUriFromAnyUri[0] != '/')
			{
				return new ArgumentException(SR.Get("PartUriShouldStartWithForwardSlash"));
			}
			ex = PackUriHelper.GetExceptionIfPartNameStartsWithTwoSlashes(stringForPartUriFromAnyUri);
			if (ex != null)
			{
				return ex;
			}
			ex = PackUriHelper.GetExceptionIfPartNameEndsWithSlash(stringForPartUriFromAnyUri);
			if (ex != null)
			{
				return ex;
			}
			ex = PackUriHelper.GetExceptionIfFragmentPresent(stringForPartUriFromAnyUri);
			if (ex != null)
			{
				return ex;
			}
			string components = new Uri(PackUriHelper._defaultUri, stringForPartUriFromAnyUri).GetComponents(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.UriEscaped);
			if (string.CompareOrdinal(partUri.OriginalString.ToUpperInvariant(), components.ToUpperInvariant()) != 0)
			{
				return new ArgumentException(SR.Get("InvalidPartUri"));
			}
			partUriString = stringForPartUriFromAnyUri;
			return null;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00039484 File Offset: 0x00037A84
		private static ArgumentException GetExceptionIfAbsoluteUri(Uri uri)
		{
			if (uri.IsAbsoluteUri)
			{
				return new ArgumentException(SR.Get("URIShouldNotBeAbsolute"));
			}
			return null;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0003949F File Offset: 0x00037A9F
		private static ArgumentException GetExceptionIfFragmentPresent(string partName)
		{
			if (partName.Contains("#"))
			{
				return new ArgumentException(SR.Get("PartUriCannotHaveAFragment"));
			}
			return null;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000394BF File Offset: 0x00037ABF
		private static ArgumentException GetExceptionIfPartNameEndsWithSlash(string partName)
		{
			if (partName.Length > 0 && partName[partName.Length - 1] == '/')
			{
				return new ArgumentException(SR.Get("PartUriShouldNotEndWithForwardSlash"));
			}
			return null;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000394ED File Offset: 0x00037AED
		private static ArgumentException GetExceptionIfPartNameStartsWithTwoSlashes(string partName)
		{
			if (partName.Length > 1 && partName[0] == '/' && partName[1] == '/')
			{
				return new ArgumentException(SR.Get("PartUriShouldNotStartWithTwoForwardSlashes"));
			}
			return null;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00039520 File Offset: 0x00037B20
		private static string GetStringForPartUriFromAnyUri(Uri partUri)
		{
			Uri uri;
			if (!partUri.IsAbsoluteUri)
			{
				uri = new Uri(partUri.GetComponents(UriComponents.SerializationInfoString, UriFormat.SafeUnescaped), UriKind.Relative);
			}
			else
			{
				uri = new Uri(partUri.GetComponents(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.SafeUnescaped), UriKind.Relative);
			}
			string components = uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
			if (PackUriHelper.IsPartNameEmpty(components))
			{
				return string.Empty;
			}
			return components;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00039579 File Offset: 0x00037B79
		private static bool IsPartNameEmpty(string partName)
		{
			return partName.Length == 0 || (partName.Length == 1 && partName[0] == '/');
		}

		// Token: 0x04000CA9 RID: 3241
		private static readonly Uri _defaultUri = new Uri("http://defaultcontainer/");

		// Token: 0x04000CAA RID: 3242
		private static readonly Uri _packageRootUri = new Uri("/", UriKind.Relative);

		// Token: 0x04000CAB RID: 3243
		private static readonly string _relationshipPartExtensionName = ".rels";

		// Token: 0x020002E7 RID: 743
		internal sealed class ValidatedPartUri : Uri, IComparable<PackUriHelper.ValidatedPartUri>, IEquatable<PackUriHelper.ValidatedPartUri>
		{
			// Token: 0x060015B0 RID: 5552 RVA: 0x000604F9 File Offset: 0x0005EAF9
			internal ValidatedPartUri(string partUriString) : this(partUriString, false, true, false)
			{
			}

			// Token: 0x060015B1 RID: 5553 RVA: 0x00060505 File Offset: 0x0005EB05
			internal ValidatedPartUri(string partUriString, bool isRelationshipUri) : this(partUriString, false, false, isRelationshipUri)
			{
			}

			// Token: 0x060015B2 RID: 5554 RVA: 0x00060511 File Offset: 0x0005EB11
			int IComparable<PackUriHelper.ValidatedPartUri>.CompareTo(PackUriHelper.ValidatedPartUri otherPartUri)
			{
				return this.Compare(otherPartUri);
			}

			// Token: 0x060015B3 RID: 5555 RVA: 0x0006051A File Offset: 0x0005EB1A
			bool IEquatable<PackUriHelper.ValidatedPartUri>.Equals(PackUriHelper.ValidatedPartUri otherPartUri)
			{
				return this.Compare(otherPartUri) == 0;
			}

			// Token: 0x1700037B RID: 891
			// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00060526 File Offset: 0x0005EB26
			internal string PartUriString
			{
				get
				{
					return this._partUriString;
				}
			}

			// Token: 0x1700037C RID: 892
			// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0006052E File Offset: 0x0005EB2E
			internal string NormalizedPartUriString
			{
				get
				{
					if (this._normalizedPartUriString == null)
					{
						this._normalizedPartUriString = this.GetNormalizedPartUriString();
					}
					return this._normalizedPartUriString;
				}
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0006054A File Offset: 0x0005EB4A
			internal PackUriHelper.ValidatedPartUri NormalizedPartUri
			{
				get
				{
					if (this._normalizedPartUri == null)
					{
						this._normalizedPartUri = this.GetNormalizedPartUri();
					}
					return this._normalizedPartUri;
				}
			}

			// Token: 0x1700037E RID: 894
			// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0006056C File Offset: 0x0005EB6C
			internal bool IsNormalized
			{
				get
				{
					return this._isNormalized;
				}
			}

			// Token: 0x1700037F RID: 895
			// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00060574 File Offset: 0x0005EB74
			internal bool IsRelationshipPartUri
			{
				get
				{
					return this._isRelationshipPartUri;
				}
			}

			// Token: 0x060015B9 RID: 5561 RVA: 0x0006057C File Offset: 0x0005EB7C
			private ValidatedPartUri(string partUriString, bool isNormalized, bool computeIsRelationship, bool isRelationshipPartUri) : base(partUriString, UriKind.Relative)
			{
				this._partUriString = partUriString;
				this._isNormalized = isNormalized;
				if (computeIsRelationship)
				{
					this._isRelationshipPartUri = this.IsRelationshipUri();
					return;
				}
				this._isRelationshipPartUri = isRelationshipPartUri;
			}

			// Token: 0x060015BA RID: 5562 RVA: 0x000605AC File Offset: 0x0005EBAC
			private bool IsRelationshipUri()
			{
				bool flag = false;
				if (!this.NormalizedPartUriString.EndsWith(PackUriHelper.ValidatedPartUri._relationshipPartUpperCaseExtension, StringComparison.Ordinal))
				{
					return false;
				}
				if (PackUriHelper.ComparePartUri(PackUriHelper.ValidatedPartUri._containerRelationshipNormalizedPartUri, this) == 0)
				{
					return true;
				}
				string[] array = this.NormalizedPartUriString.Split(PackUriHelper.ValidatedPartUri._forwardSlashSeparator);
				if (array.Length >= 3 && array[array.Length - 1].Length > PackUriHelper._relationshipPartExtensionName.Length)
				{
					flag = (string.CompareOrdinal(array[array.Length - 2], PackUriHelper.ValidatedPartUri._relationshipPartUpperCaseSegmentName) == 0);
				}
				if (array.Length > 3 && flag && array[array.Length - 1].EndsWith(PackUriHelper.ValidatedPartUri._relsrelsUpperCaseExtension, StringComparison.Ordinal) && string.CompareOrdinal(array[array.Length - 3], PackUriHelper.ValidatedPartUri._relationshipPartUpperCaseSegmentName) == 0)
				{
					throw new ArgumentException(SR.Get("NotAValidRelationshipPartUri"));
				}
				return flag;
			}

			// Token: 0x060015BB RID: 5563 RVA: 0x00060664 File Offset: 0x0005EC64
			private string GetNormalizedPartUriString()
			{
				if (this._isNormalized)
				{
					return this._partUriString;
				}
				return this._partUriString.ToUpperInvariant();
			}

			// Token: 0x060015BC RID: 5564 RVA: 0x00060680 File Offset: 0x0005EC80
			private PackUriHelper.ValidatedPartUri GetNormalizedPartUri()
			{
				if (this.IsNormalized)
				{
					return this;
				}
				return new PackUriHelper.ValidatedPartUri(this._normalizedPartUriString, true, false, this.IsRelationshipPartUri);
			}

			// Token: 0x060015BD RID: 5565 RVA: 0x0006069F File Offset: 0x0005EC9F
			private int Compare(PackUriHelper.ValidatedPartUri otherPartUri)
			{
				if (otherPartUri == null)
				{
					return 1;
				}
				return string.CompareOrdinal(this.NormalizedPartUriString, otherPartUri.NormalizedPartUriString);
			}

			// Token: 0x0400198A RID: 6538
			private PackUriHelper.ValidatedPartUri _normalizedPartUri;

			// Token: 0x0400198B RID: 6539
			private string _partUriString;

			// Token: 0x0400198C RID: 6540
			private string _normalizedPartUriString;

			// Token: 0x0400198D RID: 6541
			private bool _isNormalized;

			// Token: 0x0400198E RID: 6542
			private bool _isRelationshipPartUri;

			// Token: 0x0400198F RID: 6543
			private static readonly string _relationshipPartUpperCaseExtension = ".RELS";

			// Token: 0x04001990 RID: 6544
			private static readonly string _relationshipPartUpperCaseSegmentName = "_RELS";

			// Token: 0x04001991 RID: 6545
			private static readonly string _relsrelsUpperCaseExtension = PackUriHelper.ValidatedPartUri._relationshipPartUpperCaseExtension + PackUriHelper.ValidatedPartUri._relationshipPartUpperCaseExtension;

			// Token: 0x04001992 RID: 6546
			private static readonly Uri _containerRelationshipNormalizedPartUri = new PackUriHelper.ValidatedPartUri("/_RELS/.RELS", true, false, true);

			// Token: 0x04001993 RID: 6547
			private static readonly char[] _forwardSlashSeparator = new char[]
			{
				'/'
			};
		}
	}
}
