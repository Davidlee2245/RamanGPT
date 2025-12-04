using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000485 RID: 1157
	[Export(typeof(HexSearchServiceFactory))]
	internal sealed class HexSearchServiceFactoryImpl : HexSearchServiceFactory
	{
		// Token: 0x060026B6 RID: 9910 RVA: 0x000A307F File Offset: 0x000A127F
		[ImportingConstructor]
		private HexSearchServiceFactoryImpl(HexSearchServiceProvider hexSearchServiceProvider)
		{
			this.hexSearchServiceProvider = hexSearchServiceProvider;
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x000A3090 File Offset: 0x000A1290
		public override bool IsSearchDataValid(HexDataKind dataKind, string searchString, bool matchCase, bool isBigEndian)
		{
			if (searchString == string.Empty)
			{
				return false;
			}
			switch (dataKind)
			{
			case HexDataKind.Bytes:
				return this.hexSearchServiceProvider.IsValidByteSearchString(searchString);
			case HexDataKind.Utf8String:
			case HexDataKind.Utf16String:
				return true;
			case HexDataKind.Byte:
			case HexDataKind.SByte:
			case HexDataKind.Int16:
			case HexDataKind.UInt16:
			case HexDataKind.Int32:
			case HexDataKind.UInt32:
			case HexDataKind.Int64:
			case HexDataKind.UInt64:
			case HexDataKind.Single:
			case HexDataKind.Double:
				return DataParser.TryParseData(searchString, dataKind, isBigEndian) != null;
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x000A310C File Offset: 0x000A130C
		public override HexSearchService TryCreateHexSearchService(HexDataKind dataKind, string searchString, bool matchCase, bool isBigEndian)
		{
			if (searchString == string.Empty)
			{
				return null;
			}
			switch (dataKind)
			{
			case HexDataKind.Bytes:
				if (!this.hexSearchServiceProvider.IsValidByteSearchString(searchString))
				{
					return null;
				}
				return this.hexSearchServiceProvider.CreateByteSearchService(searchString);
			case HexDataKind.Utf8String:
				return this.hexSearchServiceProvider.CreateUtf8StringSearchService(searchString, matchCase);
			case HexDataKind.Utf16String:
				return this.hexSearchServiceProvider.CreateUtf16StringSearchService(searchString, matchCase, isBigEndian);
			case HexDataKind.Byte:
			case HexDataKind.SByte:
			case HexDataKind.Int16:
			case HexDataKind.UInt16:
			case HexDataKind.Int32:
			case HexDataKind.UInt32:
			case HexDataKind.Int64:
			case HexDataKind.UInt64:
			case HexDataKind.Single:
			case HexDataKind.Double:
			{
				byte[] data = DataParser.TryParseData(searchString, dataKind, isBigEndian);
				if (data == null)
				{
					return null;
				}
				return this.hexSearchServiceProvider.CreateByteSearchService(data);
			}
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000F0F RID: 3855
		private readonly HexSearchServiceProvider hexSearchServiceProvider;
	}
}
