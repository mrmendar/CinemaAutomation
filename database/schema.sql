-- Database Schema for Cinema Ticket Automation
-- PostgreSQL

-- 1. Users Table
CREATE TABLE Users (
    UserID SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(50) NOT NULL, -- In a real app, hash this!
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Staff')),
    FullName VARCHAR(100)
);

-- 2. Movies Table
CREATE TABLE Movies (
    MovieID SERIAL PRIMARY KEY,
    Title VARCHAR(100) NOT NULL,
    Genre VARCHAR(50),
    DurationMinutes INT NOT NULL,
    Description TEXT,
    ImagePath VARCHAR(255)
);

-- 3. Halls Table
CREATE TABLE Halls (
    HallID SERIAL PRIMARY KEY,
    HallName VARCHAR(50) NOT NULL,
    Capacity INT NOT NULL
);

-- 4. Sessions Table
CREATE TABLE Sessions (
    SessionID SERIAL PRIMARY KEY,
    MovieID INT REFERENCES Movies(MovieID),
    HallID INT REFERENCES Halls(HallID),
    SessionTime TIMESTAMP NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    CONSTRAINT fk_movie FOREIGN KEY (MovieID) REFERENCES Movies(MovieID) ON DELETE CASCADE,
    CONSTRAINT fk_hall FOREIGN KEY (HallID) REFERENCES Halls(HallID) ON DELETE CASCADE
);

-- 5. Tickets Table
CREATE TABLE Tickets (
    TicketID SERIAL PRIMARY KEY,
    SessionID INT REFERENCES Sessions(SessionID),
    SeatNumber VARCHAR(10) NOT NULL,
    SoldByUserID INT REFERENCES Users(UserID),
    SaleDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CustomerName VARCHAR(100),
    UNIQUE(SessionID, SeatNumber) -- Prevent double booking constraint
);

-- Seed Data
INSERT INTO Users (Username, Password, Role, FullName) VALUES 
('admin', 'admin123', 'Admin', 'System Administrator'),
('staff', 'staff123', 'Staff', 'Ticket Seller');

INSERT INTO Halls (HallName, Capacity) VALUES 
('Hall A', 50),
('Hall B', 30);

-- STORED PROCEDURES (Functions in PostgreSQL)

-- sp_UserLogin
CREATE OR REPLACE FUNCTION sp_UserLogin(p_username VARCHAR, p_password VARCHAR)
RETURNS TABLE(UserID INT, Role VARCHAR) AS $$
BEGIN
    RETURN QUERY SELECT u.UserID, u.Role FROM Users u WHERE u.Username = p_username AND u.Password = p_password;
END;
$$ LANGUAGE plpgsql;

-- sp_AddMovie
CREATE OR REPLACE PROCEDURE sp_AddMovie(p_Title VARCHAR, p_Genre VARCHAR, p_Duration INT, p_Description TEXT, p_ImagePath VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Movies (Title, Genre, DurationMinutes, Description, ImagePath) VALUES (p_Title, p_Genre, p_Duration, p_Description, p_ImagePath);
END;
$$;

-- sp_UpdateMovie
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

-- sp_CreateSession
CREATE OR REPLACE PROCEDURE sp_CreateSession(p_MovieID INT, p_HallID INT, p_SessionTime TIMESTAMP, p_Price DECIMAL)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Sessions (MovieID, HallID, SessionTime, Price) VALUES (p_MovieID, p_HallID, p_SessionTime, p_Price);
END;
$$;

-- sp_SellTicket
CREATE OR REPLACE PROCEDURE sp_SellTicket(p_SessionID INT, p_SeatNumber VARCHAR, p_SoldBy INT, p_CustomerName VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Tickets (SessionID, SeatNumber, SoldByUserID, CustomerName) 
    VALUES (p_SessionID, p_SeatNumber, p_SoldBy, p_CustomerName);
END;
$$;

-- TRIGGERS

-- Trigger to prevent double booking (Redundant with UNIQUE constraint, but requested by user)
CREATE OR REPLACE FUNCTION check_seat_availability()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM Tickets WHERE SessionID = NEW.SessionID AND SeatNumber = NEW.SeatNumber) THEN
        RAISE EXCEPTION 'Seat % is already sold for this session.', NEW.SeatNumber;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Note: The UNIQUE constraint on the table already handles this, but we can add a Before Insert trigger to be explicit.
-- However, since UNIQUE constraint is stronger and faster, we usually rely on that. 
-- To satisfy the "Trigger" requirement strictly, we can add a trigger that logs sales or checks something else.
-- Let's stick to the seat check for demonstration, even if redundant.

CREATE TRIGGER trg_PreventDoubleBooking
BEFORE INSERT ON Tickets
FOR EACH ROW
EXECUTE FUNCTION check_seat_availability();
