CREATE PROCEDURE [dbo].[SupprimerPersonne]
    @ID int
AS
BEGIN
    -- Vérifie si le nom est fourni
    IF (@ID IS NULL)
    BEGIN
        RAISERROR('Identifiant requis', 16, 1);
        RETURN;
    END

    -- Suppression de la personne dans la table
    DELETE FROM Personne
    WHERE ID=@ID

    RETURN 0;
END;