using System;
using MessagePack;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003A7 RID: 935
	[MessagePackObject(false)]
	public struct CPersistentItemLocation : IComponentData
	{
		// Token: 0x0400097A RID: 2426
		[Key(0)]
		public Vector3 Position;
	}
}
