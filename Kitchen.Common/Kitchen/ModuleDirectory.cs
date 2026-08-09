using System;
using System.Collections.Generic;
using Kitchen.Modules;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000DC RID: 220
	[CreateAssetMenu(fileName = "ModuleDirectory", menuName = "Kitchen/Module Directory", order = 1)]
	public class ModuleDirectory : KitchenObject
	{
		// Token: 0x06000239 RID: 569 RVA: 0x00009DB4 File Offset: 0x00007FB4
		public T GetPrefab<T>() where T : Element
		{
			Element element;
			if (this.DefaultModule.TryGetValue(typeof(T), out element))
			{
				return (T)((object)element);
			}
			return default(T);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00009DEA File Offset: 0x00007FEA
		public TMP_FontAsset Get(Font f)
		{
			return this.Fonts[f];
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00009DF8 File Offset: 0x00007FF8
		public static T Add<T>(Transform container, Vector2 position = default(Vector2)) where T : Element
		{
			T prefab = ModuleDirectory.Main.GetPrefab<T>();
			Element element;
			if (prefab == null)
			{
				element = new GameObject(typeof(T).Name)
				{
					transform = 
					{
						parent = container
					}
				}.AddComponent<T>();
			}
			else
			{
				element = global::UnityEngine.Object.Instantiate<T>(prefab, container, true);
			}
			Transform transform = element.transform;
			transform.Reset();
			transform.localPosition = position;
			element.Initialise();
			return (T)((object)element);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00009E80 File Offset: 0x00008080
		private void AddModules(List<GameObject> prefabs)
		{
			foreach (GameObject gameObject in prefabs)
			{
				Component componentInChildren = gameObject.GetComponentInChildren(typeof(Element), true);
				if (componentInChildren != null)
				{
					Element element = componentInChildren as Element;
					if (element != null)
					{
						this.DefaultModule[element.GetType()] = element;
					}
				}
			}
		}

		// Token: 0x0400020A RID: 522
		public static ModuleDirectory Main;

		// Token: 0x0400020B RID: 523
		[SerializeField]
		private Dictionary<Type, Element> DefaultModule = new Dictionary<Type, Element>();

		// Token: 0x0400020C RID: 524
		[SerializeField]
		private Dictionary<Font, TMP_FontAsset> Fonts = new Dictionary<Font, TMP_FontAsset>();
	}
}
