using System;

namespace dnlib.DotNet
{
	// Token: 0x02000123 RID: 291
	public interface ISignatureReaderHelper
	{
		// Token: 0x06000F9B RID: 3995
		ITypeDefOrRef ResolveTypeDefOrRef(uint codedToken, GenericParamContext gpContext);

		// Token: 0x06000F9C RID: 3996
		TypeSig ConvertRTInternalAddress(IntPtr address);
	}
}
