using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200001D RID: 29
	[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class UriFormatException : FormatException, ISerializable
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x0000D55F File Offset: 0x0000C75F
		public UriFormatException()
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000D567 File Offset: 0x0000C767
		[NullableContext(2)]
		public UriFormatException(string textString) : base(textString)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000D570 File Offset: 0x0000C770
		[NullableContext(2)]
		public UriFormatException(string textString, Exception e) : base(textString, e)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000D57A File Offset: 0x0000C77A
		[NullableContext(1)]
		protected UriFormatException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000D584 File Offset: 0x0000C784
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
