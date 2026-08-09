using System;
using System.Collections;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000FA RID: 250
	[MessagePackObject(false)]
	[MessagePackFormatter(typeof(DataObjectList.CardListFormatter))]
	[Serializable]
	public struct DataObjectList
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000AF98 File Offset: 0x00009198
		[IgnoreMember]
		private int[] Items
		{
			get
			{
				return this.Data.ToArray();
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000AFA5 File Offset: 0x000091A5
		[IgnoreMember]
		public int Count
		{
			get
			{
				return this.Data.Length;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000AFB2 File Offset: 0x000091B2
		[IgnoreMember]
		public static DataObjectList Empty { get; }

		// Token: 0x1700009E RID: 158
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
				if (index >= 127)
				{
					Debug.LogError("Tried to add something out of range on a DataObjectList!");
					return;
				}
				if (index == this.Data.Length)
				{
					this.Data.Add(in value);
					return;
				}
				this.Data[index] = value;
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000B012 File Offset: 0x00009212
		public bool Contains(int value)
		{
			return this.Data.Contains(value);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000B020 File Offset: 0x00009220
		[SerializationConstructor]
		public DataObjectList(FixedListInt64 data)
		{
			this.Data = in data;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000B030 File Offset: 0x00009230
		public DataObjectList(int a)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			this.Data = in fixedListInt;
			this.Data.Add(in a);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000B060 File Offset: 0x00009260
		public DataObjectList(int a, int b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			this.Data = in fixedListInt;
			this.Data.Add(in a);
			this.Data.Add(in b);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000B09C File Offset: 0x0000929C
		public static DataObjectList FromList<T>(List<T> list, Func<T, int> map)
		{
			DataObjectList dataObjectList = default(DataObjectList);
			foreach (T t in list)
			{
				dataObjectList.Add(map(t));
			}
			return dataObjectList;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000B0FC File Offset: 0x000092FC
		public void Add(int a)
		{
			if (this.Data.Length >= 127)
			{
				Debug.LogError("Tried to add something to a full DataObjectList!");
				return;
			}
			this.Data.Add(in a);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000B125 File Offset: 0x00009325
		public void AddIfUnique(int a)
		{
			if (this.Contains(a))
			{
				return;
			}
			this.Add(a);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000B138 File Offset: 0x00009338
		public DataObjectList Deduplicate()
		{
			DataObjectList dataObjectList = default(DataObjectList);
			foreach (int num in this.Data)
			{
				dataObjectList.AddIfUnique(num);
			}
			return dataObjectList;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000B198 File Offset: 0x00009398
		public void Remove(int value)
		{
			for (int i = this.Data.Length - 1; i >= 0; i--)
			{
				if (this.Data[i] == value)
				{
					this.Data.RemoveAt(i);
				}
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000B1D8 File Offset: 0x000093D8
		public void RemoveAt(int index)
		{
			this.Data.RemoveAt(index);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000B1E8 File Offset: 0x000093E8
		public bool IsEquivalent(DataObjectList other)
		{
			if (other.Count != this.Count)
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
						other[i] = -1;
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

		// Token: 0x060002A2 RID: 674 RVA: 0x0000B294 File Offset: 0x00009494
		public bool IsIdentical(DataObjectList other)
		{
			if (other.Count != this.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Data.Length; i++)
			{
				if (this.Data[i] != other.Data[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000B2E8 File Offset: 0x000094E8
		public static DataObjectList operator +(DataObjectList a, DataObjectList b)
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
			return new DataObjectList(fixedListInt);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000B388 File Offset: 0x00009588
		public static DataObjectList operator +(int a, DataObjectList b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			fixedListInt.Add(in a);
			foreach (int num in b)
			{
				fixedListInt.Add(in num);
			}
			return new DataObjectList(fixedListInt);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000B3F0 File Offset: 0x000095F0
		public static DataObjectList operator +(DataObjectList a, int b)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			foreach (int num in a)
			{
				fixedListInt.Add(in num);
			}
			fixedListInt.Add(in b);
			return new DataObjectList(fixedListInt);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000B458 File Offset: 0x00009658
		public DataObjectList.ItemComponentEnumerator GetEnumerator()
		{
			return new DataObjectList.ItemComponentEnumerator(this.Data);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000B465 File Offset: 0x00009665
		public override int GetHashCode()
		{
			return this.Data.GetHashCode();
		}

		// Token: 0x040004B9 RID: 1209
		[Key(0)]
		private FixedListInt512 Data;

		// Token: 0x02000134 RID: 308
		public struct ItemComponentEnumerator : IEnumerator<int>, IEnumerator, IDisposable
		{
			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x0600032A RID: 810 RVA: 0x0000C341 File Offset: 0x0000A541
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

			// Token: 0x0600032B RID: 811 RVA: 0x0000C364 File Offset: 0x0000A564
			public ItemComponentEnumerator(FixedListInt512 data)
			{
				this.Components = data;
				this.Index = -1;
				this.Size = data.Length;
			}

			// Token: 0x0600032C RID: 812 RVA: 0x0000C381 File Offset: 0x0000A581
			public void Initialise(FixedListInt512 data)
			{
				this.Components = data;
				this.Index = -1;
				this.Size = data.Length;
			}

			// Token: 0x0600032D RID: 813 RVA: 0x0000C39E File Offset: 0x0000A59E
			public bool MoveNext()
			{
				this.Index++;
				return this.Index < this.Size;
			}

			// Token: 0x0600032E RID: 814 RVA: 0x0000C3BC File Offset: 0x0000A5BC
			public void Reset()
			{
				this.Index = -1;
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x0600032F RID: 815 RVA: 0x0000C3C5 File Offset: 0x0000A5C5
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000330 RID: 816 RVA: 0x0000C3D2 File Offset: 0x0000A5D2
			public void Dispose()
			{
			}

			// Token: 0x04000522 RID: 1314
			private int Index;

			// Token: 0x04000523 RID: 1315
			private FixedListInt512 Components;

			// Token: 0x04000524 RID: 1316
			private int Size;
		}

		// Token: 0x02000135 RID: 309
		private class CardListFormatter : IMessagePackFormatter<DataObjectList>, IMessagePackFormatter
		{
			// Token: 0x06000331 RID: 817 RVA: 0x0000C3D4 File Offset: 0x0000A5D4
			public void Serialize(ref MessagePackWriter writer, DataObjectList value, MessagePackSerializerOptions options)
			{
				int[] array = new int[value.Count];
				for (int i = 0; i < value.Count; i++)
				{
					array[i] = value[i];
				}
				options.Resolver.GetFormatterWithVerify<int[]>().Serialize(ref writer, array, options);
			}

			// Token: 0x06000332 RID: 818 RVA: 0x0000C420 File Offset: 0x0000A620
			public DataObjectList Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
			{
				int[] array = options.Resolver.GetFormatterWithVerify<int[]>().Deserialize(ref reader, options);
				DataObjectList dataObjectList = default(DataObjectList);
				foreach (int num in array)
				{
					dataObjectList.Add(num);
				}
				return dataObjectList;
			}
		}
	}
}
