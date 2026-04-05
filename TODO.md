
# SkyFlow-Air: Enhance Agent/Flight Info Display

## Pending Steps
- [x] Step 3: Fixed assignment sync + Test changes by running `dotnet run`, login as GateAgent, check Flight Manifest (Admin assigns create StaffAssignment records now)

## Completed
- [x] Step 1: Edit Program.cs to inject StaffAssignmentRepository into GateAgent constructor
- [x] Step 2: Edit Models/GateAgent.cs 
  - Add StaffAssignmentRepository field and update ctor
  - Switch ShowFlightManifestAsync to use _staffRepo.GetAgentFlightsAsync
  - Enhance flight manifest table to show full info: ID, Flight#, Origin, Dest, Dep, Arr, Status, Occupancy/Capacity, Aircraft ID
  - Add new menu option 'View All Agents & Assignments'
- [x] Step 4: Update TODO.md and attempt completion

