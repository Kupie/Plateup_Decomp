using System;
using MessagePack;
using UnityEngine;

namespace Kitchen.Layouts
{
	// Token: 0x02000007 RID: 7
	[MessagePackObject(false)]
	[Serializable]
	public struct Room
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000022E9 File Offset: 0x000004E9
		public Room(int id, RoomType type)
		{
			this.ID = id;
			this.Type = type;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022F9 File Offset: 0x000004F9
		public Room(RoomType type)
		{
			this.ID = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			this.Type = type;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002318 File Offset: 0x00000518
		public static Room New
		{
			get
			{
				return new Room
				{
					ID = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue),
					Type = RoomType.Unassigned
				};
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000234C File Offset: 0x0000054C
		public Room(Room copy)
		{
			this.ID = copy.ID;
			this.Type = copy.Type;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002368 File Offset: 0x00000568
		public static Room Null
		{
			get
			{
				return new Room
				{
					ID = 0,
					Type = RoomType.NoRoom
				};
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000238E File Offset: 0x0000058E
		public static implicit operator RoomType(Room room)
		{
			return room.Type;
		}

		// Token: 0x04000025 RID: 37
		[Key(0)]
		public int ID;

		// Token: 0x04000026 RID: 38
		[Key(1)]
		public RoomType Type;
	}
}
