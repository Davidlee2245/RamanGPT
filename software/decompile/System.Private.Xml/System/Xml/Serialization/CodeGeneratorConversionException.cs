using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000598 RID: 1432
	internal class CodeGeneratorConversionException : Exception
	{
		// Token: 0x06003B6D RID: 15213 RVA: 0x00194A4E File Offset: 0x0019364E
		public CodeGeneratorConversionException(Type sourceType, Type targetType, bool isAddress, string reason)
		{
			this._sourceType = sourceType;
			this._targetType = targetType;
			this._isAddress = isAddress;
			this._reason = reason;
		}

		// Token: 0x040020D4 RID: 8404
		private readonly Type _sourceType;

		// Token: 0x040020D5 RID: 8405
		private readonly Type _targetType;

		// Token: 0x040020D6 RID: 8406
		private readonly bool _isAddress;

		// Token: 0x040020D7 RID: 8407
		private readonly string _reason;
	}
}
