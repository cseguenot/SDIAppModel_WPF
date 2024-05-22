using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.Model
{
	public interface IIdentifiable<T>
	{
		T Id { get; }
	}
}
