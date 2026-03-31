CREATE PROCEDURE [dbo].[SelectionnerToutesPersonne]

AS
BEGIN

    -- Lecture des personnes dans la table
    SELECT ID,NOM,PRENOM,DATENAISSANCE FROM Personne


    RETURN 0;
END;