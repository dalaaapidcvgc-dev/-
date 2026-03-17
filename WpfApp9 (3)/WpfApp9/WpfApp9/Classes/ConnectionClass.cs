using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp9.DBModel;

namespace WpfApp9.Classes
{
    internal class ConnectionClass
    {
        public static StudentEntities connect = new StudentEntities();
    }
}
