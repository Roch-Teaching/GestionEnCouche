CREATE PROCEDURE [dbo].[SelectionnerUnePersonne]
	@ID int

AS
BEGIN
    -- Vérifie si l'ID est fourni
    IF (@ID IS NULL)
    BEGIN
        RAISERROR('Identifiant requis', 16, 1);
        RETURN;
    END

    -- Lecture de la personne dans la table
    SELECT ID,NOM,PRENOM FROM Personne WHERE ID=@ID


    RETURN 0;
END;