SOLID Principles 

Dependency Inversion Principle (DIP). 
* Where: It was located in program.cs and Controllers
* Why: was it a violation: The ItemController correctly depended on an abstraction (IItemReader), but the application's Dependency Injection (DI) container was missing the 
configuration to resolve this interface to a concrete implementation
* The fix: I registered the services in the DI container inside Program.cs. First, 
I mapped the repository using builder.Services.AddHttpClient<IItemReader, 
ItemRepository>(); to fetch the external data. Later, as the architecture evolved, 
I also registered the new service layer using builder.Services.AddScoped<IGradeService, GradeService>(); to ensure all abstractions could be cleanly resolved.

Single Responsibility Principle (SRP) Violation
   Where in the code: Controllers/ItemController.cs (specifically inside the GetAll() method).

* Why it is a violation: A Controller should have exactly one responsibility: receiving HTTP requests and returning HTTP responses. \
In the original codebase, the ItemController was also handling core business logic, such as counting the total items, calculating the average value, and interacting directly with the data access layer.

* The fix I applied: I introduced a dedicated Service Layer by creating IGradeService and GradeService. I moved all the business logic—including the filtering requirements (grades >= 5, active status, and taking the top N items)—out of the 
Controller and into this new service. I then injected IGradeService into the ItemController. Now, the Controller simply delegates the work to the Service and wraps the result in an Ok() HTTP response, cleanly separating the concerns.