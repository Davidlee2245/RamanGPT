using System;
using System.IO;
using System.IO.Packaging;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using MS.Internal.IO.Packaging;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D1 RID: 721
	internal class FontSource : IFontSource
	{
		// Token: 0x06001E99 RID: 7833 RVA: 0x000E4FAA File Offset: 0x000E35AA
		public FontSource(Uri fontUri, bool skipDemand)
		{
			this.Initialize(fontUri, skipDemand, false, false);
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000E4FBC File Offset: 0x000E35BC
		public FontSource(Uri fontUri, bool skipDemand, bool isComposite)
		{
			this.Initialize(fontUri, skipDemand, isComposite, false);
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000E4FCE File Offset: 0x000E35CE
		public FontSource(Uri fontUri, bool skipDemand, bool isComposite, bool isInternalCompositeFont)
		{
			this.Initialize(fontUri, skipDemand, isComposite, isInternalCompositeFont);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000E4FE1 File Offset: 0x000E35E1
		private void Initialize(Uri fontUri, bool skipDemand, bool isComposite, bool isInternalCompositeFont)
		{
			this._fontUri = fontUri;
			this._skipDemand = skipDemand;
			this._isComposite = isComposite;
			this._isInternalCompositeFont = isInternalCompositeFont;
			Invariant.Assert(this._isInternalCompositeFont || this._fontUri.IsAbsoluteUri);
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001E9D RID: 7837 RVA: 0x000E501B File Offset: 0x000E361B
		public bool IsFile
		{
			get
			{
				return !this._isInternalCompositeFont && this._fontUri.IsFile;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000E5032 File Offset: 0x000E3632
		public bool IsComposite
		{
			get
			{
				return this._isComposite;
			}
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000E503A File Offset: 0x000E363A
		public string GetUriString()
		{
			return this._fontUri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x000E504A File Offset: 0x000E364A
		public string ToStringUpperInvariant()
		{
			return this.GetUriString().ToUpperInvariant();
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x000E5057 File Offset: 0x000E3657
		public override int GetHashCode()
		{
			return HashFn.HashString(this.ToStringUpperInvariant(), 0);
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000E5065 File Offset: 0x000E3665
		public Uri Uri
		{
			get
			{
				return this._fontUri;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x000E506D File Offset: 0x000E366D
		public bool IsAppSpecific
		{
			get
			{
				return Util.IsAppSpecificUri(this._fontUri);
			}
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x000E507A File Offset: 0x000E367A
		internal long SkipLastWriteTime()
		{
			return -1L;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000E507E File Offset: 0x000E367E
		public DateTime GetLastWriteTimeUtc()
		{
			if (this.IsFile)
			{
				return Directory.GetLastWriteTimeUtc(this._fontUri.LocalPath);
			}
			return DateTime.MaxValue;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000E50A0 File Offset: 0x000E36A0
		public UnmanagedMemoryStream GetUnmanagedStream()
		{
			if (this.IsFile)
			{
				FileMapping fileMapping = new FileMapping();
				fileMapping.OpenFile(this._fontUri.LocalPath);
				return fileMapping;
			}
			SizeLimitedCache<Uri, byte[]> resourceCache = FontSource._resourceCache;
			byte[] array;
			lock (resourceCache)
			{
				array = FontSource._resourceCache.Get(this._fontUri);
			}
			if (array == null)
			{
				Stream stream;
				if (this._isInternalCompositeFont)
				{
					stream = this.GetCompositeFontResourceStream();
				}
				else
				{
					WebResponse webResponse = WpfWebRequestHelper.CreateRequestAndGetResponse(this._fontUri);
					stream = webResponse.GetResponseStream();
					if (string.Equals(webResponse.ContentType, "application/vnd.ms-package.obfuscated-opentype", StringComparison.Ordinal))
					{
						stream = new DeobfuscatingStream(stream, this._fontUri, false);
					}
				}
				UnmanagedMemoryStream unmanagedMemoryStream = stream as UnmanagedMemoryStream;
				if (unmanagedMemoryStream != null)
				{
					return unmanagedMemoryStream;
				}
				array = FontSource.StreamToByteArray(stream);
				if (stream != null)
				{
					stream.Close();
				}
			}
			resourceCache = FontSource._resourceCache;
			lock (resourceCache)
			{
				FontSource._resourceCache.Add(this._fontUri, array, false);
			}
			return FontSource.ByteArrayToUnmanagedStream(array);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000E51B0 File Offset: 0x000E37B0
		public void TestFileOpenable()
		{
			if (this.IsFile)
			{
				FileMapping fileMapping = new FileMapping();
				fileMapping.OpenFile(this._fontUri.LocalPath);
				fileMapping.Close();
			}
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000E51D8 File Offset: 0x000E37D8
		public Stream GetStream()
		{
			if (this.IsFile)
			{
				FileMapping fileMapping = new FileMapping();
				fileMapping.OpenFile(this._fontUri.LocalPath);
				return fileMapping;
			}
			SizeLimitedCache<Uri, byte[]> resourceCache = FontSource._resourceCache;
			byte[] array;
			lock (resourceCache)
			{
				array = FontSource._resourceCache.Get(this._fontUri);
			}
			if (array != null)
			{
				return new MemoryStream(array);
			}
			Stream stream;
			if (this._isInternalCompositeFont)
			{
				stream = this.GetCompositeFontResourceStream();
			}
			else
			{
				WebResponse response = PackWebRequestFactory.CreateWebRequest(this._fontUri).GetResponse();
				stream = response.GetResponseStream();
				if (string.Equals(response.ContentType, "application/vnd.ms-package.obfuscated-opentype", StringComparison.Ordinal))
				{
					stream = new DeobfuscatingStream(stream, this._fontUri, false);
				}
			}
			return stream;
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000E5294 File Offset: 0x000E3894
		private static UnmanagedMemoryStream ByteArrayToUnmanagedStream(byte[] bits)
		{
			return new FontSource.PinnedByteArrayStream(bits);
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000E529C File Offset: 0x000E389C
		private static byte[] StreamToByteArray(Stream fontStream)
		{
			byte[] array;
			if (fontStream.CanSeek)
			{
				checked
				{
					array = new byte[(int)fontStream.Length];
					PackagingUtilities.ReliableRead(fontStream, array, 0, (int)fontStream.Length);
				}
			}
			else
			{
				int num = 1048576;
				byte[] array2 = new byte[num];
				int num2 = 0;
				for (;;)
				{
					int num3 = num - num2;
					if (num3 < num / 3)
					{
						num *= 2;
						byte[] array3 = new byte[num];
						Array.Copy(array2, array3, num2);
						array2 = array3;
						num3 = num - num2;
					}
					int num4 = fontStream.Read(array2, num2, num3);
					if (num4 == 0)
					{
						break;
					}
					num2 += num4;
				}
				if (num2 == num)
				{
					array = array2;
				}
				else
				{
					array = new byte[num2];
					Array.Copy(array2, array, num2);
				}
			}
			return array;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000E5338 File Offset: 0x000E3938
		private Stream GetCompositeFontResourceStream()
		{
			string str = this._fontUri.OriginalString.Substring(this._fontUri.OriginalString.LastIndexOf('/') + 1).ToLowerInvariant();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			ResourceManager resourceManager = new ResourceManager(executingAssembly.GetName().Name + ".g", executingAssembly);
			if (resourceManager == null)
			{
				return null;
			}
			return resourceManager.GetStream("fonts/" + str);
		}

		// Token: 0x040014C2 RID: 5314
		private bool _isComposite;

		// Token: 0x040014C3 RID: 5315
		private bool _isInternalCompositeFont;

		// Token: 0x040014C4 RID: 5316
		private Uri _fontUri;

		// Token: 0x040014C5 RID: 5317
		private bool _skipDemand;

		// Token: 0x040014C6 RID: 5318
		private static SizeLimitedCache<Uri, byte[]> _resourceCache = new SizeLimitedCache<Uri, byte[]>(10);

		// Token: 0x040014C7 RID: 5319
		private const int MaximumCacheItems = 10;

		// Token: 0x040014C8 RID: 5320
		private const string ObfuscatedContentType = "application/vnd.ms-package.obfuscated-opentype";

		// Token: 0x020002E4 RID: 740
		private class PinnedByteArrayStream : UnmanagedMemoryStream
		{
			// Token: 0x06001F01 RID: 7937 RVA: 0x000E69C7 File Offset: 0x000E4FC7
			internal unsafe PinnedByteArrayStream(byte[] bits)
			{
				this._memoryHandle = GCHandle.Alloc(bits, GCHandleType.Pinned);
				base.Initialize((byte*)((void*)this._memoryHandle.AddrOfPinnedObject()), (long)bits.Length, (long)bits.Length, FileAccess.Read);
			}

			// Token: 0x06001F02 RID: 7938 RVA: 0x000E5954 File Offset: 0x000E3F54
			~PinnedByteArrayStream()
			{
				this.Dispose(false);
			}

			// Token: 0x06001F03 RID: 7939 RVA: 0x000E69FB File Offset: 0x000E4FFB
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				this._memoryHandle.Free();
			}

			// Token: 0x04001521 RID: 5409
			private GCHandle _memoryHandle;
		}
	}
}
