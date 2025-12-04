using System;
using System.Collections.Generic;
using System.IO.Packaging;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000C9 RID: 201
	internal struct PartManifestEntry
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0003920C File Offset: 0x0003780C
		internal bool IsRelationshipEntry
		{
			get
			{
				return this._relationshipSelectors != null;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00039217 File Offset: 0x00037817
		internal Uri Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0003921F File Offset: 0x0003781F
		internal ContentType ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00039227 File Offset: 0x00037827
		internal string HashAlgorithm
		{
			get
			{
				return this._hashAlgorithm;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0003922F File Offset: 0x0003782F
		internal string HashValue
		{
			get
			{
				return this._hashValue;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00039237 File Offset: 0x00037837
		internal List<string> Transforms
		{
			get
			{
				return this._transforms;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0003923F File Offset: 0x0003783F
		internal List<PackageRelationshipSelector> RelationshipSelectors
		{
			get
			{
				return this._relationshipSelectors;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00039247 File Offset: 0x00037847
		internal Uri OwningPartUri
		{
			get
			{
				return this._owningPartUri;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00039250 File Offset: 0x00037850
		internal PartManifestEntry(Uri uri, ContentType contentType, string hashAlgorithm, string hashValue, List<string> transforms, List<PackageRelationshipSelector> relationshipSelectors)
		{
			Invariant.Assert(uri != null);
			Invariant.Assert(contentType != null);
			Invariant.Assert(hashAlgorithm != null);
			this._uri = uri;
			this._contentType = contentType;
			this._hashAlgorithm = hashAlgorithm;
			this._hashValue = hashValue;
			this._transforms = transforms;
			this._relationshipSelectors = relationshipSelectors;
			this._owningPartUri = null;
			if (this._relationshipSelectors != null)
			{
				Invariant.Assert(relationshipSelectors.Count > 0);
				this._owningPartUri = relationshipSelectors[0].SourceUri;
			}
		}

		// Token: 0x04000CA2 RID: 3234
		private Uri _owningPartUri;

		// Token: 0x04000CA3 RID: 3235
		private Uri _uri;

		// Token: 0x04000CA4 RID: 3236
		private ContentType _contentType;

		// Token: 0x04000CA5 RID: 3237
		private string _hashAlgorithm;

		// Token: 0x04000CA6 RID: 3238
		private string _hashValue;

		// Token: 0x04000CA7 RID: 3239
		private List<string> _transforms;

		// Token: 0x04000CA8 RID: 3240
		private List<PackageRelationshipSelector> _relationshipSelectors;
	}
}
