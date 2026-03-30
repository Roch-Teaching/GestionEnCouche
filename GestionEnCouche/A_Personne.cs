using GestionEnCouche;
using Microsoft.Data.SqlClient;
using System.Data;

public class A_Personne : A_BaseDeDonnee
{


#region Constructeur
    public A_Personne(string chConn) : base(chConn) { }

#endregion

public int AjouterPersonne(string nom, string prenom, DateTime naissance)
    {
        using SqlConnection conn = new SqlConnection(_chaineConnexion);
        using SqlCommand cmd = new SqlCommand("AjouterPersonne", conn);

        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
        cmd.Parameters.Add("@NOM", System.Data.SqlDbType.VarChar, 50).Value = nom;
        cmd.Parameters.Add("@PRENOM", System.Data.SqlDbType.VarChar, 50).Value = prenom;
        cmd.Parameters.Add("@DATENAISSANCE", System.Data.SqlDbType.Date).Value = naissance;

        conn.Open();
        cmd.ExecuteNonQuery();

        return (int)cmd.Parameters["@ID"].Value;
    }

    public int ModifierPersonne(int id, string nom, string prenom, DateTime naissance)
    {
        using SqlConnection conn = new SqlConnection(_chaineConnexion);
        using SqlCommand cmd = new SqlCommand("ModifierPersonne", conn);
        
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@NOM", System.Data.SqlDbType.VarChar, 50).Value = nom;
        cmd.Parameters.Add("@PRENOM", System.Data.SqlDbType.VarChar, 50).Value = prenom;
        cmd.Parameters.Add("@DATENAISSANCE", System.Data.SqlDbType.Date).Value = naissance;

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int SupprimerPersonne(int id)
    {
        using SqlConnection conn = new SqlConnection(_chaineConnexion);
        using SqlCommand cmd = new SqlCommand("SupprimerPersonne", conn);
        
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public List<C_Personne> SelectionnerToutesPersonne()
    {
        var list = new List<C_Personne>();

        using SqlConnection conn = new SqlConnection(_chaineConnexion);
        using SqlCommand cmd = new SqlCommand("SelectionnerToutesPersonne", conn);
        
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        conn.Open();
        using SqlDataReader dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new C_Personne(
                (int)dr["ID"],
                dr["NOM"].ToString(),
                dr["PRENOM"].ToString(),
                (DateTime)dr["DATENAISSANCE"]
            ));
        }

        return list;
    }

    public C_Personne SelectionnerUnePersonne(int id)
    {
        using SqlConnection conn = new SqlConnection(_chaineConnexion);
        using SqlCommand cmd = new SqlCommand("SelectionnerUnePersonne", conn);

        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;

        conn.Open();
        using SqlDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            return new C_Personne(
                (int)dr["ID"],
                dr["NOM"].ToString(),
                dr["PRENOM"].ToString(),
                (DateTime)dr["DATENAISSANCE"]
            );
        }
        return null;
    }
}