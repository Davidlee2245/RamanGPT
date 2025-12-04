using System;
using System.IO;
using System.IO.Packaging;
using System.Net;

namespace MS.Internal.AppModel
{
	// Token: 0x02000311 RID: 785
	internal class SiteOfOriginPart : PackagePart
	{
		// Token: 0x060020ED RID: 8429 RVA: 0x000EA790 File Offset: 0x000E8D90
		internal SiteOfOriginPart(Package container, Uri uri) : base(container, uri)
		{
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000EA7B0 File Offset: 0x000E8DB0
		protected override Stream GetStreamCore(FileMode mode, FileAccess access)
		{
			return this.GetStreamAndSetContentType(false);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000EA7B9 File Offset: 0x000E8DB9
		protected override string GetContentTypeCore()
		{
			this.GetStreamAndSetContentType(true);
			return this._contentType.ToString();
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000EA7D0 File Offset: 0x000E8DD0
		private Stream GetStreamAndSetContentType(bool onlyNeedContentType)
		{
			object globalLock = this._globalLock;
			Stream result;
			lock (globalLock)
			{
				if (onlyNeedContentType && this._contentType != MS.Internal.ContentType.Empty)
				{
					result = null;
				}
				else if (this._cacheStream != null)
				{
					Stream cacheStream = this._cacheStream;
					this._cacheStream = null;
					result = cacheStream;
				}
				else
				{
					if (this._absoluteLocation == null)
					{
						string text = base.Uri.ToString();
						Invariant.Assert(text[0] == '/');
						string relativeUri = text.Substring(1);
						this._absoluteLocation = new Uri(SiteOfOriginContainer.SiteOfOrigin, relativeUri);
					}
					Stream stream;
					if (SecurityHelper.AreStringTypesEqual(this._absoluteLocation.Scheme, Uri.UriSchemeFile))
					{
						stream = this.HandleFileSource(onlyNeedContentType);
					}
					else
					{
						stream = this.HandleWebSource(onlyNeedContentType);
					}
					result = stream;
				}
			}
			return result;
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000EA8A8 File Offset: 0x000E8EA8
		private Stream HandleFileSource(bool onlyNeedContentType)
		{
			if (this._contentType == MS.Internal.ContentType.Empty)
			{
				this._contentType = MimeTypeMapper.GetMimeTypeFromUri(base.Uri);
			}
			if (!onlyNeedContentType)
			{
				return File.OpenRead(this._absoluteLocation.LocalPath);
			}
			return null;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000EA8E0 File Offset: 0x000E8EE0
		private Stream HandleWebSource(bool onlyNeedContentType)
		{
			WebResponse webResponse = WpfWebRequestHelper.CreateRequestAndGetResponse(this._absoluteLocation);
			Stream responseStream = webResponse.GetResponseStream();
			if (this._contentType == MS.Internal.ContentType.Empty)
			{
				this._contentType = WpfWebRequestHelper.GetContentType(webResponse);
			}
			if (onlyNeedContentType)
			{
				this._cacheStream = responseStream;
			}
			return responseStream;
		}

		// Token: 0x04001577 RID: 5495
		private Uri _absoluteLocation;

		// Token: 0x04001578 RID: 5496
		private ContentType _contentType = MS.Internal.ContentType.Empty;

		// Token: 0x04001579 RID: 5497
		private Stream _cacheStream;

		// Token: 0x0400157A RID: 5498
		private object _globalLock = new object();
	}
}
