using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AppEscuteiros
{
    public abstract class BaseClass
    {
        public int Id { get; set; }

        protected static int GetNextId<T>(List<T> lista) where T : BaseClass
        {
            if (lista == null || lista.Count == 0) return 1;
            return lista.Max(x => x.Id) + 1;
        }
    }
}
