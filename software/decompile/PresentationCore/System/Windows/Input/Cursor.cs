using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000477 RID: 1143
	[TypeConverter(typeof(CursorConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class Cursor : IDisposable
	{
		// Token: 0x06003013 RID: 12307 RVA: 0x0012C62C File Offset: 0x0012AC2C
		internal Cursor(CursorType cursorType)
		{
			if (this.IsValidCursorType(cursorType))
			{
				this.LoadCursorHelper(cursorType);
				return;
			}
			throw new ArgumentException(SR.Get("InvalidCursorType", new object[]
			{
				cursorType
			}));
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x0012C679 File Offset: 0x0012AC79
		public Cursor(string cursorFile) : this(cursorFile, false)
		{
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x0012C684 File Offset: 0x0012AC84
		public Cursor(string cursorFile, bool scaleWithDpi)
		{
			this._scaleWithDpi = scaleWithDpi;
			if (cursorFile == null)
			{
				throw new ArgumentNullException("cursorFile");
			}
			if (cursorFile != string.Empty && (cursorFile.EndsWith(".cur", StringComparison.OrdinalIgnoreCase) || cursorFile.EndsWith(".ani", StringComparison.OrdinalIgnoreCase)))
			{
				this.LoadFromFile(cursorFile);
				this._fileName = cursorFile;
				return;
			}
			throw new ArgumentException(SR.Get("Cursor_UnsupportedFormat", new object[]
			{
				cursorFile
			}));
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x0012C708 File Offset: 0x0012AD08
		public Cursor(Stream cursorStream) : this(cursorStream, false)
		{
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x0012C712 File Offset: 0x0012AD12
		public Cursor(Stream cursorStream, bool scaleWithDpi)
		{
			this._scaleWithDpi = scaleWithDpi;
			if (cursorStream == null)
			{
				throw new ArgumentNullException("cursorStream");
			}
			this.LoadFromStream(cursorStream);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x0012C741 File Offset: 0x0012AD41
		[FriendAccessAllowed]
		internal Cursor(SafeHandle cursorHandle)
		{
			if (!cursorHandle.IsInvalid)
			{
				this._cursorHandle = cursorHandle;
			}
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x0012C764 File Offset: 0x0012AD64
		~Cursor()
		{
			this.Dispose(false);
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x0012C794 File Offset: 0x0012AD94
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x0012C7A3 File Offset: 0x0012ADA3
		private void Dispose(bool disposing)
		{
			if (this._cursorHandle != null)
			{
				this._cursorHandle.Dispose();
				this._cursorHandle = null;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x0012C7BF File Offset: 0x0012ADBF
		internal CursorType CursorType
		{
			get
			{
				return this._cursorType;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x0012C7C7 File Offset: 0x0012ADC7
		internal SafeHandle Handle
		{
			get
			{
				return this._cursorHandle ?? NativeMethods.CursorHandle.GetInvalidCursor();
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x0012C7D8 File Offset: 0x0012ADD8
		internal string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0012C7E0 File Offset: 0x0012ADE0
		private void LoadFromFile(string fileName)
		{
			this._cursorHandle = UnsafeNativeMethods.LoadImageCursor(IntPtr.Zero, fileName, 2, 0, 0, 16 | (this._scaleWithDpi ? 64 : 0));
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (this._cursorHandle != null && !this._cursorHandle.IsInvalid)
			{
				return;
			}
			if (lastWin32Error == 0)
			{
				throw new ArgumentException(SR.Get("Cursor_LoadImageFailure", new object[]
				{
					fileName
				}));
			}
			if (lastWin32Error == 2 || lastWin32Error == 3)
			{
				throw new Win32Exception(lastWin32Error, SR.Get("Cursor_LoadImageFailure", new object[]
				{
					fileName
				}));
			}
			throw new Win32Exception(lastWin32Error);
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x0012C874 File Offset: 0x0012AE74
		private void LegacyLoadFromStream(Stream cursorStream)
		{
			string tempFileName = Path.GetTempFileName();
			try
			{
				using (BinaryReader binaryReader = new BinaryReader(cursorStream))
				{
					using (FileStream fileStream = new FileStream(tempFileName, FileMode.Open, FileAccess.Write, FileShare.None))
					{
						byte[] array = binaryReader.ReadBytes(4096);
						int i;
						for (i = array.Length; i >= 4096; i = binaryReader.Read(array, 0, 4096))
						{
							fileStream.Write(array, 0, 4096);
						}
						fileStream.Write(array, 0, i);
					}
				}
				this._cursorHandle = UnsafeNativeMethods.LoadImageCursor(IntPtr.Zero, tempFileName, 2, 0, 0, 16 | (this._scaleWithDpi ? 64 : 0));
				if (this._cursorHandle == null || this._cursorHandle.IsInvalid)
				{
					throw new ArgumentException(SR.Get("Cursor_InvalidStream"));
				}
			}
			finally
			{
				try
				{
					File.Delete(tempFileName);
				}
				catch (IOException)
				{
				}
			}
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x0012C97C File Offset: 0x0012AF7C
		private void LoadFromStream(Stream cursorStream)
		{
			if (CoreAppContextSwitches.AllowExternalProcessToBlockAccessToTemporaryFiles)
			{
				this.LegacyLoadFromStream(cursorStream);
				return;
			}
			string text = null;
			try
			{
				using (FileStream fileStream = FileHelper.CreateAndOpenTemporaryFile(out text, FileAccess.Write, FileOptions.None, null, "WPF"))
				{
					cursorStream.CopyTo(fileStream);
				}
				this._cursorHandle = UnsafeNativeMethods.LoadImageCursor(IntPtr.Zero, text, 2, 0, 0, 16 | (this._scaleWithDpi ? 64 : 0));
				if (this._cursorHandle == null || this._cursorHandle.IsInvalid)
				{
					throw new ArgumentException(SR.Get("Cursor_InvalidStream"));
				}
			}
			finally
			{
				FileHelper.DeleteTemporaryFile(text);
			}
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x0012CA2C File Offset: 0x0012B02C
		private void LoadCursorHelper(CursorType cursorType)
		{
			if (cursorType != CursorType.None)
			{
				this._cursorHandle = SafeNativeMethods.LoadCursor(new HandleRef(this, IntPtr.Zero), (IntPtr)Cursor.CursorTypes[(int)cursorType]);
			}
			this._cursorType = cursorType;
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x0012CA5A File Offset: 0x0012B05A
		public override string ToString()
		{
			if (this._fileName != string.Empty)
			{
				return this._fileName;
			}
			return Enum.GetName(typeof(CursorType), this._cursorType);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x0012CA8F File Offset: 0x0012B08F
		private bool IsValidCursorType(CursorType cursorType)
		{
			return cursorType >= CursorType.None && cursorType <= CursorType.ArrowCD;
		}

		// Token: 0x04001F49 RID: 8009
		private const int BUFFERSIZE = 4096;

		// Token: 0x04001F4A RID: 8010
		private string _fileName = string.Empty;

		// Token: 0x04001F4B RID: 8011
		private CursorType _cursorType;

		// Token: 0x04001F4C RID: 8012
		private bool _scaleWithDpi;

		// Token: 0x04001F4D RID: 8013
		private SafeHandle _cursorHandle;

		// Token: 0x04001F4E RID: 8014
		private static readonly int[] CursorTypes = new int[]
		{
			0,
			32648,
			32512,
			32650,
			32515,
			32651,
			32513,
			32646,
			32643,
			32645,
			32642,
			32644,
			32516,
			32514,
			32649,
			32631,
			32652,
			32653,
			32654,
			32655,
			32656,
			32657,
			32658,
			32659,
			32660,
			32661,
			32662,
			32663
		};
	}
}
