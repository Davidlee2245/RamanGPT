using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000191 RID: 401
	public interface ITokenProvider : IWriterError
	{
		// Token: 0x060015C8 RID: 5576
		MDToken GetToken(object o);

		// Token: 0x060015C9 RID: 5577
		MDToken GetToken(IList<TypeSig> locals, uint origToken);
	}
}
