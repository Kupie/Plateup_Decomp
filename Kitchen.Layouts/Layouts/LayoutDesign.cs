using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen.Layouts
{
	// Token: 0x0200000F RID: 15
	[CreateAssetMenu(fileName = "LayoutDesign", menuName = "Kitchen/Layout Design", order = 1)]
	public class LayoutDesign : SerializedScriptableObject
	{
		// Token: 0x06000055 RID: 85 RVA: 0x000032E4 File Offset: 0x000014E4
		private ValueTuple<bool, int> GetPaint()
		{
			for (int i = 0; i < this.RoomSet.Count; i++)
			{
				LayoutDesign.ColorRoom colorRoom = this.RoomSet[i];
				if (colorRoom.RequestPaint)
				{
					this.PaintColour = i;
					this.PaintFeatures = false;
					colorRoom.RequestPaint = false;
				}
			}
			for (int j = 0; j < this.FeatureSet.Count; j++)
			{
				LayoutDesign.ColorFeature colorFeature = this.FeatureSet[j];
				if (colorFeature.RequestPaint)
				{
					this.PaintColour = j;
					this.PaintFeatures = true;
					colorFeature.RequestPaint = false;
				}
			}
			return new ValueTuple<bool, int>(this.PaintFeatures, this.PaintColour);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003382 File Offset: 0x00001582
		private void Resize(int w, int h)
		{
			if (this.Rooms == null)
			{
				this.Rooms = new LayoutDesign.DesignRoom[w, h];
				return;
			}
			this.Rooms = this.ResizeArray<LayoutDesign.DesignRoom>(this.Rooms, w, h);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000033AE File Offset: 0x000015AE
		private int NextRoom(int value)
		{
			return (this.RoomSet.Count + value + 1) % this.RoomSet.Count;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000033CB File Offset: 0x000015CB
		private LayoutDesign.ColorRoom GetRoom(int index)
		{
			if (index < 0)
			{
				return this.RoomSet[0];
			}
			return this.RoomSet[index];
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000033EA File Offset: 0x000015EA
		private FeatureType GetFeature(int index)
		{
			if (index < 0)
			{
				return FeatureType.Generic;
			}
			return this.FeatureSet[index].Feature;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003404 File Offset: 0x00001604
		private int RoomIndex(Room value)
		{
			for (int i = 0; i < this.RoomSet.Count; i++)
			{
				if (this.RoomSet[i].Room.ID == value.ID)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003448 File Offset: 0x00001648
		protected T[,] ResizeArray<T>(T[,] original, int x, int y)
		{
			T[,] array = new T[x, y];
			int num = Math.Min(original.GetLength(0), array.GetLength(0));
			int num2 = Math.Min(original.GetLength(1), array.GetLength(1));
			for (int i = 0; i < num2; i++)
			{
				Array.Copy(original, i * original.GetLength(0), array, i * array.GetLength(0), num);
			}
			return array;
		}

		// Token: 0x04000031 RID: 49
		public List<LayoutDesign.ColorRoom> RoomSet = new List<LayoutDesign.ColorRoom>();

		// Token: 0x04000032 RID: 50
		public List<LayoutDesign.ColorFeature> FeatureSet = new List<LayoutDesign.ColorFeature>();

		// Token: 0x04000033 RID: 51
		public LayoutDesign.DesignRoom[,] Rooms;

		// Token: 0x04000034 RID: 52
		private bool PaintFeatures;

		// Token: 0x04000035 RID: 53
		private int PaintColour;

		// Token: 0x02000049 RID: 73
		public class ColorRoom
		{
			// Token: 0x060000EF RID: 239 RVA: 0x0000612D File Offset: 0x0000432D
			private void SetRequestPaint()
			{
				this.RequestPaint = true;
			}

			// Token: 0x040000A5 RID: 165
			public Room Room;

			// Token: 0x040000A6 RID: 166
			public Color Color;

			// Token: 0x040000A7 RID: 167
			[HideInInspector]
			public bool RequestPaint;
		}

		// Token: 0x0200004A RID: 74
		public class ColorFeature
		{
			// Token: 0x060000F1 RID: 241 RVA: 0x0000613E File Offset: 0x0000433E
			private void SetRequestPaint()
			{
				this.RequestPaint = true;
			}

			// Token: 0x040000A8 RID: 168
			public FeatureType Feature;

			// Token: 0x040000A9 RID: 169
			public Color Color;

			// Token: 0x040000AA RID: 170
			[HideInInspector]
			public bool RequestPaint;
		}

		// Token: 0x0200004B RID: 75
		public class DesignRoom
		{
			// Token: 0x040000AB RID: 171
			public int Room;

			// Token: 0x040000AC RID: 172
			public bool HasBottomFeature;

			// Token: 0x040000AD RID: 173
			public bool HasRightFeature;

			// Token: 0x040000AE RID: 174
			public int BottomFeature;

			// Token: 0x040000AF RID: 175
			public int RightFeature;
		}
	}
}
