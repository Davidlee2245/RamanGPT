using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001AE RID: 430
	public interface ISignatureWriterHelper : IWriterError
	{
		// Token: 0x06001785 RID: 6021
		uint ToEncodedToken(ITypeDefOrRef typeDefOrRef);
	}
}
