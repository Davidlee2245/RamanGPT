using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace System.Xml.Resolvers
{
	// Token: 0x02000589 RID: 1417
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlPreloadedResolver : XmlResolver
	{
		// Token: 0x06003ABE RID: 15038 RVA: 0x0019251D File Offset: 0x0019111D
		public XmlPreloadedResolver() : this(null)
		{
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00192526 File Offset: 0x00191126
		public XmlPreloadedResolver(XmlKnownDtds preloadedDtds) : this(null, preloadedDtds, null)
		{
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x00192531 File Offset: 0x00191131
		[NullableContext(2)]
		public XmlPreloadedResolver(XmlResolver fallbackResolver) : this(fallbackResolver, XmlKnownDtds.All, null)
		{
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x00192540 File Offset: 0x00191140
		[NullableContext(2)]
		public XmlPreloadedResolver(XmlResolver fallbackResolver, XmlKnownDtds preloadedDtds) : this(fallbackResolver, preloadedDtds, null)
		{
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x0019254C File Offset: 0x0019114C
		[NullableContext(2)]
		public XmlPreloadedResolver(XmlResolver fallbackResolver, XmlKnownDtds preloadedDtds, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<Uri> uriComparer)
		{
			this._fallbackResolver = fallbackResolver;
			this._mappings = new Dictionary<Uri, XmlPreloadedResolver.PreloadedData>(16, uriComparer);
			this._preloadedDtds = preloadedDtds;
			if (preloadedDtds != XmlKnownDtds.None)
			{
				if ((preloadedDtds & XmlKnownDtds.Xhtml10) != XmlKnownDtds.None)
				{
					this.AddKnownDtd(XmlPreloadedResolver.s_xhtml10_Dtd);
				}
				if ((preloadedDtds & XmlKnownDtds.Rss091) != XmlKnownDtds.None)
				{
					this.AddKnownDtd(XmlPreloadedResolver.s_rss091_Dtd);
				}
			}
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x001925A0 File Offset: 0x001911A0
		[NullableContext(2)]
		[return: Nullable(1)]
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			if (relativeUri != null && relativeUri.StartsWith("-//", StringComparison.CurrentCulture))
			{
				if ((this._preloadedDtds & XmlKnownDtds.Xhtml10) != XmlKnownDtds.None && relativeUri.StartsWith("-//W3C//", StringComparison.CurrentCulture))
				{
					for (int i = 0; i < XmlPreloadedResolver.s_xhtml10_Dtd.Length; i++)
					{
						if (relativeUri == XmlPreloadedResolver.s_xhtml10_Dtd[i].publicId)
						{
							return new Uri(relativeUri, UriKind.Relative);
						}
					}
				}
				if ((this._preloadedDtds & XmlKnownDtds.Rss091) != XmlKnownDtds.None && relativeUri == XmlPreloadedResolver.s_rss091_Dtd[0].publicId)
				{
					return new Uri(relativeUri, UriKind.Relative);
				}
			}
			return base.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00192634 File Offset: 0x00191234
		[NullableContext(2)]
		public override object GetEntity([Nullable(1)] Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (!this._mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				if (this._fallbackResolver != null)
				{
					return this._fallbackResolver.GetEntity(absoluteUri, role, ofObjectToReturn);
				}
				throw new XmlException(SR.Format(SR.Xml_CannotResolveUrl, absoluteUri));
			}
			else
			{
				if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
				{
					return preloadedData.AsStream();
				}
				if (ofObjectToReturn == typeof(TextReader))
				{
					return preloadedData.AsTextReader();
				}
				throw new XmlException(SR.Xml_UnsupportedClass);
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (set) Token: 0x06003AC5 RID: 15045 RVA: 0x001926E4 File Offset: 0x001912E4
		public override ICredentials Credentials
		{
			set
			{
				if (this._fallbackResolver != null)
				{
					this._fallbackResolver.Credentials = value;
				}
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x001926FC File Offset: 0x001912FC
		public override bool SupportsType(Uri absoluteUri, [Nullable(2)] Type type)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (this._mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				return preloadedData.SupportsType(type);
			}
			if (this._fallbackResolver != null)
			{
				return this._fallbackResolver.SupportsType(absoluteUri, type);
			}
			return base.SupportsType(absoluteUri, type);
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x00192753 File Offset: 0x00191353
		public void Add(Uri uri, byte[] value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(value, 0, value.Length));
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x00192788 File Offset: 0x00191388
		public void Add(Uri uri, byte[] value, int offset, int count)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (value.Length - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(value, offset, count));
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x001927FC File Offset: 0x001913FC
		public void Add(Uri uri, Stream value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			checked
			{
				if (value.CanSeek)
				{
					int num = (int)value.Length;
					byte[] array = new byte[num];
					value.Read(array, 0, num);
					this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(array));
					return;
				}
				MemoryStream memoryStream = new MemoryStream();
				byte[] array2 = new byte[4096];
				int count;
				while ((count = value.Read(array2, 0, array2.Length)) > 0)
				{
					memoryStream.Write(array2, 0, count);
				}
				int num2 = (int)memoryStream.Position;
				byte[] array3 = new byte[num2];
				Array.Copy(memoryStream.ToArray(), array3, num2);
				this.Add(uri, new XmlPreloadedResolver.ByteArrayChunk(array3));
			}
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x001928B7 File Offset: 0x001914B7
		public void Add(Uri uri, string value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Add(uri, new XmlPreloadedResolver.StringData(value));
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06003ACB RID: 15051 RVA: 0x001928E8 File Offset: 0x001914E8
		public IEnumerable<Uri> PreloadedUris
		{
			get
			{
				return this._mappings.Keys;
			}
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x001928F5 File Offset: 0x001914F5
		public void Remove(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this._mappings.Remove(uri);
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x00192918 File Offset: 0x00191518
		private void Add(Uri uri, XmlPreloadedResolver.PreloadedData data)
		{
			if (this._mappings.ContainsKey(uri))
			{
				this._mappings[uri] = data;
				return;
			}
			this._mappings.Add(uri, data);
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x00192944 File Offset: 0x00191544
		private void AddKnownDtd(XmlPreloadedResolver.XmlKnownDtdData[] dtdSet)
		{
			foreach (XmlPreloadedResolver.XmlKnownDtdData xmlKnownDtdData in dtdSet)
			{
				this._mappings.Add(new Uri(xmlKnownDtdData.publicId, UriKind.RelativeOrAbsolute), xmlKnownDtdData);
				this._mappings.Add(new Uri(xmlKnownDtdData.systemId, UriKind.RelativeOrAbsolute), xmlKnownDtdData);
			}
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x00192994 File Offset: 0x00191594
		public override Task<object> GetEntityAsync(Uri absoluteUri, [Nullable(2)] string role, [Nullable(2)] Type ofObjectToReturn)
		{
			if (absoluteUri == null)
			{
				throw new ArgumentNullException("absoluteUri");
			}
			XmlPreloadedResolver.PreloadedData preloadedData;
			if (!this._mappings.TryGetValue(absoluteUri, out preloadedData))
			{
				if (this._fallbackResolver != null)
				{
					return this._fallbackResolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
				}
				throw new XmlException(SR.Format(SR.Xml_CannotResolveUrl, absoluteUri));
			}
			else
			{
				if (ofObjectToReturn == null || ofObjectToReturn == typeof(Stream) || ofObjectToReturn == typeof(object))
				{
					return Task.FromResult<object>(preloadedData.AsStream());
				}
				if (ofObjectToReturn == typeof(TextReader))
				{
					return Task.FromResult<object>(preloadedData.AsTextReader());
				}
				throw new XmlException(SR.Xml_UnsupportedClass);
			}
		}

		// Token: 0x0400208D RID: 8333
		private readonly XmlResolver _fallbackResolver;

		// Token: 0x0400208E RID: 8334
		private readonly Dictionary<Uri, XmlPreloadedResolver.PreloadedData> _mappings;

		// Token: 0x0400208F RID: 8335
		private readonly XmlKnownDtds _preloadedDtds;

		// Token: 0x04002090 RID: 8336
		private static readonly XmlPreloadedResolver.XmlKnownDtdData[] s_xhtml10_Dtd = new XmlPreloadedResolver.XmlKnownDtdData[]
		{
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Strict//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd", "xhtml1-strict.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Transitional//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd", "xhtml1-transitional.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//DTD XHTML 1.0 Frameset//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-frameset.dtd", "xhtml1-frameset.dtd"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Latin 1 for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-lat1.ent", "xhtml-lat1.ent"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Symbols for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-symbol.ent", "xhtml-symbol.ent"),
			new XmlPreloadedResolver.XmlKnownDtdData("-//W3C//ENTITIES Special for XHTML//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml-special.ent", "xhtml-special.ent")
		};

		// Token: 0x04002091 RID: 8337
		private static readonly XmlPreloadedResolver.XmlKnownDtdData[] s_rss091_Dtd = new XmlPreloadedResolver.XmlKnownDtdData[]
		{
			new XmlPreloadedResolver.XmlKnownDtdData("-//Netscape Communications//DTD RSS 0.91//EN", "http://my.netscape.com/publish/formats/rss-0.91.dtd", "rss-0.91.dtd")
		};

		// Token: 0x0200058A RID: 1418
		private abstract class PreloadedData
		{
			// Token: 0x06003AD1 RID: 15057
			internal abstract Stream AsStream();

			// Token: 0x06003AD2 RID: 15058 RVA: 0x00192B14 File Offset: 0x00191714
			internal virtual TextReader AsTextReader()
			{
				throw new XmlException(SR.Xml_UnsupportedClass);
			}

			// Token: 0x06003AD3 RID: 15059 RVA: 0x00192B20 File Offset: 0x00191720
			internal virtual bool SupportsType(Type type)
			{
				return type == null || type == typeof(Stream);
			}
		}

		// Token: 0x0200058B RID: 1419
		private class XmlKnownDtdData : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x06003AD5 RID: 15061 RVA: 0x00192B40 File Offset: 0x00191740
			internal XmlKnownDtdData(string publicId, string systemId, string resourceName)
			{
				this.publicId = publicId;
				this.systemId = systemId;
				this._resourceName = resourceName;
			}

			// Token: 0x06003AD6 RID: 15062 RVA: 0x00192B60 File Offset: 0x00191760
			internal override Stream AsStream()
			{
				Assembly assembly = base.GetType().Assembly;
				return assembly.GetManifestResourceStream(this._resourceName);
			}

			// Token: 0x04002092 RID: 8338
			internal string publicId;

			// Token: 0x04002093 RID: 8339
			internal string systemId;

			// Token: 0x04002094 RID: 8340
			private readonly string _resourceName;
		}

		// Token: 0x0200058C RID: 1420
		private class ByteArrayChunk : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x06003AD7 RID: 15063 RVA: 0x00192B85 File Offset: 0x00191785
			internal ByteArrayChunk(byte[] array) : this(array, 0, array.Length)
			{
			}

			// Token: 0x06003AD8 RID: 15064 RVA: 0x00192B92 File Offset: 0x00191792
			internal ByteArrayChunk(byte[] array, int offset, int length)
			{
				this._array = array;
				this._offset = offset;
				this._length = length;
			}

			// Token: 0x06003AD9 RID: 15065 RVA: 0x00192BAF File Offset: 0x001917AF
			internal override Stream AsStream()
			{
				return new MemoryStream(this._array, this._offset, this._length);
			}

			// Token: 0x04002095 RID: 8341
			private readonly byte[] _array;

			// Token: 0x04002096 RID: 8342
			private readonly int _offset;

			// Token: 0x04002097 RID: 8343
			private readonly int _length;
		}

		// Token: 0x0200058D RID: 1421
		private class StringData : XmlPreloadedResolver.PreloadedData
		{
			// Token: 0x06003ADA RID: 15066 RVA: 0x00192BC8 File Offset: 0x001917C8
			internal StringData(string str)
			{
				this._str = str;
			}

			// Token: 0x06003ADB RID: 15067 RVA: 0x00192BD7 File Offset: 0x001917D7
			internal override Stream AsStream()
			{
				return new MemoryStream(Encoding.Unicode.GetBytes(this._str));
			}

			// Token: 0x06003ADC RID: 15068 RVA: 0x00192BEE File Offset: 0x001917EE
			internal override TextReader AsTextReader()
			{
				return new StringReader(this._str);
			}

			// Token: 0x06003ADD RID: 15069 RVA: 0x00192BFB File Offset: 0x001917FB
			internal override bool SupportsType(Type type)
			{
				return type == typeof(TextReader) || base.SupportsType(type);
			}

			// Token: 0x04002098 RID: 8344
			private readonly string _str;
		}
	}
}
