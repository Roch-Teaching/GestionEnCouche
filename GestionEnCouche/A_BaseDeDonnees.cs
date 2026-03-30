using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEnCouche
{
    public class A_BaseDeDonnee
    {
        protected SqlCommand _Commande;
        protected string _chaineConnexion;

        public A_BaseDeDonnee(string chConn)
        {
            _chaineConnexion = chConn;
        }
    }
}
