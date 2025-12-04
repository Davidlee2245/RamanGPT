using System;

namespace System.Windows.Input
{
	// Token: 0x0200047B RID: 1147
	public static class Cursors
	{
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x0012CD75 File Offset: 0x0012B375
		public static Cursor None
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.None);
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x0012CD7D File Offset: 0x0012B37D
		public static Cursor No
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.No);
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x0012CD85 File Offset: 0x0012B385
		public static Cursor Arrow
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Arrow);
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x0012CD8D File Offset: 0x0012B38D
		public static Cursor AppStarting
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.AppStarting);
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x0012CD95 File Offset: 0x0012B395
		public static Cursor Cross
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Cross);
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x0012CD9D File Offset: 0x0012B39D
		public static Cursor Help
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Help);
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x0012CDA5 File Offset: 0x0012B3A5
		public static Cursor IBeam
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.IBeam);
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06003035 RID: 12341 RVA: 0x0012CDAD File Offset: 0x0012B3AD
		public static Cursor SizeAll
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.SizeAll);
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x0012CDB5 File Offset: 0x0012B3B5
		public static Cursor SizeNESW
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.SizeNESW);
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x0012CDBD File Offset: 0x0012B3BD
		public static Cursor SizeNS
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.SizeNS);
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x0012CDC6 File Offset: 0x0012B3C6
		public static Cursor SizeNWSE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.SizeNWSE);
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x0012CDCF File Offset: 0x0012B3CF
		public static Cursor SizeWE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.SizeWE);
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x0012CDD8 File Offset: 0x0012B3D8
		public static Cursor UpArrow
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.UpArrow);
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x0012CDE1 File Offset: 0x0012B3E1
		public static Cursor Wait
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Wait);
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x0012CDEA File Offset: 0x0012B3EA
		public static Cursor Hand
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Hand);
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x0012CDF3 File Offset: 0x0012B3F3
		public static Cursor Pen
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.Pen);
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x0012CDFC File Offset: 0x0012B3FC
		public static Cursor ScrollNS
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollNS);
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x0012CE05 File Offset: 0x0012B405
		public static Cursor ScrollWE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollWE);
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x0012CE0E File Offset: 0x0012B40E
		public static Cursor ScrollAll
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollAll);
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x0012CE17 File Offset: 0x0012B417
		public static Cursor ScrollN
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollN);
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x0012CE20 File Offset: 0x0012B420
		public static Cursor ScrollS
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollS);
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x0012CE29 File Offset: 0x0012B429
		public static Cursor ScrollW
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollW);
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x0012CE32 File Offset: 0x0012B432
		public static Cursor ScrollE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollE);
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x0012CE3B File Offset: 0x0012B43B
		public static Cursor ScrollNW
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollNW);
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x0012CE44 File Offset: 0x0012B444
		public static Cursor ScrollNE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollNE);
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x0012CE4D File Offset: 0x0012B44D
		public static Cursor ScrollSW
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollSW);
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x0012CE56 File Offset: 0x0012B456
		public static Cursor ScrollSE
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ScrollSE);
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x0012CE5F File Offset: 0x0012B45F
		public static Cursor ArrowCD
		{
			get
			{
				return Cursors.EnsureCursor(CursorType.ArrowCD);
			}
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x0012CE68 File Offset: 0x0012B468
		internal static Cursor EnsureCursor(CursorType cursorType)
		{
			if (Cursors._stockCursors[(int)cursorType] == null)
			{
				Cursors._stockCursors[(int)cursorType] = new Cursor(cursorType);
			}
			return Cursors._stockCursors[(int)cursorType];
		}

		// Token: 0x04001F6D RID: 8045
		private static int _cursorTypeCount = 28;

		// Token: 0x04001F6E RID: 8046
		private static Cursor[] _stockCursors = new Cursor[Cursors._cursorTypeCount];
	}
}
