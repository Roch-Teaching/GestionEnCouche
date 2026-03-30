CREATE PROCEDURE [dbo].[ModifierPersonne]
	@ID int,
	@NOM VARCHAR(50),
	@PRENOM VARCHAR(50)

AS
BEGIN
    -- Vérifie si le nom est fourni
    IF (@ID IS NULL OR @NOM IS NULL OR @PRENOM IS NULL)
    BEGIN
        RAISERROR('Identifiant, Nom et prénom requis', 16, 1);
        RETURN;
    END

    -- Insertion de la nouvelle personne dans la table
    UPDATE Personne SET NOM=@NOM,PRENOM=@PRENOM WHERE ID=@ID


    RETURN 0;
END;