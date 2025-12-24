-- Add ImagePath column to Movies table
ALTER TABLE Movies ADD COLUMN ImagePath VARCHAR(255);

-- Update sp_AddMovie to include ImagePath
CREATE OR REPLACE PROCEDURE sp_AddMovie(
    p_Title VARCHAR, 
    p_Genre VARCHAR, 
    p_Duration INT, 
    p_Description TEXT,
    p_ImagePath VARCHAR
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Movies (Title, Genre, DurationMinutes, Description, ImagePath) 
    VALUES (p_Title, p_Genre, p_Duration, p_Description, p_ImagePath);
END;
$$;
