# Add Booking Creation

## Complete
- [x] Edit Models/Admin.cs: Add "Create Booking" to Manage Flights (menu + CreateBookingAsync with lists + AddAsync)
- [x] List passengers (UserRepository.GetAllAsync, Role="Passenger"), flights (FlightRepository)
- [x] Input PassengerId, FlightId, Seat → BookingRepository.AddAsync
- [x] Test dotnet run (run to verify)

**Fixed FK**: PassengerId uses UserId, but Booking FK requires PassengerId. Create Passenger record after User for valid ID.

Task done.


