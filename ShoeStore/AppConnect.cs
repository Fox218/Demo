using ShoeStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore
{
    internal class AppConnect
    {
        public static ShoeStoreEntities entities = new ShoeStoreEntities();
        public static User_ CurrentUser { get; set; }
    }
}
