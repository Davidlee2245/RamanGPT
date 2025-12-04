using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000088 RID: 136
	internal static class BinHexEncoder
	{
		// Token: 0x060008AD RID: 2221 RVA: 0x00086BEC File Offset: 0x000857EC
		internal static void Encode(byte[] buffer, int index, int count, XmlWriter writer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > buffer.Length - index)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			char[] array = new char[(count * 2 < 128) ? (count * 2) : 128];
			int num = index + count;
			while (index < num)
			{
				int num2 = (count < 64) ? count : 64;
				HexConverter.EncodeToUtf16(buffer.AsSpan(index, num2), array, HexConverter.Casing.Upper);
				writer.WriteRaw(array, 0, num2 * 2);
				index += num2;
				count -= num2;
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00086C95 File Offset: 0x00085895
		internal static string Encode(byte[] inArray, int offsetIn, int count)
		{
			return Convert.ToHexString(inArray, offsetIn, count);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00086CA0 File Offset: 0x000858A0
		internal static Task EncodeAsync(byte[] buffer, int index, int count, XmlWriter writer)
		{
			BinHexEncoder.<EncodeAsync>d__3 <EncodeAsync>d__;
			<EncodeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<EncodeAsync>d__.buffer = buffer;
			<EncodeAsync>d__.index = index;
			<EncodeAsync>d__.count = count;
			<EncodeAsync>d__.writer = writer;
			<EncodeAsync>d__.<>1__state = -1;
			<EncodeAsync>d__.<>t__builder.Start<BinHexEncoder.<EncodeAsync>d__3>(ref <EncodeAsync>d__);
			return <EncodeAsync>d__.<>t__builder.Task;
		}
	}
}
