-- SkyFlow-Air PostgreSQL Database Setup
-- Run: createdb skyflow_air && psql skyflow_air -f setup.sql

-- Drop if exists (cleanup)
DROP TABLE IF EXISTS AuditLogs, Notifications, Baggage, MaintenanceLogs, StaffAssignments, StaffDetails, Bookings, Passengers, Flights, Aircraft, Airports, Users CASCADE;

-- Create tables (from tables.txt)
CREATE TABLE Users (
    UserId SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    CreatedAt TIMESTAMP DEFAULT NOW()
);

CREATE TABLE Airports (
    AirportId SERIAL PRIMARY KEY,
    AirportCode VARCHAR(10) UNIQUE,
    AirportName VARCHAR(100),
    City VARCHAR(50),
    Country VARCHAR(50)
);

CREATE TABLE Aircraft (
    AircraftId SERIAL PRIMARY KEY,
    AircraftType VARCHAR(50),
    RegistrationNumber VARCHAR(20),
    Manufacturer VARCHAR(50),
    Capacity INT,
    Status VARCHAR(20)
);

CREATE TABLE Flights (
    FlightId SERIAL PRIMARY KEY,
    FlightNumber VARCHAR(10),
    OriginAirportId INT REFERENCES Airports(AirportId),
    DestinationAirportId INT REFERENCES Airports(AirportId),
    DepartureTime TIMESTAMP,
    ArrivalTime TIMESTAMP,
    AircraftId INT REFERENCES Aircraft(AircraftId),
    Capacity INT,
    CurrentOccupancy INT DEFAULT 0,
    Status VARCHAR(20) DEFAULT 'Scheduled',
    GateAgentId INT REFERENCES Users(UserId)
);

CREATE TABLE Passengers (
    PassengerId SERIAL PRIMARY KEY,
    UserId INT REFERENCES Users(UserId),
    PassportNumber VARCHAR(20),
    DateOfBirth DATE,
    Nationality VARCHAR(50),
    ContactNumber VARCHAR(20)
);

CREATE TABLE Bookings (
    BookingId SERIAL PRIMARY KEY,
    FlightId INT REFERENCES Flights(FlightId),
    PassengerId INT REFERENCES Passengers(PassengerId),
    SeatNumber VARCHAR(10),
    BookingStatus VARCHAR(20) DEFAULT 'Booked',
    BookingDate TIMESTAMP DEFAULT NOW(),
    CheckInTime TIMESTAMP,
    BoardingTime TIMESTAMP
);

CREATE TABLE StaffDetails (
    StaffId SERIAL PRIMARY KEY,
    UserId INT REFERENCES Users(UserId),
    YearsOfExperience INT,
    Status VARCHAR(20)
);

CREATE TABLE StaffAssignments (
    AssignmentId SERIAL PRIMARY KEY,
    UserId INT REFERENCES Users(UserId),
    FlightId INT REFERENCES Flights(FlightId),
    AssignedDate TIMESTAMP DEFAULT NOW()
);

CREATE TABLE MaintenanceLogs (
    MaintenanceId SERIAL PRIMARY KEY,
    AircraftId INT REFERENCES Aircraft(AircraftId),
    PerformedAt TIMESTAMP DEFAULT NOW(),
    Details TEXT
);

CREATE TABLE Baggage (
    BaggageId SERIAL PRIMARY KEY,
    BookingId INT REFERENCES Bookings(BookingId),
    Weight DECIMAL,
    Status VARCHAR(20)
);

CREATE TABLE Notifications (
    NotificationId SERIAL PRIMARY KEY,
    UserId INT REFERENCES Users(UserId),
    Message TEXT,
    CreatedAt TIMESTAMP DEFAULT NOW(),
    IsRead BOOLEAN DEFAULT FALSE
);

CREATE TABLE AuditLogs (
    LogId SERIAL PRIMARY KEY,
    UserId INT REFERENCES Users(UserId),
    Action VARCHAR(100),
    Timestamp TIMESTAMP DEFAULT NOW()
);

-- Seed initial data
INSERT INTO Airports (AirportCode, AirportName, City, Country) VALUES
('JNB', 'O.R. Tambo International', 'Johannesburg', 'South Africa'),
('CPT', 'Cape Town International', 'Cape Town', 'South Africa'),
('DUR', 'King Shaka International', 'Durban', 'South Africa');

INSERT INTO Aircraft (AircraftType, RegistrationNumber, Manufacturer, Capacity, Status) VALUES
('Boeing 737', 'ZS-SKY1', 'Boeing', 180, 'Active'),
('Airbus A320', 'ZS-SKY2', 'Airbus', 150, 'Active');

INSERT INTO Users (Username, PasswordHash, Role, Email, FirstName, LastName) VALUES
('admin', '$2a$11$WyyTPHUS0inY.KUtwUutmuoWLk1Pxw.2fwxjB1KGPFYfrOfdB65M', 'Admin', 'admin@skyflow.com', 'Admin', 'User'), -- pw: admin
('gateagent1', '$2a$11$6y2KdL.OYdgZeBy.ZrKX1O9l4j8k6mP2n4q6r8s0t2u4v6w8x0y2z4a', 'GateAgent', 'agent1@skyflow.com', 'Gate', 'Agent'); -- pw: agent1

INSERT INTO StaffDetails (UserId, YearsOfExperience, Status) VALUES
(2, 5, 'Active');

INSERT INTO Flights (FlightNumber, OriginAirportId, DestinationAirportId, DepartureTime, ArrivalTime, AircraftId, Capacity, GateAgentId) VALUES
('SKY101', 1, 2, NOW() + INTERVAL '2 hours', NOW() + INTERVAL '4 hours', 1, 180, 2);

