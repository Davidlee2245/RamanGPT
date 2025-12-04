using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000118 RID: 280
	internal interface IDtdParser
	{
		// Token: 0x06000CCF RID: 3279
		IDtdInfo ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset);

		// Token: 0x06000CD0 RID: 3280
		IDtdInfo ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter);

		// Token: 0x06000CD1 RID: 3281
		Task<IDtdInfo> ParseInternalDtdAsync(IDtdParserAdapter adapter, bool saveInternalSubset);

		// Token: 0x06000CD2 RID: 3282
		Task<IDtdInfo> ParseFreeFloatingDtdAsync(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter);
	}
}
