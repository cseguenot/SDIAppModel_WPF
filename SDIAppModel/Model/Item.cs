using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.Model
{
	internal class Item : ValidatableBase, IIdentifiable<int>
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Le libellé est obligatoire")]
		public string? Label { get; set; }

		[Required(ErrorMessage = "Le prix est obligatoire")]
		public decimal Price { get; set; }

		public Item GetCopy()
		{
			return (Item)MemberwiseClone();
		}
	}
}
