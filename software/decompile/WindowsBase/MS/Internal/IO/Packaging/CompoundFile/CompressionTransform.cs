using System;
using System.Collections;
using System.IO;
using System.IO.Packaging;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DD RID: 221
	internal class CompressionTransform : IDataTransform
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0002537C File Offset: 0x0002397C
		public bool IsReady
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0002537C File Offset: 0x0002397C
		public bool FixedSettings
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0003E792 File Offset: 0x0003CD92
		public object TransformIdentifier
		{
			get
			{
				return CompressionTransform.ClassTransformIdentifier;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0003E799 File Offset: 0x0003CD99
		internal static string ClassTransformIdentifier
		{
			get
			{
				return "{86DE7F2B-DDCE-486d-B016-405BBE82B8BC}";
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0003E7A0 File Offset: 0x0003CDA0
		Stream IDataTransform.GetTransformedStream(Stream encodedStream, IDictionary transformContext)
		{
			Stream stream = new SparseMemoryStream(102400L, 10485760L);
			stream = new CompressEmulationStream(encodedStream, stream, 0L, new CompoundFileDeflateTransform());
			return new VersionedStream(stream, this._versionedStreamOwner);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0003E7DA File Offset: 0x0003CDDA
		public CompressionTransform(TransformEnvironment myEnvironment)
		{
			this._transformEnvironment = myEnvironment;
			this._versionedStreamOwner = new VersionedStreamOwner(this._transformEnvironment.GetPrimaryInstanceData(), new FormatVersion(CompressionTransform._featureName, CompressionTransform._minimumReaderVersion, CompressionTransform._minimumUpdaterVersion, CompressionTransform._currentFeatureVersion));
		}

		// Token: 0x04000D05 RID: 3333
		private TransformEnvironment _transformEnvironment;

		// Token: 0x04000D06 RID: 3334
		private VersionedStreamOwner _versionedStreamOwner;

		// Token: 0x04000D07 RID: 3335
		private static readonly string _featureName = "Microsoft.Metadata.CompressionTransform";

		// Token: 0x04000D08 RID: 3336
		private static readonly VersionPair _currentFeatureVersion = new VersionPair(1, 0);

		// Token: 0x04000D09 RID: 3337
		private static readonly VersionPair _minimumReaderVersion = new VersionPair(1, 0);

		// Token: 0x04000D0A RID: 3338
		private static readonly VersionPair _minimumUpdaterVersion = new VersionPair(1, 0);

		// Token: 0x04000D0B RID: 3339
		private const long _lowWaterMark = 102400L;

		// Token: 0x04000D0C RID: 3340
		private const long _highWaterMark = 10485760L;
	}
}
