-- UPDATE SCHEMA V2
-- Adds Customer role, new procedures, and more halls.

-- 1. Update Users Table Constraint to allow 'Customer'
DO $$ BEGIN
    ALTER TABLE Users DROP CONSTRAINT IF EXISTS users_role_check;
    ALTER TABLE Users ADD CONSTRAINT users_role_check CHECK (Role IN ('Admin', 'Staff', 'Customer'));
EXCEPTION
    WHEN undefined_object THEN
        -- If constraint name is different, try to just add the new one or ignore if already compatible
        NULL;
END $$;

-- 2. Add More Halls (Up to 10)
INSERT INTO Halls (HallName, Capacity) VALUES 
('Hall C', 40), ('Hall D', 40), ('Hall E', 60), ('Hall F', 60),
('Hall G', 80), ('Hall H', 80), ('Hall I', 100), ('Hall J', 120)
ON CONFLICT DO NOTHING; -- Assuming HallID is serial, but we rely on name uniqueness conceptually or just append

-- 3. sp_RegisterUser
CREATE OR REPLACE PROCEDURE sp_RegisterUser(p_Username VARCHAR, p_Password VARCHAR, p_FullName VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Users (Username, Password, Role, FullName) 
    VALUES (p_Username, p_Password, 'Customer', p_FullName);
END;
$$;

-- 4. sp_UpdateUser (For Admin)
CREATE OR REPLACE PROCEDURE sp_UpdateUser(p_UserID INT, p_Username VARCHAR, p_Password VARCHAR, p_Role VARCHAR, p_FullName VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE Users 
    SET Username = p_Username,
        Password = p_Password,
        Role = p_Role,
        FullName = p_FullName
    WHERE UserID = p_UserID;
END;
$$;

-- 5. sp_DeleteUser (For Admin)
CREATE OR REPLACE PROCEDURE sp_DeleteUser(p_UserID INT)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM Users WHERE UserID = p_UserID;
END;
$$;

-- 6. sp_CancelTicket (Refund)
CREATE OR REPLACE PROCEDURE sp_CancelTicket(p_TicketID INT)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM Tickets WHERE TicketID = p_TicketID;
END;
$$;

-- 7. sp_UpdateSession
CREATE OR REPLACE PROCEDURE sp_UpdateSession(p_SessionID INT, p_SessionTime TIMESTAMP, p_HallID INT, p_Price DECIMAL)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE Sessions
    SET SessionTime = p_SessionTime,
        HallID = p_HallID,
        Price = p_Price
    WHERE SessionID = p_SessionID;
END;
$$;
