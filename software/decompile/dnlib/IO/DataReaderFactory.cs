using System;

namespace dnlib.IO
{
	// Token: 0x0200003B RID: 59
	public abstract class DataReaderFactory : IDisposable
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001D8 RID: 472
		public abstract string Filename { get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001D9 RID: 473
		public abstract uint Length { get; }

		// Token: 0x060001DA RID: 474 RVA: 0x00005D11 File Offset: 0x00003F11
		public DataReader CreateReader()
		{
			return this.CreateReader(0U, this.Length);
		}

		// Token: 0x060001DB RID: 475
		public abstract DataReader CreateReader(uint offset, uint length);

		// Token: 0x060001DC RID: 476 RVA: 0x00005D20 File Offset: 0x00003F20
		private static void ThrowArgumentOutOfRangeException(string paramName)
		{
			throw new ArgumentOutOfRangeException(paramName);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00005D28 File Offset: 0x00003F28
		private static void Throw_CreateReader_2(int offset, int length)
		{
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			throw new ArgumentOutOfRangeException("length");
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00005D43 File Offset: 0x00003F43
		public DataReader CreateReader(uint offset, int length)
		{
			if (length < 0)
			{
				DataReaderFactory.ThrowArgumentOutOfRangeException("length");
			}
			return this.CreateReader(offset, (uint)length);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00005D5B File Offset: 0x00003F5B
		public DataReader CreateReader(int offset, uint length)
		{
			if (offset < 0)
			{
				DataReaderFactory.ThrowArgumentOutOfRangeException("offset");
			}
			return this.CreateReader((uint)offset, length);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00005D73 File Offset: 0x00003F73
		public DataReader CreateReader(int offset, int length)
		{
			if (offset < 0 || length < 0)
			{
				DataReaderFactory.Throw_CreateReader_2(offset, length);
			}
			return this.CreateReader((uint)offset, (uint)length);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00005D8C File Offset: 0x00003F8C
		protected DataReader CreateReader(DataStream stream, uint offset, uint length)
		{
			uint length2 = this.Length;
			if (offset > length2)
			{
				offset = length2;
			}
			if ((ulong)offset + (ulong)length > (ulong)length2)
			{
				length = length2 - offset;
			}
			return new DataReader(stream, offset, length);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060001E2 RID: 482 RVA: 0x00005DBD File Offset: 0x00003FBD
		// (remove) Token: 0x060001E3 RID: 483 RVA: 0x00005DBF File Offset: 0x00003FBF
		public virtual event EventHandler DataReaderInvalidated
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x060001E4 RID: 484
		public abstract void Dispose();
	}
}
