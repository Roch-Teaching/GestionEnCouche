using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEnCouche
{
    public class C_Personne
    {
        #region membres
        private int _ID;
        private string _prenom;
        private string _nom;
        private DateTime? _naissance;
        #endregion

        #region constructeurs

        public C_Personne()
        {}
        public C_Personne(string nom_, string prenom_,DateTime naissance_)
        {
            prenom = prenom_;
            nom = nom_;
            naissance = naissance_;
        }

        public C_Personne(int ID_, string nom_,string prenom_, DateTime naissance_)
        {
            ID = ID_;
            prenom = prenom_;
            nom = nom_;
            naissance = naissance_;
        }
        #endregion

        #region accesseurs
        public int ID 
        { 
            get { return _ID; } 
            set { _ID = value; } 
        }

        public string prenom 
        {  
            get { return _prenom; } 
            set { _prenom = value; }
        }

        public string nom
        { 
            get { return _nom; }
            set { _nom = value; }
        }

        public DateTime? naissance
        { 
            get { return _naissance; }
            set { _naissance = value; }
        }

        #endregion



    }
}
