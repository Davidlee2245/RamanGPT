using System;
using System.Collections.Generic;
using System.Linq;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000186 RID: 390
	public sealed class MetadataOptions
	{
		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0003909C File Offset: 0x0003729C
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x000390C1 File Offset: 0x000372C1
		public MetadataHeaderOptions MetadataHeaderOptions
		{
			get
			{
				MetadataHeaderOptions result;
				if ((result = this.metadataHeaderOptions) == null)
				{
					result = (this.metadataHeaderOptions = new MetadataHeaderOptions());
				}
				return result;
			}
			set
			{
				this.metadataHeaderOptions = value;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x000390CC File Offset: 0x000372CC
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x000390F1 File Offset: 0x000372F1
		public MetadataHeaderOptions DebugMetadataHeaderOptions
		{
			get
			{
				MetadataHeaderOptions result;
				if ((result = this.debugMetadataHeaderOptions) == null)
				{
					result = (this.debugMetadataHeaderOptions = MetadataHeaderOptions.CreatePortablePdbV1_0());
				}
				return result;
			}
			set
			{
				this.debugMetadataHeaderOptions = value;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x000390FC File Offset: 0x000372FC
		// (set) Token: 0x0600149F RID: 5279 RVA: 0x00039121 File Offset: 0x00037321
		public TablesHeapOptions TablesHeapOptions
		{
			get
			{
				TablesHeapOptions result;
				if ((result = this.tablesHeapOptions) == null)
				{
					result = (this.tablesHeapOptions = new TablesHeapOptions());
				}
				return result;
			}
			set
			{
				this.tablesHeapOptions = value;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0003912C File Offset: 0x0003732C
		// (set) Token: 0x060014A1 RID: 5281 RVA: 0x00039151 File Offset: 0x00037351
		public TablesHeapOptions DebugTablesHeapOptions
		{
			get
			{
				TablesHeapOptions result;
				if ((result = this.tablesHeapOptions) == null)
				{
					result = (this.tablesHeapOptions = TablesHeapOptions.CreatePortablePdbV1_0());
				}
				return result;
			}
			set
			{
				this.tablesHeapOptions = value;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x0003915C File Offset: 0x0003735C
		public List<IHeap> CustomHeaps
		{
			get
			{
				List<IHeap> result;
				if ((result = this.customHeaps) == null)
				{
					result = (this.customHeaps = new List<IHeap>());
				}
				return result;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060014A3 RID: 5283 RVA: 0x00039184 File Offset: 0x00037384
		// (remove) Token: 0x060014A4 RID: 5284 RVA: 0x000391BC File Offset: 0x000373BC
		public event EventHandler2<MetadataHeapsAddedEventArgs> MetadataHeapsAdded;

		// Token: 0x060014A5 RID: 5285 RVA: 0x000391F1 File Offset: 0x000373F1
		internal void RaiseMetadataHeapsAdded(MetadataHeapsAddedEventArgs e)
		{
			EventHandler2<MetadataHeapsAddedEventArgs> metadataHeapsAdded = this.MetadataHeapsAdded;
			if (metadataHeapsAdded == null)
			{
				return;
			}
			metadataHeapsAdded(e.Metadata, e);
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0003920C File Offset: 0x0003740C
		public void PreserveHeapOrder(ModuleDef module, bool addCustomHeaps)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			ModuleDefMD moduleDefMD = module as ModuleDefMD;
			if (moduleDefMD != null)
			{
				if (addCustomHeaps)
				{
					IEnumerable<DataReaderHeap> source = from a in moduleDefMD.Metadata.AllStreams
					where a.GetType() == typeof(CustomDotNetStream)
					select new DataReaderHeap(a);
					this.CustomHeaps.AddRange(source.OfType<IHeap>());
				}
				Dictionary<DotNetStream, int> streamToOrder = new Dictionary<DotNetStream, int>(moduleDefMD.Metadata.AllStreams.Count);
				int i = 0;
				int num = 0;
				while (i < moduleDefMD.Metadata.AllStreams.Count)
				{
					DotNetStream dotNetStream = moduleDefMD.Metadata.AllStreams[i];
					if (dotNetStream.StartOffset != (FileOffset)0U)
					{
						streamToOrder.Add(dotNetStream, num++);
					}
					i++;
				}
				Dictionary<string, int> nameToOrder = new Dictionary<string, int>(moduleDefMD.Metadata.AllStreams.Count, StringComparer.Ordinal);
				int j = 0;
				int num2 = 0;
				while (j < moduleDefMD.Metadata.AllStreams.Count)
				{
					DotNetStream dotNetStream2 = moduleDefMD.Metadata.AllStreams[j];
					if (dotNetStream2.StartOffset != (FileOffset)0U)
					{
						bool flag = dotNetStream2 is BlobStream || dotNetStream2 is GuidStream || dotNetStream2 is PdbStream || dotNetStream2 is StringsStream || dotNetStream2 is TablesStream || dotNetStream2 is USStream;
						if (!nameToOrder.ContainsKey(dotNetStream2.Name) || flag)
						{
							nameToOrder[dotNetStream2.Name] = num2;
						}
						num2++;
					}
					j++;
				}
				Comparison<IHeap> <>9__3;
				this.MetadataHeapsAdded += delegate(object s, MetadataHeapsAddedEventArgs e)
				{
					List<IHeap> heaps = e.Heaps;
					Comparison<IHeap> comparison;
					if ((comparison = <>9__3) == null)
					{
						comparison = (<>9__3 = delegate(IHeap a, IHeap b)
						{
							int order = MetadataOptions.GetOrder(streamToOrder, nameToOrder, a);
							int order2 = MetadataOptions.GetOrder(streamToOrder, nameToOrder, b);
							int num3 = order - order2;
							if (num3 != 0)
							{
								return num3;
							}
							return StringComparer.Ordinal.Compare(a.Name, b.Name);
						});
					}
					heaps.Sort(comparison);
				};
			}
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x000393F4 File Offset: 0x000375F4
		private static int GetOrder(Dictionary<DotNetStream, int> streamToOrder, Dictionary<string, int> nameToOrder, IHeap heap)
		{
			DataReaderHeap dataReaderHeap = heap as DataReaderHeap;
			int result;
			if (dataReaderHeap != null)
			{
				DotNetStream optionalOriginalStream = dataReaderHeap.OptionalOriginalStream;
				if (optionalOriginalStream != null && streamToOrder.TryGetValue(optionalOriginalStream, out result))
				{
					return result;
				}
			}
			if (nameToOrder.TryGetValue(heap.Name, out result))
			{
				return result;
			}
			return int.MaxValue;
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x00039439 File Offset: 0x00037639
		public MetadataOptions()
		{
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00039441 File Offset: 0x00037641
		public MetadataOptions(MetadataFlags flags)
		{
			this.Flags = flags;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00039450 File Offset: 0x00037650
		public MetadataOptions(MetadataHeaderOptions mdhOptions)
		{
			this.metadataHeaderOptions = mdhOptions;
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0003945F File Offset: 0x0003765F
		public MetadataOptions(MetadataHeaderOptions mdhOptions, MetadataFlags flags)
		{
			this.Flags = flags;
			this.metadataHeaderOptions = mdhOptions;
		}

		// Token: 0x0400067D RID: 1661
		private MetadataHeaderOptions metadataHeaderOptions;

		// Token: 0x0400067E RID: 1662
		private MetadataHeaderOptions debugMetadataHeaderOptions;

		// Token: 0x0400067F RID: 1663
		private TablesHeapOptions tablesHeapOptions;

		// Token: 0x04000680 RID: 1664
		private List<IHeap> customHeaps;

		// Token: 0x04000681 RID: 1665
		public MetadataFlags Flags;
	}
}
