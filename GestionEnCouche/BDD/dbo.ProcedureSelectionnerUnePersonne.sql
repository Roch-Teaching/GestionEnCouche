CREATE PROCEDURE [dbo].[SelectionnerUnePersonne]
@ID int

AS
BEGIN

    -- Lecture des personnes dans la table
    SELECT ID,NOM,PRENOM,DATENAISSANCE FROM Personne
	WHERE ID=@ID


    RETURN 0;
END;