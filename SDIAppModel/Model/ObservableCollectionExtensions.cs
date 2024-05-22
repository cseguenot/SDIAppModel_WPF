using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.Model
{
	public static class ObservableCollectionExtensions
	{
		/// <summary>
		/// Met à jour l'item existant de même Id que celui de l'item passé en paramètre,
		/// ou bien ajoute ce dernier à la collection.
		/// </summary>
		/// <typeparam name="TItem">Type des items de la collection</typeparam>
		/// <typeparam name="TKey">Type de l'Id des items</typeparam>
		/// <param name="coll">la collection</param>
		/// <param name="newItem">L'item à mettre à jour ou à ajouter</param>
		public static void UpdateOrAddItem<TItem, TKey>(this ObservableCollection<TItem> coll, TItem newItem)
			where TItem : IIdentifiable<TKey>
		{
			// Si un article de même Id existe déjà dans la liste, on le met à jour
			bool updated = false;
			for (int i = 0; i < coll.Count; i++)
			{
				if (coll[i].Id.Equals(newItem.Id))
				{
					coll[i] = newItem;
					updated = true;
					break;
				}
			}
			// Si aucun item n'a été mis à jour, on ajoute l'item à la collection
			if (!updated) coll.Add(newItem);
		}
	}
}
