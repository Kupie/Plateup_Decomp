using System;
using System.Collections.Generic;
using System.Reflection;
using JetBrains.Annotations;
using Sirenix.Utilities;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000079 RID: 121
	public abstract class GameDataObject : KitchenObject, IEquatable<GameDataObject>
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00007078 File Offset: 0x00005278
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00007080 File Offset: 0x00005280
		private int _ID
		{
			get
			{
				return this.ID;
			}
			set
			{
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007082 File Offset: 0x00005282
		private void GenerateID()
		{
			this.ID = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007099 File Offset: 0x00005299
		private void SetID(int id)
		{
			this.ID = id;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000070A2 File Offset: 0x000052A2
		private void Awake()
		{
			if (this.ID == 0)
			{
				this.GenerateID();
				this.InitialiseDefaults();
			}
		}

		// Token: 0x0600011A RID: 282
		protected abstract void InitialiseDefaults();

		// Token: 0x0600011B RID: 283 RVA: 0x000070B8 File Offset: 0x000052B8
		public virtual void SetupForGame()
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000070BA File Offset: 0x000052BA
		public virtual void SetupFinal()
		{
			this.HandlePostSerialization();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000070C2 File Offset: 0x000052C2
		public virtual bool Localise(Locale locale, StringSubstitutor subs)
		{
			return true;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000070C5 File Offset: 0x000052C5
		public static explicit operator int(GameDataObject gdo)
		{
			return gdo.ID;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000070D0 File Offset: 0x000052D0
		protected virtual void HandlePostSerialization()
		{
			foreach (FieldInfo fieldInfo in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(HashSet<>))
				{
					Type[] genericArguments = fieldInfo.FieldType.GetGenericArguments();
					MethodInfo method = typeof(GameDataObject).GetMethod("Rehash");
					if (method != null)
					{
						method.MakeGenericMethod(genericArguments).Invoke(this, new object[] { fieldInfo.GetValue(this) });
					}
				}
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000716C File Offset: 0x0000536C
		[UsedImplicitly]
		public static void Rehash<T>(HashSet<T> set)
		{
			if (set == null)
			{
				return;
			}
			HashSet<T> hashSet = new HashSet<T>();
			hashSet.AddRange(set);
			set.Clear();
			set.AddRange(hashSet);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007197 File Offset: 0x00005397
		public void UsedOnlyForAOTCodeGeneration()
		{
			GameDataObject.Rehash<Dish.IngredientUnlock>(new HashSet<Dish.IngredientUnlock>());
			throw new InvalidOperationException("This method is used for AOT code generation only. Do not call it at runtime.");
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000071AD File Offset: 0x000053AD
		public bool Equals(GameDataObject other)
		{
			return other != null && (this == other || (base.Equals(other) && this.ID == other.ID));
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000071D3 File Offset: 0x000053D3
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((GameDataObject)obj)));
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007201 File Offset: 0x00005401
		public override int GetHashCode()
		{
			return this.ID;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007209 File Offset: 0x00005409
		public static bool operator ==(GameDataObject left, GameDataObject right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007212 File Offset: 0x00005412
		public static bool operator !=(GameDataObject left, GameDataObject right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x04000278 RID: 632
		[HideInInspector]
		public int ID;
	}
}
