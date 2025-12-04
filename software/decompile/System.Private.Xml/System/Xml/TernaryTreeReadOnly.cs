using System;

namespace System.Xml
{
	// Token: 0x02000134 RID: 308
	internal class TernaryTreeReadOnly
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x000A24AE File Offset: 0x000A10AE
		public TernaryTreeReadOnly(byte[] nodeBuffer)
		{
			this._nodeBuffer = nodeBuffer;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x000A24C0 File Offset: 0x000A10C0
		public byte FindCaseInsensitiveString(string stringToFind)
		{
			int num = 0;
			int num2 = 0;
			byte[] nodeBuffer = this._nodeBuffer;
			int num3 = (int)stringToFind[num];
			if (num3 > 122)
			{
				return 0;
			}
			if (num3 >= 97)
			{
				num3 -= 32;
			}
			int num4;
			for (;;)
			{
				num4 = num2 * 4;
				int num5 = (int)nodeBuffer[num4];
				if (num3 < num5)
				{
					if (nodeBuffer[num4 + 1] == 0)
					{
						return 0;
					}
					num2 += (int)nodeBuffer[num4 + 1];
				}
				else if (num3 > num5)
				{
					if (nodeBuffer[num4 + 2] == 0)
					{
						return 0;
					}
					num2 += (int)nodeBuffer[num4 + 2];
				}
				else
				{
					if (num3 == 0)
					{
						break;
					}
					num2++;
					num++;
					if (num == stringToFind.Length)
					{
						num3 = 0;
					}
					else
					{
						num3 = (int)stringToFind[num];
						if (num3 > 122)
						{
							return 0;
						}
						if (num3 >= 97)
						{
							num3 -= 32;
						}
					}
				}
			}
			return nodeBuffer[num4 + 3];
		}

		// Token: 0x040005AF RID: 1455
		private readonly byte[] _nodeBuffer;
	}
}
