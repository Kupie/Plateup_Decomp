using System;
using KitchenData;
using MessagePack;
using Unity.Collections;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000308 RID: 776
	[MessagePackObject(false)]
	[Serializable]
	public struct LayoutDecorMap
	{
		// Token: 0x0600094F RID: 2383 RVA: 0x00029052 File Offset: 0x00027252
		public bool Apply(CChangeDecorEvent evt)
		{
			if (evt.Type == LayoutMaterialType.Wallpaper)
			{
				return this.Wallpaper(evt.RoomID, evt.DecorID);
			}
			return this.Floor(evt.RoomID, evt.DecorID);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00029081 File Offset: 0x00027281
		public int Wallpaper(int room)
		{
			return this.Get(ref this.Wallpapers, this.Index(room));
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00029096 File Offset: 0x00027296
		public int Floor(int room)
		{
			return this.Get(ref this.Floors, this.Index(room));
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000290AB File Offset: 0x000272AB
		public bool Wallpaper(int room, int set)
		{
			return this.SetOrAdd(ref this.Wallpapers, room, set);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000290BB File Offset: 0x000272BB
		public bool Floor(int room, int set)
		{
			return this.SetOrAdd(ref this.Floors, room, set);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000290CC File Offset: 0x000272CC
		public bool SetOrAdd(ref FixedListInt64 list, int room, int value)
		{
			int num = this.Index(room);
			if (num == -1)
			{
				this.Rooms.Add(in room);
				int num2 = 0;
				this.Wallpapers.Add(in num2);
				num2 = 0;
				this.Floors.Add(in num2);
				num = this.Index(room);
			}
			return this.Set(ref list, num, value);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00029124 File Offset: 0x00027324
		public bool IsChangedFrom(LayoutDecorMap other)
		{
			if (other.Rooms.Length != this.Rooms.Length)
			{
				return true;
			}
			foreach (int num in this.Rooms)
			{
				if (this.Wallpaper(num) != other.Wallpaper(num))
				{
					return true;
				}
				if (this.Floor(num) != other.Floor(num))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000291B8 File Offset: 0x000273B8
		private int Get(ref FixedListInt64 list, int index)
		{
			if (index == -1 || index >= list.Length)
			{
				return 0;
			}
			return list[index];
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x000291D0 File Offset: 0x000273D0
		private bool Set(ref FixedListInt64 list, int index, int value)
		{
			if (index == -1 || index >= list.Length)
			{
				return false;
			}
			if (value == list[index])
			{
				return false;
			}
			list[index] = value;
			return true;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x000291F8 File Offset: 0x000273F8
		private int Index(int room)
		{
			for (int i = 0; i < this.Rooms.Length; i++)
			{
				if (this.Rooms[i] == room)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04000826 RID: 2086
		[Key(0)]
		[SerializeField]
		public FixedListInt64 Rooms;

		// Token: 0x04000827 RID: 2087
		[Key(1)]
		[SerializeField]
		public FixedListInt64 Wallpapers;

		// Token: 0x04000828 RID: 2088
		[SerializeField]
		[Key(2)]
		public FixedListInt64 Floors;
	}
}
