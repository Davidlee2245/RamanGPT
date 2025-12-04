using System;
using System.Collections;
using System.IO;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000EB RID: 235
	internal class StreamWithDictionary : Stream, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x000402BC File Offset: 0x0003E8BC
		internal StreamWithDictionary(Stream wrappedStream, IDictionary wrappedDictionary)
		{
			this.baseStream = wrappedStream;
			this.baseDictionary = wrappedDictionary;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x000402D2 File Offset: 0x0003E8D2
		public override bool CanRead
		{
			get
			{
				return !this._disposed && this.baseStream.CanRead;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x000402E9 File Offset: 0x0003E8E9
		public override bool CanSeek
		{
			get
			{
				return !this._disposed && this.baseStream.CanSeek;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00040300 File Offset: 0x0003E900
		public override bool CanWrite
		{
			get
			{
				return !this._disposed && this.baseStream.CanWrite;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00040317 File Offset: 0x0003E917
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this.baseStream.Length;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0004032A File Offset: 0x0003E92A
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0004033D File Offset: 0x0003E93D
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this.baseStream.Position;
			}
			set
			{
				this.CheckDisposed();
				this.baseStream.Position = value;
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00040351 File Offset: 0x0003E951
		public override void Flush()
		{
			this.CheckDisposed();
			this.baseStream.Flush();
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00040364 File Offset: 0x0003E964
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			return this.baseStream.Seek(offset, origin);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00040379 File Offset: 0x0003E979
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			this.baseStream.SetLength(newLength);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0004038D File Offset: 0x0003E98D
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			return this.baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000403A3 File Offset: 0x0003E9A3
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			this.baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000403BC File Offset: 0x0003E9BC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !this._disposed)
				{
					this._disposed = true;
					this.baseStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00040400 File Offset: 0x0003EA00
		bool IDictionary.Contains(object key)
		{
			this.CheckDisposed();
			return this.baseDictionary.Contains(key);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00040414 File Offset: 0x0003EA14
		void IDictionary.Add(object key, object val)
		{
			this.CheckDisposed();
			this.baseDictionary.Add(key, val);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00040429 File Offset: 0x0003EA29
		void IDictionary.Clear()
		{
			this.CheckDisposed();
			this.baseDictionary.Clear();
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0004043C File Offset: 0x0003EA3C
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			this.CheckDisposed();
			return this.baseDictionary.GetEnumerator();
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0004044F File Offset: 0x0003EA4F
		void IDictionary.Remove(object key)
		{
			this.CheckDisposed();
			this.baseDictionary.Remove(key);
		}

		// Token: 0x170000F8 RID: 248
		object IDictionary.this[object index]
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary[index];
			}
			set
			{
				this.CheckDisposed();
				this.baseDictionary[index] = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0004048C File Offset: 0x0003EA8C
		ICollection IDictionary.Keys
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.Keys;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0004049F File Offset: 0x0003EA9F
		ICollection IDictionary.Values
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.Values;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x000404B2 File Offset: 0x0003EAB2
		bool IDictionary.IsReadOnly
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.IsReadOnly;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000404C5 File Offset: 0x0003EAC5
		bool IDictionary.IsFixedSize
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.IsFixedSize;
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000404D8 File Offset: 0x0003EAD8
		void ICollection.CopyTo(Array array, int index)
		{
			this.CheckDisposed();
			this.baseDictionary.CopyTo(array, index);
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000404ED File Offset: 0x0003EAED
		int ICollection.Count
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.Count;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00040500 File Offset: 0x0003EB00
		object ICollection.SyncRoot
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.SyncRoot;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00040513 File Offset: 0x0003EB13
		bool ICollection.IsSynchronized
		{
			get
			{
				this.CheckDisposed();
				return this.baseDictionary.IsSynchronized;
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00040526 File Offset: 0x0003EB26
		IEnumerator IEnumerable.GetEnumerator()
		{
			this.CheckDisposed();
			return this.baseDictionary.GetEnumerator();
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00040539 File Offset: 0x0003EB39
		internal bool Disposed
		{
			get
			{
				return this._disposed;
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00040541 File Offset: 0x0003EB41
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("Stream");
			}
		}

		// Token: 0x04000D5A RID: 3418
		private Stream baseStream;

		// Token: 0x04000D5B RID: 3419
		private IDictionary baseDictionary;

		// Token: 0x04000D5C RID: 3420
		private bool _disposed;
	}
}
