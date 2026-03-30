using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEnCouche
{
    public class G_Personne
    {
        private readonly A_Personne _dal;

        public G_Personne(string chConn)
        {
            _dal = new A_Personne(chConn);
        }

        public int AjouterPersonne(string nom, string prenom, DateTime naissance)
        {
            if (string.IsNullOrWhiteSpace(nom))
                throw new Exception("Nom obligatoire");

            if (string.IsNullOrWhiteSpace(prenom))
                throw new Exception("Prénom obligatoire");

            if (naissance > DateTime.Now)
                throw new Exception("Date de naissance invalide");

            return _dal.AjouterPersonne(nom, prenom, naissance);
        }

        public int ModifierPersonne(int id, string nom, string prenom, DateTime naissance)
        {
            if (id <= 0)
                throw new Exception("ID invalide");

            return _dal.ModifierPersonne(id, nom, prenom, naissance);
        }

        public int SupprimerPersonne(int id)
        {
            if (id <= 0)
                throw new Exception("ID invalide");

            return _dal.SupprimerPersonne(id);
        }

        public List<C_Personne> LirePersonnes()
        {
            return _dal.SelectionnerToutesPersonne();
        }

        public C_Personne LirePersonne_ID(int id)
        {
            if (id <= 0)
                throw new Exception("ID invalide");

            return _dal.SelectionnerUnePersonne(id);
        }
    }
}
