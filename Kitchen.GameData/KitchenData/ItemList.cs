using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace KitchenData
{
	// Token: 0x020000FF RID: 255
	[MessagePackObject(false)]
	[MessagePackFormatter(typeof(ItemList.ItemListFormatter))]
	[Serializable]
	public struct ItemList
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000B622 File Offset: 0x00009822
		[IgnoreMember]
		private int[] Items
		{
			get
			{
				return this.Data.ToArray();
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000B62F File Offset: 0x0000982F
		public int[] AsArray()
		{
			return this.Data.ToArray();
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000B63C File Offset: 0x0000983C
		[IgnoreMember]
		public int Primary
		{
			get
			{
				if (this.Data.Length <= 0)
				{
					return 0;
				}
				return this[0];
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000B655 File Offset: 0x00009855
		[IgnoreMember]
		public int Count
		{
			get
			{
				return this.Data.Length;
			}
		}

		// Token: 0x170000A2 RID: 162
		[IgnoreMember]
		public int this[int index]
		{
			get
			{
				if (this.Data.Length <= index)
				{
					return 0;
				}
				return this.Data[index];
			}
			set
			{
				if (index == this.Data.Length)
				{
					this.Data.Add(in value);
					return;
				}
				this.Data[index] = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000B6AB File Offset: 0x000098AB
		[IgnoreMember]
		public bool IsValid
		{
			get
			{
				return this.Data.Length != 0 && this.Primary != 0;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000B6C5 File Offset: 0x000098C5
		[IgnoreMember]
		public bool IsNonGroup
		{
			get
			{
				return this.Data.Length == 1 && this.Primary != 0;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000B6E0 File Offset: 0x000098E0
		[SerializationConstructor]
		public ItemList(FixedListInt64 data)
		{
			this.Data = data;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000B6EC File Offset: 0x000098EC
		public ItemList(List<int> data)
		{
			this.Data = default(FixedListInt64);
			foreach (int num in data)
			{
				this.Data.Add(in num);
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000B74C File Offset: 0x0000994C
		public ItemList(int a)
		{
			this.Data = default(FixedListInt64);
			this.Data.Add(in a);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000B767 File Offset: 0x00009967
		public ItemList(int a, int b)
		{
			this.Data = default(FixedListInt64);
			this.Data.Add(in a);
			this.Data.Add(in b);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000B78F File Offset: 0x0000998F
		public void Add(int a)
		{
			this.Data.Add(in a);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000B79E File Offset: 0x0000999E
		public void RemoveAt(int index)
		{
			this.Data.RemoveAt(index);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000B7AC File Offset: 0x000099AC
		[Pure]
		public bool IsEquivalent(int id)
		{
			return this.Data.Length == 1 && id == this.Primary;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B7C8 File Offset: 0x000099C8
		[Pure]
		public bool IsEquivalent(ItemList other, bool require_first_match = false)
		{
			if (other.Count != this.Count)
			{
				return false;
			}
			if (require_first_match && other.Primary != this.Primary)
			{
				return false;
			}
			int num = 0;
			foreach (int num2 in this.Data)
			{
				bool flag = false;
				for (int i = 0; i < other.Count; i++)
				{
					if (other[i] == num2)
					{
						num++;
						other[i] = 0;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return num == this.Count;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000B888 File Offset: 0x00009A88
		[Pure]
		public ItemList Without(int exclude_item, int max_exclusions = -1)
		{
			ItemList itemList = default(ItemList);
			int num = 0;
			foreach (int num2 in this.Data)
			{
				if ((max_exclusions < 0 || num < max_exclusions) && num2 == exclude_item)
				{
					num++;
				}
				else
				{
					itemList.Add(num2);
				}
			}
			return itemList;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000B8FC File Offset: 0x00009AFC
		[Pure]
		public bool Contains(int id)
		{
			using (FixedListInt64.Enumerator enumerator = this.Data.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == id)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000B954 File Offset: 0x00009B54
		public static ItemList operator +(ItemList a, ItemList b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			foreach (int num in a)
			{
				fixedListInt.Add(in num);
			}
			foreach (int num2 in b)
			{
				fixedListInt.Add(in num2);
			}
			return new ItemList(fixedListInt);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		public static ItemList operator +(int a, ItemList b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			fixedListInt.Add(in a);
			foreach (int num in b)
			{
				fixedListInt.Add(in num);
			}
			return new ItemList(fixedListInt);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000BA5C File Offset: 0x00009C5C
		public static ItemList operator +(ItemList a, int b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			foreach (int num in a)
			{
				fixedListInt.Add(in num);
			}
			fixedListInt.Add(in b);
			return new ItemList(fixedListInt);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		public ItemList.ItemComponentEnumerator GetEnumerator()
		{
			return new ItemList.ItemComponentEnumerator(this.Data);
		}

		// Token: 0x040004BC RID: 1212
		[Key(0)]
		private FixedListInt64 Data;

		// Token: 0x02000137 RID: 311
		public struct ItemComponentEnumerator : IEnumerator<int>, IEnumerator, IDisposable
		{
			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000337 RID: 823 RVA: 0x0000C493 File Offset: 0x0000A693
			public int Current
			{
				get
				{
					if (this.Size > this.Index)
					{
						return this.Components[this.Index];
					}
					return 0;
				}
			}

			// Token: 0x06000338 RID: 824 RVA: 0x0000C4B6 File Offset: 0x0000A6B6
			public ItemComponentEnumerator(FixedListInt64 data)
			{
				this.Components = data;
				this.Index = -1;
				this.Size = data.Length;
			}

			// Token: 0x06000339 RID: 825 RVA: 0x0000C4D3 File Offset: 0x0000A6D3
			public void Initialise(FixedListInt64 data)
			{
				this.Components = data;
				this.Index = -1;
				this.Size = data.Length;
			}

			// Token: 0x0600033A RID: 826 RVA: 0x0000C4F0 File Offset: 0x0000A6F0
			public bool MoveNext()
			{
				this.Index++;
				return this.Index < this.Size;
			}

			// Token: 0x0600033B RID: 827 RVA: 0x0000C50E File Offset: 0x0000A70E
			public void Reset()
			{
				this.Index = -1;
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x0600033C RID: 828 RVA: 0x0000C517 File Offset: 0x0000A717
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600033D RID: 829 RVA: 0x0000C524 File Offset: 0x0000A724
			public void Dispose()
			{
			}

			// Token: 0x04000527 RID: 1319
			private int Index;

			// Token: 0x04000528 RID: 1320
			private FixedListInt64 Components;

			// Token: 0x04000529 RID: 1321
			private int Size;
		}

		// Token: 0x02000138 RID: 312
		private class ItemListFormatter : IMessagePackFormatter<ItemList>, IMessagePackFormatter
		{
			// Token: 0x0600033E RID: 830 RVA: 0x0000C528 File Offset: 0x0000A728
			public void Serialize(ref MessagePackWriter writer, ItemList value, MessagePackSerializerOptions options)
			{
				int[] array = new int[value.Count];
				for (int i = 0; i < value.Count; i++)
				{
					array[i] = value[i];
				}
				options.Resolver.GetFormatterWithVerify<int[]>().Serialize(ref writer, array, options);
			}

			// Token: 0x0600033F RID: 831 RVA: 0x0000C574 File Offset: 0x0000A774
			public ItemList Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
			{
				int[] array = options.Resolver.GetFormatterWithVerify<int[]>().Deserialize(ref reader, options);
				ItemList itemList = default(ItemList);
				foreach (int num in array)
				{
					itemList.Add(num);
				}
				return itemList;
			}
		}
	}
}
