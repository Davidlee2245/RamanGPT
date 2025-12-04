using System;

namespace dnlib.DotNet
{
	// Token: 0x02000109 RID: 265
	public abstract class PublicKeyBase
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x000232BD File Offset: 0x000214BD
		public bool IsNullOrEmpty
		{
			get
			{
				return this.data == null || this.data.Length == 0;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x000232D3 File Offset: 0x000214D3
		public bool IsNull
		{
			get
			{
				return this.Data == null;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x000232DE File Offset: 0x000214DE
		public virtual byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000E03 RID: 3587
		public abstract PublicKeyToken Token { get; }

		// Token: 0x06000E04 RID: 3588 RVA: 0x000232E6 File Offset: 0x000214E6
		protected PublicKeyBase(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x000232F5 File Offset: 0x000214F5
		protected PublicKeyBase(string hexString)
		{
			this.data = PublicKeyBase.Parse(hexString);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00023309 File Offset: 0x00021509
		private static byte[] Parse(string hexString)
		{
			if (hexString == null || hexString == "null")
			{
				return null;
			}
			return Utils.ParseBytes(hexString);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00023323 File Offset: 0x00021523
		public static bool IsNullOrEmpty2(PublicKeyBase a)
		{
			return a == null || a.IsNullOrEmpty;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00023330 File Offset: 0x00021530
		public static PublicKeyToken ToPublicKeyToken(PublicKeyBase pkb)
		{
			PublicKeyToken publicKeyToken = pkb as PublicKeyToken;
			if (publicKeyToken != null)
			{
				return publicKeyToken;
			}
			PublicKey publicKey = pkb as PublicKey;
			if (publicKey != null)
			{
				return publicKey.Token;
			}
			return null;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0002335B File Offset: 0x0002155B
		public static int TokenCompareTo(PublicKeyBase a, PublicKeyBase b)
		{
			if (a == b)
			{
				return 0;
			}
			return PublicKeyBase.TokenCompareTo(PublicKeyBase.ToPublicKeyToken(a), PublicKeyBase.ToPublicKeyToken(b));
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00023374 File Offset: 0x00021574
		public static bool TokenEquals(PublicKeyBase a, PublicKeyBase b)
		{
			return PublicKeyBase.TokenCompareTo(a, b) == 0;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00023380 File Offset: 0x00021580
		public static int TokenCompareTo(PublicKeyToken a, PublicKeyToken b)
		{
			if (a == b)
			{
				return 0;
			}
			return PublicKeyBase.TokenCompareTo((a != null) ? a.Data : null, (b != null) ? b.Data : null);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x000233A5 File Offset: 0x000215A5
		private static int TokenCompareTo(byte[] a, byte[] b)
		{
			return Utils.CompareTo(a ?? PublicKeyBase.EmptyByteArray, b ?? PublicKeyBase.EmptyByteArray);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x000233C0 File Offset: 0x000215C0
		public static bool TokenEquals(PublicKeyToken a, PublicKeyToken b)
		{
			return PublicKeyBase.TokenCompareTo(a, b) == 0;
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x000233CC File Offset: 0x000215CC
		public static int GetHashCodeToken(PublicKeyBase a)
		{
			return PublicKeyBase.GetHashCode(PublicKeyBase.ToPublicKeyToken(a));
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x000233D9 File Offset: 0x000215D9
		public static int GetHashCode(PublicKeyToken a)
		{
			if (a == null)
			{
				return 0;
			}
			return Utils.GetHashCode(a.Data);
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x000233EB File Offset: 0x000215EB
		public static PublicKey CreatePublicKey(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			return new PublicKey(data);
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x000233F8 File Offset: 0x000215F8
		public static PublicKeyToken CreatePublicKeyToken(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			return new PublicKeyToken(data);
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00023405 File Offset: 0x00021605
		public static byte[] GetRawData(PublicKeyBase pkb)
		{
			if (pkb == null)
			{
				return null;
			}
			return pkb.Data;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00023414 File Offset: 0x00021614
		public override string ToString()
		{
			byte[] array = this.Data;
			if (array == null || array.Length == 0)
			{
				return "null";
			}
			return Utils.ToHex(array, false);
		}

		// Token: 0x0400045A RID: 1114
		protected readonly byte[] data;

		// Token: 0x0400045B RID: 1115
		private static readonly byte[] EmptyByteArray = Array2.Empty<byte>();
	}
}
