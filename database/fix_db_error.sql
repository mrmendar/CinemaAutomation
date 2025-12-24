-- FIX SCRIPT
-- Run this in your PostgreSQL database to fix the 'procedure does not exist' error.

-- 1. Add ImagePath column if it doesn't exist
DO $$ 
BEGIN 
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name='movies' AND column_name='imagepath') THEN
        ALTER TABLE Movies ADD COLUMN ImagePath VARCHAR(255);
    END IF;
END $$;

-- 2. Update sp_AddMovie Procedure
CREATE OR REPLACE PROCEDURE sp_AddMovie(p_Title VARCHAR, p_Genre VARCHAR, p_Duration INT, p_Description TEXT, p_ImagePath VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Movies (Title, Genre, DurationMinutes, Description, ImagePath) 
    VALUES (p_Title, p_Genre, p_Duration, p_Description, p_ImagePath);
END;
$$;

-- 3. Update sp_UpdateMovie Procedure
CREATE OR REPLACE PROCEDURE sp_UpdateMovie(p_MovieID INT, p_Title VARCHAR, p_Genre VARCHAR, p_Duration INT, p_Description TEXT, p_ImagePath VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE Movies 
    SET Title = p_Title, 
        Genre = p_Genre, 
        DurationMinutes = p_Duration, 
        Description = p_Description,
        ImagePath = p_ImagePath
    WHERE MovieID = p_MovieID;
END;
$$;
