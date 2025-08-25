-- Drop tables if already exist (to avoid conflicts while testing)
Create Database MVCAssignment1;

-- Create Country Table
CREATE TABLE Country (
    CountryId INT PRIMARY KEY IDENTITY(1,1),
    CountryName VARCHAR(100) NOT NULL
);


-- Create City Table
CREATE TABLE City (
    CityId INT PRIMARY KEY IDENTITY(1,1),
    CityName VARCHAR(100) NOT NULL,
    CountryId INT NOT NULL FOREIGN KEY REFERENCES Country(CountryId)
);


-- Create Customer Table
CREATE TABLE Customer (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    PhoneNumber VARCHAR(10) NOT NULL,
    CountryId INT NOT NULL FOREIGN KEY REFERENCES Country(CountryId),
    CityId INT NOT NULL FOREIGN KEY REFERENCES City(CityId)
);


-- Insert sample Countries
INSERT INTO Country (CountryName) VALUES ('India'), ('USA'), ('UK'),('Bangladesh'),('Malaysia');

-- Insert sample Cities
INSERT INTO City (CityName, CountryId) VALUES 
('Ahmedabad', 1), ('Mumbai', 1), ('Delhi', 1),  -- India
('New York', 2), ('Chicago', 2), ('Houston', 2), -- USA
('London', 3), ('Manchester', 3), ('Liverpool', 3), -- UK
('Dhaka',4), ('Pabna',4), ('Jessor',4),
('Kuala Lumpur',5) , ('Ipoh',5),('LangKawi',5)
GO

select * from Country;
select * from City;
select * from Customer;


CREATE PROCEDURE pc_SaveCustomers
		@FirstnName varchar(50),
		@LastName varchar(50),
		@PhoneNumber varchar(10),
		@CountryId int,
		@CityId int
AS
	BEGIN
		SET NOCOUNT ON

		INSERT INTO Customer([FirstName],[LastName],[PhoneNumber],[CountryId],[CityId])
		Values (@FirstnName, @LastName,@PhoneNumber,@CountryId, @CityId	);
	END;


	SELECT CountryId, CountryName FROM Country;



	CREATE PROCEDURE sp_SearchCustomers
    @Id INT = NULL,
    @FirstName NVARCHAR(50) = NULL,
    @LastName NVARCHAR(50) = NULL,
    @CountryId INT = NULL,
    @CityIds NVARCHAR(MAX) = NULL 
AS
BEGIN
    SELECT c.CustomerId,
           c.FirstName + ' ' + c.LastName AS FullName,
           ci.CityName,
           co.CountryName
    FROM Customer c
    INNER JOIN City ci ON c.CityId = ci.CityId
    INNER JOIN Country co ON c.CountryId = co.CountryId
    WHERE (@Id IS NULL OR c.CustomerId = @Id)
      AND (@FirstName IS NULL OR c.FirstName LIKE '%' + @FirstName + '%')
      AND (@LastName IS NULL OR c.LastName LIKE '%' + @LastName + '%')
      AND (@CountryId IS NULL OR c.CountryId = @CountryId)
      AND (
            @CityIds IS NULL 
            OR c.CityId IN (SELECT value FROM STRING_SPLIT(@CityIds, ','))
          )
END
GO

-- Delete Customer
CREATE PROCEDURE sp_DeleteCustomer
    @CustomerId INT
AS
BEGIN
    DELETE FROM Customer WHERE CustomerId = @CustomerId
END
GO



-- Get Customer by Id (for Edit)
CREATE PROCEDURE sp_GetCustomerById
    @CustomerId INT
AS
BEGIN
    SELECT CustomerId, FirstName, LastName, PhoneNumber, CountryId, CityId
    FROM Customer
    WHERE CustomerId = @CustomerId
END
GO

-- Update Customer
CREATE PROCEDURE sp_UpdateCustomer
    @CustomerId INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @PhoneNumber NVARCHAR(15),
    @CountryId INT,
    @CityId INT
AS
BEGIN
    UPDATE Customer
    SET FirstName=@FirstName, LastName=@LastName,
        PhoneNumber=@PhoneNumber, CountryId=@CountryId, CityId=@CityId
    WHERE CustomerId=@CustomerId
END
GO

