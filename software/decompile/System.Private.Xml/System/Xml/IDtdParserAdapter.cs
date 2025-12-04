using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000119 RID: 281
	internal interface IDtdParserAdapter
	{
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000CD3 RID: 3283
		XmlNameTable NameTable { get; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000CD4 RID: 3284
		IXmlNamespaceResolver NamespaceResolver { get; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000CD5 RID: 3285
		Uri BaseUri { get; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000CD6 RID: 3286
		char[] ParsingBuffer { get; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000CD7 RID: 3287
		int ParsingBufferLength { get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000CD8 RID: 3288
		// (set) Token: 0x06000CD9 RID: 3289
		int CurrentPosition { get; set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000CDA RID: 3290
		int LineNo { get; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000CDB RID: 3291
		int LineStartPosition { get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000CDC RID: 3292
		bool IsEof { get; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000CDD RID: 3293
		int EntityStackLength { get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000CDE RID: 3294
		bool IsEntityEolNormalized { get; }

		// Token: 0x06000CDF RID: 3295
		int ReadData();

		// Token: 0x06000CE0 RID: 3296
		void OnNewLine(int pos);

		// Token: 0x06000CE1 RID: 3297
		int ParseNumericCharRef(StringBuilder internalSubsetBuilder);

		// Token: 0x06000CE2 RID: 3298
		int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder);

		// Token: 0x06000CE3 RID: 3299
		void ParsePI(StringBuilder sb);

		// Token: 0x06000CE4 RID: 3300
		void ParseComment(StringBuilder sb);

		// Token: 0x06000CE5 RID: 3301
		bool PushEntity(IDtdEntityInfo entity, out int entityId);

		// Token: 0x06000CE6 RID: 3302
		bool PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId);

		// Token: 0x06000CE7 RID: 3303
		bool PushExternalSubset(string systemId, string publicId);

		// Token: 0x06000CE8 RID: 3304
		void PushInternalDtd(string baseUri, string internalDtd);

		// Token: 0x06000CE9 RID: 3305
		void OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo);

		// Token: 0x06000CEA RID: 3306
		void OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo);

		// Token: 0x06000CEB RID: 3307
		[DoesNotReturn]
		void Throw(Exception e);

		// Token: 0x06000CEC RID: 3308
		Task<int> ReadDataAsync();

		// Token: 0x06000CED RID: 3309
		Task<int> ParseNumericCharRefAsync(StringBuilder internalSubsetBuilder);

		// Token: 0x06000CEE RID: 3310
		Task<int> ParseNamedCharRefAsync(bool expand, StringBuilder internalSubsetBuilder);

		// Token: 0x06000CEF RID: 3311
		Task ParsePIAsync(StringBuilder sb);

		// Token: 0x06000CF0 RID: 3312
		Task ParseCommentAsync(StringBuilder sb);

		// Token: 0x06000CF1 RID: 3313
		Task<Tuple<int, bool>> PushEntityAsync(IDtdEntityInfo entity);

		// Token: 0x06000CF2 RID: 3314
		Task<bool> PushExternalSubsetAsync(string systemId, string publicId);
	}
}
