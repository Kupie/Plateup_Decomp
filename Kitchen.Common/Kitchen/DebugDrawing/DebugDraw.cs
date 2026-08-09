using System;
using Shapes;
using UnityEngine;

namespace Kitchen.DebugDrawing
{
	// Token: 0x020005CC RID: 1484
	public static class DebugDraw
	{
		// Token: 0x060011B6 RID: 4534 RVA: 0x00049445 File Offset: 0x00047645
		public static Line AddLineComponent(GameObject obj, Vector3 start, Vector3 end, Color color)
		{
			Line line = obj.AddComponent<Line>();
			line.Start = start;
			line.End = end;
			line.Color = color;
			return line;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00049462 File Offset: 0x00047662
		public static Line DrawLine(this Transform parent, Vector3 start, Vector3 end, Color color)
		{
			return DebugDraw.AddLineComponent(parent.AddChild(), start, end, color);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00049474 File Offset: 0x00047674
		public static GameObject DrawBounds(this Transform parent, Bounds bounds, Color color)
		{
			GameObject gameObject = parent.AddChild();
			Vector3 vector = bounds.max - bounds.min;
			Vector3 vector2 = new Vector3(vector.x, 0f, 0f);
			Vector3 vector3 = new Vector3(0f, vector.y, 0f);
			parent.DrawLine(bounds.min, bounds.min + vector2, color);
			parent.DrawLine(bounds.min, bounds.min + vector3, color);
			parent.DrawLine(bounds.max - vector2, bounds.max, color);
			parent.DrawLine(bounds.max - vector3, bounds.max, color);
			return gameObject;
		}
	}
}
