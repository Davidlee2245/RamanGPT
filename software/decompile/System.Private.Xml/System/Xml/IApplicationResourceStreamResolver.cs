using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020000E0 RID: 224
	[NullableContext(1)]
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public interface IApplicationResourceStreamResolver
	{
		// Token: 0x06000B24 RID: 2852
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		Stream GetApplicationResourceStream(Uri relativeUri);
	}
}
