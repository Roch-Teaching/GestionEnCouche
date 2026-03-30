CREATE PROCEDURE [dbo].[AjouterPersonne]
	
	@NOM VARCHAR(50),
	@PRENOM VARCHAR(50),

	@ID INT OUTPUT


AS
BEGIN
    -- Vérifie si le nom est fourni
    IF (@NOM IS NULL OR @PRENOM IS NULL)
    BEGIN
        RAISERROR('Nom et prénom requis', 16, 1);
        RETURN;
    END

    -- Insertion de la nouvelle personne dans la table
    INSERT INTO Personne (NOM, PRENOM)
    VALUES (@NOM, @PRENOM);
    SET @ID = SCOPE_IDENTITY();

    RETURN 0;
END;